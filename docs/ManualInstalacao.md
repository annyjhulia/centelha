<Table>
  <tr>
    <td><a href="https://aventurateatros.com.br/"><img src="../assets/logo-aventura.png" alt="Aventura Teatros" border="0"></td>
    <td>
      <a href="https://www.inteli.edu.br/"><img src="../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Nome do Projeto: Portal Aventura

## Nome do Grupo: Fenix

Este manual explica como montar, configurar e executar o backend do Portal Aventura
localmente via Docker. O ponto central é: **nunca suba a stack sem antes preparar o
arquivo `.env`** — vários serviços não iniciam sem os segredos corretos.

> **Escopo:** este documento cobre apenas a execução **local** (na sua máquina, via
> Docker). Ele **não** descreve a implantação do projeto em servidor — nem no servidor da
> Inteli, nem em nuvem. Para publicar o backend na AWS, consulte o
> [manual_deploy.md](manual_deploy.md).

---

## 1. Pré-requisitos

- **Docker** e **Docker Compose v2** (`docker compose`, sem hífen).
  - Verifique com: `docker --version` e `docker compose version`.
- **Git** para clonar o repositório.
- Acesso às credenciais do projeto no **Supabase** (Postgres + Auth).
- `openssl` (ou equivalente) para gerar o segredo de pseudonimização do tracking.

Não é necessário ter o .NET SDK instalado para subir via Docker — cada serviço é
compilado dentro do seu próprio container.

---

## 2. Configurar as variáveis de ambiente (`.env`)

A stack lê um único arquivo `.env` na **raiz do repositório**. O `docker-compose.yml`
(em `infra/`) injeta esse arquivo em todos os serviços via `env_file: ../.env`.

> **Atenção:** o `.env` está no `.gitignore` e nunca deve ser commitado com segredos reais.
> Use sempre o `.env.example` como ponto de partida.

### Passo 1 — copie o template

A partir da **raiz do repositório**:

```bash
cp .env.example .env
```

### Passo 2 — preencha os segredos

Abra o `.env` e substitua todos os marcadores `<...>` pelos valores reais. As variáveis
**obrigatórias** (sem elas o `docker compose up` falha) são:

| Variável | Serviço(s) que usam | Onde obter |
| --- | --- | --- |
| `SUPABASE_DB_CONNECTION_STRING` | database-api | Supabase → *Project Settings → Database → Connection string* (use o **pooler**, porta 5432). Mantenha os parâmetros de SSL/pooler do final da string. |
| `Supabase__Url` | auth-service, api-gateway, tracking-service | Supabase → *Project Settings → API* → **Project URL** |
| `Supabase__AnonKey` | auth-service | Supabase → *Project Settings → API* → **anon public** key |
| `Tracking__PseudonymizationSecret` | tracking-service | Gere você mesmo (veja abaixo) |

> O formato `Secao__Campo` (duplo underscore) é proposital: é assim que o ASP.NET Core
> mapeia a variável de ambiente para a seção correspondente do `appsettings.json`.

**Gerando o `Tracking__PseudonymizationSecret`:**

```bash
openssl rand -base64 32
```

Cole o valor gerado no `.env`. Use **sempre o mesmo segredo** entre execuções — se ele
mudar, o mesmo usuário passa a gerar pseudo-IDs diferentes e o agrupamento das
recomendações quebra.

**Variáveis opcionais:** o MongoDB já é provido por um container local no Docker
(`mongodb://mongo:27017`), então as variáveis `MONGO_*` ficam comentadas e só precisam
ser preenchidas para rodar a `database-api` fora do Docker contra um Mongo externo.

### Passo 3 — só então suba a stack

Com o `.env` preenchido:

```bash
cd infra
docker compose up -d --build
```

- `--build` garante que as imagens sejam (re)compiladas a partir do código atual.
- `-d` roda em segundo plano (omita para acompanhar os logs no terminal).
- Na primeira execução, a subida pode levar alguns minutos (build + pull do Mongo).

