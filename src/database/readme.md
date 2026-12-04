<Table>
  <tr>
   <td><a href="https://aventurateatros.com.br/"><img src="../../assets/LOGO_AVENTURA.png" alt="Aventura Teatros" border="0"></td>
       <td>
      <a href= "https://www.inteli.edu.br/"><img src="../../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Nome do Projeto: Portal Aventura

## Nome do Grupo: Grupo 01

# 1 Modelo Físico de Dados

O modelo físico de dados pode ser encontrado no arquivo [`01_create_database.sql`](01_create_database.sql), seguido pelo arquivo de população inicial do banco no arquivo [`02_initial_data.sql`](02_initial_data.sql).

## 1.1 Implantação

A implantação do banco de dados foi realizada utilizando a plataforma Supabase, que oferece infraestrutura gerenciada baseada em PostgreSQL, autenticação integrada, armazenamento e APIs automáticas para acesso aos dados.

A estrutura física do banco encontra-se dividida em dois arquivos principais:

* `01_create_database.sql` — responsável pela criação das tabelas, relacionamentos, restrições e regras de integridade;
* `02_initial_data.sql` — responsável pela inserção dos dados iniciais necessários para testes e funcionamento básico do sistema.

### Requisitos

| Item                  | Versão Recomendada    |
| :-------------------- | :-------------------- |
| PostgreSQL (Supabase) | PostgreSQL 15+        |
| Conta Supabase        | Gratuita ou superior  |
| SQL Editor            | Integrado ao Supabase |

### Dependências e Recursos Utilizados

O modelo utiliza recursos nativos do PostgreSQL disponibilizados pelo Supabase, incluindo:

* Tipo `UUID` para identificação única dos registros;
* Constraints `PRIMARY KEY`, `FOREIGN KEY`, `UNIQUE` e `CHECK`;
* Expressões regulares (`regex`) para validação de URLs;
* `CURRENT_TIMESTAMP` para geração automática de timestamps;
* Política `ON DELETE CASCADE` para manutenção automática da integridade referencial.

Além disso, o Supabase fornece automaticamente:

* API REST para acesso às tabelas;
* Interface visual para gerenciamento do banco;
* Sistema de autenticação integrado;
* Controle de permissões via políticas de segurança (RLS).

### Procedimento de Configuração no Supabase

