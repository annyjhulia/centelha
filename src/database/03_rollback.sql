-- =====================================================================
-- 03_rollback.sql — Portal Aventura (Grupo 01)
-- Desfaz a estrutura criada por 01_create_database.sql.
--
-- Uso: executar no SQL Editor do Supabase (ou psql) quando for
--      necessário recriar o banco do zero. A ordem respeita as
--      dependências de chave estrangeira (tabelas-filhas primeiro).
--      O CASCADE garante a remoção de constraints remanescentes.
-- =====================================================================

-- Auditoria/rastreabilidade transacional (triggers, função e trilha).
-- Removidos antes das tabelas para não deixar objetos órfãos.
DROP TRIGGER IF EXISTS "trg_audit_cultural_events" ON "cultural_events";
DROP TRIGGER IF EXISTS "trg_audit_sessions" ON "sessions";
DROP TRIGGER IF EXISTS "trg_audit_reviews" ON "reviews";
DROP FUNCTION IF EXISTS "fn_audit"() CASCADE;
DROP TABLE IF EXISTS "audit_logs" CASCADE;

-- Tabelas dependentes (possuem FKs para as tabelas principais)
DROP TABLE IF EXISTS "event_tags" CASCADE;
DROP TABLE IF EXISTS "reviews" CASCADE;
DROP TABLE IF EXISTS "sessions" CASCADE;

-- Tabelas principais (referenciadas pelas anteriores)
DROP TABLE IF EXISTS "cultural_events" CASCADE;
DROP TABLE IF EXISTS "genres" CASCADE;
DROP TABLE IF EXISTS "venues" CASCADE;

