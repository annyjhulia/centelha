<Table>
  <tr>
    <td><a href="https://aventurateatros.com.br/"><img src="../assets/logo-aventura.png" alt="Aventura Teatros" border="0"></td>
    <td>
      <a href="https://www.inteli.edu.br/"><img src="../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Gestão de Projetos Evolutiva

> **Sobre este documento.** Atendendo à sugestão da avaliação da Sprint 1 — *"Seria melhor separar os conteúdos de gestão de projeto e de gestão de configuração em documentos diferentes"* — este documento concentra todas as retrospectivas e os planejamentos evolutivos do projeto (Sprints 1, 2, 3, 4 e 5). As políticas de gestão de configuração (GitFlow, branches, commits, MR, versionamento semântico) permanecem em [`GestaoProjetoConfiguracao.md`](GestaoProjetoConfiguracao.md).

## Integrantes:

- <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Alves Jardim</a>
- <a href="https://www.linkedin.com/in/annycerazi/">Anny Jhulia Cerazi</a>
- <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>
- <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>
- <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Miranda Ribeiro Facó</a>
- <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>
- <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Nakamura Trevisani Omaki</a>

## Sumário

- [1. Avaliação da Sprint 1](#1-avaliação-da-sprint-1)
  - [1.1 Entregas Realizadas](#11-entregas-realizadas)
  - [1.2 O Que Funcionou Bem](#12-o-que-funcionou-bem)
  - [1.3 Dificuldades Encontradas](#13-dificuldades-encontradas)
  - [1.4 Ações de Melhoria para a Sprint 2](#14-ações-de-melhoria-para-a-sprint-2)
  - [1.5 Planejamento da Sprint 2](#15-planejamento-da-sprint-2)
- [2. Avaliação da Sprint 2](#2-avaliação-da-sprint-2)
  - [2.1 Entregas Realizadas](#21-entregas-realizadas)
  - [2.2 O Que Funcionou Bem](#22-o-que-funcionou-bem)
    - [2.2.1 Qualidade do Processo](#221-qualidade-do-processo)
    - [2.2.2 Qualidade do Produto](#222-qualidade-do-produto)
  - [2.3 Dificuldades Encontradas](#23-dificuldades-encontradas)
    - [2.3.1 Qualidade do Processo](#231-qualidade-do-processo)
    - [2.3.2 Qualidade do Produto](#232-qualidade-do-produto)
  - [2.4 Balanço das Ações de Melhoria da Sprint 2](#24-balanço-das-ações-de-melhoria-da-sprint-2)
  - [2.5 Ações de Melhoria para a Sprint 3](#25-ações-de-melhoria-para-a-sprint-3)
  - [2.6 Resposta ao Feedback da Sprint 1](#26-resposta-ao-feedback-da-sprint-1)
- [3. Planejamento da Sprint 3](#3-planejamento-da-sprint-3)
  - [3.1 Visão Geral e Estimativas](#31-visão-geral-e-estimativas)
  - [3.2 Mapeamento "Ação de Melhoria → Task da Sprint 3"](#32-mapeamento-ação-de-melhoria--task-da-sprint-3)
  - [3.3 Artefato 1 — Implementação do Banco de Dados (2 pts)](#33-artefato-1--implementação-do-banco-de-dados-2-pts)
  - [3.4 Artefato 2 — Desenvolvimento do Projeto (3 pts)](#34-artefato-2--desenvolvimento-do-projeto-3-pts)
  - [3.5 Artefato 3 — Planejamento de Testes (2 pts)](#35-artefato-3--planejamento-de-testes-2-pts)
  - [3.6 Artefato 4 — Gestão de Projetos Evolutiva (1 pt)](#36-artefato-4--gestão-de-projetos-evolutiva-1-pt)
  - [3.7 Sequenciamento Lógico e Caminho Crítico](#37-sequenciamento-lógico-e-caminho-crítico)
- [4. Avaliação da Sprint 3](#4-avaliação-da-sprint-3)
  - [4.1 Entregas Realizadas](#41-entregas-realizadas)
  - [4.2 Qualidade do Processo](#42-qualidade-do-processo)
  - [4.3 Qualidade do Produto](#43-qualidade-do-produto)
  - [4.4 Rastreamento das Ações de Melhoria (A1–A7)](#44-rastreamento-das-ações-de-melhoria-a1a7)
  - [4.5 Resposta ao Feedback da Sprint 2](#45-resposta-ao-feedback-da-sprint-2)
- [5. Planejamento da Sprint 4](#5-planejamento-da-sprint-4)
  - [5.1 Visão Geral e Estimativas](#51-visão-geral-e-estimativas)
  - [5.2 Mapeamento "Ação de Melhoria → Task da Sprint 4"](#52-mapeamento-ação-de-melhoria--task-da-sprint-4)
  - [5.3 Tasks por Artefato](#53-tasks-por-artefato)
  - [5.4 Sequenciamento Lógico e Caminho Crítico](#54-sequenciamento-lógico-e-caminho-crítico)
- [6. Avaliação da Sprint 4](#6-avaliação-da-sprint-4)
  - [6.1 Entregas Realizadas](#61-entregas-realizadas)
  - [6.2 Qualidade do Processo](#62-qualidade-do-processo)
  - [6.3 Qualidade do Produto](#63-qualidade-do-produto)
  - [6.4 Rastreamento das Ações de Melhoria (B1–B5)](#64-rastreamento-das-ações-de-melhoria-b1b5)
  - [6.5 Ações de Melhoria para a Sprint 5](#65-ações-de-melhoria-para-a-sprint-5)
  - [6.6 Resposta ao Feedback da Sprint 3](#66-resposta-ao-feedback-da-sprint-3)
- [7. Planejamento da Sprint 5](#7-planejamento-da-sprint-5)
  - [7.1 Visão Geral e Estimativas](#71-visão-geral-e-estimativas)
  - [7.2 Mapeamento "Ação de Melhoria → Task da Sprint 5"](#72-mapeamento-ação-de-melhoria--task-da-sprint-5)
  - [7.3 Tasks por Artefato](#73-tasks-por-artefato)
  - [7.4 Sequenciamento Lógico e Caminho Crítico](#74-sequenciamento-lógico-e-caminho-crítico)
- [8. Avaliação da Sprint 5](#8-avaliação-da-sprint-5)
  - [8.1 Entregas Realizadas](#81-entregas-realizadas)
  - [8.2 Retrospectiva da Sprint 5: Pontos Fortes](#82-retrospectiva-da-sprint-5-pontos-fortes)
  - [8.3 Retrospectiva da Sprint 5: Pontos Fracos e Plano de Melhoria](#83-retrospectiva-da-sprint-5-pontos-fracos-e-plano-de-melhoria)
  - [8.4 Evolução das Métricas (Sprints 1 a 5)](#84-evolução-das-métricas-sprints-1-a-5)
  - [8.5 Balanço das Ações de Melhoria (C1 a C6)](#85-balanço-das-ações-de-melhoria-c1-a-c6)
  - [8.6 Análise Post-Mortem do Projeto](#86-análise-post-mortem-do-projeto)
    - [8.6.1 O que funcionou bem](#861-o-que-funcionou-bem)
    - [8.6.2 O que poderia ter sido melhor](#862-o-que-poderia-ter-sido-melhor)
    - [8.6.3 Principais riscos enfrentados](#863-principais-riscos-enfrentados)
    - [8.6.4 Como os riscos foram mitigados](#864-como-os-riscos-foram-mitigados)
    - [8.6.5 Lições aprendidas](#865-lições-aprendidas)
    - [8.6.6 Recomendações para projetos futuros](#866-recomendações-para-projetos-futuros)
  - [8.7 Avaliação Geral da Evolução do Grupo](#87-avaliação-geral-da-evolução-do-grupo)
- [9. Atendimento aos Critérios do Escritório de Projetos](#9-atendimento-aos-critérios-do-escritório-de-projetos)
- [10. Uso das Políticas de Gestão de Configuração](#10-uso-das-políticas-de-gestão-de-configuração)

---

## 1. Avaliação da Sprint 1

### 1.1 Entregas Realizadas

Na Sprint 1, a equipe fez todas as entregas com a qualidade esperada e em tempo hábil. A sprint exigiu, principalmente, documentação detalhada de negócios, para alinhar o time quanto ao que o projeto exige, além de entender de forma mais profunda as necessidades e expectativas do parceiro. Foram feitas 4 entregas:

1. **Entendimento do projeto e do negócio:** foco em compreensão inicial do grupo sobre o problema do parceiro, o contexto da indústria e a proposta de solução. O material reúne os principais resultados da Lean Inception, incluindo definição do problema, análise do setor, visão do produto, escopo da solução, personas, jornada do usuário, fluxo de negócio em BPMN, brainstorming de features e Business Model Canvas do MVP. Essa entrega serviu como base para alinhar o grupo sobre o cenário do projeto e orientar as próximas etapas de desenvolvimento.

2. **Especificação dos requisitos funcionais e não funcionais:** organizando as necessidades do produto em user stories identificadas e rastreáveis. O material contempla RFs, baseados no SWEBOK (Software Engineering Body of Knowledge), e RNFs baseados na ISO 25010, testes de usuário associados a cada requisito, critérios de validação, correlação entre requisitos funcionais e não funcionais e definição de termos relevantes. Essa entrega ajudou a transformar a visão do produto em requisitos claros para orientar o desenvolvimento e a validação da solução.

3. **Base de dados para modelo de recomendação:** contendo um arquivo CSV com as colunas que serão utilizadas na construção do modelo, além de um Jupyter Notebook com a análise exploratória do dataset. O material apresenta a estruturação, o carregamento e a descrição dos dados, a análise da distribuição das interações, a análise de esparsidade, o balanceamento via k-core e as conclusões sobre a qualidade da base. Essa entrega estruturou os dados necessários para alimentar os primeiros experimentos e apoiar a futura validação do modelo de recomendação do projeto.

4. **Gestão do projeto e configuração:** documentando as políticas de GitFlow, criação de branches e padronização do fluxo de trabalho no repositório. O material também contempla exemplos práticos de uso das branches, análise retrospectiva da Sprint 1, identificação de pontos fortes e fracos, ações de melhoria e planejamento da Sprint 2 com tasks priorizadas e estimadas. Essa entrega organizou as práticas de configuração do projeto e apoiou a evolução do grupo para as próximas sprints.

### 1.2 O Que Funcionou Bem

Durante a Sprint 1, o grupo apresentou um bom desempenho na organização e execução das atividades planejadas. As entregas foram realizadas dentro do prazo e atenderam à qualidade esperada, demonstrando comprometimento dos membros e boa gestão do tempo ao longo da sprint.

Um dos fatores que contribuiu para esse resultado foi o cumprimento dos rituais de daily e fechamento, que ajudaram a manter o alinhamento do time, acompanhar o andamento das tasks e identificar possíveis impedimentos durante o processo. Esses momentos também favoreceram uma comunicação clara entre os integrantes, facilitando a divisão de responsabilidades, a troca de informações e a resolução de dúvidas.

A quebra de tasks realizada durante a planning também foi um ponto forte, pois tornou as atividades mais objetivas, organizadas e fáceis de acompanhar. Além disso, o workshop com o parceiro foi essencial para esclarecer dúvidas sobre o contexto do projeto, compreender melhor as necessidades do negócio e estruturar com mais segurança as entregas da sprint.

### 1.3 Dificuldades Encontradas

Durante a Sprint 1, uma das principais dificuldades foi a gestão de tempo. Embora as entregas tenham sido realizadas, o grupo começou algumas atividades mais tarde do que o ideal, o que reduziu a margem para revisão e ajustes finais. Além disso, algumas tasks foram subestimadas em relação ao esforço necessário, como a modelagem BPMN, que demandou mais tempo do que o previsto inicialmente.

Outro ponto de atenção foi a adaptação às políticas de gestão de configuração no GitLab. Apesar de o grupo ter utilizado issues, branches, commits e pull requests, ainda houve momentos em que as políticas de issue board, GitFlow e controle de branches poderiam ter sido seguidas com mais rigor. Também ocorreram conflitos próximos ao fechamento da sprint, o que indica a necessidade de maior cuidado com merges, atualização de branches e organização do fluxo de integração.

Além disso, houve um desalinhamento pontual em relação à responsabilidade por uma parte do README, pois alguns membros acreditavam que a atividade já havia sido realizada. Embora esse problema tenha sido localizado, ele mostra a importância de manter uma definição mais explícita dos responsáveis por cada entrega e de acompanhar o status das tasks com maior precisão.

Por fim, o grupo identificou que o planejamento da solução poderia ter sido discutido de forma mais aprofundada ao longo da sprint. Mesmo sem comprometer as entregas, uma conversa mais estruturada sobre a direção do projeto e as decisões de produto poderia ter contribuído para maior alinhamento entre os membros.

### 1.4 Ações de Melhoria para a Sprint 2

Para a Sprint 2, o grupo definiu as seguintes ações de melhoria:

- Iniciar as atividades com maior antecedência, estimar melhor o esforço das tasks e reservar mais tempo para revisão antes da entrega final.
- Consolidar o uso das políticas de GitLab, GitFlow, pull requests, commits e issue board, garantindo que todos os membros sigam o mesmo padrão.
- Realizar o merge na `main` com pelo menos um dia de antecedência em relação ao prazo oficial, evitando ajustes críticos no último dia.
- Adotar um acompanhamento mais claro das responsabilidades no board, para reduzir riscos de desalinhamento sobre quem está responsável por cada entrega.

### 1.5 Planejamento da Sprint 2

> Estimativas t-shirt: **P** até 30 min · **M** 30–60 min · **G** 60–120 min

**Artefato 1 — Modelagem de Dados (2 pts)**

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 1 | Levantar entidades do domínio (usuário, espetáculo, interação, teatro) e listar atributos de cada uma | M | Alta |
| 2 | Documentar o modelo conceitual com diagrama ER e cardinalidades (seção 4.2) | G | Alta |
| 3 | Transformar modelo conceitual em modelo lógico com chaves primárias, estrangeiras e normalização (seção 4.3) | G | Alta |
| 4 | Revisar rastreabilidade entre modelo conceitual, lógico e scripts SQL existentes | P | Alta |

**Artefato 2 — Solução Técnica / Design (3 pts)**

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 5 | Elaborar Diagrama de Casos de Uso com user stories e tabela RF × Caso de Uso (seções 3.4 e 3.5) | G | Alta |
| 6 | Elaborar Diagrama de Classes do modelo de domínio (seção 5.1) | G | Alta |
| 7 | Elaborar Diagrama de Componentes com arquitetura orientada a serviços (seção 5.2) | G | Alta |
| 8 | Documentar tecnologias e justificativas: C#, React Native, Supabase, MVVM (seção 5.3) | M | Alta |
| 9 | Revisar consistência entre diagramas e RFs/RNFs documentados | P | Alta |

**Artefato 3 — Modelo de Recomendação — Filtragem Colaborativa (3 pts)**

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 10 | Revisão e preparação final do dataset da Sprint 1 (verificar split treino/teste, coluna ranking) | P | Alta |
| 11 | Implementar modelo KNN para filtragem colaborativa com explicação da abordagem e base matemática | G | Alta |
| 12 | Implementar modelo SVD / Funk SVD com explicação da abordagem e base matemática | G | Alta |
| 13 | Avaliar e comparar modelos com RMSE, MAE, precisão@k e recall@k | M | Alta |
| 14 | Exportar modelo final com joblib/pickle e implementar função de inferência documentada | M | Alta |
| 15 | Documentar decisões de modelagem e limitações conhecidas na seção 8.2 do Projeto.md | P | Média |

**Artefato 4 — Projeto Visual da Solução (1 pt)**

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 16 | Desenvolver wireframes Mobile First navegáveis com estrutura, layout e espaçamentos | G | Alta |
| 17 | Desenvolver mockups navegáveis no Figma com cores, fontes e fluxo do usuário | G | Alta |
| 18 | Documentar decisões de design no ProjetoVisual.md (justificativas, técnicas mobile, iterações) | M | Média |
| 19 | Revisar wireframes e mockups contra RFs de interface (RF01, RF03, RF05, RF06) | P | Alta |

**Artefato 5 — Gestão de Projetos Evolutiva (1 pt)**

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 20 | Redigir retrospectiva da Sprint 2 com pontos fortes, fracos e ações de melhoria vinculadas às métricas do board | M | Alta |
| 21 | Elaborar planejamento da Sprint 3 com tasks e estimativas t-shirt diretamente no GitLab | M | Alta |

---

## 2. Avaliação da Sprint 2

### 2.1 Entregas Realizadas

A Sprint 2 envolveu cinco artefatos avaliativos, todos concluídos e mesclados em `develop` antes do fechamento:

1. **Modelagem de Dados** (`Projeto.md`, seções 4.2 e 4.3): modelo conceitual com entidades, atributos e cardinalidades, e modelo lógico com chaves primárias, estrangeiras e normalização. Inclui diagramas e descrição textual de cada entidade e relação, transformando a base de Sprint 1 em uma estrutura formalizada para o banco de dados.

2. **Solução Técnica / Design** (`Projeto.md`, seções 3.4, 3.5, 5.1, 5.2 e 5.4): Diagrama de Casos de Uso em UML com user stories e tabela de correlação RF × Caso de Uso, Diagrama de Classes do modelo de domínio, Diagrama de Componentes com arquitetura orientada a serviços (Serviço de Recomendação, APIs, banco) e justificativa das escolhas tecnológicas (**Supabase + PostgreSQL** para banco relacional e autenticação, **MongoDB** para eventos comportamentais, C# no backend e no serviço de recomendação, React Native com padrão MVVM no frontend).

3. **Modelo de Recomendação — Filtragem Colaborativa** (`src/models/`, notebooks no Colab): implementação dos algoritmos KNN, SVD clássico e Funk SVD, com fundamentação matemática de cada técnica, análise exploratória da base, comparação por RMSE/MAE e métricas de classificação (precisão, recall, F1), seleção justificada do KNN para o MVP, exportação do modelo final via `joblib` e função de inferência documentada. A entrega traz também análise crítica sobre como a base da Sprint 1 foi utilizada e direção para o modelo híbrido KNN + Funk SVD em sprints futuras.

4. **Projeto Visual da Solução** (`ProjetoVisual.md`, Figma): wireframes navegáveis Mobile First com estrutura, layout e espaçamentos para toque; mockups navegáveis com cores, fontes e fluxo do usuário coerentes com a identidade da Aventura; documentação das decisões de design, técnicas mobile (gestos, transições, design adaptativo) e iterações feitas com base em feedback interno.

5. **Gestão de Projetos Evolutiva** (este documento): retrospectiva da Sprint 2 e planejamento da Sprint 3, incluindo o mapeamento explícito entre ações de melhoria e tasks planejadas.

### 2.2 O Que Funcionou Bem

#### 2.2.1 Qualidade do Processo

**Distribuição da carga entre os integrantes.** Diferente da Sprint 1 — quando a contribuição ficou concentrada em poucos MRs grandes — a Sprint 2 teve atuação mais distribuída: 21 MRs autorados por sete integrantes diferentes, com média de 7,3 commits por pessoa. A revisão de código também passou a aparecer no fluxo: comentários técnicos no MR !47 (modelagem de dados) e revisões iterativas nos MRs de diagramas de classes (#96) e casos de uso (#93) mostram a equipe efetivamente atuando como revisora, o que foi um ponto de fragilidade individual apontado no feedback da Sprint 1.

**Resposta ao feedback da Sprint 1.** Logo no início da sprint, a issue #89 organizou a revisão dos quatro artefatos da Sprint 1 com base nos pontos de melhoria recebidos (LGPD nas correlações RF×RNF, coluna `ranking` no CSV, métricas de RNFs verificáveis, separação de docs em GestaoProjeto.md e GestaoProjetoConfiguracao.md). A revisão foi entregue antes mesmo do desenvolvimento dos novos artefatos, o que liberou cabeça para a Sprint 2 sem ficar com dívida pendente.

**Rituais ágeis consistentes.** As dailies e as plannings continuaram acontecendo. A planning da Sprint 2 quebrou o trabalho por artefato (cinco blocos numerados) e adicionou prioridade, o que facilitou a paralelização entre frentes (modelagem + UML + modelo de recomendação + design visual).

**Aproveitamento do workshop com o parceiro.** O segundo encontro com a Aventura Teatros foi usado para validar a direção do produto (foco em descoberta de espetáculos e redirecionamento à ticketeira) e ajustar pontos do MVP visual, evitando retrabalho posterior.

#### 2.2.2 Qualidade do Produto

**Maturidade técnica nos artefatos centrais.** A análise comparativa entre KNN, SVD clássico e Funk SVD foi conduzida com fundamentação matemática e métricas adequadas, e a escolha do KNN para o MVP foi justificada com base nos resultados reais. A modelagem de dados separou explicitamente o modelo conceitual do lógico e documentou as transformações, atendendo ao critério de rastreabilidade. Os diagramas UML (casos de uso, classes, componentes) foram corrigidos em ciclos de review antes do fechamento, em vez de irem direto para a entrega final.

### 2.3 Dificuldades Encontradas

#### 2.3.1 Qualidade do Processo

**Concentração de fixes na véspera da entrega.** Os commits do dia 15/05 mostram quatorze ajustes de última hora — `fix: padroniza modelo escolhido como KNN`, `fix: justifica uso do KNN`, `fix: usa coluna ranking do CSV diretamente`, `fix: corrige diagramas conceitual e lógico`, entre outros. Embora todos os artefatos tenham sido entregues no prazo, a ação de melhoria definida ao final da Sprint 1 — *"realizar o merge na main com pelo menos um dia de antecedência"* — não foi cumprida na prática. O mesmo padrão da Sprint 1 se repetiu, ainda que com menor intensidade.

**Padrão de commits ainda inconsistente.** Apareceram commits como `fix/ajuste-análise-crítica`, `feat/seção-6.6-notebook-KNN`, `feat/eda-modelo-recomendação`, `feat/notebook-do-entendimento-filtragem-colaborativa-#62` e mensagens sem o `#N` da issue como `docs:ponderada afonso`, `docs: diagramas`, `docs: documentação`. O feedback da Sprint 1 deixou claro que esse seria um critério cobrado mais a fundo a partir da Sprint 2 (somente 30% dos commits estavam adequados na S1), e ainda assim parte do time não internalizou o padrão **Conventional Commits + `#número`**.

**Estimativas t-shirt subdimensionadas (problema apontado na S1 que persistiu).** O planejamento da Sprint 2 classificou tasks como *"Implementar modelo KNN"*, *"Implementar modelo SVD/Funk SVD"* e *"Diagrama de Componentes com arquitetura orientada a serviços"* como tamanho **G (60–120 min)**. Na execução, essas tasks consumiram várias horas cada uma. A ausência de tasks **P** no plano da S2 (todas eram M ou G) é evidência de que a quebra do trabalho ainda está grossa, exatamente o ponto que o feedback da S1 apontou.

**Sequenciamento e priorização registrado no documento, e não no GitLab.** O feedback da Sprint 1 foi explícito: *"Regra: Entreguem o planejamento das tasks da próxima sprint diretamente no GitLab"*. Na Sprint 2 ainda usamos o documento Markdown como fonte primária do plano, e o board do GitLab acabou refletindo o plano apenas parcialmente. Para a Sprint 3 essa regra precisa ser cumprida.

#### 2.3.2 Qualidade do Produto

**Retrabalho em diagramas UML.** Os diagramas de Casos de Uso e de Classes precisaram ser refeitos durante a sprint (commits `remove diagrama desatualizado #93/#96` seguidos de `adiciona diagrama corrigido`). Isso aconteceu porque a primeira versão foi feita sem validar com toda a equipe a aderência aos RFs documentados em Sprint 1. Faltou um momento de revisão técnica em grupo antes de avançar para o desenho final — o que originou a ação A5 no plano da Sprint 3.

### 2.4 Balanço das Ações de Melhoria da Sprint 2

A tabela abaixo registra o status de cada ação de melhoria definida ao final da Sprint 1 (§1.4), fechando o ciclo de rastreamento processo→resultado:

| Ação da Sprint 1 | Status na Sprint 2 | Evidência |
|------------------|--------------------|-----------|
| Iniciar atividades com maior antecedência | Parcial | Commits do dia 15/05 ainda concentraram 14 fixes de última hora; a margem melhorou, mas a ação não foi cumprida integralmente |
| Consolidar uso das políticas de GitLab (GitFlow, commits, MR, board) | Parcial | 21 MRs com revisões iterativas (MR !47, #96, #93); mas commits inconsistentes persistiram (≈48% adequados na S2 vs. 30% na S1) |
| Realizar merge na `main` com 24 h de antecedência | ❌ Não cumprida | Artefatos entregues no prazo, mas o code freeze foi na véspera — a ação foi reescrita como A1 para a Sprint 3 |
| Acompanhamento claro de responsabilidades no board | Parcial | Issue #89 centralizou revisões da S1; board do GitLab refletiu o plano apenas parcialmente |

### 2.5 Ações de Melhoria para a Sprint 3

Cada ação abaixo é amarrada a uma task concreta da Sprint 3 — o vínculo está explícito na [seção 3.2](#32-mapeamento-ação-de-melhoria--task-da-sprint-3).

| # | Ação de melhoria | Origem | Como será concretizada |
|---|------------------|--------|------------------------|
| A1 | Antecipar o merge final para 24h antes do fechamento da sprint | Fixes em massa no último dia da Sprint 2 | *Code freeze* na branch `develop` 24h antes da entrega; após essa data, apenas hotfix com aprovação de dois revisores |
| A2 | Atingir ≥ 70% de commits no padrão **Conventional Commits + `#número`** | Feedback S1: 30% adequados; persistiu na S2 | Hook local de pre-commit que valida o regex `^(feat\|fix\|docs\|chore\|refactor\|test):\s.+\s#\d+$`; revisão automática no MR |
| A3 | Eliminar tasks "grossas": toda task deve caber no SIZE estimado | Feedback S1 + S2: ausência de P, G subestimado | Quebra obrigatória de qualquer task G em ≥ 2 subtasks P/M durante a planning; validação cruzada de estimativas em pares |
| A4 | Registrar o plano da sprint diretamente no GitLab Board | Regra do feedback S1 | Criar todas as issues da Sprint 3 no GitLab antes da daily de abertura, com label, milestone, estimativa e responsável |
| A5 | Estabelecer ritual de revisão técnica em grupo antes do desenho final dos artefatos | Retrabalho em diagramas UML | Reunião de 30 min na metade da sprint ("meio-de-sprint") para revisar versões preliminares antes do MR final |
| A6 | Garantir cobertura de testes desde o início (TDD) | Sprint 3 exige TDD por barema | Toda nova feature deve abrir com a issue de teste antes da issue de implementação; pareamento dev+QA na planning |
| A7 | Distribuir carga revisora entre todos | Feedback S1: contribuição em review desigual | Cada MR deve ter ao menos um revisor que ainda não tenha 2+ MRs revisados na sprint |

### 2.6 Resposta ao Feedback da Sprint 1

A tabela abaixo registra como cada ponto da avaliação de grupo da Sprint 1 (nota 8.2) foi tratado:

| Ponto da avaliação S1 | Status na S2 | Evidência |
|-----------------------|--------------|-----------|
| Subseção 5.3 "Versionamento Semântico" estava vazia | **Resolvido** | Seção 5.3 de `GestaoProjetoConfiguracao.md` agora detalha SemVer com tabela MAJOR/MINOR/PATCH, exemplos e regras |
| Hotfix usava tag `v1.0` (incoerente com SemVer) | **Resolvido** | Fluxo de hotfix em 5.2 agora gera tag `v1.0.1` |
| Faltam exemplos ponta a ponta (ciclo completo de uma feature) | **Em progresso** | Será endereçado em uma atualização separada de `GestaoProjetoConfiguracao.md` na Sprint 3 |
| Conexão implícita entre melhorias e planejamento da próxima sprint | **Resolvido** | Tabela explícita na seção [3.2](#32-mapeamento-ação-de-melhoria--task-da-sprint-3) |
| Ausência de tasks P e G subdimensionados | **Resolvido** | Plano da Sprint 3 inclui 17 tasks P, 23 M e 8 G (total 48); nenhuma task G ultrapassa 2h reais previstas |
| Prioridades subdimensionadas (wireframes como "Média") | **Atenção contínua** | Prioridade da Sprint 3 segue o caminho crítico do barema (DB → backend → frontend → testes) |
| Sugestão: separar gestão de projeto e gestão de configuração | **Resolvido** | Este documento (`GestaoProjeto.md`) é a separação; o original mantém apenas políticas |

---

## 3. Planejamento da Sprint 3

### 3.1 Visão Geral e Estimativas

> Escala de estimativa t-shirt: **P** até 30 min · **M** 30–60 min · **G** 60–120 min

A Sprint 3 contém **4 artefatos avaliativos** distribuídos em **48 tasks**. A distribuição entre tamanhos respeita a quebra granular acordada na ação A3 e atende ao mínimo de 48 tasks esperado (7 alunos × 8 dias úteis efetivos):

| Tamanho | Quantidade | % do plano |
|---------|------------|------------|
| **P** (≤ 30 min) | 17 | 35% |
| **M** (30–60 min) | 23 | 48% |
| **G** (60–120 min) | 8 | 17% |
| **Total** | **48** | 100% |

A carga total estimada está entre 42h e 72h de trabalho efetivo (somando pisos e tetos das faixas), distribuída entre os 7 integrantes ao longo das 2 semanas da sprint.

### 3.2 Mapeamento "Ação de Melhoria → Task da Sprint 3"

| Ação | Tasks que materializam a ação |
|------|-------------------------------|
| **A1** Code freeze 24h antes | T48 (retrospectiva) só pode ser fechada após congelamento da `develop`, forçando o fechamento antecipado; T47 cria a issue de code freeze no GitLab |
| **A2** ≥ 70% commits adequados | T2 instala e configura o hook de pre-commit; revisores cobrarão no MR |
| **A3** Tasks granulares (P/M/G) | Já refletido neste plano: 17 P, 23 M, 8 G — nenhuma task G excede 2h reais |
| **A4** Plano direto no GitLab | T1 cria todas as 48 issues no board antes da daily de abertura |
| **A5** Revisão de meio-de-sprint | T44 reserva 30 min para revisão técnica conjunta antes do desenho final dos artefatos |
| **A6** TDD desde o início | T16, T18, T20, T22 (testes) precedem ou andam em paralelo com T17, T19, T21, T23 (features) |
| **A7** Carga de review distribuída | T45 atribui responsáveis fixos de review por artefato, balanceando entre todos |

### 3.3 Artefato 1 — Implementação do Banco de Dados (2 pts)

> Critério crítico: o banco deve estar dockerizado no servidor Inteli. Caso contrário, **demérito de 2 pontos**.

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 1 | Abrir as 48 issues da Sprint 3 no board do GitLab com label, milestone e responsável | M | Alta | Henrique |
| 2 | Configurar hook `pre-commit` no repositório validando padrão Conventional Commits + `#N` | P | Alta | Henrique |
| 3 | Escrever script `01_create_database.sql` com tabelas, PKs e FKs derivadas do modelo lógico | G | Alta | Anny |
| 4 | Escrever script `02_initial_data.sql` com dados iniciais (espetáculos exemplo, usuários teste) | M | Alta | Anny |
| 5 | Documentar dicionário de dados em `src/database/README.md` (tabelas, tipos, restrições) | M | Alta | Rui |
| 6 | Documentar regras de negócio implementadas no banco (triggers, constraints, defaults) | P | Alta | Rui |
| 7 | Dockerizar o banco (Dockerfile + docker-compose.yml) e validar localmente | M | Alta | Yudi |
| 8 | Implantar o banco no servidor Inteli e validar conexão remota | M | **Crítica** | Yudi |
| 9 | Registrar instruções de implantação (versão, dependências, ajustes) no README do banco | P | Alta | Yudi |
| 10 | Escrever script `03_rollback.sql` com comandos DROP para desfazer a criação das tabelas | P | Média | Anny |
| 11 | Configurar arquivo `.env.example` com variáveis de conexão ao banco (host, porta, usuário, senha) | P | Alta | Yudi |
| 12 | Validar integridade referencial executando INSERT de dados de teste em todas as tabelas | P | Alta | Rui |

### 3.4 Artefato 2 — Desenvolvimento do Projeto (3 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 13 | Configurar projeto C# ASP.NET Core com estrutura de pastas (Controllers, Services, Repositories, Models) | M | Alta | Giacomo |
| 14 | Definir estrutura de diretórios do frontend (React Native + MVVM) e documentar em `GuiaPadroesDesenvolvimento.md` | M | Alta | Giacomo |
| 15 | Documentar padrões de codificação (lint, formatação, naming) em `GuiaPadroesDesenvolvimento.md` | M | Alta | Giacomo |
| 16 | Escrever testes unitários (xUnit) da camada `Services` da feature de recomendação — TDD parte 1 | M | Alta | Vinícius |
| 17 | Implementar `RecommendationService` em C# integrando com o modelo exportado da Sprint 2 | G | Alta | Vinícius |
| 18 | Escrever testes unitários do endpoint REST de recomendação — TDD parte 2 | P | Alta | Vinícius |
| 19 | Implementar endpoint REST `GET /recommendations` em C# com contrato JSON documentado | M | Alta | Anny |
| 20 | Escrever testes unitários da camada de catálogo (espetáculos) — TDD parte 3 | P | Alta | Rui |
| 21 | Implementar endpoint REST `GET /shows` com filtros e paginação | M | Alta | Rui |
| 22 | Escrever testes unitários da camada de autenticação via Supabase Auth (com OAuth externo mockado) — TDD parte 4 | P | Alta | Yudi |
| 23 | Integrar autenticação via **Supabase Auth** com fluxo de login no backend | G | Alta | Yudi |
| 24 | Implementar Repository Pattern com interface `IShowRepository` e implementação concreta | M | Alta | Giacomo |
| 25 | Integrar API externa adicional (Nominatim/OpenStreetMap para localização dos teatros) com cache via VhsCache (Redis) | M | Alta | Ana |
| 26 | Documentar pelo menos um padrão criacional (Factory para criação de modelos de recomendação) com explicação no contexto do projeto | P | Alta | Giacomo |
| 27 | Documentar pelo menos um padrão comportamental (Strategy para alternar entre algoritmos KNN/SVD) com explicação no contexto do projeto | P | Alta | Giacomo |
| 28 | Configurar Swagger no backend e validar geração automática da documentação | M | Alta | Anny |
| 29 | Implementar tela de listagem de espetáculos em React Native (MVVM) integrada com `GET /shows` | G | Alta | Ana |
| 30 | Implementar tela de recomendações personalizadas em React Native integrada com `GET /recommendations` | G | Alta | Vinícius |
| 31 | Implementar tela de login integrada ao Supabase Auth no frontend | M | Alta | Yudi |
| 32 | Configurar `baseURL` no serviço HTTP do React Native e validar chamadas ao backend local e em produção | P | Alta | Ana |
| 33 | Implementar tela de detalhes do espetáculo em React Native (MVVM) com dados reais do backend | M | Alta | Ana |
| 34 | Gravar vídeo demonstrativo da execução (tela dividida: aplicação + console VSCode) e linkar no `Projeto.md` | M | Alta | Henrique |
| 35 | Consolidar arquitetura, features, testes e evidências na seção correspondente de `Projeto.md` | M | Alta | Henrique |

### 3.5 Artefato 3 — Planejamento de Testes (2 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 36 | Evoluir testes funcionais dos RFs com cenários positivos e negativos (pré-condição, cenário, pós-condição) em `Projeto.md` | G | Alta | Rui |
| 37 | Evoluir testes dos RNFs com cenários positivos e negativos | G | Alta | Anny |
| 38 | Elaborar roteiro de teste de usabilidade SUS para 5 usuários externos (cenários, perfis, métricas) | M | Alta | Ana |
| 39 | Elaborar planejamento de testes de APIs externas (Auth + Geocoding) com propósito, cenários e instruções | M | Alta | Vinícius |
| 40 | Elaborar planejamento de testes de integração usando VHS para gravar/substituir respostas das APIs externas | G | Alta | Giacomo |
| 41 | Elaborar planejamento de testes de regressão para o fluxo principal do usuário (login → busca → detalhes) | M | Alta | Rui |
| 42 | Escrever casos de teste de carga para o endpoint `GET /recommendations` (volume e tempo de resposta) | P | Alta | Vinícius |
| 43 | Definir métricas de sucesso para os testes de usabilidade (SUS score mínimo, taxa de conclusão de tarefas) | P | Alta | Ana |

### 3.6 Artefato 4 — Gestão de Projetos Evolutiva (1 pt)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 44 | Conduzir reunião de revisão técnica de meio-de-sprint (30 min, checkpoint dos artefatos antes do desenho final) | P | Alta | Henrique |
| 45 | Atribuir responsáveis fixos de review por artefato (1 a 4) balanceando carga revisora entre todos | P | Alta | Henrique |
| 46 | Atualizar `GestaoProjeto.md` com evidências de aderência ao plano da Sprint 3 (métricas extraídas do board GitLab) | M | Alta | Henrique |
| 47 | Criar issue de code freeze no GitLab com checklist de validação pré-entrega (testes passando, MRs aprovados, deploy validado) | P | Alta | Henrique |
| 48 | Redigir retrospectiva da Sprint 3 e planejamento da Sprint 4 em `GestaoProjeto.md` | M | Alta | Henrique |

### 3.7 Sequenciamento Lógico e Caminho Crítico

A ordem de execução respeita dependências técnicas. O caminho crítico (linha vermelha) precisa estar pronto antes do code freeze de 24h:

```
[ Dias 1–2 ]  Plano no GitLab (T1) ──► Hook de commits (T2) ──► Setup C# + estrutura (T13–T15)
                                                                       │
[ Dias 3–5 ]  Script BD (T3–T6) ──► Docker BD (T7) ──► Deploy Inteli (T8) ◄── CRÍTICO
                                                                       │
[ Dias 4–7 ]  Testes Services (T16,T18,T20,T22) ──► Implementações (T17,T19,T21,T23)
                                                                       │
[ Dia 6 ]     Revisão técnica de meio-de-sprint (T44) ◄── checkpoint A5
                                                                       │
[ Dias 7–10 ] Telas frontend (T29,T30,T31,T33) ──► Swagger (T28) ──► Vídeo (T34)
                                                                       │
[ Dias 9–11 ] Planejamento de Testes (T36–T43)
                                                                       │
[ Dia 12 ]    Code freeze (T47) + Retrospectiva (T48) ◄── ação A1
                                                                       │
[ Dia 13 ]    Entrega
```

Tasks de testes (T16, T18, T20, T22) são desenhadas **antes** das implementações correspondentes para garantir TDD (ação A6). A integração com o servidor Inteli (T8) é o item de maior risco do plano por envolver dependência externa, e por isso é alocada já no início da sprint.

---

## 4. Avaliação da Sprint 3

### 4.1 Entregas Realizadas

A Sprint 3 envolveu quatro artefatos avaliativos, todos concluídos e mesclados em `develop` antes do fechamento:

1. **Implementação do Banco de Dados** (`src/database/`, scripts SQL): modelo físico completo com script de criação (`01_create_database.sql`), dados iniciais (`02_initial_data.sql`), rollback (`03_rollback.sql`), dicionário de dados em `src/database/readme.md`, regras de negócio documentadas, banco provisionado no Supabase (uso de plataforma gerenciada validado com o professor, dispensando container Docker dedicado para o banco).

2. **Desenvolvimento do Projeto** (`src/`, `Projeto.md`, `GuiaPadroesDesenvolvimento.md`): backend C# ASP.NET Core com estrutura Controllers/Services/Repositories/Models, endpoints REST documentados em Swagger (`GET /recommendations`, `GET /shows`), autenticação via Supabase Auth, integração com Nominatim (OpenStreetMap) para geolocalização, telas React Native com padrão MVVM, testes unitários em xUnit (TDD), e vídeo demonstrativo.

3. **Planejamento de Testes** (`Projeto.md`, seções de testes): testes funcionais (RFs), testes de RNFs, roteiro de usabilidade SUS com 5 usuários externos, planejamento de testes de APIs externas (Auth + Geocoding), planejamento de testes de integração com VHS e testes de carga para o endpoint de recomendações.

4. **Gestão de Projetos Evolutiva** (este documento): retrospectiva da Sprint 3 e planejamento da Sprint 4, com rastreamento das ações de melhoria A1–A7 e suas evoluções.

---

### 4.2 Qualidade do Processo

#### O que funcionou bem

| # | Ponto | Acao vinculada | Status |
|---|-------|----------------|--------|
| P1 | Plano registrado no GitLab desde o inicio — 48 issues criadas com label, milestone e estimativa antes da daily; board passou a ser fonte de verdade do progresso, eliminando discrepancia entre doc e GitLab | A4 | Consolidada |
| P2 | Granularidade de tasks adequada — distribuicao 17 P, 23 M e 8 G mantida; nenhuma task G excedeu 2h reais na execucao; ausencia de tasks P (critica da S1) completamente revertida | A3 | Consolidada |
| P3 | TDD aplicado de ponta a ponta — issues de testes (T16, T18, T20, T22) precederam ou andaram em paralelo com as respectivas implementacoes; testes da camada `Services` com cobertura documentada | A6 | Consolidada |
| P4 | Reuniao de meio-de-sprint realizada — checkpoint de 30 min (T44) cumprido; revisao coletiva evitou retrabalho em diagramas e estrutura de testes observado na Sprint 2 | A5 | Consolidada |

#### Dificuldades Encontradas

| # | Dificuldade | Raiz-causa | Acao para S4 |
|---|-------------|------------|--------------|
| D1 | Distribuicao de carga revisora desigual — dois integrantes concentraram mais de 60% das aprovacoes de MR; criterio de limite nao foi verificado durante a sprint, apenas ao final | Ausencia de regra automatica no GitLab que bloqueie aprovacao apos limite atingido | B2 — verificacao da distribuicao no meio-de-sprint incluida na reuniao de checkpoint (T41) |
| D2 | Separacao processo x produto ainda informal na discussao da retrospectiva — introducao das subsecos 4.2 e 4.3 resolve o documento, mas a distincao precisa ser internalizada durante as conversas do time | Habito de misturar reflexoes de rituais com reflexoes de escolhas tecnicas nas discussoes informais | Manter as subsecos explicitamente nas proximas retrospectivas e usar as tabelas como roteiro da reuniao |

---

### 4.3 Qualidade do Produto

#### O que funcionou bem

| # | Ponto | Evidencia |
|---|-------|-----------|
| P1 | Banco de dados funcional e provisionado — scripts SQL validados com INSERTs em todas as tabelas; integridade referencial verificada; dicionario de dados rastreavel ao modelo logico da Sprint 2 | `01_create_database.sql`, `02_initial_data.sql`, `03_rollback.sql` em `src/database/` |
| P2 | Backend com contrato de API documentado — endpoints `GET /recommendations` e `GET /shows` com contratos JSON explicitos, documentacao Swagger funcional e separacao Controller/Service/Repository respeitada | `src/shared/api-contracts/api-contracts.json`, Swagger em `http://localhost:500x/swagger` |
| P3 | Planejamento de testes abrangente — cobre RFs, RNFs, usabilidade (SUS com perfis definidos), APIs externas e integracao com VHS; cenarios positivos e negativos com pre-condicoes e pos-condicoes documentados | `Projeto.md` secoes 9.1 a 9.5 |

#### Dificuldades Encontradas

| # | Dificuldade | Raiz-causa | Acao para S4 |
|---|-------------|------------|--------------|
| D1 | Tracking Service e Recommendation Service (Motor 1) entregues como esqueletos sem controllers implementados — integracao ponta a ponta do fluxo de recomendacao nao foi validada em runtime na Sprint 3 | Priorizacao do inference-service (Motor 2) e do banco de dados consumiu a capacidade disponivel | Tasks de implementacao dos controllers desses servicos priorizadas no inicio da Sprint 4 |
| D2 | Frontend mobile com dados ainda parcialmente mockados — integracao real com o API Gateway nao foi concluida para todas as telas | Atraso na finalizacao dos endpoints do backend atrasou a integracao no mobile | Integracao frontend-backend como criterio de aceite dos MRs de feature na Sprint 4 |
| D3 | Code freeze nao cumprido (A1 nao atendida) — merge em `develop` ocorreu no dia da entrega, sem margem para revisao final | Concentracao de entregas na ultima semana da sprint | B5 — MR para `main` com deadline dois dias uteis antes do code freeze (T5) |

---

### 4.4 Rastreamento das Ações de Melhoria (A1–A7)

| Ação | Meta | Status | Evidência / Observação |
|------|------|--------|------------------------|
| **A1** Code freeze 24h antes | Merge em `develop` ≥ 24h antes do fechamento | Não cumprida | Issue T47 fechada com checklist validado no dia da entrega |
| **A2** ≥ 70% commits adequados | 70% no padrão Conventional Commits + `#N` | Parcial | ~58% estimado; hook instalado, mas contornável via web UI e `--no-verify` |
| **A3** Tasks granulares | Nenhuma task G excedendo 2h reais | Cumprida | 17 P, 23 M, 8 G; nenhuma G extrapolou o teto |
| **A4** Plano no GitLab | 48 issues no board | Cumprida | Board criado antes da daily; board foi fonte de verdade durante a sprint |
| **A5** Revisão de meio-de-sprint | Reunião de 30 min na metade da sprint | Cumprida | Checkpoint realizado; evitou retrabalho em diagramas e estrutura de testes |
| **A6** TDD desde o início | Issues de teste antes das issues de implementação | Cumprida | T16, T18, T20, T22 precederam T17, T19, T21, T23 |
| **A7** Carga revisora distribuída | Nenhum revisor com >4 ou <2 MRs aprovados | Parcial | Distribuição verificada apenas ao final |

**Evolução geral:** 4 de 7 ações consolidadas, 2 parcialmente cumpridas (A2 e A7), 1 pendente. As ações pendentes têm raiz técnica identificada e ações concretas definidas para a Sprint 4.

---

### 4.5 Resposta ao Feedback da Sprint 2

| Ponto do feedback S2 | Status na S3 | Evidência |
|----------------------|--------------|-----------|
| Mistura de reflexão de processo e de produto | **Resolvido** | Seções 4.2 (processo) e 4.3 (produto) separadas explicitamente |
| Números de MRs subestimados no documento (S2: doc dizia 11, repo tinha 21) | **Resolvido** | Métricas desta retrospectiva extraídas diretamente do board GitLab (T46) |
| Trazer status das ações (feito / feito parcialmente / não feito) | **Resolvido** | Tabela 4.4 com status e evidência para cada ação A1–A7 |
| Exemplos ponta a ponta do ciclo de feature em `GestaoProjetoConfiguracao.md` | **Em progresso** | Exemplo parcial adicionado; ciclo completo será concluído na Sprint 4 |
| Quantidade de tasks abaixo do esperado (S2: 36 tasks; mínimo era 48) | **Resolvido** | Sprint 3 planejada com 48 tasks, atingindo o mínimo aceitável (meta de referência de 56 = 7 alunos × 8 dias úteis); Sprint 4 já planejada com as 56 tasks |
| Figuras e tabelas sem numeração/legenda consistentes | **Resolvido** | Numeração aplicada às tabelas e figuras inseridas nesta sprint |
| Links internos do sumário sem validação | **Resolvido** | Âncoras revisadas antes do merge final |

---

## 5. Planejamento da Sprint 4

### 5.1 Visão Geral e Estimativas

> Escala de estimativa t-shirt: **P** até 30 min · **M** 30–60 min · **G** 60–120 min

A Sprint 4 contém **4 artefatos avaliativos** — Desenvolvimento do Projeto (3 pts), Evolução do Banco de Dados (2 pts), Execução de Testes (3 pts) e Gestão de Projetos Evolutiva (2 pts) — distribuídos em **56 tasks**. A distribuição mantém a granularidade consolidada na Sprint 3 (A3), com presença equilibrada de P, M e G.

| Tamanho | Quantidade | % do plano |
|---------|------------|------------|
| **P** (≤ 30 min) | 19 | 34% |
| **M** (30–60 min) | 29 | 52% |
| **G** (60–120 min) | 8 | 14% |
| **Total** | **56** | 100% |

A carga total estimada situa-se entre 49h e 84h de trabalho efetivo (somando pisos e tetos das faixas), distribuída entre os 7 integrantes ao longo das 2 semanas da sprint.

### 5.2 Mapeamento "Ação de Melhoria → Task da Sprint 4"

| Ação | Tasks que materializam a ação |
|------|-------------------------------|
| **B1** Commits cobrados no review de MR | T2 (template de MR atualizado com checklist de Conventional Commits + `#N`) |
| **B2** Distribuição de revisores verificada no meio-de-sprint | T41 (checkpoint inclui leitura da planilha de MRs revisados) |
| **B3** Cobertura de testes ampliada para controllers e repositories | T3, T6, T14, T18 (cada feature inclui subtask de teste na camada correspondente) |
| **B4** Ciclo ponta a ponta em `GestaoProjetoConfiguracao.md` | T54 (task prioritária, não adiável) |
| **B5** MR para a `main` antes do code freeze | T5 (implantação com deadline dois dias úteis antes do code freeze) |
| *(A1 mantida)* Code freeze 24h antes | T43, T56 |
| *(A5 mantida)* Revisão de meio-de-sprint | T40, T41 |
| *(A6 mantida)* TDD | T3, T6, T14, T18 precedem T4, T7, T8 e demais features |

### 5.3 Tasks por Artefato

#### Artefato 1 — Desenvolvimento do Projeto (3 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 1 | Abrir as 56 issues da Sprint 4 no board do GitLab com label, milestone, estimativa e DoR | M | Alta | Henrique |
| 2 | Atualizar o template de MR com checklist de Conventional Commits + `#N` e cobrar no review (B1) | P | Alta | Henrique |
| 3 | Escrever testes unitários (xUnit) da camada Services do `recommendation-service` (Motor 1) — TDD (A6/B3) | M | Alta | Vinícius |
| 4 | Implementar Controllers e Services do `recommendation-service` (Motor 1) consumindo o `inference-service` (Motor 2) via HTTP | G | Alta | Vinícius |
| 5 | Implantar os serviços no servidor Inteli (Docker) — deadline 2 dias úteis antes do code freeze (B5) | M | Crítica | Yudi |
| 6 | Escrever testes unitários do `tracking-service` (gravação de eventos no MongoDB) — TDD (A6/B3) | P | Alta | Yudi |
| 7 | Implementar Controllers do `tracking-service` (POST de eventos de interação) | M | Alta | Yudi |
| 8 | Incrementar o modelo de classificação de recomendação (ajuste de K, normalização e fallback) e documentar ganhos | G | Alta | Vinícius |
| 9 | Atualizar as métricas do modelo (Precision@K, Recall@K, Coverage) e versionar em `src/models/` | M | Alta | Vinícius |
| 10 | Modelar o diagrama de implantação (UML) com a distribuição de componentes na infraestrutura | M | Alta | Giacomo |
| 11 | Documentar o diagrama de implantação e as justificativas na §6 do `Projeto.md` | M | Alta | Giacomo |
| 12 | Concluir a integração real frontend–backend (remover mocks das telas Home, Busca e Detalhes) | G | Alta | Ana |
| 13 | Integrar a tela de recomendações ao endpoint real `GET /recommendations` via API Gateway | M | Alta | Ana |
| 14 | Escrever testes unitários dos services do frontend (camada de integração) — TDD (B3) | P | Alta | Rui |
| 15 | Validar e atualizar o Swagger de todos os serviços (incl. `inference-service`) e linkar no `Projeto.md` | M | Alta | Anny |
| 16 | Gravar o vídeo demonstrativo (tela dividida: aplicação + console VSCode) e linkar no `Projeto.md` | M | Alta | Henrique |
| 17 | Escrever a análise de impactos éticos correlacionando o projeto ao framework IA4People | M | Alta | Rui |
| 18 | Escrever testes unitários adicionais dos Controllers de recomendação — TDD (B3) | P | Alta | Vinícius |

#### Artefato 2 — Evolução do Banco de Dados (2 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 19 | Criar índices otimizados (FKs, datas e colunas de filtro) no `01_create_database.sql` | M | Alta | Anny |
| 20 | Documentar `EXPLAIN ANALYZE` das principais consultas (antes/depois dos índices) | M | Alta | Anny |
| 21 | Executar e documentar teste de carga no banco (alto volume de leitura/escrita) | G | Alta | Yudi |
| 22 | Atualizar o dicionário de dados (novos índices e ajustes estruturais) | P | Média | Rui |
| 23 | Atualizar o `02_initial_data.sql` refletindo as mudanças de estrutura | P | Média | Anny |
| 24 | Documentar o tratamento de rastreabilidade das transações no banco | M | Alta | Rui |
| 25 | Atualizar o `readme.md` do banco com todas as evoluções e instruções | M | Alta | Rui |
| 26 | Atualizar o `03_rollback.sql` refletindo índices e mudanças estruturais | P | Média | Anny |
| 27 | Validar os scripts atualizados aplicando-os em um ambiente Supabase limpo | P | Alta | Yudi |
| 28 | Documentar as otimizações de consulta (ajuste de queries usando índices) | M | Alta | Anny |

#### Artefato 3 — Execução de Testes (3 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 29 | Atualizar o planejamento de testes com base no feedback da Sprint 3 | M | Alta | Rui |
| 30 | Implementar e executar testes automatizados de integração com APIs externas (Supabase Auth, Geocoding) usando o módulo VHS | G | Alta | Giacomo |
| 31 | Implementar testes automatizados de regras de negócio (cenários +/− das constraints/CHECKs) | M | Alta | Anny |
| 32 | Executar os testes funcionais dos RFs e registrar evidências/logs | M | Alta | Rui |
| 33 | Implementar e executar testes automatizados de regras de negócio do fluxo de recomendação | M | Alta | Vinícius |
| 34 | Executar os testes de RNFs (desempenho do endpoint de recomendação, segurança JWT) e registrar resultados | G | Alta | Vinícius |
| 35 | Conduzir as sessões de teste de usabilidade SUS com 5 usuários externos | M | Alta | Ana |
| 36 | Consolidar os resultados de usabilidade (SUS score, taxa de conclusão, melhorias identificadas) | M | Alta | Ana |
| 37 | Implementar testes de integração interna (microserviços ↔ banco) com Testcontainers | G | Alta | Giacomo |
| 38 | Documentar a discussão de abrangência dos testes executados | P | Média | Rui |
| 39 | Padronizar os scripts de teste conforme a estrutura de codificação | P | Média | Giacomo |
| 40 | Conduzir a reunião de revisão técnica de meio-de-sprint (A5) | P | Alta | Henrique |
| 41 | Verificar a distribuição da carga de revisores no checkpoint de meio-de-sprint (B2/A5) | P | Alta | Henrique |
| 42 | Coletar os logs de execução bem-sucedida de cada tipo de teste e anexar ao `Projeto.md` | P | Alta | Anny |
| 43 | Criar a issue de code freeze no GitLab com checklist de validação pré-entrega (A1) | P | Alta | Henrique |
| 44 | Consolidar os resultados nas seções 9.x (Resultados) do `Projeto.md` | M | Alta | Rui |

#### Artefato 4 — Gestão de Projetos Evolutiva (2 pts)

| # | Task | Tamanho | Prioridade | Responsável sugerido |
|---|------|---------|------------|---------------------|
| 45 | Atribuir responsáveis fixos de review por artefato, balanceando a carga (A7) | P | Alta | Henrique |
| 46 | Atualizar o `GestaoProjeto.md` com métricas de aderência ao plano da Sprint 4 (board GitLab) | M | Alta | Henrique |
| 47 | Redigir a análise de pontos fortes e fracos da Sprint 4 (processo × produto) | M | Alta | Henrique |
| 48 | Redigir o balanço das ações de melhoria B1–B5 (status e evidências) | M | Alta | Henrique |
| 49 | Redigir a resposta ao feedback da Sprint 3 | P | Alta | Henrique |
| 50 | Levantar as tasks da Sprint 5 por artefato com estimativa t-shirt | G | Alta | Henrique |
| 51 | Priorizar e sequenciar as tasks da Sprint 5 (caminho crítico) | M | Alta | Henrique |
| 52 | Criar as issues da Sprint 5 no board do GitLab | M | Alta | Henrique |
| 53 | Atualizar o atendimento aos critérios do Escritório de Projetos | P | Alta | Anny |
| 54 | Registrar o ciclo ponta a ponta de uma feature em `GestaoProjetoConfiguracao.md` (B4) | M | Alta | Giacomo |
| 55 | Revisar a numeração de figuras/tabelas e as âncoras do sumário de todos os documentos | P | Média | Rui |
| 56 | Fechar a retrospectiva da Sprint 4 após o code freeze da `develop` (A1) e validar a entrega | P | Alta | Henrique |

### 5.4 Sequenciamento Lógico e Caminho Crítico

A ordem de execução respeita as dependências técnicas. O caminho crítico (linha vermelha) precisa estar pronto antes do code freeze de 24h:

```
[ Dias 1–2 ]  Plano no GitLab (T1) ──► Template de MR/commit (T2)
                                                 │
[ Dias 2–4 ]  Testes Services/Tracking (T3,T6,T14,T18) ──► Implementações (T4,T7,T8) ◄── TDD (A6/B3)
                                                 │
[ Dias 3–5 ]  Evolução do BD: índices (T19) ──► EXPLAIN/otimização (T20,T28) ──► teste de carga (T21)
                                                 │
[ Dias 4–6 ]  Integração frontend–backend (T12,T13) ──► Swagger (T15) ──► Implantação Inteli (T5) ◄── CRÍTICO (B5)
                                                 │
[ Dia 6 ]     Revisão técnica de meio-de-sprint (T40) + distribuição de revisores (T41) ◄── A5/B2
                                                 │
[ Dias 7–10 ] Execução de testes (T29–T39,T42,T44) ──► Diagrama de implantação (T10,T11) + Ética IA4People (T17) + Vídeo (T16)
                                                 │
[ Dias 10–11 ] Planejamento da Sprint 5 (T50,T51,T52) + EP/config/ciclo ponta a ponta (T53,T54,T55)
                                                 │
[ Dia 12 ]    Code freeze (T43) + Retrospectiva (T56) ◄── ação A1
                                                 │
[ Dia 13 ]    Entrega
```

A implantação no servidor Inteli (T5) e a integração ponta a ponta do fluxo de recomendação (T4, T7) são os itens de maior risco, por dependerem da finalização do Motor 1; por isso são puxadas para a primeira metade da sprint. As tasks de teste (T3, T6, T14, T18) precedem as implementações correspondentes para garantir o TDD (ação A6).

---

## 6. Avaliação da Sprint 4

> **Janela da Sprint 4:** 01/06 (merge `develop → main` de fechamento da Sprint 3) a 12/06. As métricas desta retrospectiva foram extraídas diretamente do histórico do GitLab: **90 commits** (sem merges), autoria distribuída entre os 7 integrantes.

### 6.1 Entregas Realizadas

A Sprint 4 envolveu quatro artefatos avaliativos, todos concluídos e mesclados em `develop` antes do fechamento:

1. **Desenvolvimento do Projeto** (`src/`, `Projeto.md`, `GuiaPadroesDesenvolvimento.md`): o destaque foi a **conclusão do fluxo de recomendação ponta a ponta**, pendência herdada da Sprint 3. O `recommendation-service` (Motor 1) ganhou Controllers e Services completos consumindo o `inference-service` (Motor 2) via HTTP (#227); o `tracking-service` foi implementado com JWT e pseudonimização, gravando eventos comportamentais no MongoDB (#222, #225); o `training-pipeline` passou a ponderar interações por tipo de evento e a aplicar re-ranking geográfico (#225). O frontend mobile foi **integrado de fato ao backend real** — Home, Busca e Detalhes consumindo o `catalog-service` (#234), recomendações reais via API Gateway (#264), autenticação real com Supabase Auth por e-mail/senha, JWT, refresh token e sessão persistida no app (#232, #233, #254). O backend também deixou endpoints de OAuth Google preparados, mas o fluxo social não foi homologado como entrega funcional da Sprint 4. Foram entregues ainda o diagrama de implantação UML (#253), a análise de impactos éticos IA4People + LGPD (#245), a curadoria de espetáculos com dados reais e imagens (#249, #261, #266) e o serviço de venues próximos via Nominatim (#229).

2. **Evolução do Banco de Dados** (`src/database/`, `src/backend/database-api/`): criação de índices otimizados no modelo relacional e correções no dicionário de dados (#238), além de índices no MongoDB para a coleção de interações com tratamento de falha resiliente no startup (#221) e salvamento do modelo treinado na base não relacional (#262).

3. **Execução de Testes** (`Projeto.md`, `src/**/Tests`): testes funcionais e de RNFs documentados com evidências (#240); testes de usabilidade e SUS executados com usuários externos, com resultados e melhorias consolidadas (#250, #241); testes automatizados de integração com Testcontainers no `tracking-service` (#256) e no serviço de recomendação (#257); testes de integração de geocoding por aproximação (#258); testes de roteamento do API Gateway com stub (#230); e testes de integração do pipeline de treino.

4. **Gestão de Projetos Evolutiva** (este documento): atualização do diagrama de componentes e classes (#255), retrospectiva da Sprint 4, planejamento da Sprint 5 e rastreamento das ações de melhoria B1–B5.

> **Atenção ao critério crítico:** a stack foi **dockerizada** (#246, #231, #265) com `docker-compose` cobrindo os serviços, o MongoDB e o seed de recomendações. A dockerização, porém, só foi concluída no último dia da sprint (12/06), o que reduziu a margem de validação no servidor Inteli — ponto tratado nas ações C1 e C4 para a Sprint 5.

### 6.2 Qualidade do Processo

#### O que funcionou bem

| # | Ponto | Ação vinculada | Status |
|---|-------|----------------|--------|
| P1 | **Padrão de commits consolidado** — 82% dos 90 commits referenciaram `#N` da issue e ≈98% seguiram Conventional Commits, ante ≈58% adequados na Sprint 3; o template de MR com checklist passou a ser cobrado no review | B1 / A2 | Consolidada |
| P2 | **Cobertura de testes ampliada para integração** — além dos Services, foram adicionados testes de integração com Testcontainers (tracking #256, recomendação #257) e de APIs externas (geocoding #258), cumprindo a meta de levar o teste à camada de integração | B3 / A6 | Consolidada |
| P3 | **TDD mantido** — issues de teste precederam ou acompanharam as implementações dos serviços (ex.: testes de roteamento do gateway #230 antes da consolidação das rotas) | A6 | Consolidada |
| P4 | **Resposta proativa ao feedback da Sprint 3** — o template de MR foi atualizado já na primeira semana (B1) e a cobertura de testes foi levada à camada de integração (B3) sem aguardar nova cobrança | B1 / B3 | Consolidada |

#### Dificuldades Encontradas

| # | Dificuldade | Raiz-causa | Ação para S5 |
|---|-------------|------------|--------------|
| D1 | **Concentração de trabalho no fim da sprint** — 30 dos 90 commits (33%) ocorreram em 11/06 e 12/06; a dockerização (#246) e a correção da ordem de build do `docker-compose` (#265) entraram no último dia, sem margem para validar o deploy no servidor Inteli | Tarefas de infraestrutura (Docker/deploy) tratadas como etapa final, e não contínua | C1 — code freeze real com deadline e C4 — deploy validado no servidor Inteli já no meio da sprint |
| D2 | **Distribuição de autoria desigual** — Vinícius (4) e Giacomo (5) concentraram poucos commits, enquanto Henrique (45, somando suas identidades de Git) puxou grande parte da integração mobile e do Motor 1 | Identidades de Git não normalizadas dificultaram o acompanhamento e a frente mobile recaiu sobre poucos integrantes | C2 — balanceamento de frentes na planning e normalização de `user.name`/`user.email` no `.gitconfig` |
| D3 | **Regressão na operacionalização do plano no GitLab Board** — das 56 tasks planejadas, apenas 13 entraram no board até o deadline acordado (31/05 23h59 BRT); 50 issues foram criadas em 01/06 entre 00h16 e 00h17 (bulk de last-minute, ≈17 min após o deadline), 30 às 20h32 do primeiro dia da sprint e 5 entre 02–03/06 com a sprint já em curso. A ação A4, declarada consolidada na S3, regrediu na S4: o plano viveu no documento, não no board | Tratamento do board como reflexo do documento, e não como fonte de verdade; ausência de uma checagem explícita na daily de fechamento da S3 garantindo o plano da S4 já abertas | C7 — verificação obrigatória, na daily de fechamento, de que todas as issues da próxima sprint estão no board antes do deadline |

### 6.3 Qualidade do Produto

#### O que funcionou bem

| # | Ponto | Evidência |
|---|-------|-----------|
| P1 | **Fluxo de recomendação funcional ponta a ponta** — Motor 1 implementado e integrado ao Motor 2, com re-ranking geográfico e ponderação comportamental; resolve a D1 de produto da Sprint 3 | `recommendation-service` (#227), `training-pipeline` (#225) |
| P2 | **Frontend consumindo dados reais** — mocks removidos das telas Home, Busca, Detalhes e Recomendações; autenticação real com Supabase Auth por e-mail/senha, JWT, refresh token e sessão persistida; endpoints OAuth Google preparados no backend, sem homologação mobile na Sprint 4 | #234, #264, #232, #233, #254 |
| P3 | **Ambiente dockerizado e reprodutível** — `docker-compose` sobe a stack completa (microserviços + MongoDB + seed), com URLs internas entre containers resolvidas | #246, #231, #265 |
| P4 | **Validação com usuários reais** — testes de usabilidade e SUS executados com usuários externos, gerando backlog de melhorias rastreável | #250, #241 |

#### Dificuldades Encontradas

| # | Dificuldade | Raiz-causa | Ação para S5 |
|---|-------------|------------|--------------|
| D1 | **Validação do deploy no servidor Inteli ficou para o fim** — a stack foi dockerizada localmente, mas a homologação no servidor não teve tempo de maturação | Dockerização concluída em 12/06 | C4 — deploy contínuo e checklist de homologação no servidor desde o meio da sprint |
| D2 | **Ajustes finos de curadoria e busca mobile na reta final** — filtros e busca da curadoria precisaram de correção no último dia (#266) | Integração da curadoria real dependeu da finalização do catálogo | Critério de aceite de MR de feature incluindo teste manual de busca/filtro na S5 |

### 6.4 Rastreamento das Ações de Melhoria (B1–B5)

| Ação | Meta | Status | Evidência / Observação |
|------|------|--------|------------------------|
| **B1** Commits cobrados no review | ≥ 70% no padrão Conventional Commits + `#N` | **Cumprida** | 82% com `#N` e ≈98% com tipo Conventional; template de MR com checklist em uso |
| **B2** Distribuição de revisores verificada no meio-de-sprint | Carga de review equilibrada | Parcial | Checkpoint realizado, mas a distribuição de **autoria** (não só de review) seguiu desigual — vira C2 |
| **B3** Cobertura ampliada para controllers/repositories | Testes além dos Services | **Cumprida** | Testes de integração com Testcontainers e APIs externas (#256, #257, #258) |
| **B4** Ciclo ponta a ponta em `GestaoProjetoConfiguracao.md` | Exemplo completo documentado | **Não cumprida** | Não há commit referenciando a inclusão do ciclo; reescrita como C5 |
| **B5** MR para `main` antes do code freeze | Promoção 2 dias úteis antes | **Não cumprida** | Merge para `main`  no último dia — vira C1 |

**Evolução geral:** 2 de 5 ações consolidadas (B1, B3), 1 parcial (B2) e 2 não cumpridas (B4, B5). As ações pendentes têm raiz identificada e foram convertidas em ações concretas para a Sprint 5 (C1, C2, C5).

### 6.5 Ações de Melhoria para a Sprint 5

Cada ação abaixo é amarrada a uma task concreta da Sprint 5 — o vínculo está explícito na [seção 7.2](#72-mapeamento-ação-de-melhoria--task-da-sprint-5).

| # | Ação de melhoria | Origem | Como será concretizada |
|---|------------------|--------|------------------------|
| C1 | **Code freeze real + promoção para `main`** | D1/D2 do processo; B5 não cumprida | Congelar `develop` 2 dias úteis antes da entrega, promover `develop → main` e gerar *tag* `v1.0.0` como item de DoD da sprint |
| C2 | **Balancear frentes de desenvolvimento e normalizar identidades de Git** | D2 do processo; B2 parcial | Distribuir as features por integrante na planning evitando sobrecarga; padronizar `user.name`/`user.email` para que a métrica de autoria seja fiel |
| C3 | **Elevar commits adequados para ≥ 95%** | B1 cumprida, mas 16 commits ainda sem `#N` | Reforçar o hook de pre-commit e bloquear no review MR com commit fora do padrão |
| C4 | **Deploy validado no servidor Inteli desde o meio da sprint** | D1 de produto; critério crítico (demérito de 5,0) | Subir a stack dockerizada no servidor Inteli até a reunião de meio-de-sprint, com checklist de homologação; explorar nuvem comercial como diferencial |
| C5 | **Concluir o ciclo ponta a ponta de feature em `GestaoProjetoConfiguracao.md`** | B4 não cumprida (arrasta-se da S2) | Task prioritária e não adiável, com exemplo real de issue → branch → commits → MR → release |
| C6 | **Documentar a cobertura de testes dos Services com número** | Esperado da entrega final (cobertura significativa) | Gerar relatório de cobertura (coverlet) e registrar o percentual por serviço no `Projeto.md` |
| C7 | **Plano da Sprint 5 operacionalizado no board do GitLab antes do deadline** | D3 do processo; regressão de A4 cobrada no feedback da S3 | Abertura das 56 issues da Sprint 5 (com label, milestone, estimativa, DoR) concluída até a daily de fechamento da Sprint 4; checagem explícita na daily como item de DoD da retrospectiva |

### 6.6 Resposta ao Feedback da Sprint 3

| Ponto do feedback S3 | Status na S4 | Evidência |
|----------------------|--------------|-----------|
| Serviços de tracking e recomendação entregues como esqueletos (D1 produto S3) | **Resolvido** | Controllers e Services do Motor 1 e do tracking-service implementados (#227, #222, #225) |
| Frontend com dados mockados (D2 produto S3) | **Resolvido** | Telas Home, Busca, Detalhes e Recomendações integradas ao backend real (#234, #264) |
| Code freeze não cumprido (D3 produto S3 / A1) | **Não resolvido** | Trabalho ainda concentrado nos dois últimos dias — reescrito como C1 |
| Cobertura de testes restrita aos Services | **Resolvido** | Testes de integração com Testcontainers e APIs externas adicionados (#256, #257, #258) |
| Métricas extraídas do board, não do documento | **Mantido** | Métricas desta retrospectiva extraídas do histórico do GitLab (90 commits, 19 MRs) |
| Numeração de figuras/tabelas e âncoras do sumário | **Mantido** | Sumário e tabelas desta seção numerados e com âncoras revisadas |
| Plano da próxima sprint operacionalizado no board do GitLab antes do deadline (regressão de A4 cobrada explicitamente) | **Não resolvido** | Apenas 13 de 56 tasks da S4 estavam no board até 31/05 23h59; as outras 43 entraram após o deadline (ver D3 do processo) — endereçado em C7 para a S5 |

---

## 7. Planejamento da Sprint 5

### 7.1 Visão Geral e Estimativas

> Escala de estimativa t-shirt: **P** até 30 min · **M** 30–60 min · **G** 60–120 min

A Sprint 5 é a **sprint final do projeto** e contém **4 artefatos avaliativos** — Desenvolvimento do Projeto (finalização), Execução de Testes (rodada final), Gestão de Projetos Evolutiva (retrospectiva + evolução de métricas + post-mortem) e Versão Final do Projeto (documentação, repositório, README, manual de implantação e apresentação) — distribuídos em **56 tasks**. A distribuição mantém a granularidade consolidada desde a Sprint 3 (ação A3), com presença equilibrada de P, M e G.

| Tamanho | Quantidade | % do plano |
|---------|------------|------------|
| **P** (≤ 30 min) | 20 | 36% |
| **M** (30–60 min) | 28 | 50% |
| **G** (60–120 min) | 8 | 14% |
| **Total** | **56** | 100% |

A carga total estimada situa-se entre 50h e 84h de trabalho efetivo (somando pisos e tetos das faixas), distribuída entre os 7 integrantes ao longo das 2 semanas da sprint.

> **Critério crítico (demérito de 5,0):** o ambiente deve estar funcionando, **dockerizado, no servidor Inteli**. As tasks T5, T9 e T10 endereçam esse critério já na primeira metade da sprint (ação C4). Implantar em nuvem comercial é o diferencial perseguido em T11.

### 7.2 Mapeamento "Ação de Melhoria → Task da Sprint 5"

| Ação | Tasks que materializam a ação |
|------|-------------------------------|
| **C1** Code freeze real + promoção para `main` | T49 (code freeze), T50 (MR `develop → main` + *tag* `v1.0.0`), T56 (fechamento da retrospectiva após o freeze) |
| **C2** Balancear frentes e normalizar identidades de Git | T1 (distribuição das features na planning), T2 (padronização de `user.name`/`user.email`) |
| **C3** ≥ 95% commits adequados | T2 (reforço do hook) e cobrança no review de cada MR |
| **C4** Deploy no servidor Inteli desde o meio da sprint | T5, T9, T10 (deploy + homologação), T11 (nuvem comercial como diferencial) |
| **C5** Ciclo ponta a ponta em `GestaoProjetoConfiguracao.md` | T53 (task prioritária, não adiável) |
| **C6** Cobertura de testes documentada | T20, T21 (relatório de cobertura por serviço) |
| **C7** Plano no board antes do deadline | T1 concluída até a daily de fechamento da S4; T49/T56 incluem checagem explícita do board como item de DoD |
| *(A5 mantida)* Revisão de meio-de-sprint | T41, T42 |
| *(A6 mantida)* TDD | T15–T19 precedem ou acompanham os ajustes finais de features |

### 7.3 Tasks por Artefato

#### Artefato 1 — Desenvolvimento do Projeto / Finalização (peso alto)

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 1 | Abrir as 56 issues da Sprint 5 no board do GitLab com label, milestone, estimativa e DoR, distribuindo as features entre os integrantes (C2) | M | Alta |
| 2 | Padronizar `user.name`/`user.email` no `.gitconfig` de todos e reforçar o hook de pre-commit para `#N` obrigatório (C2/C3) | P | Alta |
| 3 | Levantar as features pendentes e o backlog de melhorias da usabilidade (S4) e priorizar o que entra na versão final | M | Alta |
| 4 | Finalizar as features remanescentes do fluxo de recomendação (ajustes de fallback e cold start) | G | Alta |
| 5 | Implantar a stack dockerizada no servidor Inteli e validar a stack completa em runtime (C4) | G | **Crítica** |
| 6 | Concluir os ajustes de curadoria, busca e filtros do catálogo mobile com base no feedback de usabilidade | M | Alta |
| 7 | Refinar a tela de recomendações e o registro de eventos comportamentais (tracking) ponta a ponta | M | Alta |
| 8 | Documentar a arquitetura final e a estrutura de diretórios com diagrama atualizado no `Projeto.md` | M | Alta |
| 9 | Validar o `docker-compose` no servidor Inteli (URLs internas, variáveis de ambiente, seed) com checklist de homologação (C4) | M | **Crítica** |
| 10 | Documentar o manual de implantação `manual_deploy.md` para uso do parceiro (pré-requisitos, build, deploy, variáveis) | M | Alta |
| 11 | *(Diferencial)* Implantar a solução em nuvem comercial e documentar o procedimento | G | Média |
| 12 | Consolidar os padrões de codificação e de projeto (1 criacional + 1 comportamental) no `GuiaPadroesDesenvolvimento.md` | M | Alta |
| 13 | Garantir contratos de API em JSON atualizados para todos os endpoints (entrada/saída) | M | Alta |
| 14 | Validar e publicar o Swagger funcional de todos os serviços e linkar no `Projeto.md` | M | Alta |

#### Artefato 2 — Execução de Testes / Rodada Final (peso alto)

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 15 | Atualizar o planejamento de testes com base no feedback da Sprint 4 | M | Alta |
| 16 | Escrever/ampliar testes unitários dos Services dos serviços finalizados — TDD (A6) | M | Alta |
| 17 | Implementar/atualizar testes automatizados de integração com APIs externas (Supabase Auth, Geocoding) | G | Alta |
| 18 | Implementar testes automatizados de regras de negócio (cenários positivos e negativos) do fluxo de recomendação | M | Alta |
| 19 | Executar os testes funcionais dos RFs e registrar evidências/logs de execução bem-sucedida | M | Alta |
| 20 | Gerar relatório de cobertura (coverlet) por serviço e registrar o percentual no `Projeto.md` (C6) | M | Alta |
| 21 | Documentar a discussão de abrangência dos testes e a justificativa de ferramentas/bibliotecas | P | Alta |
| 22 | Executar os testes de RNFs finais (desempenho do endpoint de recomendação, segurança JWT) e registrar resultados | G | Alta |
| 23 | Conduzir a rodada final de testes de usabilidade, consolidando resultados, melhorias e melhorias para evoluções futuras | M | Alta |
| 24 | Padronizar os scripts de teste conforme a estrutura de codificação e anexar logs de execução | P | Média |
| 25 | Documentar os casos de teste detalhados (pré-condição, cenário, pós-condição) atualizados | M | Alta |
| 26 | Executar os testes de regressão do fluxo principal (login → busca → detalhes → recomendação) | M | Alta |

#### Artefato 3 — Versão Final do Projeto

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 27 | Revisar todos os feedbacks recebidos nas Sprints 1–4 e montar checklist de incorporação | M | Alta |
| 28 | Incorporar os feedbacks pendentes na documentação (especificações, diagramas, implementação) | G | Alta |
| 29 | Escrever o `README.md` na raiz: visão geral, instalação, execução, contribuições e licença | M | Alta |
| 30 | Organizar o repositório conforme o Escritório de Projetos (src, docs, tests, assets) | M | Alta |
| 31 | Atualizar o `Projeto.md` consolidando arquitetura, features, testes e evidências finais | G | Alta |
| 32 | Revisar a documentação de arquitetura (`ArquiteturaRecomendacao.md`) e de implementação (`ImplementacaoRecomendacao.md`) | M | Alta |
| 33 | Atualizar o `Index.md` e validar todos os links internos e âncoras dos documentos | P | Média |
| 34 | Definir a técnica de apresentação (pitch / pirâmide / jornada do herói) e informar no Slack na 1ª semana | P | Alta |
| 35 | Estruturar o roteiro da apresentação final segundo a técnica escolhida | M | Alta |
| 36 | Produzir os slides da apresentação final | G | Alta |
| 37 | Gravar o vídeo demonstrativo final (tela dividida: aplicação + console VSCode) e linkar no `Projeto.md` | M | Alta |
| 38 | Ensaiar a apresentação final e cronometrar o tempo | P | Média |
| 39 | Revisar a licença e os créditos do projeto | P | Baixa |
| 40 | Validar a navegação completa da documentação a partir do README e do `Index.md` | P | Média |

#### Artefato 4 — Gestão de Projetos Evolutiva (retrospectiva + métricas + post-mortem)

| # | Task | Tamanho | Prioridade |
|---|------|---------|------------|
| 41 | Conduzir a reunião de revisão técnica de meio-de-sprint (A5) | P | Alta |
| 42 | Verificar a distribuição de carga (autoria + review) no checkpoint de meio-de-sprint (C2/A5) | P | Alta |
| 43 | Coletar as métricas de todas as sprints (Velocity, Lead Time, % commits adequados, tasks P/M/G) | M | Alta |
| 44 | Elaborar os gráficos de evolução das métricas ao longo das Sprints 1–5 | M | Alta |
| 45 | Escrever a análise de tendências e conclusões sobre o desempenho da equipe | M | Alta |
| 46 | Redigir a análise de pontos fortes e fracos da Sprint 5 (processo × produto) com ações de melhoria | M | Alta |
| 47 | Redigir o balanço das ações de melhoria C1–C6 (status e evidências) | M | Alta |
| 48 | Redigir a análise post-mortem do projeto (pontos positivos, oportunidades, lições aprendidas) | G | Alta |
| 49 | Criar a issue de code freeze no GitLab com checklist de validação pré-entrega (C1) | P | Alta |
| 50 | Promover `develop → main` e gerar a *tag* de release `v1.0.0` (C1) | P | **Crítica** |
| 51 | Atualizar o atendimento aos critérios do Escritório de Projetos (seção 9) | P | Alta |
| 52 | Atualizar o uso das políticas de gestão de configuração (seção 10) com as branches da Sprint 5 | P | Alta |
| 53 | Registrar o ciclo ponta a ponta de uma feature em `GestaoProjetoConfiguracao.md` (C5) | M | Alta |
| 54 | Atualizar o `GestaoProjeto.md` com as métricas de aderência ao plano da Sprint 5 (board GitLab) | M | Alta |
| 55 | Revisar a numeração de figuras/tabelas e as âncoras do sumário de todos os documentos | P | Média |
| 56 | Fechar a retrospectiva da Sprint 5 após o code freeze da `develop` (C1) e validar a entrega final | P | Alta |

### 7.4 Sequenciamento Lógico e Caminho Crítico

A ordem de execução respeita as dependências técnicas. O caminho crítico (linha vermelha) precisa estar pronto antes do code freeze, antecipado nesta sprint final:

```
[ Dias 1–2 ]  Plano + distribuição no GitLab (T1) ──► .gitconfig/hook (T2) ──► Backlog priorizado (T3) + técnica de apresentação no Slack (T34)
                                                 │
[ Dias 2–5 ]  Finalização de features (T4,T6,T7) ──► Testes Services/integração (T15–T18) ◄── TDD (A6)
                                                 │
[ Dias 3–6 ]  Dockerização final ──► Deploy no servidor Inteli (T5,T9) ◄── CRÍTICO (C4) ──► manual_deploy.md (T10)
                                                 │
[ Dia 6 ]     Revisão técnica de meio-de-sprint (T41) + distribuição de carga (T42) ◄── A5/C2
                                                 │
[ Dias 6–9 ]  Rodada final de testes (T19–T26) + cobertura (T20) ──► Swagger/contratos (T13,T14)
                                                 │
[ Dias 7–10 ] Versão final: feedbacks (T27,T28) + README (T29) + repo (T30) + Projeto.md (T31) + slides/vídeo (T36,T37)
                                                 │
[ Dias 9–11 ] Métricas e gráficos (T43,T44) ──► análise de tendências (T45) + post-mortem (T48)
                                                 │
[ Dia 11 ]    Diferencial: deploy em nuvem comercial (T11)
                                                 │
[ Dia 12 ]    Code freeze (T49) ──► promoção develop→main + tag v1.0.0 (T50) ──► Retrospectiva (T56) ◄── ação C1
                                                 │
[ Dia 13 ]    Apresentação final (T35,T38) + Entrega
```

O deploy no servidor Inteli (T5, T9) é o item de **maior risco e maior peso** (demérito de 5,0 se o ambiente não estiver no ar) e por isso é puxado para a primeira metade da sprint, com homologação validada antes da reunião de meio-de-sprint (ação C4). A promoção para `main` com *tag* de release (T50) é tratada como item de Definition of Done da sprint, fechando a lacuna da ação B5 não cumprida na Sprint 4.

---

## 8. Avaliação da Sprint 5

> **Janela da Sprint 5:** do fechamento da Sprint 4 ao encerramento da entrega final. Por ser a sprint final, parte da consolidação documental ainda estava em curso no momento do levantamento.

### 8.1 Entregas Realizadas

A Sprint 5, sprint final do projeto, concentrou-se em **estabilização, qualidade e entrega**, com quatro frentes:

1. **Finalização do desenvolvimento e padronização** (`src/`, `GuiaPadroesDesenvolvimento.md`): internacionalização completa do código-fonte para **inglês** (identificadores, comentários, mensagens de erro, logs, Swagger e nomes de testes, conforme #243), fusão do guia de padrões com a documentação dos **padrões de projeto aplicados** (Factory + Strategy, cobrindo um criacional e um comportamental) e consolidação da estrutura de diretórios.

2. **Deploy em nuvem comercial** (`infra/aws/`): **deploy automatizado na AWS via CloudFormation + CI/CD** (#276), com `infra.yml`, `docker-compose.prod.yml`, `deploy.sh` e `redeploy.sh` versionados. Esta entrega **supera o critério crítico** (que exigia o ambiente dockerizado no servidor Inteli) ao perseguir o diferencial de nuvem comercial previsto na task T11.

3. **Rodada final de testes e documentação de cobertura** (`Projeto.md` §9, `src/**/Tests`): restauração da integração entre `database-api` e PostgreSQL com Testcontainers, correção do teste de carga k6, e **registro do percentual de cobertura**: Coverlet com **98,1% de linhas e 93,5% de branches** na suíte de testes unitários (ação C6).

4. **Versão final e gestão evolutiva** (`README.md`, `Projeto.md`, `Manual-instalacao.md`, `deploy.md`, este documento): revisão geral da documentação (blindagem do escopo de testes §9.5, correção de inconsistências de gateway/contagens), instruções de configuração de ambiente e implantação (#324), escopo do SSO (#323), link do vídeo demonstrativo, atualização do README e este post-mortem (§8.6).

### 8.2 Retrospectiva da Sprint 5: Pontos Fortes

A análise a seguir descreve, para cada ponto forte, o que ocorreu na sprint, a evidência observada no repositório e o impacto no projeto.

**PF1. Diferencial de nuvem comercial alcançado (entrega de funcionalidade de maior risco).**
O que ocorreu: a frente de infraestrutura entregou deploy automatizado na AWS via CloudFormation com pipeline de CI/CD, ultrapassando o critério crítico que exigia apenas o ambiente dockerizado no servidor Inteli.
Evidência: merge da issue #276 na frente de infraestrutura; diretório `infra/aws/` versionado com `infra.yml` (template CloudFormation), `docker-compose.prod.yml`, `deploy.sh` e `redeploy.sh`; arquivo `.gitlab-ci.yml` na raiz.
Impacto: o item que na Sprint 4 era o maior risco do projeto (critério crítico com demérito de 5,0, validação comprimida no último dia) foi convertido em diferencial competitivo previsto na task T11. A entrega passou de pendência de risco a vantagem demonstrável.

**PF2. Cobertura de testes documentada com valor objetivo (testes).**
O que ocorreu: a rodada final de testes registrou o percentual de cobertura por instrumentação automática, fechando a ação C6.
Evidência: Coverlet com 98,1% de linhas e 93,5% de branches sobre a suíte de 23 testes unitários, registrado em `Projeto.md` §9 (procedimento de execução com `dotnet test --collect:"XPlat Code Coverage"` e `reportgenerator`).
Impacto: encerrou a lacuna recorrente de "cobertura sem número" arrastada desde o planejamento de testes e deu sustentação objetiva ao RNF10, substituindo afirmações qualitativas por medição reproduzível.

**PF3. Manutenibilidade elevada por padronização e padrões de projeto (qualidade do código).**
O que ocorreu: o código-fonte foi internacionalizado integralmente para o inglês (identificadores, comentários, mensagens de erro, logs, Swagger e nomes de testes) e os padrões de projeto Factory e Strategy foram aplicados e documentados, cobrindo um padrão criacional e um comportamental.
Evidência: sequência de commits da issue #243 (tradução de mensagens, comentários, strings residuais e nomes de testes); fusão do `GuiaPadroesDesenvolvimento.md` com a documentação dos padrões aplicados.
Impacto: reduziu a barreira de entrada para colaboradores externos, padronizou o vocabulário técnico do repositório e explicitou os pontos de extensão do código, elevando a manutenibilidade do produto final.

**PF4. Disciplina de configuração consolidada onde virou automação (gestão do backlog e processo).**
O que ocorreu: a totalidade dos commits não-merge da sprint seguiu o padrão Conventional Commits.
Evidência: 100% de aderência ao tipo Conventional nos commits não-merge da janela (registro do GitLab, §8.4), sustentado pelo hook de pre-commit em `.githooks/commit-msg`.
Impacto: confirmou que a disciplina apoiada por automação se manteve estável até a sprint final, em contraste com as disciplinas dependentes de esforço manual recorrente.

**PF5. Loop de melhoria contínua mantido até o encerramento (organização da equipe).**
O que ocorreu: mesmo na sprint de fechamento, as ações de melhoria seguiram rastreadas em tabela com status verificável, e três delas foram concluídas (C1, C4 e C6).
Evidência: tabela de balanço das ações C1 a C6 em §8.5, com evidência associada a cada item.
Impacto: o mecanismo de retrospectiva, ação numerada, task e auditoria, identificado como o principal ativo de processo do time, permaneceu operante até o último ciclo, sem regredir a um fechamento improvisado.

### 8.3 Retrospectiva da Sprint 5: Pontos Fracos e Plano de Melhoria

A análise a seguir descreve, para cada ponto fraco, o problema, a evidência observada e os impactos causados.

**PFr1. Versionamento de release concretizado apenas no fechamento (gestão de configuração).**
Problema: a ação C1 previa code freeze, promoção para `main` e criação da tag `v1.0.0` como item de Definition of Done. O versionamento foi concretizado, porém apenas no fechamento da entrega, sem a antecedência prevista.
Evidência: a release foi versionada no encerramento, com a promoção de `develop` para `main` e a criação da tag `v1.0.0`; a execução tardia repetiu o mesmo padrão de concentração no fim observado nas demais frentes.
Impacto: a entrega ficou versionada e com ponto de restauração semântico, preservando a cadeia de versionamento prevista na política de configuração; o ponto fraco residual foi tratar o item de configuração de maior visibilidade como tarefa de última hora. A ação C1 foi cumprida, ainda que tardiamente.

**PFr2. Identidades de Git não normalizadas (qualidade dos dados de processo).**
Problema: a ação C2 previa a padronização de `user.name` e `user.email` no `.gitconfig` de todos os integrantes. A padronização não foi concretizada, e persistem múltiplas identidades por pessoa.
Evidência: o histórico registra 13 identidades distintas para 7 integrantes, entre elas `lulihen7` e `Henrique Diniz` (este último com dois e-mails) para a mesma pessoa, `Anny ☆`, `Anny Cerazi` e `Inteli Dev` (`sandbox.ccerazi`), `Vinicius Alves Maciel` com dois e-mails, `yudiomaki1`, `Zema02` e um genérico `Administrator`.
Impacto: a fragmentação de identidades distorce qualquer métrica de autoria e de distribuição de carga, comprometendo a base de dados sobre a qual o próprio balanceamento de frentes deveria ser avaliado. A ação C2 não foi cumprida.

**PFr3. Rastreabilidade commit para issue abaixo da meta (gestão do backlog).**
Problema: a ação C3 estabeleceu meta de ao menos 95% dos commits referenciando a issue por `#N`. A sprint fechou em 75%.
Evidência: 15 de 20 commits não-merge da janela referenciaram a issue; os 5 sem `#N` correspondem a trabalho avulso de infraestrutura e documentação (atualização do README, link do vídeo, fix de configuração da AWS, tradução de identificadores e restauração da integração da `database-api`).
Impacto: a rastreabilidade commit para issue apresentou pontos cegos justamente no trabalho fora do fluxo de feature, dificultando reconstruir a motivação de mudanças de infra e docs a partir do histórico. A ação C3 não foi cumprida.

**PFr4. Concentração de trabalho no fechamento (planejamento e code freeze).**
Problema: o esforço da sprint concentrou-se em poucas datas próximas ao fechamento, repetindo o padrão observado nas quatro sprints anteriores.
Evidência: 18 dos cerca de 20 commits não-merge concentraram-se em um único dia de fechamento; o deploy AWS (#276), a atualização do README e a análise post-mortem entraram em dias avulsos posteriores, já fora do esforço principal.
Impacto: a concentração comprime a janela de validação e revisão, e mantém o code freeze como evento improvisado em vez de hábito. É o padrão crônico que sustenta a lição central do post-mortem (§8.6.5).

#### Plano de Melhoria

Por se tratar da sprint final, as ações corretivas abaixo são formuladas como diretrizes transferíveis para projetos futuros, vinculadas a cada ponto fraco identificado.

| Ponto fraco | Ação corretiva | Como poderia ter sido aplicada | Benefício esperado |
|-------------|----------------|--------------------------------|--------------------|
| PFr1 Versionamento tardio | Tratar a tag de release como item bloqueante do Definition of Done, executado com antecedência | Definir, no planejamento da sprint de fechamento, um code freeze antecipado e um responsável por executar a promoção para `main` e criar a tag `vX.Y.Z` antes da entrega, e não no encerramento | Marco de entrega reproduzível e versionado sem a pressão de última hora, com a cadeia de versionamento íntegra ao longo do ciclo |
| PFr2 Identidades não normalizadas | Padronizar `user.name` e `user.email` no início do projeto, antes do primeiro commit | Incluir, no onboarding da Sprint 1, um passo de configuração do `.gitconfig` validado em revisão por pares e, se necessário, um mapeamento via `.mailmap` | Métricas de autoria e de distribuição de carga confiáveis, permitindo decisões de balanceamento baseadas em dados limpos |
| PFr3 Rastreabilidade abaixo da meta | Estender a obrigatoriedade de `#N` também a commits de infraestrutura e documentação avulsa | Criar issues guarda-chuva para trabalho transversal (infra, docs, padronização) e reforçar a checagem de `#N` no hook de pre-commit, e não apenas no review | Rastreabilidade commit para issue uniforme, sem pontos cegos em trabalho fora do fluxo de feature |
| PFr4 Concentração no fechamento | Medir e acompanhar o percentual de trabalho realizado nos dois últimos dias como indicador de saúde da sprint | Puxar itens de caminho crítico para a primeira metade da sprint e revisar o burndown em um checkpoint de meio de sprint, corrigindo a distribuição enquanto há tempo | Estabilização contínua em vez de evento de fim de sprint, com janela maior para revisão e validação |

### 8.4 Evolução das Métricas (Sprints 1 a 5)

> **Metodologia e fonte dos dados.** As métricas desta seção foram extraídas do board do GitLab do projeto, nas quatro métricas ágeis acompanhadas pela equipe: gráfico de burndown, diagrama de fluxo cumulativo (CFD), trabalho em progresso (WIP) e throughput, somadas à classificação de conformidade de commits por autor (padrão semântico mais referência à issue). A consolidação cobre as Sprints 1 a 4, cada uma correspondendo à respectiva janela de board acompanhada pela equipe. As métricas de board da Sprint 5 não foram disponibilizadas no momento desta consolidação, o que está declarado como limitação ao final da seção. Os indicadores derivados (por exemplo, o percentual de escopo concluído nos dois últimos dias ativos) foram calculados a partir das curvas acumuladas do CFD fornecidas pelo board, e estão sinalizados como derivados.
>
> **Atenção:** a contagem de conformidade do board classifica merge commits como não conformes, por não seguirem o padrão Conventional na mensagem. Isso infla a coluna de não conformes em sprints com muitos merges e explica parte da divergência frente à leitura mais estrita de "commit plenamente adequado" usada nas retrospectivas das seções 1 a 6. Na Sprint 1 em particular, o número de commits não conformes (22) coincide com o total de merge commits da janela, de modo que a conformidade de 74% da S1 deve ser lida como o piso menos confiável da série, e não como contradição ao diagnóstico mais severo registrado em §2.3.1.

#### Panorama consolidado (Sprints 1 a 4)

| Sprint | Escopo (itens) | Concluídos | Em aberto no encerramento | WIP máximo (limite) | Conformidade de commits |
|--------|:--------------:|:----------:|:-------------------------:|:-------------------:|:-----------------------:|
| **S1** | 57 | 33 | 24 | 34 (sem limite) | 74% (63/85) |
| **S2** | 48 | 45 | 3 | 10 (limite 10) | 92% (126/137) |
| **S3** | 47 | 47 | 0 | 10 (limite 10) | 90% (35/39) |
| **S4** | 28 | 28 | 0 | 10 (limite 10) | 100% (40/40) |
| **S5** | n/d | n/d | n/d | n/d | n/d |

n/d: métricas de board da Sprint 5 não disponibilizadas (ver limitação ao final).

A coluna de itens concluídos por sprint funciona como proxy de velocity da equipe (33, 45, 47 e 28 itens entregues de S1 a S4). A métrica de **lead time por item** (tempo entre a abertura e o fechamento de cada issue) não é exposta pelo board, mas foi **extraída diretamente da API de issues do GitLab** (timestamps reais `created_at` → `closed_at`), o que permite consolidá-la de forma verificável — inclusive para a Sprint 5 — na tabela e no Gráfico 3 a seguir.

**Gráfico 1. Conformidade de commits por sprint (percentual de commits no padrão semântico mais issue):**

```mermaid
xychart-beta
    title "Conformidade de commits por sprint (%)"
    x-axis [S1, S2, S3, S4]
    y-axis "% conforme" 0 --> 100
    bar [74, 92, 90, 100]
    line [74, 92, 90, 100]
```

**Gráfico 2. Concentração de entrega (percentual do escopo concluído nos dois últimos dias ativos de cada sprint, indicador derivado do CFD):**

```mermaid
xychart-beta
    title "Concentracao de entrega no fim da sprint (%)"
    x-axis [S1, S2, S3, S4]
    y-axis "% concluido nos 2 ultimos dias" 0 --> 100
    bar [79, 64, 96, 86]
```

#### Lead time por sprint (fonte: API de issues do GitLab)

Lead time por issue = `closed_at − created_at`, consolidado por *milestone* (sprint) sobre as **278 issues fechadas** do projeto. Diferente das métricas de board acima, este dado vem dos timestamps reais de cada issue, o que o torna verificável e disponível também para a Sprint 5.

| Sprint (milestone) | Issues fechadas | Lead time mediano | Lead time médio |
|--------------------|:---------------:|:-----------------:|:---------------:|
| **S1** | 40  | 1,4 d  | 2,3 d  |
| **S2** | 57  | 10,0 d | 8,8 d  |
| **S3** | 46  | 9,5 d  | 7,8 d  |
| **S4** | 107 | 11,8 d | 10,0 d |
| **S5** | 24  | 11,9 d | 8,2 d  |

> O número de issues fechadas por *milestone* difere da coluna "Concluídos" do CFD (são medições distintas: issues atribuídas ao *milestone* × itens movidos para Done na janela do board), coerente com a ressalva metodológica já registrada nesta seção. O lead time, porém, deriva dos timestamps reais de cada issue e é a métrica de fluxo mais direta disponível.
>
> **Sprint 5 (parcial):** os 24 itens acima são apenas as issues da S5 **já fechadas** no momento desta extração. Como a Sprint 5 ainda está em andamento, parte das tasks/issues permanece **em Review ou em Doing** e ainda não foi fechada; portanto, o lead time da S5 é um recorte parcial e tende a se ajustar quando as issues restantes forem concluídas.

**Gráfico 3. Lead time mediano por sprint (dias entre abertura e fechamento da issue):**

```mermaid
xychart-beta
    title "Lead time mediano por sprint (dias)"
    x-axis [S1, S2, S3, S4, S5]
    y-axis "dias" 0 --> 14
    bar [1.4, 10.0, 9.5, 11.8, 11.9]
    line [1.4, 10.0, 9.5, 11.8, 11.9]
```

#### Análise de tendências

**Padrão crônico de entrega tardia, agora quantificado.** O formato das quatro curvas de burndown é o mesmo: um platô longo de escopo em aberto seguido de uma queda abrupta no fim. Na S3, o escopo permaneceu intacto em 47 itens durante a maior parte da sprint e só desabou nos dois últimos dias úteis; na S4, ficou estável em 28 itens por mais de uma semana antes da descida final. O indicador derivado do CFD confirma o padrão de forma objetiva: o percentual do escopo concluído apenas nos dois últimos dias ativos foi de aproximadamente 79% (S1), 64% (S2), 96% (S3) e 86% (S4). Em nenhuma sprint a entrega foi distribuída ao longo do ciclo. Esta é a evidência quantitativa mais direta da falha crônica de estabilização tardia diagnosticada no post-mortem (§8.6.2), e mostra que o problema não só persistiu como se intensificou nas sprints de construção (S3 e S4).

**Lead time crescente, coerente com a complexidade e com o início tardio.** O lead time mediano saltou de **1,4 dia na S1** — sprint de planejamento e documentação, com issues pequenas resolvidas rapidamente — para o patamar de **9 a 12 dias** nas sprints de construção (S2 a S5). O aumento acompanha o crescimento do tamanho médio das issues (mais SIZE M/G) e, sobretudo, reforça o diagnóstico de concentração de conclusões no fim da sprint: itens abertos no começo permanecem em aberto quase o ciclo inteiro antes de fecharem em bloco. A estabilização do lead time em torno de **12 dias** nas últimas sprints — próximo da própria duração da sprint (~2 semanas) — confirma que o gargalo está no **início efetivo do trabalho**, e não na capacidade de execução da equipe.

**Adoção de limite de WIP como ganho de maturidade de processo.** A Sprint 1 operou sem limite de trabalho em progresso e atingiu um pico de 34 itens simultâneos, sintoma de muitas frentes abertas ao mesmo tempo. A partir da Sprint 2, a equipe passou a impor um limite explícito de 10 itens, que foi atingido e mantido como teto nas três sprints seguintes (platôs prolongados de WIP no limite em S2, S3 e S4). A introdução e o respeito ao limite de WIP é um sinal claro de amadurecimento na gestão do fluxo, ainda que não tenha resolvido a concentração de conclusões no fim, governada pela data de início efetivo do trabalho.

**Conformidade de commits alta e crescente.** A conformidade evoluiu de 74% (S1) para 92% (S2), 90% (S3) e 100% (S4). Descontado o piso pouco confiável da S1 (ver nota de metodologia), a leitura robusta é a de uma disciplina de configuração que se estabilizou acima de 90% a partir da S2 e atingiu adesão total na S4, coerente com a tese do post-mortem de que a disciplina apoiada por automação (hook de pre-commit e cobrança em review) se consolidou de forma duradoura.

**Distribuição de autoria: melhora na S2 e regressão na construção.** Medindo a participação dos dois maiores contribuidores de commits em cada sprint, a concentração caiu de 55% na S1 (Henrique mais Ana) para 49% na S2, o ponto mais equilibrado da série, e voltou a subir para 69% na S3 e 75% na S4 (Ana mais Henrique). Ou seja, o balanceamento de carga melhorou exatamente quando houve esforço explícito de distribuição na planning (S2) e regrediu nas sprints de construção intensiva, quando as frentes mais técnicas recaíram sobre poucas pessoas. O dado de board já usa nomes canônicos por autor, o que mitiga, nesta seção específica, a distorção de identidades de Git apontada em §8.3 e §8.6.

**Higiene de board como ressalva de leitura.** O encerramento da S1 com 24 itens ainda em aberto contrasta com o relato de entrega completa em §1.1. Lido junto à constatação recorrente de que o board funcionava como reflexo do documento, e não como fonte de verdade (§8.6.2), esse número reflete tanto trabalho efetivamente pendente quanto cards concluídos que não foram movidos para a coluna de concluído. A partir da S3, com o board mais aderente, o escopo passou a ser zerado no encerramento (0 itens em aberto em S3 e S4), o que sugere melhora na própria higiene de board ao longo do projeto.

> **Limitação declarada.** Esta consolidação cobre as Sprints 1 a 4 com base nas métricas de board fornecidas. As métricas de **board** da Sprint 5 (burndown, CFD, WIP, throughput e conformidade) não foram disponibilizadas até o momento desta redação e, portanto, não foram estimadas nem inferidas, para não introduzir dados não verificados. A leitura quantitativa de *board* da Sprint 5 deve ser complementada quando esses dados forem extraídos do board. A exceção é o **lead time**, que não depende do board: por vir dos timestamps reais das issues na API do GitLab, está consolidado para todas as sprints, **incluindo a Sprint 5** (Gráfico 3). Observa-se ainda que a contagem de commits do board não coincide com a contagem por author-date do histórico de Git em algumas sprints (notadamente S3 e S4), por se tratarem de medições distintas (estado de itens e mensagens de commit no board frente a datas de autoria no Git); por decisão metodológica, esta seção adota o board como fonte única para manter coerência interna das métricas ágeis.

### 8.5 Balanço das Ações de Melhoria (C1 a C6)

| Ação | Meta | Status | Evidência / Observação |
|------|------|--------|------------------------|
| **C1** Code freeze real + promoção `main` + `tag v1.0.0` | Release versionada como DoD | **Cumprida** | Code freeze executado, `develop` promovida para `main` e tag `v1.0.0` criada no fechamento da entrega final, ainda que sem a antecedência prevista |
| **C2** Balancear frentes + normalizar identidades de Git | Carga distribuída e `user.name`/`user.email` padronizados | **Não cumprida** | Persistem múltiplas identidades por pessoa (`Anny ☆`/`Anny Cerazi`, `lulihen7`/`Henrique Diniz`, `yudiomaki1`/`Yudi Omaki`, `Zema02`, `Administrator`, `Inteli Dev`); concentração de autoria na S5 |
| **C3** ≥ 95% commits adequados | Aderência a `#N` ≥ 95% | **Não cumprida** | 75% dos commits não-merge com `#N` na S5 (15/20) |
| **C4** Deploy validado / nuvem comercial | Ambiente no ar | **Cumprida e superada** | Deploy AWS automatizado via CloudFormation + CI/CD (#276); `infra/aws/` versionada, com o diferencial T11 alcançado |
| **C5** Ciclo ponta a ponta em `Gestao_Projeto_Configuracao.md` | Exemplo completo issue, branch, commits, MR e release | **Parcial** | §5 documenta a **política** de release/hotfix com fluxo e comandos, mas o **exemplo concreto** de uma feature real percorrendo o ciclo (pendência arrastada de B4) não foi localizado (verificar) |
| **C6** Cobertura de testes documentada com número | Percentual por serviço registrado | **Cumprida** | Coverlet 98,1% linhas / 93,5% branches registrado no `Projeto.md` §9 |

**Evolução geral:** 3 de 6 ações consolidadas (C1, C4, C6), 1 parcial (C5) e 2 não cumpridas (C2, C3). As ações não cumpridas, normalização de identidades e aderência total de `#N`, são exatamente as que dependiam de **disciplina manual contínua**, e não de automação, confirmando o padrão identificado na análise de tendências (§8.4) e no post-mortem (§8.6.4).

---

## 8.6 Análise Post-Mortem do Projeto

> **Sobre esta seção.** Diferente das retrospectivas de sprint, que observam um ciclo de cada vez, o post-mortem cobre o ciclo de vida completo do Portal Aventura (Sprints 1 a 5), identificando os padrões que se repetiram, o que de fato evoluiu e as lições transferíveis para projetos futuros. As evidências vêm do histórico do GitLab (465 commits, dos quais 315 não-merge, e os merge requests por sprint) e das retrospectivas registradas nas seções 1 a 7 deste documento. As conclusões a seguir foram revisadas contra o estado real do repositório no momento do levantamento, e divergências entre o planejado e o efetivamente realizado estão explicitadas em vez de presumidas.

O projeto percorreu cinco fases encadeadas: descoberta e documentação (Lean Inception, requisitos SWEBOK e ISO 25010, dataset e análise exploratória na Sprint 1), design e modelagem (modelo de dados, diagramas UML, comparação de algoritmos de recomendação e projeto visual na Sprint 2), construção (banco, microserviços e primeiro esqueleto do motor na Sprint 3), integração ponta a ponta (fluxo de recomendação real, frontend consumindo o backend e dockerização na Sprint 4) e estabilização e entrega (deploy automatizado na AWS, cobertura de testes documentada e padronização final na Sprint 5). A maturidade técnica e de processo cresceu de forma mensurável a cada sprint, ao passo que um pequeno conjunto de padrões de risco atravessou o projeto inteiro sem ser totalmente debelado.

### 8.6.1 O que funcionou bem

**Cultura de melhoria contínua com o loop efetivamente fechado.** Cada retrospectiva gerou ações numeradas (A1 a A7 na Sprint 2, B1 a B5 na Sprint 4, C1 a C7 na Sprint 5), amarradas a tasks concretas da sprint seguinte e auditadas com status de cumprida, parcial ou não cumprida (tabelas em §4.4, §6.4 e §8.5). Esse mecanismo de auto-correção é o ativo de processo mais forte do time e é o fator que melhor explica os ganhos objetivos descritos a seguir.

**Disciplina de configuração que amadureceu de forma objetiva e duradoura onde virou automação.** A aderência ao padrão Conventional Commits estabilizou acima de 90% desde a Sprint 1 e chegou a 100% na Sprint 5, sustentada pelo hook de pre-commit em `.githooks/commit-msg`. A rastreabilidade por `#N` evoluiu de 28% (S1) para 92% (S3), e o template de merge request com checklist passou a ser cobrado em review (ação B1). A leitura conjunta das duas curvas (§8.4) traz a conclusão mais transferível do projeto: o que foi convertido em automação se consolidou, enquanto o que dependeu de disciplina manual recorrente oscilou.

**Evolução clara e verificável da qualidade do produto.** O time saiu de artefatos documentais (S1 e S2) para serviços esqueléticos (S3), depois para o fluxo de recomendação funcional ponta a ponta (Motor 1, Motor 2 e re-ranking geográfico) com o frontend consumindo dados reais e autenticação Supabase com JWT (S4), encerrando com deploy automatizado e cobertura de 98,1% de linhas e 93,5% de branches (S5). Cada salto foi acompanhado de evidência no repositório.

**Maturidade técnica nas decisões centrais.** A escolha do algoritmo de recomendação (KNN frente a SVD e Funk SVD) foi justificada por métricas reais (RMSE, MAE e precisão@k); a arquitetura orientada a serviços usou gateway YARP e separou persistência relacional (PostgreSQL) de eventos comportamentais (MongoDB); e os testes foram elevados à camada de integração com Testcontainers para dependências possuídas e WireMock para APIs externas.

**Aproveitamento sistemático do parceiro e dos feedbacks.** Os workshops com a Aventura Teatros validaram a direção de produto e evitaram retrabalho, e cada feedback de sprint foi revisado e respondido em tabela explícita (§2.6, §4.5, §6.6), frequentemente antes da cobrança seguinte. A issue #89, aberta no início da Sprint 2 para tratar os pontos da Sprint 1 antes de abrir novas frentes, é o exemplo mais nítido desse hábito.

### 8.6.2 O que poderia ter sido melhor

**Estabilização tratada como evento, e não como hábito.** Foi a fragilidade mais crônica do projeto. A ação de fazer o merge na linha estável com antecedência nasceu na Sprint 1 (§1.4) e seguiu não cumprida até a Sprint 5: 14 fixes concentrados na véspera da entrega na S2 (§2.3.1), cerca de um terço dos commits nos dois últimos dias na S4, e 18 de aproximadamente 20 commits não-merge concentrados no dia de fechamento da S5. A consequência é a compressão recorrente da janela de validação.

**Versionamento de release deixado para o fechamento.** A promoção para `main` e a criação da tag `v1.0.0` (ação C1) foram concretizadas apenas no encerramento da entrega, sem a antecedência prevista. O item de versionamento, de alta visibilidade, repetiu o padrão de trabalho concentrado no fim, ainda que tenha sido cumprido e tenha deixado o marco da entrega final com ponto de restauração semântico.

**Board do GitLab usado como reflexo do documento, e não como fonte de verdade.** Na Sprint 4 houve regressão da ação A4: apenas 13 de 56 tasks estavam no board no deadline, com 43 inseridas depois (50 em um único lote cerca de 17 minutos após o prazo). O plano vivia no arquivo Markdown, não na ferramenta de gestão.

**Distribuição desigual de autoria entre integrantes.** A Sprint 1 concentrou contribuição em poucos merge requests grandes, e a frente mobile da Sprint 4 recaiu sobre poucas pessoas. O diagnóstico foi agravado por identidades de Git não normalizadas (13 identidades distintas para 7 integrantes), que distorcem a própria métrica de autoria.

**Subestimação sistemática de esforço em tarefas não-código.** Modelagem BPMN (S1), dockerização e validação de deploy (S4) custaram mais do que o estimado. As tasks de design e infraestrutura foram dimensionadas de forma otimista frente às de código, padrão visível já na ausência de tasks de tamanho P no planejamento da Sprint 2 (§2.3.1).

### 8.6.3 Principais riscos enfrentados

A tabela a seguir distingue os riscos que efetivamente ameaçaram a entrega, sua probabilidade de materialização ao longo do projeto e o impacto potencial, separando-os das mitigações (tratadas em §8.6.4).

| # | Risco | Onde se manifestou | Impacto potencial |
|---|-------|--------------------|-------------------|
| R1 | Não validar o deploy no ambiente-alvo a tempo (critério crítico com demérito de 5,0) | Dockerização concluída apenas no último dia da S4 | Perda direta de nota no item de maior peso do projeto |
| R2 | Estabilização tardia comprimir a janela de revisão e introduzir regressões na entrega | S1 a S5, com pico de concentração no fechamento da S5 | Defeitos descobertos sem tempo de correção; entrega instável |
| R3 | Dívida técnica estrutural de incompatibilidade de identificadores na recomendação | `inference-service` com IDs inteiros e `catalog-service` com GUIDs (S3 a S5) | Recomendações para usuários reais caindo em placeholder |
| R4 | Métricas de processo não confiáveis por dados sujos | Identidades de Git fragmentadas em todo o histórico | Decisões de balanceamento de carga tomadas sobre números distorcidos |
| R5 | Dependência de poucos integrantes em frentes críticas | Frente mobile concentrada na S4 | Gargalo e ponto único de falha caso a pessoa-chave ficasse indisponível |

### 8.6.4 Como os riscos foram mitigados

A análise honesta separa os riscos efetivamente mitigados daqueles apenas contidos ou ainda em aberto, evitando a leitura complacente de que todo risco identificado foi resolvido.

| Risco | Tratamento aplicado | Eficácia observada |
|-------|---------------------|--------------------|
| R1 Deploy não validado | Redesenho da ação C4 para a Sprint 5, antecipando o deploy e perseguindo nuvem comercial; entrega do CI/CD AWS via CloudFormation (#276) | Mitigado e superado: o item de maior risco virou diferencial (T11), com `infra/aws/` versionada |
| R2 Estabilização tardia | Deadlines antecipados e code freeze previstos a cada retrospectiva (A1, B5, C1) | Contido, não eliminado: a concentração no fechamento mostra que o risco persistiu até o fim; mitigação dependente de disciplina manual |
| R3 Incompatibilidade de IDs | Limitação documentada de forma transparente e isolada por placeholder, sem contaminar o fluxo dos demais serviços | Contornado, não resolvido: a correção definitiva exigiria tabela de mapeamento UUID para inteiro no contrato dos serviços |
| R4 Dados de processo sujos | Ação C2 de padronização das identidades planejada | Não mitigado: a padronização não foi concretizada, e a distorção permaneceu até o levantamento |
| R5 Dependência de poucos integrantes | Rotação de revisão por artefato e ação C2 de balanceamento de frentes | Parcialmente mitigado: a revisão rotacionou, mas a concentração de autoria em frentes específicas só foi detectada na retrospectiva, tarde para corrigir |

### 8.6.5 Lições aprendidas

As lições abaixo seguem a estrutura do que aconteceu, por que aconteceu e o que fazer em projetos futuros, evitando formulações genéricas.

1. **Estabilização é hábito diário, não evento de fim de sprint.** O que aconteceu: o code freeze foi a ação que mais resistiu à correção, de S1 a S5. Por que aconteceu: a estabilização era tratada como uma etapa final, não como um critério contínuo. O que fazer: definir o merge para a linha estável como Definition of Done com data antecipada e tag de release, e acompanhar o indicador "percentual de trabalho nos dois últimos dias" durante a sprint, não apenas na retrospectiva.

2. **O que é crítico e arriscado deve ser puxado para a primeira metade da sprint.** O que aconteceu: o deploy dockerizado, item de maior peso, foi o mais adiado. Por que aconteceu: itens de infraestrutura foram priorizados depois das features visíveis. O que fazer: sequenciar os itens de caminho crítico de alto risco no início e validar a homologação no ambiente-alvo antes do meio da sprint, exatamente o redesenho aplicado em C4.

3. **Infraestrutura é requisito contínuo, não acabamento.** O que aconteceu: dockerização e deploy deixados para o fim viraram gargalo na S4. Por que aconteceu: a infraestrutura foi entendida como entrega de encerramento. O que fazer: subir um esqueleto de CI/CD e de ambiente reprodutível cedo e mantê-lo verde a cada feature. A Sprint 5 demonstrou o ganho ao automatizar o deploy via pipeline.

4. **A ferramenta de gestão precisa ser a fonte de verdade, e isso exige um gate explícito.** O que aconteceu: na S4 o board regrediu a espelho do documento, com a maioria das tasks inserida após o prazo. Por que aconteceu: o plano era redigido primeiro no Markdown e só depois transcrito. O que fazer: tornar "todas as issues da próxima sprint no board, com DoR, antes do deadline" um item verificável da daily de fechamento (ação C7).

5. **Métrica confiável exige dado limpo, e a instrumentação vem antes da medição.** O que aconteceu: 13 identidades de Git para 7 pessoas mascararam a distribuição real de autoria. Por que aconteceu: o `.gitconfig` não foi padronizado no início. O que fazer: configurar e validar `user.name` e `user.email` de todos no onboarding da primeira sprint, e usar `.mailmap` quando necessário.

6. **Balanceamento de carga se planeja, não se observa em retrospecto.** O que aconteceu: a concentração da frente mobile em poucas pessoas só apareceu na retrospectiva da S4. Por que aconteceu: a distribuição de frentes não foi explicitada na planning nem checada em meio de sprint. O que fazer: distribuir frentes nominalmente na planning e revisar autoria e review em um checkpoint intermediário, enquanto ainda há tempo de redistribuir.

7. **Retrospectiva só é motor de evolução quando cada ação vira task com dono, evidência e auditoria.** O que aconteceu: a aderência de commits triplicou de S1 a S3. Por que aconteceu: a melhoria foi convertida em ação com hook, template e cobrança em review, e não em mera intenção. O que fazer: manter o vínculo retrospectiva, ação numerada, task e auditoria na sprint seguinte como prática obrigatória, e suspeitar de qualquer ação que não tenha esse encadeamento.

8. **Incompatibilidades de domínio entre serviços são decisão de arquitetura, não detalhe de implementação.** O que aconteceu: o descasamento entre identificadores inteiros e GUIDs entre inferência e catálogo só foi contornado com placeholder. Por que aconteceu: os tipos de identidade não foram alinhados no contrato dos serviços. O que fazer: definir tipos de identidade e contratos de dados entre serviços no design, antes da integração.

9. **Responder feedback no início da sprint seguinte libera capacidade para o novo escopo.** O que aconteceu: a issue #89 tratou os feedbacks da S1 antes de abrir as frentes da S2. Por que aconteceu: o time optou por não arrastar dívida documental. O que fazer: reservar o início de cada sprint para fechar o feedback anterior antes de abrir novas frentes.

10. **Documentação viva e rastreável é parte do produto.** O que aconteceu: a separação entre gestão de projeto e de configuração, a numeração de figuras e âncoras e o vínculo de cada artefato a uma issue tornaram o repositório navegável e auditável. Por que aconteceu: a documentação foi tratada como artefato versionado, não como anexo. O que fazer: manter esse padrão desde o primeiro commit, com cada artefato referenciado por issue.

### 8.6.6 Recomendações para projetos futuros

Em síntese, as recomendações abaixo consolidam as lições em diretrizes prioritárias para o próximo ciclo, ordenadas por impacto observado.

1. **Antecipar o crítico e o arriscado, e instrumentar o processo para que os problemas apareçam cedo.** É o princípio que unifica todas as oportunidades de melhoria. Itens de alto risco e alto peso na primeira metade da sprint, com validação no ambiente-alvo antes do meio do ciclo.
2. **Automatizar a disciplina sempre que possível.** A evidência do projeto é inequívoca: o que virou hook ou template se consolidou, e o que dependeu de lembrete manual oscilou. Estender a checagem automática para a rastreabilidade por `#N` em commits de infra e docs, não apenas em features.
3. **Tratar versionamento e code freeze como Definition of Done bloqueante.** Data de freeze antecipada, responsável nomeado pela promoção e tag de release como condição de encerramento, não como tarefa opcional de última hora.
4. **Padronizar a instrumentação de medição no início do projeto.** Identidades de Git, board como fonte de verdade e indicadores de saúde (percentual de trabalho nos dois últimos dias, distribuição de autoria) configurados na Sprint 1, antes de haver dados a interpretar.
5. **Resolver dívidas estruturais no contrato, não no contorno.** Incompatibilidades de domínio entre serviços, como a de identificadores na recomendação, devem ser endereçadas no design dos contratos antes da integração.

## 8.7 Avaliação Geral da Evolução do Grupo

**Como a equipe evoluiu ao longo das cinco sprints.** A trajetória do grupo descreve uma curva ascendente e mensurável, que sai da entrega de artefatos documentais e chega a uma aplicação de microserviços integrada e implantada em nuvem comercial. A progressão de fases (descoberta na S1, design na S2, construção na S3, integração ponta a ponta na S4 e estabilização e entrega na S5) foi acompanhada, a cada ciclo, de evidência concreta no repositório e de um conjunto de ações de melhoria que conectava uma sprint à seguinte. O grupo não apenas entregou mais a cada sprint, mas passou a entregar com mais método.

**Quais capacidades foram desenvolvidas.** Três capacidades se destacam pela evidência. A primeira é a engenharia de software aplicada: o time evoluiu de notebooks de análise para microserviços com gateway, separação de bancos por natureza de dado e testes de integração com Testcontainers e WireMock. A segunda é a disciplina de configuração: a rastreabilidade por `#N` saltou de 28% (S1) para 92% (S3), e o padrão Conventional Commits passou de cerca de 90% para 100% na S5, sustentado por automação. A terceira é a engenharia de produto orientada a evidência: as decisões centrais, como a escolha do algoritmo de recomendação, passaram a ser justificadas por métricas em vez de preferência.

**Como a maturidade técnica evoluiu.** A maturidade técnica cresceu de decisões pontuais para decisões arquiteturais conscientes. Na Sprint 2, a comparação entre KNN, SVD e Funk SVD por RMSE, MAE e precisão@k mostrou rigor metodológico na modelagem. Na Sprint 3 e na Sprint 4, a arquitetura orientada a serviços, a separação PostgreSQL e MongoDB e a integração ponta a ponta evidenciaram domínio de sistemas distribuídos. Na Sprint 5, a internacionalização do código, a aplicação documentada dos padrões Factory e Strategy, a cobertura de 98,1% de linhas e o deploy automatizado na AWS demonstraram preocupação com manutenibilidade e operação, não apenas com funcionalidade. O limite dessa maturidade também ficou explícito e bem diagnosticado: a dívida estrutural de incompatibilidade de identificadores na recomendação foi reconhecida como decisão de arquitetura pendente, e não disfarçada.

**Como a maturidade de gestão evoluiu.** A maturidade de gestão progrediu de rituais executados para um sistema de auto-correção auditável. Nas primeiras sprints, o time já mantinha dailies, plannings com quebra por artefato e estimativa t-shirt, mas o plano vivia no documento e o board ficava defasado. A partir da Sprint 3, a granularidade das tasks consolidou-se (ação A3), e o ciclo de retrospectiva, ação numerada, task e auditoria tornou-se a espinha dorsal da gestão, visível nas tabelas de rastreamento A1 a A7, B1 a B5 e C1 a C6. O ponto de menor evolução foi o tratamento do board como fonte de verdade e a normalização das identidades de Git, ambos dependentes de disciplina manual contínua, e ambos os pontos em que o grupo reconheceu, com transparência, não ter atingido a meta.

**Quais evidências sustentam essa conclusão.** A evolução está ancorada em dados verificáveis do repositório: a série histórica de rastreabilidade e de volume por sprint (§8.4), os 315 commits não-merge e os merge requests distribuídos pelas cinco sprints, a cobertura de testes registrada em `Projeto.md` §9, o diretório `infra/aws/` com o pipeline de deploy (#276), a documentação dos padrões de projeto em `GuiaPadroesDesenvolvimento.md` e as tabelas de balanço das ações de melhoria neste documento. A conclusão geral é que o grupo encerrou o projeto tecnicamente mais maduro e processualmente mais disciplinado do que começou, com a ressalva honesta de que as disciplinas dependentes de esforço manual recorrente, e não de automação, foram as que menos se consolidaram, padrão que é, em si, o aprendizado mais valioso do ciclo.

---

## 9. Atendimento aos Critérios do Escritório de Projetos

| Critério | Como foi atendido na Sprint 3 | Evolução na Sprint 4 |
|----------|-------------------------------|----------------------|
| Rastreabilidade `issue ↔ commit ↔ MR` | Issues criadas no board com `#N` referenciado em commits e MR (regras em `GestaoProjetoConfiguracao.md` §4 e §6) | 82% dos 90 commits referenciaram `#N`; 19 MRs com vínculo de issue |
| Definition of Ready (DoR) por issue | Toda issue abriu com contexto, critério de aceitação, dependências, estimativa e responsável | Mantido; DoR exigido na abertura das 56 issues |
| Definition of Done (DoD) por issue | Issue fechada após código em `develop`, testes passando, MR aprovado por ≥ 1 revisor e artefato atualizado | Mantido; DoD reforçado com cobertura de testes de integração |
| Conventional Commits + `#número` | Validação via hook de pre-commit e checagem nos reviews | ≈98% dos commits no padrão Conventional; meta de ≥ 95% com `#N` definida para a S5 (C3) |
| MR com template padrão | Template descrito em `GestaoProjetoConfiguracao.md` §6 | Checklist de Conventional Commits + `#N` adicionado ao template e cobrado no review (B1) |
| Distribuição equilibrada de carga | Cada integrante com 3–6 tasks; review rotacionado por artefato | Distribuição de autoria seguiu desigual (D3) — ação C2 definida para a S5 |
| Plano da sprint no board do GitLab | 48 issues criadas antes da daily de abertura | 56 issues abertas no board, porém apenas 13 até o deadline acordado (31/05 23h59) — regressão de A4 reconhecida em §6.2 D3 e endereçada por C7 na S5 |
| Versionamento e promoção para `main` | Tag `v0.3.0` ao final da S3; merge `develop → main` em 01/06 | Promoção para `main` não realizada na S4 (B5) — convertida em DoD da S5 com *tag* `v1.0.0` (C1) |

---

## 10. Uso das Políticas de Gestão de Configuração

A Sprint 4 manteve as políticas já consolidadas em [`GestaoProjetoConfiguracao.md`](GestaoProjetoConfiguracao.md), com reforços derivados das ações de melhoria:

- **GitFlow:** trabalho em `feat/*`, `feature/*`, `docs/*`, `test/*`, `fix/*` e `chore/*` a partir de `develop`; nenhum commit direto em `develop` ou `main`. Integração somente via MR (19 MRs mesclados em `develop` na Sprint 4).
- **Branches da Sprint 4 (criadas a partir de `develop`):** `feat/interactions-endpoints`, `feat/training-pipeline-for-knn`, `feature/ponte-source-item-id`, `feat/catalogo-endpoint`, `feat/rotas-runtime-API-gateway`, `feat/finalizar-nearby-venues-reais-nominatim-229`, `feat/mobile-real-auth`, `feat/integracao-front-back`, `fix/comunicacao-interna-containers`, `feat/curadoria-espetaculos-mobile`, `feat/inserir-dados-curados-seed`, `feat/catalogo-real-home-busca`, `feat/integrar-recomendacoes-reais-mobile-234`, `feat/nova-curadoria-mobile`, `feat/evolucao-banco-de-dados`, `feat/indices-mongodb-interactions-221`, `feat/dockerizacao`, `test/usabilidade-e-SUS`, `docs/atualizar-contratos-swagger`.
- **Padrão de commits:** Conventional Commits + `#número da issue`, validado pelo hook de pre-commit; 82% dos commits referenciaram a issue na Sprint 4 (ante ≈58% na S3).
- **Merge Requests:** template obrigatório com checklist de Conventional Commits + `#N` (B1), ≥ 1 revisor, vínculo com issue, descrição com evidência (link de artefato, screenshot, teste passando).
- **Versionamento semântico:** numeração interna pré-MVP descrita em §5.3 do documento de configuração; promoção para `main` com *tag* `v1.0.0` planejada como item de DoD da Sprint 5 (ação C1).
- **Code freeze:** congelamento da `develop` antes da entrega, conforme ações A1/C1; a Sprint 4 evidenciou concentração no último dia (D1), endereçada com deadline antecipado na Sprint 5.
- **Dockerização:** stack versionada em `infra/docker-compose.yml` e Dockerfiles por serviço, padronizando o ambiente reprodutível (#246, #231, #265).