---

## 3. Verificar se subiu corretamente

```bash
# Status e healthcheck de cada container
docker compose ps

# Logs de um serviço específico (ex.: tracking)
docker compose logs -f tracking-service
```

Quando tudo estiver `healthy`, os endpoints ficam disponíveis em:

| Serviço | URL local | Observação |
| --- | --- | --- |
| **API Gateway** | http://localhost:5050 | Ponto de entrada único da API |
| Swagger (gateway) | http://localhost:5050/swagger | Documentação agregada de todos os serviços |
| Auth Service | http://localhost:5001 | |
| Catalog Service | http://localhost:5002 | |
| Recommendation Service | http://localhost:5003 | |
| Tracking Service | http://localhost:5004 | |
| Database API | http://localhost:5005 | Interno (acesso a dados) |
| Inference Service | http://localhost:5006 | |

Cada serviço expõe um `GET /health` — ex.: http://localhost:5050/health.

Ao subir, um job pontual (`recommendations-seed`) popula um documento de recomendações
populares para a Home funcionar mesmo sem o pipeline de treino ter rodado.

---

## 4. Configurar o mobile para ambiente implantado

Em desenvolvimento com Expo Go, o app tenta descobrir automaticamente o IP da máquina
que está rodando o Metro e usa a porta local do API Gateway (`5050`).

Para um ambiente implantado, como AWS, defina explicitamente a URL pública do gateway
antes de iniciar ou gerar o build do mobile:

```bash
EXPO_PUBLIC_API_BASE_URL=https://<dominio-ou-ip-publico-do-gateway> npm start
```

Sem essa variável, builds fora do modo de desenvolvimento caem no fallback local
(`http://localhost:5050`), que aponta para o próprio dispositivo e não para o servidor.

---

## 5. Comandos úteis

```bash
# Parar a stack (mantém os volumes/dados do Mongo)
docker compose down

# Parar e apagar também os volumes (reset total dos dados locais)
docker compose down -v

# Reconstruir e reiniciar apenas um serviço
docker compose up -d --build catalog-service

# Rodar o pipeline de treino (perfil opcional, não sobe por padrão)
docker compose --profile training up training-pipeline
```

---

## 6. Problemas comuns

| Sintoma | Causa provável | Solução |
| --- | --- | --- |
| `tracking-service` em crash-loop e `api-gateway` não sobe | `Tracking__PseudonymizationSecret` vazio | Preencha o segredo no `.env` (veja Passo 2) e rode `docker compose up -d` de novo |
| `database-api` falha no startup com erro de `SUPABASE_DB_CONNECTION_STRING` | Connection string do Postgres ausente/incorreta | Confira a variável no `.env` e os parâmetros do pooler |
| `502` intermitente no `database-api` | Pooler do Supabase | A connection string já inclui `No Reset On Close=true`; mantenha esse parâmetro |
| Variáveis não aplicadas após editar o `.env` | Containers usam o `.env` lido na subida | Rode `docker compose up -d` novamente para recriar os containers |

---

<p xmlns:cc="http://creativecommons.org/ns#" xmlns:dct="http://purl.org/dc/terms/"><a property="dct:title" rel="cc:attributionURL" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">Portal Aventura</a> by <a rel="cc:attributionURL dct:creator" property="cc:attributionName" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">INTELI, <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Jardim</a>, <a href="https://www.linkedin.com/in/annycerazi/">Anny Cerazi</a>, <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>, <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>, <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Facó</a>, <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>, <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Omaki</a> is licensed under <a href="http://creativecommons.org/licenses/by/4.0/?ref=chooser-v1" target="_blank" rel="license noopener noreferrer" style="display:inline-block;">Attribution 4.0 International<img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/cc.svg?ref=chooser-v1"><img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/by.svg?ref=chooser-v1"></a></p>
