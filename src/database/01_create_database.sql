-- Os usuários da plataforma NÃO são armazenados neste schema: eles são
-- gerenciados pelo Supabase Auth (schema "auth", tabela auth.users), na
-- aba Authentication do projeto. 

CREATE TABLE "venues" (
  "id" uuid PRIMARY KEY,
  "name" varchar NOT NULL,
  "address" varchar NOT NULL,
  "aventura_venue" boolean DEFAULT FALSE,
  "created_at" timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE "genres" (
  "id" uuid PRIMARY KEY,
  "name" varchar UNIQUE NOT NULL
);

CREATE TABLE "cultural_events" (
  "id" uuid PRIMARY KEY,
  "title" varchar NOT NULL,
  "description" text,
  "aventura_production" boolean DEFAULT FALSE,
  "start_date" timestamp NOT NULL,
  "end_date" timestamp,
  "purchase_link" varchar CHECK ("purchase_link" ~ '^https?://[a-zA-Z0-9.-]+\.[a-zA-Z]{2,}(/[^[:space:]]*)?$' ),
  "created_at" timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  "source_item_id" integer NOT NULL UNIQUE CHECK ("source_item_id" > 0),
  CONSTRAINT "chk_event_dates"
    CHECK ("end_date" IS NULL OR "end_date" >= "start_date")
);

CREATE TABLE "sessions" (
  "id" uuid PRIMARY KEY,
  "event_id" uuid NOT NULL,
  "venue_id" uuid NOT NULL,
  "session_date" timestamp NOT NULL,
  "notes" text
);

CREATE TABLE "reviews" (
  "id" uuid PRIMARY KEY,
  "user_id" uuid NOT NULL,
  "event_id" uuid NOT NULL,
  "rating" int NOT NULL,
  "comment" text,
  "created_at" timestamp NOT NULL DEFAULT CURRENT_TIMESTAMP,
  CONSTRAINT "chk_rating_range"
    CHECK ("rating" BETWEEN 1 AND 5),
  CONSTRAINT "uq_user_event_review"
    UNIQUE ("user_id", "event_id")
);

CREATE TABLE "event_tags" (
  "id" uuid PRIMARY KEY,
  "event_id" uuid NOT NULL,
  "genre_id" uuid NOT NULL,
  CONSTRAINT "uq_event_genre"
    UNIQUE ("event_id", "genre_id")
);

COMMENT ON COLUMN "reviews"."rating" IS '1 to 5';

ALTER TABLE "sessions" ADD FOREIGN KEY ("event_id") REFERENCES "cultural_events" ("id") ON DELETE CASCADE;

ALTER TABLE "sessions" ADD FOREIGN KEY ("venue_id") REFERENCES "venues" ("id") ON DELETE CASCADE;

-- O usuário avaliador é gerenciado pelo Supabase Auth (auth.users).
ALTER TABLE "reviews" ADD FOREIGN KEY ("user_id") REFERENCES "auth"."users" ("id") ON DELETE CASCADE;

ALTER TABLE "reviews" ADD FOREIGN KEY ("event_id") REFERENCES "cultural_events" ("id") ON DELETE CASCADE;

ALTER TABLE "event_tags" ADD FOREIGN KEY ("event_id") REFERENCES "cultural_events" ("id") ON DELETE CASCADE;

ALTER TABLE "event_tags" ADD FOREIGN KEY ("genre_id") REFERENCES "genres" ("id") ON DELETE CASCADE;

-- =====================================================================
-- Índices de performance
-- Justificados pelas consultas reais do database-api (ShowRepository.cs).
-- Índices implícitos já existentes (NÃO recriados aqui):
--   * PKs (id) de todas as tabelas;
--   * cultural_events.source_item_id (UNIQUE) — usado em
--     GetShowBySourceItemIdAsync (WHERE source_item_id = @id);
--   * uq_event_genre (event_id, genre_id) — cobre event_tags.event_id
--     (coluna líder) usado no filtro por gênero e no genres_json;
--   * uq_user_event_review (user_id, event_id) — cobre buscas por user_id.
-- =====================================================================

-- reviews: subconsultas correlacionadas AVG(rating)/COUNT(*) WHERE
-- r.event_id = ce.id, executadas para CADA show em toda listagem.
-- A UNIQUE (user_id, event_id) NÃO ajuda aqui (event_id não é líder).
CREATE INDEX IF NOT EXISTS "idx_reviews_event_id" ON "reviews" ("event_id");

-- sessions: join s.event_id = ce.id (venues_json / detalhe do show) e o
-- fluxo "próximos shows" (JOIN + filtro session_date + MIN/ORDER BY).
-- O composto cobre tanto a busca por event_id quanto a ordenação por data.
CREATE INDEX IF NOT EXISTS "idx_sessions_event_id_date" ON "sessions" ("event_id", "session_date");

-- sessions: FK para venues (join com venues e ON DELETE CASCADE de venues).
CREATE INDEX IF NOT EXISTS "idx_sessions_venue_id" ON "sessions" ("venue_id");

-- event_tags: FK para genres (join no filtro por gênero e ON DELETE
-- CASCADE de genres). A busca por event_id já é coberta por uq_event_genre.
CREATE INDEX IF NOT EXISTS "idx_event_tags_genre_id" ON "event_tags" ("genre_id");

-- cultural_events: ORDER BY ce.start_date, ce.id + filtro start_date >=
-- na listagem paginada (GetShowsAsync). Casa exatamente com a ordenação,
-- permitindo evitar o sort e paginar via índice.
CREATE INDEX IF NOT EXISTS "idx_cultural_events_start_date" ON "cultural_events" ("start_date", "id");

-- (Opcional) Busca textual por título: LOWER(ce.title) LIKE '%termo%'.
-- O curinga à esquerda impede o uso de um btree comum; um índice GIN de
-- trigramas resolve. Habilite se a busca por título entrar no teste de
-- carga (a extensão pg_trgm está disponível no Supabase):
--   CREATE EXTENSION IF NOT EXISTS pg_trgm;
--   CREATE INDEX IF NOT EXISTS "idx_cultural_events_title_trgm"
--     ON "cultural_events" USING gin (LOWER("title") gin_trgm_ops);

-- =====================================================================
-- Rastreabilidade transacional no nível do banco relacional
-- ---------------------------------------------------------------------
-- Eleva a auditabilidade (RNF08) acima do simples created_at: cada
-- INSERT/UPDATE/DELETE nas entidades críticas do catálogo é registrado
-- de forma transacional na tabela de histórico abaixo. Como os triggers
-- disparam dentro da MESMA transação da operação de origem (AFTER ... FOR
-- EACH ROW), o registro de auditoria só é persistido se a operação for
-- COMMIT — e é descartado junto no ROLLBACK, garantindo consistência.
-- Complementa o tracking-service (interações de usuário no MongoDB) com
-- uma trilha de auditoria do modelo relacional, no próprio banco.
-- =====================================================================

CREATE TABLE IF NOT EXISTS "audit_logs" (
  "id"         bigint GENERATED ALWAYS AS IDENTITY PRIMARY KEY,
  "table_name" varchar NOT NULL,
  "record_id"  uuid,
  "operation"  varchar NOT NULL CHECK ("operation" IN ('INSERT','UPDATE','DELETE')),
  "changed_by" uuid,        -- auth.uid() quando há sessão autenticada; NULL em jobs/seed
  "changed_at" timestamptz NOT NULL DEFAULT CURRENT_TIMESTAMP,
  "old_data"   jsonb,       -- linha anterior (UPDATE/DELETE)
  "new_data"   jsonb        -- linha resultante (INSERT/UPDATE)
);

-- Consulta típica da trilha: "histórico de um registro ao longo do tempo".
CREATE INDEX IF NOT EXISTS "idx_audit_logs_table_record"
  ON "audit_logs" ("table_name", "record_id", "changed_at" DESC);

-- Função única de auditoria, reutilizada por todos os triggers.
-- auth.uid() é resolvido em tempo de execução; fora do Supabase (ex.: psql
-- local, testes) o bloco EXCEPTION mantém a função portável (changed_by NULL).
CREATE OR REPLACE FUNCTION "fn_audit"() RETURNS trigger AS $$
DECLARE
  v_actor uuid;
BEGIN
  BEGIN
    v_actor := auth.uid();
  EXCEPTION WHEN OTHERS THEN
    v_actor := NULL;
  END;

  IF (TG_OP = 'DELETE') THEN
    INSERT INTO "audit_logs" (table_name, record_id, operation, changed_by, old_data, new_data)
    VALUES (TG_TABLE_NAME, OLD.id, TG_OP, v_actor, to_jsonb(OLD), NULL);
    RETURN OLD;
  ELSIF (TG_OP = 'UPDATE') THEN
    INSERT INTO "audit_logs" (table_name, record_id, operation, changed_by, old_data, new_data)
    VALUES (TG_TABLE_NAME, NEW.id, TG_OP, v_actor, to_jsonb(OLD), to_jsonb(NEW));
    RETURN NEW;
  ELSE -- INSERT
    INSERT INTO "audit_logs" (table_name, record_id, operation, changed_by, old_data, new_data)
    VALUES (TG_TABLE_NAME, NEW.id, TG_OP, v_actor, NULL, to_jsonb(NEW));
    RETURN NEW;
  END IF;
END;
$$ LANGUAGE plpgsql;

-- Triggers nos pontos críticos: catálogo, sessões e avaliações.
DROP TRIGGER IF EXISTS "trg_audit_cultural_events" ON "cultural_events";
CREATE TRIGGER "trg_audit_cultural_events"
  AFTER INSERT OR UPDATE OR DELETE ON "cultural_events"
  FOR EACH ROW EXECUTE FUNCTION "fn_audit"();

DROP TRIGGER IF EXISTS "trg_audit_sessions" ON "sessions";
CREATE TRIGGER "trg_audit_sessions"
  AFTER INSERT OR UPDATE OR DELETE ON "sessions"
  FOR EACH ROW EXECUTE FUNCTION "fn_audit"();

DROP TRIGGER IF EXISTS "trg_audit_reviews" ON "reviews";
CREATE TRIGGER "trg_audit_reviews"
  AFTER INSERT OR UPDATE OR DELETE ON "reviews"
  FOR EACH ROW EXECUTE FUNCTION "fn_audit"();