1. Criar um novo projeto na plataforma [Supabase](https://supabase.com?utm_source=chatgpt.com).

2. Após a criação do projeto, acessar a seção **SQL Editor** no painel administrativo.

3. Executar o conteúdo do arquivo `01_create_database.sql` para criação da estrutura do banco de dados.

4. Em seguida, executar o conteúdo do arquivo `02_initial_data.sql` para popular o banco com os dados iniciais.

> **Reset / recriação do banco:** para recriar o banco do zero (ou desfazer uma execução),
> rode primeiro o [`03_rollback.sql`](03_rollback.sql) — ele remove triggers, função de
> auditoria, tabelas e *constraints* na ordem correta de dependências (filhas primeiro,
> `CASCADE`) — e em seguida reexecute `01_create_database.sql` e `02_initial_data.sql`. O
> ciclo de setup/reset é, portanto: `03_rollback.sql` → `01_create_database.sql` →
> `02_initial_data.sql`.

### Ajustes Necessários

Antes da utilização em ambiente de produção, recomenda-se:

* Configurar políticas de segurança utilizando **Row Level Security (RLS)**;
* Criar usuários e permissões adequadas para cada perfil do sistema;
* Configurar variáveis de ambiente contendo:

  * URL do projeto Supabase;
  * Chave pública (`anon key`);
  * Chave de serviço (`service_role key`);
* Revisar índices para otimização de consultas com grande volume de dados;
* Configurar backups automáticos disponíveis pela plataforma.

### Estrutura Implantada

O processo de implantação cria automaticamente as seguintes entidades principais:

* `venues`
* `genres`
* `cultural_events`
* `sessions`
* `reviews`
* `event_tags`
* `audit_logs` (trilha de auditoria — ver §1.5)

> **Usuários:** não há tabela `users` neste schema. Os usuários da plataforma são gerenciados pelo **Supabase Auth** (schema `auth`, tabela `auth.users`), acessível pela aba **Authentication** do projeto. O perfil/papel (`role`) do usuário fica no metadata do Auth (`raw_app_meta_data`). A tabela `reviews` referencia diretamente `auth.users(id)`.

Todos os relacionamentos e regras de integridade são aplicados automaticamente durante a execução dos scripts SQL, garantindo consistência e confiabilidade dos dados desde a inicialização do sistema.

## 1.2 Regras de Negócio

A integridade dos dados é fundamentada no uso de identificadores universais únicos (UUID) e restrições de unicidade em campos críticos. A tabela abaixo resume as principais restrições aplicadas para evitar a duplicidade de informações e garantir a correta identificação dos registros.

| Tabela | Campo(s) | Tipo de Restrição | Descrição da Regra |
| :--- | :--- | :--- | :--- |
| Todas | `id` | `PRIMARY KEY` | Garante a identificação única de cada registro através de um UUID. |
| genres | `name` | `UNIQUE` | Garante que não existam gêneros duplicados no sistema. |
| cultural_events | `source_item_id` | `UNIQUE`, `CHECK > 0` | Mantém a referência ao identificador numérico histórico usado pelo modelo de recomendação. |
| reviews | `user_id`, `event_id` | `UNIQUE` | Restringe cada usuário a realizar apenas uma avaliação por evento. |
| event_tags | `event_id`, `genre_id` | `UNIQUE` | Evita a associação duplicada de um mesmo gênero a um evento. |

Para assegurar que os dados inseridos sejam logicamente válidos, foram implementadas cláusulas `CHECK`. Estas regras operam diretamente no motor do banco de dados, rejeitando qualquer tentativa de inserção ou atualização que viole os critérios estabelecidos.

A consistência temporal é vital para o agendamento de eventos. A regra `chk_event_dates` na tabela `cultural_events` assegura que a data de encerramento (`end_date`) nunca seja anterior à data de início (`start_date`). Adicionalmente, o campo `purchase_link` passa por uma validação de formato via expressão regular para garantir que apenas URLs válidas sejam armazenadas.

Alguns campos possuem domínios de valores estritos para manter a padronização do sistema.

> Regra de Avaliação: O campo `rating` na tabela `reviews` deve obrigatoriamente conter um valor inteiro entre 1 e 5, representando a escala de satisfação do usuário.

O papel do usuário (`admin`/`customer`) não fica neste schema: é gerenciado pelo Supabase Auth, no metadata de `auth.users`. Em `cultural_events`, o campo `source_item_id` deve ser positivo e único, permitindo resolver os IDs numéricos históricos do modelo para os UUIDs internos do catálogo relacional.

Os relacionamentos entre as entidades utilizam a política `ON DELETE CASCADE`. Esta decisão arquitetural garante que, ao remover um registro pai (como um `cultural_event`), todos os dados dependentes (sessões, avaliações e tags) sejam eliminados automaticamente, prevenindo a existência de registros órfãos que poderiam comprometer a integridade do sistema.

## 1.3 Dicionário de Dados

O banco de dados do projeto foi estruturado para armazenar informações relacionadas a usuários, eventos culturais, sessões e avaliações. O modelo busca garantir rastreabilidade, organização e suporte ao sistema de recomendação por meio do vínculo entre UUIDs internos e IDs históricos do catálogo. Recomendações materializadas não fazem parte do schema relacional; quando persistidas, pertencem ao banco documental. O dicionário de dados, que pode ser encontrado no arquivo [`DicionarioDeDados.xlsx`](../../assets/computacao/DicionarioDeDados.xlsx), detalha essas informações e permite um entendimento mais profundo do modelo.

#### Delta desta sprint (o que mudou em relação à Sprint 3)

O dicionário e o modelo físico evoluíram de forma incremental. A tabela abaixo torna explícito
o que foi **adicionado/alterado nesta sprint** em relação ao schema entregue na Sprint 3:

| Item | Mudança nesta sprint | Origem / motivação |
| :--- | :--- | :--- |
| `audit_logs` (+ `fn_audit()` e *triggers*) | **Adicionado** — trilha de auditoria transacional do catálogo (ver §1.5). | Rastreabilidade/auditabilidade (RNF08) acima do `created_at`. |
| Índices de performance (`idx_reviews_event_id`, `idx_sessions_event_id_date`, `idx_sessions_venue_id`, `idx_event_tags_genre_id`, `idx_cultural_events_start_date`) | **Adicionados/consolidados** a partir das consultas reais do `database-api`. | Otimização do modelo físico, comprovada por `EXPLAIN ANALYZE` sob massa (§2.1.1). |
| `cultural_events.source_item_id` (`UNIQUE`, `CHECK > 0`) | **Mantido** da Sprint 3 — vínculo UUID interno ↔ ID histórico do catálogo. | Resolução dos IDs numéricos do modelo de recomendação. |
| Tabela `interactions` | **Permanece fora** do schema relacional (no MongoDB). | Decisão de persistência poliglota (ver `Projeto.md` §5.4.6). |

> Itens marcados como **Mantido** já existiam na Sprint 3 e são listados apenas para deixar a
> fronteira do delta inequívoca; os marcados como **Adicionado** são a evolução desta entrega.

### Tabelas Principais

#### Usuários (`auth.users` — Supabase Auth)

Os usuários **não** possuem tabela neste schema. São gerenciados pelo **Supabase Auth** (tabela `auth.users`), criados via aba **Authentication** ou pelo fluxo de cadastro da aplicação. Os campos relevantes para o domínio são:

| Coluna              | Tipo      | Restrição                        | Descrição                                              |
| ------------------- | --------- | -------------------------------- | ------------------------------------------------------ |
| id                  | uuid      | PK                               | Identificador único do usuário (referenciado por `reviews.user_id`) |
| email               | varchar   | UNIQUE, NOT NULL                 | Email do usuário (gerenciado pelo Auth, único)         |
| raw_app_meta_data   | jsonb     | —                                | Metadata onde fica o perfil/papel (`admin`/`customer`) |
| created_at          | timestamp | NOT NULL DEFAULT                 | Data de criação do registro no Auth                    |

#### `venues`

Armazena os equipamentos culturais onde os eventos acontecem.

| Coluna         | Tipo      | Restrição                | Descrição                        |
| -------------- | --------- | ------------------------ | -------------------------------- |
| id             | uuid      | PK                       | Identificador único              |
| name           | varchar   | NOT NULL                 | Nome do local                    |
| address        | varchar   | NOT NULL                 | Endereço do equipamento cultural |
| aventura_venue | boolean   | DEFAULT FALSE            | Indica se pertence à Aventura    |
| created_at     | timestamp | NOT NULL DEFAULT         | Data de criação                  |

#### `genres`

Define os gêneros dos eventos culturais.

| Coluna | Tipo    | Restrição        | Descrição           |
| ------ | ------- | ---------------- | ------------------- |
| id     | uuid    | PK               | Identificador único |
| name   | varchar | UNIQUE, NOT NULL | Nome do gênero      |

#### `cultural_events`

Armazena os eventos culturais cadastrados na plataforma.

| Coluna              | Tipo      | Restrição                                   | Descrição                     |
| ------------------- | --------- | ------------------------------------------- | ----------------------------- |
| id                  | uuid      | PK                                          | Identificador único           |
| title               | varchar   | NOT NULL                                    | Nome do evento                |
| description         | text      | —                                           | Descrição detalhada           |
| aventura_production | boolean   | DEFAULT FALSE                               | Indica se é produção própria  |
| start_date          | timestamp | NOT NULL                                    | Data de início                |
| end_date            | timestamp | CHECK (IS NULL OR >= start_date)            | Data de encerramento          |
| purchase_link       | varchar   | CHECK (regex URL `^https?://...`)           | Link para compra de ingressos |
| created_at          | timestamp | NOT NULL DEFAULT                            | Data de criação               |
| source_item_id      | integer   | NOT NULL, UNIQUE, CHECK (> 0)               | ID numérico histórico usado pelo modelo de recomendação |

#### `sessions`

Registra as sessões relacionadas aos eventos culturais.

| Coluna       | Tipo      | Restrição                                   | Descrição                |
| ------------ | --------- | ------------------------------------------- | ------------------------ |
| id           | uuid      | PK                                          | Identificador único      |
| event_id     | uuid      | NOT NULL, FK → cultural_events ON DELETE CASCADE | Referência ao evento |
| venue_id     | uuid      | NOT NULL, FK → venues ON DELETE CASCADE     | Referência ao local      |
| session_date | timestamp | NOT NULL                                    | Data e horário da sessão |
| notes        | text      | —                                           | Observações adicionais   |

#### `reviews`

Armazena avaliações realizadas pelos usuários.

> **Contrato de dados:** a tabela `reviews` está **vazia após o seed** (`02_initial_data.sql`), por design — as avaliações são criadas em runtime pelos usuários via aplicação. O script de seed roda sem erro (EXIT 0) com `count = 0` em `reviews`; isso é comportamento esperado, não defeito do seed.

| Coluna     | Tipo      | Restrição                                            | Descrição                |
| ---------- | --------- | ---------------------------------------------------- | ------------------------ |
| id         | uuid      | PK                                                   | Identificador único      |
| user_id    | uuid      | NOT NULL, FK → auth.users ON DELETE CASCADE          | Referência ao usuário (`auth.users` do Supabase Auth) |
| event_id   | uuid      | NOT NULL, FK → cultural_events ON DELETE CASCADE     | Referência ao evento     |
| rating     | int       | NOT NULL, CHECK (1–5), UNIQUE com event_id (ver abaixo) | Nota atribuída ao evento |
| comment    | text      | —                                                    | Comentário da avaliação  |
| created_at | timestamp | NOT NULL DEFAULT                                     | Data de criação          |

> Restrição composta: `UNIQUE (user_id, event_id)` — cada usuário pode avaliar um mesmo evento apenas uma vez (`uq_user_event_review`).

#### `event_tags`

Tabela associativa entre eventos e gêneros.

| Coluna   | Tipo | Restrição                                          | Descrição            |
| -------- | ---- | -------------------------------------------------- | -------------------- |
| id       | uuid | PK                                                 | Identificador único  |
| event_id | uuid | NOT NULL, FK → cultural_events ON DELETE CASCADE   | Referência ao evento |
| genre_id | uuid | NOT NULL, FK → genres ON DELETE CASCADE            | Referência ao gênero |

> Restrição composta: `UNIQUE (event_id, genre_id)` — evita associação duplicada do mesmo gênero a um evento (`uq_event_genre`).

### Relacionamentos Principais

* Um usuário pode realizar várias avaliações (`reviews`).
* Um evento pode possuir várias sessões (`sessions`).
* Um evento pode estar associado a vários gêneros através de `event_tags`.
* O catálogo relacional expõe `source_item_id` para resolver recomendações geradas com IDs históricos do modelo.
* Sessões relacionam eventos culturais e locais (`venues`).

### Objetivo do Modelo

O modelo foi projetado para:

* Gerenciar eventos culturais e suas sessões;
* Armazenar interações e avaliações dos usuários;
* Permitir categorização por gêneros;
* Suportar mecanismos de recomendação personalizados;
* Garantir organização e integridade relacional dos dados.

## 1.4 Índices e Otimizações de Performance

Os índices foram definidos a partir das **consultas reais** executadas pelo `database-api` (`src/database-api/Repositories/ShowRepository.cs`), e não de forma especulativa. Cada índice abaixo atende a um padrão de acesso concreto do sistema.

### Índices criados

| Índice | Tabela | Coluna(s) | Consulta que o justifica |
| :--- | :--- | :--- | :--- |
| `idx_reviews_event_id` | `reviews` | `event_id` | Subconsultas `AVG(rating)` e `COUNT(*) WHERE r.event_id = ce.id`, executadas para cada show em toda listagem. A UNIQUE `(user_id, event_id)` não cobre busca só por `event_id`. |
| `idx_sessions_event_id_date` | `sessions` | `event_id, session_date` | Join `s.event_id = ce.id` (detalhe do show / `venues_json`) e o fluxo "próximos shows" (`GetUpcomingShowsAsync`: filtro `session_date >=` + `MIN(session_date)` + ordenação). |
| `idx_sessions_venue_id` | `sessions` | `venue_id` | FK para `venues`: join com `venues` e `ON DELETE CASCADE` ao remover um local. |
| `idx_event_tags_genre_id` | `event_tags` | `genre_id` | FK para `genres`: join no filtro por gênero e `ON DELETE CASCADE` ao remover um gênero. |
| `idx_cultural_events_start_date` | `cultural_events` | `start_date, id` | `ORDER BY ce.start_date, ce.id` + filtro `start_date >=` na listagem paginada (`GetShowsAsync`). Casa com a ordenação e evita o *sort*. |

### Índices já existentes reaproveitados (não recriados)

* **PKs (`id`)** de todas as tabelas;
* **`cultural_events.source_item_id` (UNIQUE)** — atende `GetShowBySourceItemIdAsync` (`WHERE source_item_id = @id`);
* **`uq_event_genre (event_id, genre_id)`** — a coluna líder `event_id` cobre o filtro por gênero e o `genres_json`, dispensando um índice dedicado em `event_tags.event_id`;
* **`uq_user_event_review (user_id, event_id)`** — cobre buscas por `user_id`.

### Otimização opcional: busca textual por título

A listagem filtra por título com `LOWER(ce.title) LIKE '%termo%'`. O curinga à esquerda impede o uso de um btree comum. Se a busca por título entrar nos cenários do teste de carga, habilite o índice de trigramas (bloco comentado no `01_create_database.sql`):

```sql
CREATE EXTENSION IF NOT EXISTS pg_trgm;
CREATE INDEX IF NOT EXISTS "idx_cultural_events_title_trgm"
  ON "cultural_events" USING gin (LOWER("title") gin_trgm_ops);
```

### Como coletar as evidências (EXPLAIN ANALYZE)

Rode os planos **antes e depois** de criar os índices para comparar. Exemplos alinhados às consultas do repositório:

```sql
-- Listagem paginada (GetShowsAsync) — ordenação + agregados de reviews
EXPLAIN ANALYZE
SELECT ce.id, ce.title,
       (SELECT AVG(r.rating) FROM reviews r WHERE r.event_id = ce.id) AS avg
FROM cultural_events ce
ORDER BY ce.start_date, ce.id
LIMIT 20 OFFSET 0;

-- Próximos shows (GetUpcomingShowsAsync) — join + filtro por data
EXPLAIN ANALYZE
SELECT ce.id, MIN(s.session_date)
FROM cultural_events ce
INNER JOIN sessions s ON s.event_id = ce.id
WHERE s.session_date >= CURRENT_TIMESTAMP::timestamp
GROUP BY ce.id;

-- Detalhe do show (GetShowByIdAsync) — sessões de um evento
EXPLAIN ANALYZE
SELECT s.id, s.venue_id, s.session_date
FROM sessions s
WHERE s.event_id = '<uuid_de_um_evento>';
```

> **Observação sobre volume:** com a massa atual (~570 eventos e poucas sessões/reviews) o planejador pode optar por *sequential scan* mesmo com os índices presentes, pois ler a tabela inteira sai mais barato. O ganho dos índices fica evidente sob o **volume representativo do teste de carga**; por isso a coleta de `EXPLAIN ANALYZE` deve ser feita após gerar a massa de dados ampliada — a prova sob massa está em [§2.1.1](#211-prova-sob-massa-representativa-antes--depois-rows--0).

---

## 1.5 Rastreabilidade e Auditoria Transacional

Para elevar a **auditabilidade (RNF08)** acima do simples `created_at`, o modelo relacional
mantém uma **trilha de auditoria no próprio banco**, atualizada por *triggers* dentro da mesma
transação da operação de origem. Isso complementa o `tracking-service` (interações de usuário
no MongoDB) com uma trilha de mudanças do catálogo relacional.

**Componentes (em `01_create_database.sql`):**

| Objeto | Tipo | Papel |
| :--- | :--- | :--- |
| `audit_logs` | Tabela | Histórico `INSERT`/`UPDATE`/`DELETE` com `old_data`/`new_data` (jsonb), `changed_by` (`auth.uid()`) e `changed_at`. |
| `fn_audit()` | Função `plpgsql` | Função única reutilizada por todos os *triggers*; serializa a linha em jsonb e resolve o ator. |
| `trg_audit_cultural_events`, `trg_audit_sessions`, `trg_audit_reviews` | Triggers `AFTER ... FOR EACH ROW` | Disparam a auditoria nos pontos críticos (catálogo, sessões e avaliações). |

**Garantia transacional.** Como os *triggers* são `AFTER ... FOR EACH ROW`, o registro de
auditoria é gravado na **mesma transação** da operação auditada: só persiste no `COMMIT` e é
descartado no `ROLLBACK`. Comportamento validado em PostgreSQL 15 (uma operação dentro de um
bloco `BEGIN ... ROLLBACK` não deixa linha em `audit_logs`; após `COMMIT`, a linha aparece com
`old_data`/`new_data` corretos):

```sql
BEGIN;
  UPDATE cultural_events SET title = 'Novo título' WHERE source_item_id = 1;
  -- SELECT count(*) FROM audit_logs;  -- linha provisória visível dentro da TX
ROLLBACK;                              -- auditoria descartada junto com o dado
-- SELECT count(*) FROM audit_logs;     -- volta ao estado anterior

-- Consultar o histórico de um registro:
SELECT operation, changed_at, old_data->>'title', new_data->>'title'
FROM audit_logs
WHERE table_name = 'cultural_events' AND record_id = '<uuid>'
ORDER BY changed_at;
```

O `03_rollback.sql` remove triggers, função e tabela de auditoria antes das demais tabelas.

---

# 2. Teste de Carga

## 2.1. Planos de Execução Documentados (EXPLAIN ANALYZE)

### 2.1.1 Prova sob massa representativa (antes × depois, `rows > 0`)

A massa atual do seed (~570 eventos) é pequena demais para o planejador: ele opta por
*sequential scan* mesmo com os índices presentes, e os filtros podem não retornar *match*
(`rows=0`, `never executed`) — o que **não prova** o ganho dos índices. Para fechar a prova,
a consulta de listagem do catálogo (`GetShowsAsync`) foi reexecutada sob **massa
representativa que produz `rows > 0`**: **50.000 eventos** (metade com "musical" no título)
e **150.000 reviews**. O experimento é reprodutível via
[`explain_benchmark.sql`](explain_benchmark.sql):

```bash
docker run -d --name pa_bench -e POSTGRES_PASSWORD=bench -e POSTGRES_DB=bench postgres:15
docker exec -i pa_bench psql -U postgres -d bench -f - < src/database/explain_benchmark.sql
```

Cada índice foi medido isoladamente (`DROP`/`CREATE INDEX` + `ANALYZE`), comparando o mesmo
plano com e sem ele. Resultado (`EXPLAIN (ANALYZE, BUFFERS)`):

| Índice avaliado | Consulta | Plano **sem** índice | Plano **com** índice | Execution Time | Ganho |
| :--- | :--- | :--- | :--- | :--- | :--- |
| `idx_reviews_event_id` | Listagem do catálogo (agregado correlacionado `AVG(rating)` por evento) | `Seq Scan on reviews` (30.940 buffers, `rows=3` × 20 loops) | `Bitmap Index Scan on idx_reviews_event_id` (120 buffers no subplano) | **159,0 ms → 17,0 ms** | **~9,4×** |
| `idx_cultural_events_start_date` | Range `start_date >=` + `ORDER BY (start_date, id)` + `LIMIT` | `Seq Scan` + `top-N heapsort` (458 buffers, custo 1645) | `Index Scan` (23 buffers, custo 2,91; *sort eliminado*) | **4,65 ms → 0,07 ms** | **~65×** |

**Leitura honesta dos planos:**
* O índice **`idx_reviews_event_id`** é o de maior impacto: transforma o subplano
  correlacionado de `Seq Scan` (que relê toda a tabela de reviews a cada evento da página)
  em `Bitmap Index Scan`, derrubando o `Execution Time` de **159 ms para 17 ms**.
* O índice **`idx_cultural_events_start_date`** elimina o *sort* e troca o `Seq Scan` por
  `Index Scan` no filtro de data — desde que **a busca por título não use o curinga à
  esquerda** (`LIKE '%musical%'`). Esse curinga força um `Seq Scan` em `cultural_events`
  independentemente do índice de data; o remédio é o índice GIN de trigramas (`pg_trgm`,
  bloco opcional no `01_create_database.sql`), e foi por isso que a medição do `start_date`
  foi isolada na consulta de range puro.

Logs completos das execuções: [`tests/load/results/explain-benchmark.log`](../../tests/load/results/explain-benchmark.log)
e [`explain-benchmark-startdate.log`](../../tests/load/results/explain-benchmark-startdate.log).

### 2.1.2 Plano sobre a massa atual do seed (catálogo em produção)

A principal consulta de leitura do catálogo (`GetShowsAsync`, que realiza múltiplos joins e agregações JSON) também foi avaliada sobre a massa atual do seed para registrar o comportamento físico em produção.

**Comportamento Observado:**
* **Uso de Índices Confirmado:** A árvore de execução demonstra o uso direto do `Index Scan` no índice `idx_cultural_events_start_date`, confirmando que a evolução do modelo físico atendeu às necessidades de performance da listagem paginada e filtrada.
* **Otimização de Junções:** Em várias etapas de junção (ex: `Seq Scan on reviews` e `Seq Scan on sessions`), o otimizador exibiu a tag `(never executed)`. Como os filtros aplicados na tabela principal (`cultural_events`) restringiram o escopo da busca e não retornaram *matches* necessários para aquelas agregações específicas, o motor de banco de dados abortou a varredura nas tabelas secundárias, poupando recursos de I/O.
* **Performance:** O plano apresentou tempos excelentes (Planning Time: 3.791 ms | Execution Time: 0.385 ms).

<details>
<summary><b>Clique aqui para expandir o Query Plan completo</b></summary>

| QUERY PLAN |
| :--- |
| Limit  (cost=139.16..139.17 rows=1 width=293) (actual time=0.061..0.063 rows=0 loops=1) |
|   ->  Sort  (cost=139.16..139.17 rows=1 width=293) (actual time=0.060..0.062 rows=0 loops=1) |
|         Sort Key: ce.start_date, ce.id |
|         Sort Method: quicksort  Memory: 25kB |
|         ->  Nested Loop Left Join  (cost=117.16..139.15 rows=1 width=293) (actual time=0.029..0.031 rows=0 loops=1) |
|               Join Filter: (ce.id = reviews.event_id) |
|               ->  Hash Right Join  (cost=95.26..110.25 rows=1 width=253) (actual time=0.029..0.030 rows=0 loops=1) |
|                     Hash Cond: (s.event_id = ce.id) |
|                     ->  HashAggregate  (cost=41.67..48.80 rows=571 width=48) (never executed) |
|                           Group Key: s.event_id |
|                           ->  Nested Loop  (cost=0.16..35.88 rows=771 width=96) (never executed) |
|                                 ->  Seq Scan on sessions s  (cost=0.00..15.71 rows=771 width=32) (never executed) |
|                                 ->  Memoize  (cost=0.16..0.24 rows=1 width=80) (never executed) |
|                                       Cache Key: s.venue_id |
|                                       Cache Mode: logical |
|                                       ->  Index Scan using venues_pkey on venues v  (cost=0.15..0.23 rows=1 width=80) (never executed) |
|                                             Index Cond: (id = s.venue_id) |
|                     ->  Hash  (cost=53.58..53.58 rows=1 width=221) (actual time=0.020..0.021 rows=0 loops=1) |
|                           Buckets: 1024  Batches: 1  Memory Usage: 8kB |
|                           ->  Hash Right Join  (cost=39.25..53.58 rows=1 width=221) (actual time=0.020..0.021 rows=0 loops=1) |
|                                 Hash Cond: (et.event_id = ce.id) |
|                                 ->  HashAggregate  (cost=32.49..39.61 rows=570 width=48) (never executed) |
|                                       Group Key: et.event_id |
|                                       ->  Nested Loop  (cost=0.16..28.21 rows=570 width=64) (never executed) |
|                                             ->  Seq Scan on event_tags et  (cost=0.00..11.70 rows=570 width=32) (never executed) |
|                                             ->  Memoize  (cost=0.16..0.26 rows=1 width=48) (never executed) |
|                                                   Cache Key: et.genre_id |
|                                                   Cache Mode: logical |
|                                                   ->  Index Scan using genres_pkey on genres g  (cost=0.15..0.25 rows=1 width=48) (never executed) |
|                                                         Index Cond: (id = et.genre_id) |
|                                 ->  Hash  (cost=6.74..6.74 rows=1 width=189) (actual time=0.008..0.009 rows=0 loops=1) |
|                                       Buckets: 1024  Batches: 1  Memory Usage: 8kB |
|                                       ->  Index Scan using idx_cultural_events_start_date on cultural_events ce  (cost=0.28..6.74 rows=1 width=189) (actual time=0.008..0.008 rows=0 loops=1) |
|                                             Index Cond: (start_date >= '2026-01-01 00:00:00'::timestamp without time zone) |
|                                             Filter: (lower((title)::text) ~~ '%musical%'::text) |
|               ->  HashAggregate  (cost=21.90..24.40 rows=200 width=56) (never executed) |
|                     Group Key: reviews.event_id |
|                     ->  Seq Scan on reviews  (cost=0.00..16.80 rows=680 width=20) (never executed) |
| Planning Time: 3.791 ms |
| Execution Time: 0.385 ms |

</details>

## 2.2. Teste de Carga Executado (Stress Test)

Foi desenvolvido um script no k6 (`load_test.js`) para simular o comportamento de múltiplos usuários consultando o catálogo e registrando interações simultaneamente.

* **Cenário:** Ramp-up para 50 Virtual Users (VUs) simultâneos, operando em *loop* contínuo durante 2 minutos.

**Evidência do Relatório do k6 (execução após as melhorias — aprovada):**
![Print do terminal com o resultado do k6](../../assets/computacao/teste-de-carga.png)

### 2.2.1 Volume e Latência Registrados (antes × depois)

A carga foi re-executada contra o **código original** (pré-melhorias) e contra a versão **após as melhorias da Sprint 5**, no mesmo perfil (50 VUs, 2 min). Postgres no **Supabase cloud** e MongoDB em container local.

| Métrica | Antes (código original) | Depois (melhorias Sprint 5) | Limiar |
|---|---|---|---|
| Requisições processadas | 4402 (~36,6 req/s) | **9002 (~74,6 req/s)** | — |
| `http_req_duration` p(95) | 2,13 s | **1,44 ms** | `< 500 ms` ✅ |
| `http_req_failed` | 5,36 % | **0,05 %** | `< 1 %` ✅ |
| `GET /shows status 200` | 89 % | **99,9 %** | 100 % |
| `POST /interactions status 201` | 100 % | 100 % | 100 % |

### 2.2.2 Gargalo Identificado (e como foi resolvido)

**Leitura e concorrência (PostgreSQL/Supabase).** Sob 50 VUs em *loop*, a rota `GET /shows` saturava: o *pool* de conexões padrão formava fila no *pooler* do Supabase (plano gratuito), com a `database-api` em **instância única**, levando o p(95) a segundos e ~11 % de falhas. A escrita no MongoDB (`POST /interactions`) manteve 100 % de sucesso — não era o gargalo.

## 2.3. Melhorias Aplicadas (Sprint 5)

As ações técnicas mapeadas a partir do gargalo foram implementadas na `database-api` e validadas pela re-execução do k6 acima:

* **Cache de leitura do catálogo:** padrão `VhsCache`/Decorator sobre `IDistributedCache` (TTL 60 s) envolvendo os `GET` de `ShowsController`. Serve as listagens da memória, derrubando o p(95) de 2,13 s para ~1,44 ms e praticamente zerando as falhas.
* **Tuning de conexões de banco:** `MaxPoolSize=20`, `MinPoolSize=2`, *timeouts* curtos (fail-fast) e *keep-alive* aplicados à *connection string* do Postgres em `Program.cs`, eliminando a fila de conexões nos *cache misses*.
* **Escala da `database-api`:** folga de memória (512 MB) e escala horizontal documentada em `infra/docker-compose.yml` (`docker compose up -d --scale database-api=N`) para a meta de capacidade do RNF02.

