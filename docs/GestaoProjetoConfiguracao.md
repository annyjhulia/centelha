<Table>
  <tr>
    <td><a href="https://aventurateatros.com.br/"><img src="../assets/logo-aventura.png" alt="Aventura Teatros" border="0"></td>
    <td>
      <a href="https://www.inteli.edu.br/"><img src="../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Gestão de Configuração do Projeto

## Integrantes:

- <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Alves Jardim</a>
- <a href="https://www.linkedin.com/in/annycerazi/">Anny Jhulia Cerazi</a>
- <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>
- <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>
- <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Miranda Ribeiro Facó</a>
- <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>
- <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Nakamura Trevisani Omaki</a>

## Sumário
- [1. GitFlow — Definição e Estrutura de Branches](#1-gitflow--definição-e-estrutura-de-branches)
  - [1.1 Branches Principais](#11-branches-principais)
  - [1.2 Branches de Suporte](#12-branches-de-suporte)
- [2. Procedimentos de Branches](#2-procedimentos-de-branches)
  - [2.1 Criar uma branch](#21-criar-uma-branch)
  - [2.2 Excluir uma branch](#22-excluir-uma-branch)
  - [2.3 Mesclar uma branch](#23-mesclar-uma-branch)
- [3. Política de Nomenclatura de Branches](#3-política-de-nomenclatura-de-branches)
- [4. Padrão de Commits](#4-padrão-de-commits)
- [5. Ciclo de Vida de Release e Hotfix](#5-ciclo-de-vida-de-release-e-hotfix)
  - [5.1 Fluxo de Release](#51-fluxo-de-release)
  - [5.2 Fluxo de Hotfix](#52-fluxo-de-hotfix)
  - [5.3 Versionamento Semântico](#53-versionamento-semântico)
- [6. Práticas de Controle de Configuração](#6-práticas-de-controle-de-configuração)
- [7. Ciclo Ponta a Ponta de uma Feature](#7-ciclo-ponta-a-ponta-de-uma-feature)

> **Nota:** As retrospectivas e planejamentos evolutivos das sprints foram movidos para [`GestaoProjeto.md`](GestaoProjeto.md), atendendo à sugestão da avaliação da Sprint 1 de separar os conteúdos de gestão de projeto e gestão de configuração em documentos distintos.

---

## 1. GitFlow — Definição e Estrutura de Branches

O repositório segue o modelo **GitFlow**, que organiza o desenvolvimento em branches com papéis bem definidos, garantindo rastreabilidade, estabilidade em produção e colaboração ordenada entre a equipe.

### 1.1 Branches Principais

| Branch | Finalidade |
|--------|------------|
| `main` | Contém apenas código pronto para produção. Sempre estável. Nunca recebe commits diretos. |
| `develop` | Branch de integração do desenvolvimento contínuo. Recebe features concluídas e serve de base para novas branches. |

### 1.2 Branches de Suporte

| Branch | Criada a partir de | Mesclada de volta em | Finalidade |
|--------|--------------------|----------------------|------------|
| `feature/*` | `develop` | `develop` | Desenvolvimento de novas funcionalidades |
| `docs/*` | `develop` | `develop` | Criação ou atualização de documentação |
| `chore/*` | `develop` | `develop` | Tarefas de manutenção, refatoração e ajustes sem impacto funcional |
| `release/*` | `develop` | `main` e `develop` | Preparação de uma nova versão para produção |
| `hotfix/*` | `main` | `main` e `develop` | Correções urgentes em produção |

**Exemplos:**
```
feature/analise-de-dados
docs/atualizar-guia-instalacao
chore/reorganizar-estrutura-de-arquivos
release/1.0.0
hotfix/correcao-critica-de-login
```

---

## 2. Procedimentos de Branches

As branches podem ser criadas por interface de IDE ou via terminal. Os procedimentos abaixo descrevem o gerenciamento via linha de comando, pois funcionam em qualquer ambiente.

### 2.1 Criar uma branch

```bash
# Certifique-se de estar atualizado
git checkout develop
git pull origin develop

# Crie a nova branch
git checkout -b <nome-da-branch>
```

Exemplo:
```bash
git checkout -b feature/sistema-de-recomendacao
```

### 2.2 Excluir uma branch

Exclusão local:
```bash
git branch -d <nome-da-branch>
```

Exclusão remota:
```bash
git push origin --delete <nome-da-branch>
```

### 2.3 Mesclar uma branch

Merges locais via terminal **não são permitidos** para integração em branches protegidas.

Toda integração em `develop` e `main` deve ocorrer **exclusivamente por meio de Merge Requests (MR) no GitLab**.

---

## 3. Política de Nomenclatura de Branches

Para manter organização e seguir os padrões do GitFlow, a convenção de nomenclatura é obrigatória.

### Padrão

```
<tag>/<descricao-curta>
```

As descrições devem:
- Ser escritas em **português**
- Usar **hífens** no lugar de espaços
- Descrever claramente a mudança

### Tags disponíveis

| Tag       | Uso                                                                                                                  | Exemplo                           |
| --------- | -------------------------------------------------------------------------------------------------------------------- | --------------------------------- |
| `feature` | Nova funcionalidade do sistema                                                                                       | `feature/recomendacao-usuario`    |
| `docs`    | Criação ou atualização de documentação                                                                               | `docs/expandir-fluxo-negocio`     |
| `chore`   | Manutenção menor sem impacto na lógica de negócio (dependências, configs, refatorações sem mudança de comportamento) | `chore/atualizar-gitignore`       |
| `release` | Preparação de versão para produção                                                                                   | `release/1.0.0`                   |
| `hotfix`  | Correção urgente em produção                                                                                         | `hotfix/correcao-calculo-ranking` |

---

## 4. Padrão de Commits

Seguimos o padrão **Conventional Commits**, exigindo mensagens claras e descritivas.

### Formato

```
<tipo>: <descrição curta no imperativo> #<número da issue>
```

Todo commit deve referenciar a issue correspondente ao final da mensagem. Isso garante rastreabilidade entre o trabalho realizado e o planejamento.

### Tipos válidos

| Tipo | Quando usar |
|------|-------------|
| `feat` | Adição de nova funcionalidade |
| `fix` | Correção de bug |
| `docs` | Alterações em documentação |
| `chore` | Tarefas de manutenção (sem impacto funcional) |
| `refactor` | Refatoração de código sem mudança de comportamento |
| `test` | Adição ou correção de testes |

### Exemplos

```
feat: adicionar filtragem de ranking por data única de compra #12
fix: corrigir mapeamento de item_id para espetáculos duplicados #8
docs: atualizar documentação do fluxo de análise de dados #3
chore: estrutura de pastas inicial #1
refactor: simplificar pipeline de geração do CSV de ranking #15
```

---

## 5. Ciclo de Vida de Release e Hotfix

### 5.1 Fluxo de Release

```
develop → release/x.y.z → main + develop
```

1. Criar branch de release a partir de `develop`:
   ```bash
   git checkout develop
   git checkout -b release/1.0.0
   ```
2. Utilizar a branch apenas para estabilização: pequenas correções e ajustes de documentação
3. Abrir Merge Request com destino em `main`
4. Após aprovação:
   - Mesclar em `main`
   - Criar tag de versão: `v1.0.0`
   - Fazer merge-back em `develop`
   - Excluir a branch de release

### 5.2 Fluxo de Hotfix

```
main → hotfix/descricao-do-fix → main + develop
```

1. Criar branch de hotfix a partir de `main`:
   ```bash
   git checkout main
   git checkout -b hotfix/correcao-calculo-ranking
   ```
2. Implementar a correção
3. Abrir Merge Requests separados para `main` e `develop`
4. Após aprovação:
   - Mesclar em `main`
   - Criar tag de versão patch: `v1.0.1`
   - Mesclar em `develop`
   - Excluir a branch de hotfix

## 5.3 Versionamento Semântico

O projeto adota o padrão **SemVer (Semantic Versioning 2.0.0)** para nomear tags de release e controlar a evolução do sistema. Uma versão é identificada por três números no formato `MAJOR.MINOR.PATCH`:

| Campo | Quando incrementar |
|-------|--------------------|
| `MAJOR` | Mudança incompatível com versões anteriores (quebra de contrato de API, alteração de modelo de dados que inviabiliza rollback) |
| `MINOR` | Nova funcionalidade compatível com versões anteriores (novo endpoint, novo campo opcional, nova feature) |
| `PATCH` | Correção de bug ou ajuste sem impacto funcional (hotfix, ajuste de performance, correção de texto) |

### Exemplos

| Situação | Versão anterior | Nova versão |
|----------|----------------|-------------|
| Lançamento inicial do MVP | — | `v1.0.0` |
| Adição do endpoint de recomendações por gênero | `v1.0.0` | `v1.1.0` |
| Correção de bug no cálculo do fallback | `v1.1.0` | `v1.1.1` |
| Quebra de compatibilidade no contrato da API (remoção de campo) | `v1.1.1` | `v2.0.0` |

### Regras

- Tags de versão são criadas **exclusivamente em `main`**, após aprovação do Merge Request de release.
- A criação da tag segue o formato `v<MAJOR>.<MINOR>.<PATCH>` (ex.: `v1.0.1`).
- Versões `0.x.y` são reservadas para o período de desenvolvimento interno antes do primeiro MVP estável entregue ao parceiro.
- Uma versão depreciada deve permanecer acessível por **ao menos 3 meses** antes de ser removida, garantindo o RNF14.

## 6. Práticas de Controle de Configuração

### Controle de Versão

- Todo código e documentação são armazenados no GitLab
- Alterações devem ocorrer exclusivamente por meio de branches
- **Commits diretos em `main` e `develop` são proibidos**

### Merge Requests (MR)

Toda integração deve ocorrer por meio de MR no GitLab.

**Obrigatório para merges em:** `develop` e `main`

Cada MR deve conter:
- Descrição das alterações realizadas
- **Issue vinculada** — todo MR deve estar associado a uma issue existente
- Evidência de conclusão (artefato, diagrama ou atualização de documento)

É necessária a **aprovação de ao menos um revisor** antes do merge.

#### Padrão de Merge Request

Todos os Merge Requests devem utilizar o seguinte template na descrição:

```markdown
## Descrição

Breve explicação do que este MR adiciona ou altera.

## Principais mudanças
- Detalhe técnico da implementação 1
- Detalhe técnico da implementação 2

## Validação

Liste como as mudanças podem ser testadas. Se possível, inclua comandos
que o revisor pode executar para verificar o trabalho.

## Trabalho relacionado
- Issue: #<número>
- Dependências: (se houver)
```

#### Rastreabilidade entre MR e Issue

Como o grupo não utiliza o plano Enterprise do GitLab, o vínculo automático entre MR e issue não está disponível. Para manter a rastreabilidade, adotamos o seguinte procedimento manual:

1. **Na issue:** incluir o link do MR correspondente na descrição ou em um comentário
2. **No MR:** referenciar o número da issue na descrição (`#<número>`)

Isso garante navegação bidirecional entre planejamento e execução.

---

## 7. Ciclo Ponta a Ponta de uma Feature

Esta seção documenta, com um exemplo real extraído da Sprint 4, o fluxo completo que uma funcionalidade percorre desde a criação da issue até a publicação em `main`. O objetivo é tornar o processo reproduzível por qualquer integrante do grupo.

### Exemplo real: integração dos testes de geocodificação (issue #229)

#### Passo 1 — Criar a issue no GitLab

A issue é criada com:
- **Título no infinitivo**: `Implementar testes de integração do NearbyController com Nominatim e Redis`
- **DoR (Definition of Ready)**: critérios claros de entrada (ex.: `NominatimGeocodingService` implementado, `VhsCache` funcionando)
- **DoD (Definition of Done)**: critérios objetivos de saída (ex.: 4 cenários passando, Redis via Testcontainers, CI verde)
- **Labels**: `SIZE_M`, `TIPO_feature`
- **Milestone**: `Sprint 04`

#### Passo 2 — Criar a branch a partir de `develop`

```bash
git checkout develop
git pull origin develop
git checkout -b feature/testes-integracao-nearby
```

Padrão de nomenclatura: `<tag>/<descricao-curta>` (seção 3) — em português, com hífens e **sem** número de issue na branch (o número fica nos commits, seção 4).

#### Passo 3 — Implementar com commits convencionais

Cada commit referencia a issue e segue o padrão Conventional Commits (seção 4):

```bash
# Commit 1 — infraestrutura de teste
git commit -m "test: adiciona NearbyGeocodingIntegrationTests com Testcontainers Redis #229"

# Commit 2 — cenários positivos
git commit -m "test: cobre cache hit (INT-CAT-03) e geocoding real (INT-CAT-01) #229"

# Commit 3 — cenários negativos
git commit -m "test: cobre Nominatim 503 (INT-CAT-02) e coordenada zero (INT-CAT-04) #229"
```

#### Passo 4 — Abrir o Merge Request

1. Abrir MR no GitLab com destino em `develop`.
2. Preencher o template de MR (seção 6):
   - **Descrição**: o que foi implementado e por quê.
   - **Principais mudanças**: lista dos cenários e fixtures adicionados.
   - **Validação**: `dotnet test --filter "Category=Integration"` com Docker ativo.
   - **Trabalho relacionado**: `#229`.
3. Solicitar review de ao menos 1 integrante.

#### Passo 5 — Review e aprovação

O revisor:
- Executa `dotnet test` localmente para confirmar CI verde.
- Verifica conformidade com Conventional Commits e nomenclatura de branch.
- Aprova ou solicita ajustes via comentário no GitLab.

#### Passo 6 — Merge em `develop` e rastreabilidade

Após aprovação:
```bash
# No GitLab: clicar em "Merge" (sem rebase forçado para preservar histórico de commits)
```

Na issue #229: adicionar link do MR (`!<número>`) nos comentários — rastreabilidade bidirecional (seção 6).

#### Passo 7 — Release e tag em `main`

Ao final da sprint, a branch de release (`release/0.5.0`) é criada a partir de `develop`:

```bash
git checkout develop
git checkout -b release/0.5.0
# pequenas correções de estabilização, se necessário
```

MR de release → `main`:
- Aprovado pelo tech lead.
- Merge em `main`.
- Tag criada: `git tag v0.5.0 && git push origin v0.5.0`.
- Merge-back em `develop` para sincronizar eventuais correções da release.
- Branch de release excluída.

### Resumo visual do fluxo

```
Issue #229 criada
      │
      ▼
feature/testes-integracao-nearby  (criada a partir de develop)
      │  commit: test: adiciona NearbyGeocodingIntegrationTests...
      │  commit: test: cobre cache hit (INT-CAT-03)...
      │  commit: test: cobre Nominatim 503 (INT-CAT-02)...
      ▼
Merge Request !<N> → develop
      │  review + CI verde
      │  aprovação de ≥1 revisor
      ▼
develop  (integrado)
      │
      ▼ (fim da sprint)
release/0.5.0 → main  (tag v0.5.0)
```

