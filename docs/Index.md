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


Esta documentação está organizada em diferentes arquivos conforme apresentado abaixo.

### Gestão do Projeto

- **[GestaoProjeto.md](GestaoProjeto.md)**: retrospectivas das Sprints 1–5, planejamento evolutivo (tasks por artefato com estimativas t-shirt), rastreamento das ações de melhoria, respostas aos feedbacks e mapeamento ação → task.

### Processo de Desenvolvimento de Software

- **[GestaoProjetoConfiguracao.md](GestaoProjetoConfiguracao.md)**: políticas de gestão de configuração — GitFlow, padrão de branches, Conventional Commits + `#número`, template de Merge Request, versionamento semântico e code freeze.
- **[GuiaPadroesDesenvolvimento.md](GuiaPadroesDesenvolvimento.md)**: padrões de codificação, organização de pastas, lint, formatação, padrões de projeto (criacionais e comportamentais) e convenções de nomenclatura usados no backend e no mobile.

### Desenvolvimento do Produto

- **[Projeto.md](Projeto.md)**: visão geral do produto, contextualização do problema, requisitos funcionais (RF) e não funcionais (RNF), modelagem de dados, casos de uso, arquitetura de componentes, planejamento e execução de testes (funcionais, RNFs, usabilidade SUS, integração) e análise de impactos éticos.
- **[ProjetoVisual.md](ProjetoVisual.md)**: projeto visual da solução — wireframes Mobile First, mockups navegáveis no Figma, decisões de design, técnicas mobile e iterações com base em feedback de usuários.
- **[ManualInstalacao.md](ManualInstalacao.md)**: pré-requisitos, instruções de build, execução **local** via `docker-compose` e variáveis de ambiente. Não cobre implantação em servidor.
- **[manual_deploy.md](manual_deploy.md)**: manual de implantação para o parceiro — passo a passo para publicar o backend na AWS, deploy contínuo (CI/CD), operação, encerramento e solução de problemas.

### Infraestrutura e Deploy

- **[Infraestrutura (infra/)](../infra/)**: orquestração local (`infra/docker-compose.yml`) e provisionamento AWS via CloudFormation (`infra/aws/`), com pipeline de deploy automático no merge (GitLab CI/CD), arquitetura EC2 + Docker Compose e URL pública de homologação. O passo a passo de implantação está em **[manual_deploy.md](manual_deploy.md)**.

### Código e Contratos

- **[README.md](../README.md)**: página inicial do repositório — tecnologias, estrutura de diretórios e instruções de execução via Docker (com os endpoints e o Swagger de cada serviço).
- **[api-contracts.json](../src/shared/api-contracts/api-contracts.json)**: estrutura de request/response (entrada e saída) de todos os serviços REST.


<p xmlns:cc="http://creativecommons.org/ns#" xmlns:dct="http://purl.org/dc/terms/"><a property="dct:title" rel="cc:attributionURL" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">Portal Aventura</a> by <a rel="cc:attributionURL dct:creator" property="cc:attributionName" href="https://git.inteli.edu.br/graduacao/2026-1b/t17/g01">INTELI, <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Jardim</a>, <a href="https://www.linkedin.com/in/annycerazi/">Anny Cerazi</a>, <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>, <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>, <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Facó</a>, <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>, <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Omaki</a> is licensed under <a href="http://creativecommons.org/licenses/by/4.0/?ref=chooser-v1" target="_blank" rel="license noopener noreferrer" style="display:inline-block;">Attribution 4.0 International<img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/cc.svg?ref=chooser-v1"><img style="height:22px!important;margin-left:3px;vertical-align:text-bottom;" src="https://mirrors.creativecommons.org/presskit/icons/by.svg?ref=chooser-v1"></a></p>
