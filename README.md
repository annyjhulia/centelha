<Table>
  <tr>
   <td><a href="https://aventurateatros.com.br/"><img src="assets/LOGO_AVENTURA.png" alt="Aventura Teatros" border="0"></td>
       <td>
      <a href= "https://www.inteli.edu.br/"><img src="assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Nome do Projeto: Portal Aventura

## Nome do Grupo: Fenix

## Integrantes:

- <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Jardim</a>
- <a href="https://www.linkedin.com/in/annycerazi/">Anny Cerazi</a>
- <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>
- <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>
- <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Facó</a>
- <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>
- <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Omaki</a>

## Professores:
### Orientador(a) 
- <a href="https://www.linkedin.com/in/vanunes/">Vanessa Nunes</a>
### Instrutores
- <a href="https://www.linkedin.com/in/afonsolelis/">Computação - Afonso Cesar Lelis Brandão</a>
- <a href="https://www.linkedin.com/in/hermano-peixoto-1091796/">Computação - Hermano Peixoto</a>
- <a href="https://www.linkedin.com/in/luciano-galdino-26191b36/">Matemática e Física - Luciano Galdino</a>
- <a href="https://www.linkedin.com/in/rafael-jacomossi-6135b0a1/">Negócios - Rafael Jacomossi</a>
- <a href="https://www.linkedin.com/in/francisco-escobar/">Design - Francisco (Hermano Chico) Escobar</a> 
- <a href="https://www.linkedin.com/in/filipe-gon%C3%A7alves-08a55015b/">Liderança - Filipe Gonçalves</a>

## Descrição

Desenvolvimento de uma solução digital para a **Aventura Teatros**, com o objetivo de gerar recomendações inteligentes de espetáculos, conteúdos e experiências culturais personalizadas ao interesse do usuário no Portal Aventura. Atualmente, o portal não possui um sistema estruturado de recomendação, o que limita a descoberta de novos espetáculos e reduz o potencial de conversão em vendas. A solução visa estimular a navegação dentro do portal e incentivar a compra de ingressos para outras produções da Aventura.



## Vídeo demonstrativo

