<Table>
  <tr>
    <td><a href="https://aventurateatros.com.br/"><img src="../assets/logo-aventura.png" alt="Aventura Teatros" border="0"></td>
    <td>
      <a href="https://www.inteli.edu.br/"><img src="../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Nome do Projeto: Portal Aventura

## Nome do Grupo: Grupo 01

Este manual descreve o processo de deploy do backend do Portal Aventura na AWS e a operação
contínua do ambiente. Ao final, o backend estará publicado em uma URL pública, com deploy
contínuo (CI/CD) configurável e procedimentos definidos de verificação, atualização e
teardown.

> **Nota:** este manual cobre o deploy em nuvem. Para a execução local via Docker, consulte
> o [ManualInstalacao.md](ManualInstalacao.md).

---

## Sumário

- [1. Visão geral](#1-visão-geral)
- [2. Pré-requisitos](#2-pré-requisitos)
- [3. Provisionar acesso e recursos na AWS](#3-provisionar-acesso-e-recursos-na-aws)
  - [3.1 Usuário IAM e access key](#31-usuário-iam-e-access-key)
  - [3.2 IAM role e instance profile](#32-iam-role-e-instance-profile)
  - [3.3 Key pair (opcional)](#33-key-pair-opcional)
- [4. Configurar as variáveis de ambiente](#4-configurar-as-variáveis-de-ambiente)
- [5. Deploy inicial](#5-deploy-inicial)
- [6. Verificação e health check](#6-verificação-e-health-check)
- [7. Atualizações](#7-atualizações)
  - [7.1 Deploy automático via CI/CD](#71-deploy-automático-via-cicd)
  - [7.2 Redeploy manual](#72-redeploy-manual)
- [8. Encerramento e pausa de custos](#8-encerramento-e-pausa-de-custos)
- [9. Troubleshooting](#9-troubleshooting)
- [10. Referências](#10-referências)

---

## 1. Visão geral

O backend é composto por microsserviços .NET 9 orquestrados via `docker compose`. O deploy
provisiona uma instância EC2 que baixa o código, faz o build das imagens Docker no próprio
host e sobe a stack completa. Apenas o API Gateway (reverse proxy) é exposto publicamente,
roteando as requisições para os demais serviços pela rede interna do Docker. A URL pública é
derivada do IP da instância via [sslip.io](https://sslip.io).

A topologia corresponde ao diagrama de implantação do projeto: o nó «Docker Engine»
representa a instância EC2, que hospeda todos os containers; o Supabase permanece como
serviço gerenciado externo.

<div align="center">
<sub>Figura 1: Diagrama de Implantação</sub><br>
  <img src="../assets/arquitetura/diagrama-implantacao.png" width="100%" alt="Diagrama de Implantação"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

### Recursos provisionados na conta AWS

A stack CloudFormation cria estes recursos automaticamente:

| Recurso | Função |
|---|---|
| Instância **EC2** (`t3.large`, 30 GB) | Host que faz o build e executa a stack de microsserviços |
| **Security Group** | Libera as portas de ingresso (80, 5050, 22) |
| **Elastic IP** | IP público fixo associado à instância |
| **Bucket S3** | Armazena o artefato de deploy (pacote do código) |

> **Custos:** por ser uma conta AWS paga, esses recursos geram cobrança enquanto existirem,
> sobretudo a instância EC2 (cobrada por tempo de execução) e o Elastic IP. Para pausar a
> cobrança sem destruir o ambiente, pare a instância; para remover tudo, veja o passo 8.

---

## 2. Pré-requisitos

- **Conta AWS** (versão paga), onde a stack será provisionada.
- **Repositório clonado** localmente (Git).
- **AWS CLI v2** instalada e autenticável (`aws --version`). Caso não esteja instalada, siga
  a documentação oficial da AWS CLI v2 para o seu sistema operacional.
- **Shell compatível com bash** (Linux/macOS; no Windows, use WSL ou Git Bash), já que os
  scripts são `.sh`.
- **Segredos da aplicação** (connection strings do Supabase, Mongo, secret de tracking,
  etc.) para o `.env`, conforme a seção "2. Configurar as variáveis de ambiente" do
  [ManualInstalacao.md](ManualInstalacao.md). Usados no passo 4.

> **Importante:** o Docker não é necessário na máquina do operador. O build das imagens
> ocorre na própria instância EC2.

---

## 3. Provisionar acesso e recursos na AWS

Etapa única de bootstrap: cria as credenciais de deploy e os recursos IAM que a instância
referencia. Tudo é feito no console da AWS.

### 3.1 Usuário IAM e access key

Os scripts autenticam na AWS via access key de um usuário IAM dedicado.

1. No console, acesse **IAM > Users > Create user**.
2. Atribua permissões para os serviços usados no deploy: **CloudFormation, EC2, S3, SSM,
   Elastic IP e IAM (PassRole)**. Em um ambiente dedicado, a política gerenciada
   **`AdministratorAccess`** é o caminho mais direto; em produção, restrinja a esses
   serviços.
3. Em **Security credentials > Create access key**, gere a chave e registre o **Access key
   ID** e o **Secret access key** (o secret é exibido uma única vez).

> **Atenção:** o access key não expira automaticamente. Armazene o secret de forma segura e
> faça rotação periódica.

### 3.2 IAM role e instance profile

A instância EC2 precisa de um instance profile para baixar o artefato do S3 e ser
gerenciada via SSM.

1. Crie um **IAM role** (tipo EC2) com a managed policy **`AmazonSSMManagedInstanceCore`** e
   permissão de leitura no S3. A AWS gera um **instance profile** homônimo ao role.
2. Registre o nome do instance profile; ele é passado ao deploy via `INSTANCE_PROFILE`.

> **Atenção:** em conta própria, `INSTANCE_PROFILE` é obrigatório. O default do template,
> `LabInstanceProfile`, é específico do AWS Academy e não existe na sua conta.

### 3.3 Key pair (opcional)

O acesso SSH é opcional, pois a operação padrão é via SSM. Para habilitar SSH, crie um **key
pair de EC2** e passe o nome via `KEY_NAME` no deploy. Sem isso, a instância sobe sem chave.
O default `vockey` existe apenas no AWS Academy.

---

## 4. Configurar as variáveis de ambiente

A stack lê um único `.env` na raiz do repositório. Preencha duas partes:

**1) Credenciais da AWS** (seção `# AWS CLI`), obtidas no passo 3.1:

```
# AWS CLI
aws_access_key_id=<access-key-id>
aws_secret_access_key=<secret-access-key>
```

**2) Segredos da aplicação** (Supabase, Mongo, tracking, etc.), obtidos conforme o passo 2.

> **Atenção:** o `.env` contém segredos e está no `.gitignore`; nunca faça commit dele. O
> access key é usado apenas para autenticar os scripts e não é enviado para a instância.

---

## 5. Deploy inicial

Com o `.env` preenchido e o instance profile do passo 3.2, execute a partir da raiz do
repositório (substitua `<instance-profile>`):

```bash
INSTANCE_PROFILE=<instance-profile> ./infra/aws/deploy.sh
```

Variáveis opcionais:

- `KEY_NAME=<key-pair>`: habilita SSH (passo 3.3).
- `AWS_REGION=sa-east-1`: define a região (default `us-east-1`).

O script lê as credenciais do `.env`, empacota o código, sobe o artefato para o S3, cria a
stack CloudFormation e imprime os Outputs, incluindo `PublicUrl` e `HealthCheck`.

O bootstrap leva de 5 a 15 minutos, pois a instância faz o build das imagens do zero.
Prossiga para o passo 6 para validar.

---

## 6. Verificação e health check

Acesse o endpoint de health (campo `HealthCheck` dos Outputs). A resposta esperada é
`Healthy`:

```
http://<ip>.sslip.io/health
```

Endpoints expostos:

| Recurso | URL |
|---|---|
| API Gateway (entrypoint da API) | http://&lt;ip&gt;.sslip.io |
| Health check | http://&lt;ip&gt;.sslip.io/health |
| Swagger (documentação da API) | http://&lt;ip&gt;.sslip.io/swagger |

Portas liberadas pelo Security Group:

| Porta | Uso |
|---|---|
| 80 | API Gateway (URL pública) |
| 5050 | API Gateway (paridade com o ambiente local) |
| 22 | SSH (key pair definido em `KeyName`) |

### Mobile

Aponte o build de produção do app para a URL pública via `EXPO_PUBLIC_API_BASE_URL`:

```bash
EXPO_PUBLIC_API_BASE_URL=http://<ip>.sslip.io
```

> **Nota:** para inspeção do bootstrap ou do estado dos containers sem SSH, use o SSM
> (`AWS-RunShellScript`). Os comandos estão nos scripts em `infra/aws/`.

---

## 7. Atualizações

A infraestrutura é provisionada uma única vez (passo 5). Publicar uma nova versão atualiza
apenas a aplicação na instância, sem recriar a stack.

### 7.1 Deploy automático via CI/CD

O `.gitlab-ci.yml` executa o redeploy a cada merge na branch `main`. Para habilitar,
cadastre as credenciais em **Settings > CI/CD > Variables** (com a flag *Masked*):

| Variável | Valor |
|---|---|
| `AWS_ACCESS_KEY_ID` | access key id (passo 3.1) |
| `AWS_SECRET_ACCESS_KEY` | secret access key (passo 3.1) |
| `AWS_DEFAULT_REGION` *(opcional)* | ex.: `us-east-1` |

A partir daí, cada merge na `main` dispara o pipeline, que reempacota o código e recompõe os
containers via SSM.

> **Atenção:** mantenha as variáveis como *Masked* e faça rotação periódica do access key.

### 7.2 Redeploy manual

A partir da raiz do repositório:

```bash
./infra/aws/redeploy.sh
```

O script reempacota o código, sobe para o S3 e recompõe os containers via SSM, sem recriar a
infraestrutura.

---

## 8. Encerramento e pausa de custos

- **Pausar custos** sem destruir o ambiente: pare a instância EC2 pelo console. A stack e os
  dados são preservados; a aplicação volta ao iniciar a instância (os containers têm
  `restart: unless-stopped`).
- **Teardown completo** (remove instância, EIP, Security Group e bucket):

```bash
aws cloudformation delete-stack --stack-name portal-aventura-mvp
```

---

## 9. Troubleshooting

| Sintoma | Causa provável / ação |
|---|---|
| `AccessDenied` em chamadas da AWS | Policy do usuário IAM insuficiente ou credenciais incorretas no `.env`. Revise a policy (passo 3.1) e os valores. |
| Health não responde após ~15 min | Falha no build (ex.: disco insuficiente). Inspecione `/var/log/portal-aventura-bootstrap.log` via SSM; aumente `VolumeSizeGb` se necessário. |
| Pipeline de CI/CD falha no `send-command` | Instância não está `running` ou o SSM agent está offline. Confirme que a stack existe e está ativa. |
| Erro de header inválido (`\r`) na AWS CLI | `.env` salvo em CRLF (Windows). Os scripts já tratam; ao exportar variáveis manualmente, remova o `\r`. |
| Container não sobe (ex.: tracking, database-api) | Segredo da aplicação ausente no `.env`. Confira a tabela de variáveis no [ManualInstalacao.md](ManualInstalacao.md). |

---

## 10. Referências

- [ManualInstalacao.md](ManualInstalacao.md): execução local via Docker e lista completa das
  variáveis de ambiente (`.env`).
- `infra/aws/`: artefatos de infraestrutura (scripts `deploy.sh` e `redeploy.sh`, template
  CloudFormation `infra.yml` e override de produção `docker-compose.prod.yml`).

---

<p xmlns:cc="http://creativecommons.org/ns#" xmlns:dct="http://purl.org/dc/terms/"><a property="dct:title" rel="cc:attributionURL" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">Portal Aventura</a> by <a rel="cc:attributionURL dct:creator" property="cc:attributionName" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">INTELI, <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Jardim</a>, <a href="https://www.linkedin.com/in/annycerazi/">Anny Cerazi</a>, <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>, <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>, <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Facó</a>, <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>, <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Omaki</a> is licensed under <a href="http://creativecommons.org/licenses/by/4.0/?ref=chooser-v1" target="_blank" rel="license noopener noreferrer" style="display:inline-block;">Attribution 4.0 International<img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/cc.svg?ref=chooser-v1"><img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/by.svg?ref=chooser-v1"></a></p>
