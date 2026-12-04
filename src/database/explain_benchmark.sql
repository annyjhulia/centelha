-- =====================================================================
-- explain_benchmark.sql — Portal Aventura (Grupo 01)
--
-- Reprodução controlada da prova de índices (EXPLAIN ANALYZE antes × depois)
-- sob MASSA REPRESENTATIVA que produz rows > 0 — fechando a lacuna de planos
-- com filtro "sem match" da massa pequena (~570 eventos).
--
-- Espelha as colunas e a consulta real de catálogo (GetShowsAsync em
-- src/database-api/Repositories/ShowRepository.cs): paginação ordenada por
-- (start_date, id) + agregados correlacionados de reviews por evento.
-- Não depende de auth.users (usa user_id solto) para ser executável em
-- qualquer PostgreSQL local, isolando o efeito físico dos índices.
--
-- Uso:
--   psql "<conn>" -f src/database/explain_benchmark.sql
--   (ou: docker run --rm -i postgres:15 ... — ver src/database/readme.md §2.1)
-- =====================================================================

\timing off
SET client_min_messages = warning;

DROP TABLE IF EXISTS bench_reviews, bench_cultural_events CASCADE;

CREATE TABLE bench_cultural_events (
  id         uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  title      varchar NOT NULL,
  start_date timestamp NOT NULL
);

CREATE TABLE bench_reviews (
  id       uuid PRIMARY KEY DEFAULT gen_random_uuid(),
  user_id  uuid NOT NULL,
  event_id uuid NOT NULL REFERENCES bench_cultural_events(id),
  rating   int  NOT NULL
);

-- ---------------------------------------------------------------------
-- Massa representativa: 50.000 eventos (metade com "musical" no título,
-- garantindo rows > 0 no filtro) + ~150.000 reviews distribuídas.
-- ---------------------------------------------------------------------
INSERT INTO bench_cultural_events (title, start_date)
SELECT
  CASE WHEN g % 2 = 0 THEN 'Espetaculo Musical ' || g
       ELSE 'Peca Teatral ' || g END,
  TIMESTAMP '2024-01-01' + (g % 900) * INTERVAL '1 day'
FROM generate_series(1, 50000) AS g;

INSERT INTO bench_reviews (user_id, event_id, rating)
SELECT gen_random_uuid(), ce.id, 1 + (random() * 4)::int
FROM bench_cultural_events ce,
     generate_series(1, 3) AS r;

-- =====================================================================
-- CONSULTA SOB TESTE — listagem paginada do catálogo (GetShowsAsync):
-- filtro start_date >= + LIKE no título + agregado correlacionado de
-- reviews + ORDER BY (start_date, id) + LIMIT/OFFSET.
-- =====================================================================

\echo '################################################################'
\echo '#  ANTES — sem idx_cultural_events_start_date / idx_reviews_event_id'
\echo '################################################################'
DROP INDEX IF EXISTS idx_bench_start_date;
DROP INDEX IF EXISTS idx_bench_reviews_event_id;
ANALYZE bench_cultural_events;
ANALYZE bench_reviews;

EXPLAIN (ANALYZE, BUFFERS, TIMING)
SELECT ce.id, ce.title,
       (SELECT AVG(r.rating) FROM bench_reviews r WHERE r.event_id = ce.id) AS avg_rating
FROM bench_cultural_events ce
WHERE ce.start_date >= TIMESTAMP '2024-06-01'
  AND LOWER(ce.title) LIKE '%musical%'
ORDER BY ce.start_date, ce.id
LIMIT 20 OFFSET 0;

\echo '################################################################'
\echo '#  DEPOIS — com idx_cultural_events_start_date / idx_reviews_event_id'
\echo '################################################################'
CREATE INDEX idx_bench_start_date       ON bench_cultural_events (start_date, id);
CREATE INDEX idx_bench_reviews_event_id ON bench_reviews (event_id);
ANALYZE bench_cultural_events;
ANALYZE bench_reviews;

EXPLAIN (ANALYZE, BUFFERS, TIMING)
SELECT ce.id, ce.title,
       (SELECT AVG(r.rating) FROM bench_reviews r WHERE r.event_id = ce.id) AS avg_rating
FROM bench_cultural_events ce
WHERE ce.start_date >= TIMESTAMP '2024-06-01'
  AND LOWER(ce.title) LIKE '%musical%'
ORDER BY ce.start_date, ce.id
LIMIT 20 OFFSET 0;

DROP TABLE bench_reviews, bench_cultural_events CASCADE;