- **[Assista ao vídeo demonstrativo do projeto](https://drive.google.com/drive/folders/1NaXVbTwh_hpjtNJEdEsHQlvKMN6wj8hy?usp=drive_link)**

## Documentação

O ponto de entrada da documentação é o **[Índice (docs/Index.md)](docs/Index.md)**, que organiza todos os documentos:

- **[Projeto.md](docs/Projeto.md)** — documentação geral: problema, requisitos (RF/RNF), modelagem de dados, arquitetura, planejamento e execução de testes e análise ética.
- **[ManualInstalacao.md](docs/ManualInstalacao.md)** — pré-requisitos, variáveis de ambiente e execução local via Docker.
- **[manual_deploy.md](docs/manual_deploy.md)** — implantação na AWS, deploy contínuo (CI/CD) e operação do ambiente.
- **[GuiaPadroesDesenvolvimento.md](docs/GuiaPadroesDesenvolvimento.md)** · **[GestaoProjetoConfiguracao.md](docs/GestaoProjetoConfiguracao.md)** · **[GestaoProjeto.md](docs/GestaoProjeto.md)** · **[ProjetoVisual.md](docs/ProjetoVisual.md)**

## Estrutura do repositório

```
raiz-do-projeto
├── assets/                          # logos, imagens, diagramas, mockups e evidências visuais
├── docs/                            # documentação do projeto (ver docs/Index.md)
├── infra/                           # Docker Compose local e infraestrutura AWS
├── src/
│   ├── backend/                     # microsserviços .NET da aplicação
│   │   ├── api-gateway/             # ponto único de entrada
│   │   ├── auth-service/            # autenticação (Supabase Auth + JWT)
│   │   ├── catalog-service/         # catálogo de espetáculos e teatros próximos
│   │   ├── recommendation-service/  # orquestra recomendações + re-ranking geográfico
│   │   ├── tracking-service/        # rastreamento de interações do usuário
│   │   └── tests/                   # suítes xUnit por serviço
│   ├── database-api/                # API de persistência (PostgreSQL/Supabase + MongoDB)
│   ├── recommendation-engine/       # serviço de inferência e pipeline de treino
│   ├── mobile/                      # app React Native (Expo)
│   ├── web/                         # estrutura reservada para frontend web
│   ├── database/                    # scripts SQL e teste de carga (k6)
│   ├── dataset/                     # planilha original e datasets derivados (CSV)
│   ├── aad/                         # análise exploratória (notebook)
│   ├── models/                      # notebooks e métricas dos modelos (KNN/SVD)
│   └── shared/api-contracts/        # contratos de API em JSON
├── .env.example                     # modelo de variáveis de ambiente sem segredos
└── README.md
```

- **assets**: imagens do sistema, logotipos, diagramas e evidências.
- **docs**: toda a documentação do projeto (comece pelo `Index.md`).
- **infra**: orquestração local (`docker-compose.yml`) e infraestrutura de nuvem.
- **src**: todo o código-fonte — backend (microsserviços .NET), motor de recomendação, app mobile e contratos de API.
- **README.md**: página inicial do repositório, com contexto, tecnologias, estrutura e instruções de execução.


## Tecnologias

- **Backend:** .NET 9 (C#) em arquitetura SOA de microsserviços, com Swagger/OpenAPI por serviço.
- **Dados:** PostgreSQL (Supabase) e MongoDB, acessados pela Database API (Npgsql + MongoDB.Driver, **sem ORM**).
- **Recomendação:** KNN item-based (similaridade de cosseno) com fallback por popularidade e re-ranking geográfico.
- **Mobile:** React Native (Expo) + TypeScript, arquitetura MVVM.
- **Infraestrutura e testes:** Docker Compose; xUnit/Moq/WireMock.Net/Testcontainers (backend); Jest + React Native Testing Library (mobile); k6 (teste de carga).

## Como executar (Docker)

Pré-requisitos: [Git](https://git-scm.com/downloads), [Docker](https://www.docker.com/) e Docker Compose. A stack é orquestrada por `infra/docker-compose.yml`. O detalhamento das variáveis está em **[docs/ManualInstalacao.md](docs/ManualInstalacao.md)**.

```bash
# 1. Clonar
git clone https://git.inteli.edu.br/graduacao/2026-1b/t17/g01.git
cd g01

# 2. Configurar o ambiente (modelo em .env.example)
cp .env.example .env
#    Preencha as variáveis (Supabase, MongoDB, Google Geocoding...) e gere o segredo do tracking:
#    openssl rand -base64 32   ->   Tracking__PseudonymizationSecret

# 3. Subir a stack
docker compose -f infra/docker-compose.yml up -d
```

> **Atenção:** sem `Tracking__PseudonymizationSecret` preenchido, o `tracking-service` não inicia (e o gateway que depende dele fica indisponível).

Acessos locais após a stack subir (cada serviço expõe Swagger em `/swagger`):

| Serviço | URL base | Swagger |
|---|---|---|
| API Gateway | `http://localhost:5050` | `http://localhost:5050/swagger` |
| Auth Service | `http://localhost:5001` | `http://localhost:5001/swagger` |
| Catalog Service | `http://localhost:5002` | `http://localhost:5002/swagger` |
| Recommendation Service | `http://localhost:5003` | `http://localhost:5003/swagger` |
| Tracking Service | `http://localhost:5004` | `http://localhost:5004/swagger` |
| Database API | `http://localhost:5005` | `http://localhost:5005/swagger` |
| Inference Service | `http://localhost:5006` | `http://localhost:5006/swagger` |

> **Ambiente publicado (AWS, homologação):** o API Gateway é exposto em `http://54-210-240-85.sslip.io` e o Swagger agregado em `http://54-210-240-85.sslip.io/swagger`. A instância é pausada sob demanda para controle de custos (ver [docs/manual_deploy.md](docs/manual_deploy.md) e [Projeto.md §6.2.1](docs/Projeto.md)), portanto a URL fica disponível apenas durante as janelas de homologação.

### App mobile (Expo)

```bash
cd src/mobile
npm install
npm start        # abre o Expo Dev Tools; use o Expo Go ou um emulador iOS/Android
```

### Testes

Os testes automatizados (backend .NET e app mobile) e a estratégia de execução estão descritos na **seção 9 do [Projeto.md](docs/Projeto.md)** — backend via `dotnet test` por projeto e mobile via `npm test` em `src/mobile`.

O **E2E ponta a ponta do mobile** (`mobile → API Gateway → serviços`) é automatizado com **Maestro** em [`src/mobile/.maestro/`](src/mobile/.maestro/README.md): com a stack no ar, `maestro test src/mobile/.maestro/flows/recommendation_e2e.yaml` valida login + recomendações reais respondendo pela cadeia de serviços.

### Análise de dados (notebooks)

Os dados ficam em `src/dataset` (planilha original e CSVs derivados); a análise exploratória está em `src/aad` e os notebooks/métricas dos modelos em `src/models`. Para reproduzir, instale as dependências Python e rode o notebook correspondente:

```
pip install pandas matplotlib seaborn jupyter openpyxl
```

## Coordenação de fluxos - atividade ponderada individual

| Aluno | Fluxo único | Branch sugerida | MR | Dependência possuída | Dependência consumida | Cenários cobertos | RF | RNF |
|---|---|---|---|---|---|---|---|---|
| Giacomo Zema Matizonkas | Training pipeline: `Ingest -> FeatureBuilder -> Trainer -> Validator -> Generator -> Publisher` | `PonderadaAfonso-giacomo` | [!105](https://git.inteli.edu.br/graduacao/2026-1b/t17/g01/-/merge_requests/105) | MongoDB `interactions` em Testcontainers (sistema de registro do dataset, exposto pela Database API) | Database API (`GET /interactions`, `POST /recommendations/bulk`, `POST /model-metrics`) com WireMock.Net + cassette VCR JSON determinístico (fixture curado em replay, sem gravação de tráfego real) | Sucesso: quality gate aprovado publica recomendações e métricas. Erro: quality gate reprovado não sobrescreve recomendações e grava métrica rejeitada. | RF10 | RNF04, RNF05, RNF11 |

## Histórico de lançamentos

* 1.0.0 - 27/06/2026
    * DESENVOLVIMENTO DO PROJETO
    * EXECUÇÃO DE TESTES
    * GESTÃO DE PROJETOS EVOLUTIVA
    * VERSÃO FINAL DO PROJETO
* 0.4.0 - 13/06/2026
    * DESENVOLVIMENTO DO PROJETO
    * GESTÃO DE PROJETOS EVOLUTIVA
    * EVOLUÇÃO DO BANCO DE DADOS
    * EXECUÇÃO DE TESTES
* 0.3.0 - 30/05/2026
    * IMPLEMENTAÇÃO DO BANCO DE DADOS
    * DESENVOLVIMENTO DO PROJETO
    * PLANEJAMENTO DE TESTES
    * GESTÃO DE PROJETOS EVOLUTIVA
* 0.2.0 - 16/05/2026
    * MODELAGEM DE DADOS
    * SOLUÇÃO TÉCNICA (DESIGN)
    * MODELO DE RECOMENDAÇÃO BASEADO EM FILTRAGEM COLABORATIVA
    * PROJETO VISUAL DA SOLUÇÃO
    * GESTÃO DE PROJETOS EVOLUTIVA
* 0.1.0 - 30/04/2026
    * ENTENDIMENTO DO PROJETO E DO NEGÓCIO
    * ESPECIFICAÇÃO DE REQUISITOS FUNCIONAIS E NÃO FUNCIONAIS
    * BASE DE DADOS PARA MODELO DE RECOMENDAÇÃO
    * GESTÃO DE PROJETO E CONFIGURAÇÃO

## Licença/License

<p xmlns:cc="http://creativecommons.org/ns#" xmlns:dct="http://purl.org/dc/terms/"><a property="dct:title" rel="cc:attributionURL" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">Portal Aventura</a> by <a rel="cc:attributionURL dct:creator" property="cc:attributionName" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">INTELI, <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Jardim</a>, <a href="https://www.linkedin.com/in/annycerazi/">Anny Cerazi</a>, <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>, <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>, <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Facó</a>, <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>, <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Omaki</a> is licensed under <a href="http://creativecommons.org/licenses/by/4.0/?ref=chooser-v1" target="_blank" rel="license noopener noreferrer" style="display:inline-block;">Attribution 4.0 International<img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/cc.svg?ref=chooser-v1"><img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/by.svg?ref=chooser-v1"></a></p>
