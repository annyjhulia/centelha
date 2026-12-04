# Guia de Padroes de Desenvolvimento

## Sumario

- [1. Objetivo](#1-objetivo)
- [2. Escopo](#2-escopo)
- [3. Estrutura de diretorios](#3-estrutura-de-diretorios)
- [4. Padroes gerais de codificacao](#4-padroes-gerais-de-codificacao)
- [5. Padroes de nomenclatura](#5-padroes-de-nomenclatura)
  - [5.1 Documentacao Markdown](#51-documentacao-markdown)
  - [5.2 Banco de dados SQL/PostgreSQL](#52-banco-de-dados-sqlpostgresql)
  - [5.3 Python, notebooks e modelos de recomendacao](#53-python-notebooks-e-modelos-de-recomendacao)
  - [5.4 Backend C#/.NET](#54-backend-cnet)
  - [5.5 Frontend React Native](#55-frontend-react-native)
- [6. Padroes de arquitetura](#6-padroes-de-arquitetura)
  - [6.1 Padroes de projeto aplicados (criacional + comportamental)](#61-padroes-de-projeto-aplicados-criacional--comportamental)
- [7. Padroes de lint e formatacao](#7-padroes-de-lint-e-formatacao)
- [8. Padroes de testes e TDD](#8-padroes-de-testes-e-tdd)
- [9. Padroes de API e Swagger](#9-padroes-de-api-e-swagger)
- [10. Padroes de Git, branches, commits e merge requests](#10-padroes-de-git-branches-commits-e-merge-requests)
  - [10.1 Versionamento de lockfiles de dependencias](#101-versionamento-de-lockfiles-de-dependencias)
- [11. Boas praticas obrigatorias](#11-boas-praticas-obrigatorias)
- [12. Referencias internas](#12-referencias-internas)

## 1. Objetivo

Este guia define os padroes de desenvolvimento adotados pelo Projeto Aventura, incluindo organizacao de diretorios, nomenclatura, formatacao, lint, boas praticas, testes, APIs e versionamento. O objetivo e garantir consistencia entre backend, frontend, banco de dados, modelos de recomendacao e documentacao tecnica.

## 2. Escopo

Este guia se aplica a todo trabalho tecnico do Projeto Aventura:

- Documentacao em Markdown;
- Banco de dados SQL/PostgreSQL/Supabase;
- Python, notebooks e modelos de recomendacao;
- Backend C#/.NET;
- Frontend React Native;
- Testes unitarios e metodologia TDD;
- APIs, contratos JSON e Swagger;
- Fluxo de Git, branches, commits e merge requests.

## 3. Estrutura de diretorios

O backend e uma arquitetura SOA: cada microsservico tem sua propria pasta sob `src/backend/` (mais o `database-api` e o motor em `src/recommendation-engine/`), e o frontend mobile fica em `src/mobile/`. A organizacao real do repositorio e:

```text
g01/
|-- assets/                          # imagens, diagramas, artefatos de negocio/UX/arquitetura
|   |-- computacao/                  # modelos de dados, dicionario, teste de carga
|   |   `-- negocios/                # artefatos de negocio (Canvas, BPMN, 5 Forcas)
|   |-- arquitetura/                 # diagramas UML (classes, componentes, implantacao)
|   `-- uxDesign/                    # wireframes e mockups mobile e web
|-- docs/
|   |-- Projeto.md
|   |-- GestaoProjeto.md
|   |-- GestaoProjetoConfiguracao.md
|   |-- ProjetoVisual.md
|   |-- GuiaPadroesDesenvolvimento.md
|   `-- Index.md
|-- infra/
|   `-- docker-compose.yml           # orquestracao dos servicos + Mongo
|-- src/
|   |-- aad/                         # analise exploratoria
|   |-- database/                    # scripts SQL versionados + readme do banco
|   |-- dataset/                     # bases tratadas
|   |-- models/                      # notebooks e metricas dos modelos
|   |-- shared/                      # contratos de API compartilhados (JSON Schema)
|   |-- backend/                     # microsservicos .NET (cada um Controllers/Services/Repositories/Models)
|   |   |-- api-gateway/
|   |   |-- auth-service/
|   |   |-- catalog-service/
|   |   |-- recommendation-service/
|   |   |-- tracking-service/
|   |   `-- tests/                   # projetos xUnit por servico
|   |-- database-api/                # acesso a dados (Npgsql puro + MongoDB)
|   |-- recommendation-engine/
|   |   |-- inference-service/       # serve recomendacoes pre-computadas
|   |   `-- training-pipeline/       # pipeline KNN (Ingest -> ... -> Publisher)
|   `-- mobile/                      # app React Native/Expo (MVVM)
|       `-- src/
|           |-- views/               # telas e componentes
|           |-- view-models/         # hooks de estado de tela (MVVM)
|           |-- models/
|           `-- services/            # acesso a APIs
|-- readme.md
`-- .gitignore
```

Funcao de cada area:

- `assets/`: imagens e diagramas do projeto, organizados em subdiretorios: `computacao/` (modelos de dados, dicionario de dados, teste de carga) e `computacao/negocios/` (Canvas, BPMN, 5 Forcas de Porter), `arquitetura/` (diagramas UML) e `uxDesign/` (wireframes e mockups mobile e web).
- `docs/`: documentacao principal do projeto, gestao, configuracao, projeto visual e padroes.
- `infra/`: orquestracao de containers (`docker-compose.yml`).
- `src/aad/`: analise exploratoria e artefatos de analise de dados.
- `src/database/`: scripts SQL, cargas iniciais e documentacao de banco.
- `src/dataset/`: bases tratadas usadas por analise e modelos.
- `src/models/`: notebooks, metricas e artefatos dos modelos de recomendacao.
- `src/shared/`: contratos de API (JSON Schema) compartilhados entre servicos.
- `src/backend/`: microsservicos .NET (API gateway, auth, catalogo, recomendacao, tracking) e seus testes.
- `src/database-api/`: servico interno de acesso a dados (Postgres via Npgsql puro e MongoDB).
- `src/recommendation-engine/`: motor de recomendacao (inferencia + pipeline de treino).
- `src/mobile/`: aplicacao React Native, telas, componentes, view-models, models e services.

## 4. Padroes gerais de codificacao

- Escrever codigo simples, legivel e com responsabilidade clara.
- Aplicar responsabilidade unica em classes, funcoes, componentes, notebooks e arquivos.
- Evitar duplicacao de logica, consultas, regras de negocio e documentacao.
- Usar nomes descritivos que comuniquem intencao e dominio.
- Separar responsabilidades por camada, evitando regras de negocio em controllers ou telas.
- Manter alteracoes dentro do escopo da task em andamento.
- Validar entradas antes de executar regras de negocio ou persistencia.
- Padronizar respostas de erro e logs tecnicos.
- Atualizar documentacao quando houver mudanca tecnica relevante.
- Nao commitar segredos, tokens, senhas, chaves privadas, arquivos `.env`, dependencias instaladas ou arquivos temporarios.

## 5. Padroes de nomenclatura

### 5.1 Documentacao Markdown

- Arquivos Markdown institucionais devem usar PascalCase, como `Projeto.md` e `GuiaPadroesDesenvolvimento.md`.
- Titulos devem seguir hierarquia correta: um `#` principal, seguido de `##`, `###` e assim por diante.
- Secoes devem usar nomes objetivos e consistentes com o sumario.
- Tabelas devem ser usadas para criterios, requisitos, padroes e comparacoes.
- Links internos devem ser relativos sempre que possivel.
- Conteudo detalhado de outro documento deve ser resumido e referenciado, nao duplicado integralmente.

### 5.2 Banco de dados SQL/PostgreSQL

| Elemento | Padrao | Exemplo |
|---|---|---|
| Tabelas | `snake_case`, plural quando representar colecao | `cultural_events` |
| Colunas | `snake_case` | `created_at` |
| Chave primaria | `id` | `id` |
| Chave estrangeira | `<entidade>_id` | `event_id` |
| Constraints | Nome descritivo com prefixo tecnico | `chk_rating_range` |
| Scripts SQL | Prefixo numerico + descricao | `01_create_database.sql` |

Regras adicionais:

- Declarar `NOT NULL`, `UNIQUE`, `DEFAULT` e `CHECK` quando a regra de dominio exigir.
- Declarar chaves estrangeiras de forma explicita.
- Manter scripts SQL versionados em `src/database/`.
- Usar comentarios apenas quando ajudarem a explicar regra de dominio ou decisao estrutural.

### 5.3 Python, notebooks e modelos de recomendacao

| Elemento | Padrao | Exemplo |
|---|---|---|
| Variaveis | `snake_case` | `dataset_treino` |
| Funcoes | `snake_case` orientado a acao | `calcular_metricas` |
| Constantes | `UPPER_SNAKE_CASE` | `K_VIZINHOS` |
| Arquivos de metricas | Nome descritivo em `snake_case` | `metricas_knn.json` |
| Modelos exportados | Nome descritivo | `knn_item_based.pkl` |

Regras adicionais:

- Separar celulas por etapa: imports, carregamento, preparacao, treino, avaliacao, inferencia e exportacao.
- Manter imports no inicio do notebook ou da secao tecnica correspondente.
- Evitar caminhos absolutos; utilizar caminhos relativos claros.
- Registrar metricas e resultados de forma objetiva.
- Manter notebooks e artefatos de modelo em `src/models/`.
- Manter bases em `src/dataset/`, sem duplicar datasets em outras pastas.

### 5.4 Backend C#/.NET

| Elemento | Padrao | Exemplo |
|---|---|---|
| Classes | PascalCase | `RecommendationService` |
| Interfaces | Prefixo `I` + PascalCase | `IRecommendationService` |
| Metodos | PascalCase | `GetRecommendationsByUserId` |
| Variaveis locais | camelCase | `userId` |
| Parametros | camelCase | `eventId` |
| Controllers | Sufixo `Controller` | `RecommendationsController` |
| Services | Sufixo `Service` | `RecommendationService` |
| Repositories | Sufixo `Repository` | `RecommendationRepository` |
| DTOs | Sufixo `Dto` | `RecommendationResponseDto` |
| Models/Entities | PascalCase | `CulturalEvent` |
| Factories | Sufixo `Factory` | `NpgsqlConnectionFactory` |
| Strategies | Interface por algoritmo + implementacao | `IGeoReRanker` / `GeoReRanker` |

Regras adicionais:

- Controllers devem delegar regras de negocio para services.
- Services devem concentrar regras de negocio e orquestracao.
- Repositories devem concentrar acesso a dados.
- DTOs devem representar contratos de entrada e saida da API.
- Models devem representar entidades e objetos de dominio.

### 5.5 Frontend React Native

| Elemento | Padrao | Exemplo |
|---|---|---|
| Componentes | PascalCase | `ShowCard` |
| Telas | PascalCase + `Screen` | `RecommendationsScreen` |
| Hooks | Prefixo `use` + camelCase | `useRecommendations` |
| Services | camelCase | `recommendationService` |
| ViewModels | PascalCase + `ViewModel` | `RecommendationViewModel` |
| Models/Types | PascalCase | `Show` |
| Funcoes de evento | Prefixo `handle` | `handleSelectShow` |
| Arquivos de componente | PascalCase.tsx | `ShowCard.tsx` |

Regras adicionais:

- Componentes devem ser pequenos, reutilizaveis e focados em apresentacao.
- Telas devem compor componentes e delegar regras para hooks, services ou viewmodels.
- Services devem concentrar chamadas externas e acesso a APIs.
- Hooks devem encapsular estado reutilizavel e efeitos.
- ViewModels devem organizar estado e comportamento da tela quando o fluxo exigir MVVM.

## 6. Padroes de arquitetura

- O backend deve seguir organizacao em camadas: `Controllers`, `Services`, `Repositories`, `DTOs` e `Models`, com fabricas e estrategias quando houver variacao de tipo ou algoritmo.
- Controllers devem receber requisicoes HTTP, validar entradas basicas e delegar regras de negocio.
- Services devem implementar regras de negocio e orquestrar dependencias.
- Repositories devem isolar persistencia e consultas.
- DTOs devem separar contratos de API das entidades internas.
- Factories devem encapsular criacao de objetos quando houver variacao de tipo ou estrategia.
- Strategies devem encapsular algoritmos intercambiaveis, como variacoes de recomendacao.
- O frontend deve seguir MVVM quando houver fluxo com estado de tela relevante, separando `View`, `ViewModel` e `Model`.
- A logica de recomendacao deve permanecer isolada em modulo proprio, com interface clara para consumo pelo backend.
- O banco de dados deve permanecer isolado em `src/database/`, com scripts versionados e rastreaveis.
- Documentacao tecnica deve referenciar artefatos de arquitetura definidos em `docs/Projeto.md`.

### 6.1 Padroes de projeto aplicados (criacional + comportamental)

Por exigencia do modulo, a equipe identificou, descreveu e **aplicou** ao menos um padrao criacional e um comportamental no codigo (nao apenas como conceito). Os dois padroes abaixo estao implementados como classes/interfaces autorais e ligados via injecao de dependencia no `Program.cs` de cada servico.

**Criacional — Factory (`IDbConnectionFactory` / `NpgsqlConnectionFactory`).** A fabrica autoral do `database-api` encapsula a criacao de conexoes Postgres: os repositories dependem apenas da interface `IDbConnectionFactory` e nunca instanciam `NpgsqlConnection` nem conhecem a *connection string*.

```csharp
// src/database-api/Data/NpgsqlConnectionFactory.cs — fabrica autoral
public class NpgsqlConnectionFactory(string connectionString) : IDbConnectionFactory
{
    public async Task<NpgsqlConnection> OpenAsync(CancellationToken ct = default)
    {
        var connection = new NpgsqlConnection(_connectionString);
        await connection.OpenAsync(ct);
        return connection; // entrega a conexao pronta e aberta
    }
}

// src/database-api/Repositories/ShowRepository.cs — consumidor (so conhece a interface)
public class ShowRepository(IDbConnectionFactory connectionFactory) : IShowRepository
{
    // await using var conn = await connectionFactory.OpenAsync(ct);
    // ... query parametrizada via NpgsqlCommand
}

// src/database-api/Program.cs — registro que liga a interface a fabrica concreta
builder.Services.AddSingleton<IDbConnectionFactory>(_ => new NpgsqlConnectionFactory(postgresConn));
builder.Services.AddScoped<IShowRepository, ShowRepository>();
```

Trocar a implementacao da fabrica (ex.: outra fonte de conexao) nao altera nenhum repository, que continua dependendo so de `IDbConnectionFactory`. O container de DI do ASP.NET Core complementa o padrao, resolvendo a fabrica e injetando-a por construtor.

**Comportamental — Strategy (re-ranking geografico no `recommendation-service`).** O `RecommendationOrchestrator` e o **contexto**: depende apenas de interfaces de estrategia injetadas por construtor, cada uma com implementacao concreta intercambiavel.

| Interface (estrategia) | Implementacao concreta | Algoritmo encapsulado |
|---|---|---|
| `IGeocoder` | `NominatimGeocoder` | resolucao de coordenadas |
| `IDistanceCalculator` | `HaversineDistanceCalculator` | distancia entre dois pontos |
| `IVenueLocator` | `CatalogVenueLocator` | localizacao do venue de um item |
| `IGeoReRanker` | `GeoReRanker` | combinacao `score_knn x proximidade` (peso alpha) |

```csharp
// src/backend/recommendation-service/Services/IGeoReRanker.cs — contrato da estrategia
public interface IGeoReRanker
{
    IReadOnlyList<RankedItem> ReRank(
        IReadOnlyList<InferenceRecommendation> items,
        IReadOnlyDictionary<string, VenueLocation> venues,
        Coordinates? userLocation,
        double proximityWeight);
}

// Program.cs — a estrategia concreta e escolhida pelo registro
builder.Services.AddScoped<IGeoReRanker, GeoReRanker>();
builder.Services.AddSingleton<IDistanceCalculator, HaversineDistanceCalculator>();
```

Trocar a estrategia de distancia (ex.: Haversine -> Vincenty) ou o provedor de geocodificacao nao altera o orquestrador, que conhece apenas a interface — o cerne do Strategy. A mesma ideia aparece na camada de modelos em Python (`src/models/`), onde Item-Based KNN, User-Based KNN, SVD e Funk SVD sao estrategias intercambiaveis avaliadas com a mesma assinatura.

**Strategy + Factory tambem no `inference-service`.** O `RecommendationService` deixou de selecionar a fonte de recomendacoes por `if/else` e passou a ser o **contexto** que percorre uma cadeia de `IRecommendationStrategy` ate a primeira que resolve um documento. As estrategias concretas sao `PersonalizedRecommendationStrategy` (recomendacoes pre-computadas do usuario) e `PopularityRecommendationStrategy` (fallback global de cold-start), ambas dependendo so do `IRecommendationsRepository`. A ordem da cadeia (personalizada -> popularidade) e decidida pela fabrica autoral `RecommendationStrategyFactory` (`IRecommendationStrategyFactory`), que instancia as estrategias — adicionar uma nova (ex.: baseada em conteudo) e incluir uma linha na fabrica, sem tocar no contexto. Esse e o par criacional + comportamental aplicado no motor de inferencia.

```csharp
// src/recommendation-engine/inference-service/Services/Strategies/RecommendationStrategyFactory.cs
public IReadOnlyList<IRecommendationStrategy> CreateResolutionChain() =>
[
    new PersonalizedRecommendationStrategy(_repository),
    new PopularityRecommendationStrategy(_repository),
];

// RecommendationService.cs — o contexto nao conhece o tipo concreto
foreach (var strategy in _strategyFactory.CreateResolutionChain())
{
    var doc = await strategy.ResolveAsync(userId, cancellationToken);
    if (doc is null) continue;
    // ... monta a resposta a partir do documento resolvido
}
```

## 7. Padroes de lint e formatacao

Backend C#/.NET:

- Usar a formatacao padrao do .NET.
- Executar `dotnet format` antes de abrir MR.
- Executar `dotnet build` para validar compilacao.
- Executar `dotnet test` para validar testes.

Frontend React Native:

- Usar ESLint para padronizacao de codigo.
- Usar Prettier para formatacao.
- Executar `npm run lint`, `npm run format` e `npm test` quando os scripts estiverem configurados no `package.json`.

Python/notebooks:

- Usar `snake_case` para variaveis e funcoes.
- Separar celulas por etapas.
- Evitar caminhos absolutos.
- Manter imports no inicio.
- Registrar metricas e resultados de forma clara.

Markdown e SQL:

- Manter linhas e tabelas legiveis.
- Usar listas para regras curtas e tabelas para padroes comparativos.
- Validar links relativos quando documentos forem movidos.
- Usar indentacao consistente em blocos SQL.

Caso algum comando ainda nao esteja disponivel no repositorio, a equipe deve registrar a necessidade de configuracao na gestao da sprint.

## 8. Padroes de testes e TDD

O desenvolvimento deve seguir TDD sempre que a entrega envolver regra de negocio, endpoint, service, repository, estrategia de recomendacao ou transformacao de dados.

Fluxo de TDD:

1. Escrever o teste.
2. Confirmar que o teste falha pelo motivo esperado.
3. Implementar o minimo necessario para passar.
4. Executar os testes.
5. Refatorar mantendo os testes passando.
6. Registrar evidencias relevantes na documentacao do artefato.

Padrao de nome para testes C#:

```text
Metodo_DeveResultado_QuandoCondicao
```

Exemplos:

```text
GetRecommendations_ShouldReturnRecommendations_WhenUserExists
GetShows_ShouldReturnPaginatedShows_WhenFiltersAreValid
```

Regras:

- Testes de services devem cobrir regras de negocio e cenarios de erro.
- Testes de controllers devem validar contratos HTTP, status codes e DTOs.
- Testes de repositories devem validar consultas e persistencia quando houver dependencia de banco.
- Testes de integracao com dependencia real (Mongo/Postgres/Redis) usam Testcontainers; dependencias HTTP consumidas sao isoladas com WireMock.Net.
- Testes devem ser deterministas e nao depender de dados locais nao versionados.
- Mocks devem ser usados para servicos externos e integracoes instaveis.

## 9. Padroes de API e Swagger

- APIs devem expor contratos claros, versionaveis e documentados.
- Endpoints devem usar substantivos no plural quando representarem colecoes.
- DTOs devem documentar entradas e saidas.
- Swagger deve descrever endpoints, parametros, status codes e exemplos de resposta.
- Respostas de erro devem seguir formato JSON padronizado.
- Autenticacao e autorizacao devem ser declaradas na documentacao OpenAPI quando aplicaveis.
- Contratos devem ser revisados antes de serem consumidos pelo frontend.

Padrao de erro JSON:

```json
{
  "message": "Descricao do erro",
  "code": "ERROR_CODE",
  "details": []
}
```

Exemplos de endpoints:

```text
GET /recommendations
GET /shows
GET /shows/{id}
POST /auth/login
```

## 10. Padroes de Git, branches, commits e merge requests

Os padroes detalhados de GitFlow, branches, commits e merge requests estao documentados em [`docs/GestaoProjetoConfiguracao.md`](./GestaoProjetoConfiguracao.md). Este guia apenas reforca os principais pontos usados no desenvolvimento.

- Branches devem ser criadas a partir de `develop`.
- O padrao de branch deve seguir `<tipo>/<descricao-curta>`.
- A descricao da branch deve ser curta, em portugues e com hifens.
- Commits devem seguir Conventional Commits com referencia a issue (`#numero`).
- Merge requests devem seguir o template definido em `docs/GestaoProjetoConfiguracao.md`.
- Alteracoes devem ser integradas por merge request, nao por commit direto em `main` ou `develop`.

Exemplos de branches:

```text
docs/padroes-codificacao
feat/recommendation-service
test/recommendation-service
fix/swagger-config
```

### 10.1 Versionamento de lockfiles de dependencias

O **lockfile do app mobile (`src/mobile/package-lock.json`) e versionado de forma
intencional**, nao e um artefato orfao. A decisao garante builds reproduziveis e identicos
entre as maquinas do time e o CI: o `npm ci` instala exatamente as versoes resolvidas no
lockfile, evitando divergencias de transitivas entre instalacoes.

- E o **unico** `package-lock.json` da arvore do repositorio (fora de `node_modules/`); nao
  ha lockfiles duplicados ou aninhados a serem removidos.
- Deve ser **commitado junto** com qualquer alteracao em `src/mobile/package.json` (no mesmo
  MR), mantendo `package.json` e lockfile sempre coerentes.
- **Nao editar o lockfile a mao**: ele e gerenciado pelo npm. Atualize-o rodando `npm install`
  no diretorio `src/mobile` (no ambiente correto do mobile) e revise o diff no MR.
- O backend .NET nao usa lockfile equivalente; a fixacao de versoes ocorre nos `*.csproj` e no
  `global.json`.

## 11. Boas praticas obrigatorias

- Usar responsabilidade unica em arquivos, classes, funcoes e componentes.
- Evitar duplicacao de regras de negocio, queries, validacoes e textos tecnicos.
- Separar responsabilidades por camada.
- Nao commitar segredos, tokens, senhas, chaves privadas ou arquivos `.env`.
- Validar entradas de usuario, parametros de rota, payloads e dados externos.
- Padronizar erros e respostas de API.
- Manter documentacao tecnica atualizada.
- Seguir TDD em regras de negocio, services, endpoints e integracoes.
- Manter Swagger atualizado com os contratos da API.
- Nao misturar escopos diferentes no mesmo MR.
- Nao alterar arquivos gerados ou binarios sem necessidade tecnica explicita.
- Usar linguagem clara e objetiva na documentacao.
- Preservar rastreabilidade entre issue, branch, commit, MR e artefato entregue.

## 12. Referencias internas

- [`Projeto.md`](./Projeto.md)
- [`GestaoProjeto.md`](./GestaoProjeto.md)
- [`GestaoProjetoConfiguracao.md`](./GestaoProjetoConfiguracao.md)
- [`ProjetoVisual.md`](./ProjetoVisual.md)
- [`01_create_database.sql`](../src/database/01_create_database.sql)
- [`02_initial_data.sql`](../src/database/02_initial_data.sql)
- [`readme.md do banco`](../src/database/readme.md)
- [`src/models/`](../src/models/)
```