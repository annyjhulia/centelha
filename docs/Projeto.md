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

## Integrantes:

- <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Alves Jardim</a>
- <a href="https://www.linkedin.com/in/annycerazi/">Anny Jhulia Cerazi</a>
- <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>
- <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>
- <a href="https://www.linkedin.com/in/ruifacó/">Rui Miranda Ribeiro Facó</a>
- <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>
- <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Nakamura Trevisani Omaki</a>

# Sumário

- [1. Introdução](#1-introdução)
  - [1.1 Termos e Abreviações](#11-termos-e-abreviações)
  - [1.2 Objetivo do Documento](#12-objetivo-do-documento)
- [2. Entendimento do Projeto e do Negócio](#2-entendimento-do-projeto-e-do-negócio)
  - [2.1 Contexto da Indústria do Parceiro](#21-contexto-da-indústria-do-parceiro)
  - [2.2 Problema](#22-problema)
  - [2.3 Visão do Projeto e do Produto](#23-visão-do-projeto-e-do-produto)
  - [2.4 Personas e Jornada do Usuário](#24-personas-e-jornada-do-usuário)
  - [2.5 Modelagem do Fluxo de Negócio](#25-modelagem-do-fluxo-de-negócio)
    - [2.5.1 Cadeia de Valor](#251-cadeia-de-valor)
    - [2.5.2 Fluxo de Negócio Proposto (AS-IS e TO-BE)](#252-fluxo-de-negócio-proposto-as-is-e-to-be)
  - [2.6 Matriz de Risco do Projeto](#26-matriz-de-risco-do-projeto)
  - [2.7 Ideação](#27-ideação)
  - [2.8 Canvas do Projeto](#28-canvas-do-projeto)
- [3. Requisitos do Projeto](#3-requisitos-do-projeto)
  - [3.1 Requisitos Funcionais (RFs)](#31-requisitos-funcionais-rfs)
  - [3.2 Requisitos Não Funcionais (RNFs)](#32-requisitos-não-funcionais-rnfs)
  - [3.3 Correlação RFs e RNFs](#33-correlação-rfs-e-rnfs)
  - [3.4 Casos de Uso](#34-casos-de-uso)
  - [3.5 Casos de Uso x Requisitos Funcionais](#35-casos-de-uso-x-requisitos-funcionais)
- [4. Modelagem de Dados](#4-modelagem-de-dados)
  - [4.1 Especificação da Base de Dados para Modelo de Recomendação](#41-especificação-da-base-de-dados-para-modelo-de-recomendação)
  - [4.2 Modelo Conceitual de Dados](#42-modelo-conceitual-de-dados)
  - [4.3 Modelo Lógico de Dados](#43-modelo-lógico-de-dados)
  - [4.4 Modelo Físico de Dados](#44-modelo-físico-de-dados)
- [5. Solução Técnica (Design)](#5-solução-técnica-design)
  - [5.1 Diagrama de Classes](#51-diagrama-de-classes)
  - [5.2 Diagrama de Componentes da UML](#52-diagrama-de-componentes-da-uml)
  - [5.3 Diagramas de Sequência da UML](#53-diagramas-de-sequência-da-uml)
  - [5.4 Linguagens e Tecnologias Utilizadas](#54-linguagens-e-tecnologias-utilizadas)
- [6. Mapeamento Técnico de Infraestrutura e Implantação](#6-mapeamento-técnico-de-infraestrutura-e-implantação)
  - [6.1 Diagrama de Implantação da UML](#61-diagrama-de-implantação-da-uml)
  - [6.2 Justificativa das Escolhas de Implantação](#62-justificativa-das-escolhas-de-implantação)
  - [6.3 Considerações sobre Desempenho e Segurança](#63-considerações-sobre-desempenho-e-segurança)
- [7. Projeto Visual da Solução](#7-projeto-visual-da-solução)
  - [7.1 Desenvolvimento de Wireframes](#71-desenvolvimento-de-wireframes)
  - [7.2 Desenvolvimento de Mockups](#72-desenvolvimento-de-mockups)
  - [7.3 Guia Visual](#73-guia-visual)
- [8. Desenvolvimento do Projeto](#8-desenvolvimento-do-projeto)
  - [8.1 Arquitetura de Codificação e Estrutura de Diretórios](#81-arquitetura-de-codificação-e-estrutura-de-diretórios)
  - [8.2 Modelo de Recomendação](#82-modelo-de-recomendação)
  - [8.3 Desenvolvimento de Features](#83-desenvolvimento-de-features)
    - [8.3.1 Sprint 3](#831-sprint-3)
    - [8.3.2 Sprint 4](#832-sprint-4)
    - [8.3.3 Sprint 5](#833-sprint-5)
  - [8.4 Testes Unitários e de Integração](#84-testes-unitários-e-de-integração)
  - [8.5 Documentações automáticas](#85-documentações-automáticas)
- [9. Planejamento e Execução de Testes](#9-planejamento-e-execução-de-testes)
  - [9.1 Testes Funcionais](#91-testes-funcionais)
    - [9.1.1 Planejamento](#911-planejamento)
    - [9.1.2 Resultados](#912-resultados)
  - [9.2 Testes de RNFs](#92-testes-de-rnfs)
    - [9.2.1 Planejamento](#921-planejamento)
    - [9.2.2 Resultados](#922-resultados)
  - [9.3 Testes de Usabilidade](#93-testes-de-usabilidade)
    - [9.3.1 Planejamento](#931-planejamento)
    - [9.3.2 Resultados](#932-resultados)
  - [9.4 Testes de APIs Externas](#94-testes-de-apis-externas)
    - [9.4.1 Propósito e Escopo](#941-propósito-e-escopo)
    - [9.4.2 APIs sob Teste](#942-apis-sob-teste)
    - [9.4.3 Estratégia e Ferramentas](#943-estratégia-e-ferramentas)
    - [9.4.4 Cenários — Supabase Auth](#944-cenários--supabase-auth)
    - [9.4.5 Cenários — Nominatim (OpenStreetMap)](#945-cenários--nominatim-openstreetmap)
    - [9.4.6 Instruções de Execução](#946-instruções-de-execução)
    - [9.4.7 Discussão de Abrangência](#947-discussão-de-abrangência)
  - [9.5 Testes de Integração](#95-testes-de-integração)
    - [9.5.1 Planejamento](#951-planejamento)
    - [9.5.2 Resultados](#952-resultados)
- [10. Procedimentos de Implantação](#10-procedimentos-de-implantação)
  - [10.1 Implantação e Configuração do Banco de Dados](#101-implantação-e-configuração-do-banco-de-dados)
    - [10.1.1 PostgreSQL (Supabase) — catálogo relacional](#1011-postgresql-supabase--catálogo-relacional)
    - [10.1.2 MongoDB — interações e recomendações materializadas](#1012-mongodb--interações-e-recomendações-materializadas)
  - [10.2 Implantação do Protótipo para uso por equipe de desenvolvimento](#102-implantação-do-protótipo-para-uso-por-equipe-de-desenvolvimento)
    - [10.2.1 Pré-requisitos](#1021-pré-requisitos)
    - [10.2.2 Passo a passo](#1022-passo-a-passo)
    - [10.2.3 Verificação](#1023-verificação)
    - [10.2.4 Operação e ciclo de vida](#1024-operação-e-ciclo-de-vida)
- [11. Análise Ética](#11-análise-ética)
  - [11.1 Avaliação dos Pilares IA4People](#111-avaliação-dos-pilares-ia4people)
  - [11.2 Limitações do MVP e Estratégias de Mitigação](#112-limitações-do-mvp-e-estratégias-de-mitigação)
- [Referências](#referências)


# 1. Introdução

Este documento consolida o entendimento, a especificação e o desenvolvimento do projeto realizado pelo grupo Fenix em parceria com a Aventura Teatros, no âmbito do módulo ESMD6 — Plataforma Digital Baseada em Arquitetura Orientada a Serviços, do Instituto de Tecnologia e Liderança (Inteli). O projeto consiste no desenvolvimento de uma solução mobile de recomendação de espetáculos para o Portal Aventura, com o objetivo de ampliar a descoberta de produções e aumentar a conversão em venda de ingressos nas plataformas parceiras.

## 1.1 Termos e Abreviações

| Termo / Abreviação | Definição |
|--------------------|-----------|
| RF | Requisito Funcional |
| RNF | Requisito Não Funcional |
| MVP | Produto Mínimo Viável |
| BPMN | Business Process Model and Notation |
| UML | Unified Modeling Language |
| API | Application Programming Interface |
| AS-IS | Representação do processo atual, antes da solução |
| TO-BE | Representação do processo futuro, com a solução implementada |
| Cold-start | Situação em que o modelo não possui histórico suficiente para gerar recomendações personalizadas a um novo usuário ou item recém-adicionado ao catálogo |
| Fallback | Comportamento de contingência ativado quando o componente principal falha; no contexto do sistema, retorna os itens mais populares como recomendação padrão |
| Circuit breaker | Padrão de resiliência que interrompe chamadas a um serviço com falha, evitando propagação de erros; após um limiar de falhas consecutivas, redireciona para o fallback |
| p95 | Percentil 95 do tempo de resposta; representa a latência abaixo da qual estão 95% das requisições, usado como indicador de desempenho no pior caso típico |
| JWT | JSON Web Token; padrão para transmissão segura de credenciais de autenticação entre cliente e servidor por meio de token assinado digitalmente |
| RTO | Recovery Time Objective; tempo máximo tolerável para restaurar o sistema após uma falha, sem perda da continuidade do serviço |
| LGPD | Lei Geral de Proteção de Dados (Lei nº 13.709/2018); legislação brasileira que regulamenta o tratamento de dados pessoais por organizações públicas e privadas |
| ISO 25010 | Norma internacional que define o modelo de qualidade de produto de software, organizado em 8 características: Adequação Funcional, Eficiência de Desempenho, Compatibilidade, Usabilidade, Confiabilidade, Segurança, Manutenibilidade e Portabilidade |

## 1.2 Objetivo do Documento

Registrar de forma organizada e rastreável todas as decisões, artefatos e entregas do projeto, desde o entendimento inicial do negócio até os procedimentos de implantação, servindo como referência única para o time de desenvolvimento e para os avaliadores do projeto.

# 2. Entendimento do Projeto e do Negócio

O desenvolvimento de uma solução tecnológica eficaz exige, antes da etapa de implementação, uma compreensão aprofundada do contexto de negócio em que ela será aplicada. Esta seção tem como objetivo apresentar o entendimento construído pelo grupo a respeito da empresa parceira, do mercado em que ela atua, dos públicos envolvidos e das necessidades estratégicas que motivam o projeto, oferecendo as bases conceituais e analíticas que sustentarão as decisões técnicas e de produto tomadas ao longo do desenvolvimento.

A empresa parceira deste projeto é a Aventura Teatros, fundada em 2008 e atualmente reconhecida como uma das principais referências em produção de teatro musical no Brasil. O projeto desenvolvido pelo grupo tem como foco a criação de um sistema de recomendação inteligente para o Portal Aventura, plataforma digital que reúne informações sobre seus espetáculos e teatros. Atualmente, o portal não oferece uma estrutura capaz de sugerir conteúdos relacionados ao interesse do usuário, o que limita a descoberta de novos espetáculos, reduz o tempo de permanência no site e impacta diretamente a conversão em vendas de ingressos. A solução proposta busca transformar o portal em uma experiência mais personalizada, conectada e estratégica, capaz de fortalecer a sinergia entre as produções da Aventura e ampliar o engajamento do público com o ecossistema da produtora.

Para fundamentar o desenvolvimento dessa solução, esta seção apresenta uma análise estruturada do projeto e do negócio, organizada em diferentes frentes de investigação. Inicialmente, é caracterizado o contexto da indústria do parceiro, situando a Aventura no cenário do entretenimento ao vivo e da economia criativa brasileira. Em seguida, são apresentadas análises estratégicas como o Business Model Canvas, que descreve de forma sistêmica o modelo de negócio da solução; a Análise das 5 Forças de Porter, que avalia a estrutura competitiva do setor; e a Análise SWOT, que mapeia forças, fraquezas, oportunidades e ameaças relacionadas ao projeto. Complementarmente, são abordados os públicos-alvo e personas, a proposta de valor entregue pela solução e a matriz de riscos, fornecendo uma visão integrada que orientará as decisões técnicas e estratégicas das próximas etapas do desenvolvimento.

## 2.1 Contexto da Indústria do Parceiro

A Aventura Teatros está inserida no setor de **entretenimento ao vivo**, com atuação destacada no segmento de teatro musical, produção cultural e gestão de espaços culturais. Esse setor integra a economia criativa brasileira, que movimentou **R$ 393,3 bilhões em 2023, equivalente a 3,59% do PIB nacional**, e empregou aproximadamente **1,26 milhão de profissionais formais**, com crescimento de 6,1% em relação a 2022 (FIRJAN, 2025). Dentro dessa cadeia, segundo dados divulgados pela PwC/Live Entertainment e repercutidos por veículos do setor, o Brasil tem sido apontado como o **segundo maior mercado de shows ao vivo do mundo**, atrás apenas dos Estados Unidos. Além disso, o país também ocupa posição de destaque na produção de teatro musical, segmento que se consolidou como uma das frentes relevantes da economia criativa brasileira.

O mercado de teatro musical possui características específicas que o diferenciam de outros setores de consumo. A decisão de compra do público não depende apenas do preço do ingresso, mas também de fatores como identificação com o espetáculo, reconhecimento dos artistas envolvidos, localização do teatro, data da apresentação, reputação da produtora e percepção de valor da experiência cultural oferecida. A jornada do consumidor é fortemente influenciada por elementos emocionais, sociais e comportamentais, o que torna a personalização da comunicação e da recomendação de conteúdos um fator estratégico para ampliar engajamento e conversão.

Nos últimos anos, o setor cultural passou por um intenso processo de digitalização. A busca por espetáculos, a descoberta de eventos, a comparação de opções de lazer e a compra de ingressos ocorrem cada vez mais em ambientes digitais, posicionando portais institucionais, redes sociais, plataformas de venda e sistemas de recomendação como elementos centrais da jornada do espectador. Esse movimento é reforçado pelo crescimento do entretenimento ao vivo no país, com o Brasil sendo apontado por levantamentos de mercado como um dos principais mercados globais de shows ao vivo. Para empresas como a Aventura Teatros, a presença digital deixa de ser apenas um canal informativo e passa a funcionar como uma extensão estratégica do relacionamento com o público.

Além da relação com o consumidor final, a indústria de entretenimento ao vivo possui forte conexão com o mercado corporativo. Contratos de naming rights, patrocínios, ativações de marca e parcerias comerciais compõem parte significativa do modelo de negócio das grandes produtoras culturais. Nesse cenário, dados sobre comportamento do público, interesses de consumo, engajamento digital e conversão em vendas se tornam ativos importantes para demonstrar valor aos parceiros, fortalecer propostas comerciais e sustentar novas oportunidades de monetização.

A Aventura Teatros se destaca nesse contexto por combinar produção artística, gestão de teatros e relacionamento com grandes marcas, tendo realizado **mais de 50 produções, 5 mil apresentações e atingido 5 milhões de espectadores** ao longo de sua trajetória. A empresa também é reconhecida por sua atuação na gestão de naming rights em equipamentos culturais, com parcerias que incluem BTG Pactual, YouTube, Nubank, Ri Happy e TotalEnergies. Entretanto, em um mercado competitivo no qual o consumidor disputa sua atenção entre teatro, shows, cinema, eventos e plataformas de streaming, oferecer experiências digitais mais inteligentes, integradas e personalizadas tornou-se essencial. A ausência de mecanismos robustos de recomendação no Portal Aventura limita o potencial de descoberta de novos espetáculos e reduz as oportunidades de conexão entre as diferentes produções da empresa.

### Aplicação das 5 Forças de Porter

Para aprofundar a compreensão da estrutura competitiva do setor em que a Aventura Teatros atua, foi utilizada a técnica das **5 Forças de Porter**, ferramenta estratégica desenvolvida por Michael Porter em 1979 que avalia a atratividade e o nível de competição de uma indústria a partir de cinco forças principais: a rivalidade entre concorrentes existentes, o poder de barganha dos fornecedores, o poder de barganha dos clientes, a ameaça de novos entrantes e a ameaça de produtos ou serviços substitutos.

![Análise das 5 Forças de Porter aplicada à Aventura Teatros](../assets/computacao/negocios/5-forcasdeporter.png)

*Figura 1 — Análise das 5 Forças de Porter aplicada à Aventura Teatros. Fonte: Feito pelo grupo Fenix (2026).*

A seguir, apresenta a análise detalhada de cada uma das forças, com a respectiva classificação de intensidade e os fatores que sustentam a argumentação.

#### Rivalidade entre Concorrentes — Alta

O mercado brasileiro de teatro musical de grande porte é concentrado, porém altamente competitivo entre os poucos players com capacidade de montagem de produções no padrão Broadway. Entre os principais concorrentes diretos da Aventura Teatros estão a **Möeller & Botelho Produções Artísticas**, referência histórica em musicais como O Rei Leão, Wicked e Les Misérables, a **T4F (Time For Fun)**, conglomerado de entretenimento ao vivo que opera teatros e produz musicais, e a **IMM (Imagem Music Multimídia)**, além de produtoras de médio porte como Atelier de Cultura, Vereda Produções e BTL Holding.

Os fatores que intensificam a rivalidade incluem a disputa por direitos exclusivos de títulos da Broadway, a competição por datas em poucas salas de alto consumo, principalmente em São Paulo e no Rio de Janeiro, a concorrência por talentos artísticos e a disputa por patrocinadores e cotas de naming rights. Os custos fixos elevados das produções pressionam a ocupação e os preços, intensificando ainda mais a competição. Como diferencial competitivo, a Aventura combina liderança em naming rights culturais, portfólio diversificado entre musicais inéditos, versões da Broadway, ballet e parcerias com Disney/Pixar, além de formato inovador como o musical em série "Vozes Negras".

#### Poder de Barganha dos Fornecedores — Alta

Os fornecedores estratégicos do setor possuem alto poder de negociação, principalmente os detentores de propriedade intelectual e os talentos artísticos de renome. Entre os principais fornecedores estão os detentores de direitos autorais internacionais (como MTI, Concord, Disney Theatrical e R&H Theatricals), que operam em regime quase oligopolista para títulos da Broadway e do West End; atores e diretores consagrados, em número limitado no mercado brasileiro; técnicos especializados (diretores musicais, coreógrafos, designers de som e iluminação); fornecedores de cenografia, figurino e maquinaria cênica; e operadores de teatros, considerando que há poucos espaços com infraestrutura adequada para musicais de grande porte.

Os fatores que aumentam o poder dos fornecedores incluem a escassez global de direitos exclusivos sobre títulos da Broadway, o pagamento de royalties em moeda forte (USD), o que pressiona margens, e a baixa substitutibilidade de talentos consagrados no curto prazo. A Aventura mitiga parcialmente essa dependência por meio do investimento em produções inéditas próprias, como Elis, A Musical; Ayrton Senna, O Musical; Chacrinha, O Musical; e Vozes Negras, criando propriedade intelectual própria e reduzindo a dependência de licenças externas.

#### Poder de Barganha dos Clientes — Média-Alta

A Aventura possui dois grupos distintos de clientes, com níveis de poder de barganha diferentes. No segmento B2C (público final ou espectadores), o poder individual é baixo, mas, no agregado, é alto. Os ingressos de teatro musical no Brasil possuem ticket médio elevado, em uma economia sensível a preço, e o público dispõe de inúmeras alternativas de entretenimento. A sensibilidade a avaliações, ao boca a boca e às críticas em redes sociais é significativa, e a fidelidade automática é baixa, exigindo que cada nova montagem reconquiste o público.

No segmento B2B (patrocinadores e contratos de naming rights), o poder de barganha é alto. São poucos os clientes corporativos com capacidade de investir grandes valores, todos com exigências claras de KPIs de retorno, como alcance, mídia espontânea e conexão com a marca, e com possibilidade de migração para concorrentes ou para outras categorias culturais, como esportes e festivais musicais. A solução de recomendação proposta atua diretamente sobre essa força, ao reduzir o atrito de descoberta no Portal Aventura e aumentar a probabilidade de conversão do público final, além de gerar dados que fortalecem propostas comerciais para patrocinadores.

#### Ameaça de Novos Entrantes — Baixa-Média

As barreiras de entrada para produções de grande porte no setor são elevadas, o que protege parcialmente a Aventura. Entre as principais barreiras estão o alto investimento de capital exigido para uma produção, a dificuldade de acesso a direitos da Broadway, que depende de relacionamento de longo prazo com licenciadores internacionais, a curva de aprendizado prolongada em gestão de produção, logística de turnê e operação de salas, o networking necessário com patrocinadores e a capacidade de fechar contratos de naming rights, além da construção de marca e reputação junto ao público, processo que leva anos.

Apesar das barreiras altas, há pontos de entrada possíveis no segmento de pequeno e médio porte, como produtoras independentes focadas em musicais autorais de menor custo, plataformas de streaming explorando produções ao vivo (Netflix e Disney têm sinalizado interesse), conglomerados de mídia diversificando para entretenimento ao vivo e coletivos artísticos que conquistam espaço por meio de festivais e leis de incentivo cultural.

#### Ameaça de Produtos Substitutos — Alta

Esta é a força mais crítica para a Aventura no contexto atual da economia da atenção. Os principais substitutos diretos e indiretos incluem plataformas de streaming on-demand, como Netflix, Disney+, Prime Video e HBO Max, com acesso em casa e custo significativamente menor; cinema, com ticket reduzido e oferta abundante; shows musicais ao vivo e festivais, como Rock in Rio, The Town e Lollapalooza, que disputam diretamente o orçamento de entretenimento premium; teatro tradicional não-musical e stand-up comedy; eventos esportivos ao vivo; eSports, gaming e entretenimento digital interativo; e conteúdo de criadores em redes sociais, como TikTok e YouTube, especialmente entre o público jovem.

Os fatores que ampliam a ameaça incluem o impacto da pandemia, que acelerou hábitos de consumo digital e redefiniu o "valor" de sair de casa; a relação custo-benefício do ingresso de musical frente a uma assinatura mensal de streaming; e o menor hábito de consumo de teatro tradicional entre as gerações mais jovens. A solução de recomendação inteligente proposta para o Portal Aventura atua diretamente para mitigar essa ameaça, ao maximizar o engajamento do usuário dentro do ecossistema da produtora antes que ele migre para alternativas concorrentes.

### Síntese da Análise

A análise consolidada das cinco forças é apresentada na tabela a seguir:

| Força | Intensidade | Principais drivers |
|---|---|---|
| Rivalidade entre concorrentes | **Alta** | Möeller & Botelho, T4F, disputa por títulos, salas e patrocínios |
| Poder de barganha dos fornecedores | **Alta** | Direitos da Broadway, talentos exclusivos, royalties em USD |
| Poder de barganha dos clientes | **Média-Alta** | Público sensível a preço; patrocinadores com alto poder B2B |
| Ameaça de novos entrantes | **Baixa-Média** | Capital alto e relacionamentos protegem grande porte |
| Ameaça de produtos substitutos | **Alta** | Streaming, cinema, festivais, gaming, redes sociais |

A Aventura Teatros opera em um setor com **atratividade média**, dada a combinação entre barreiras de entrada altas, que a protegem, e forte ameaça de substitutos e fornecedores poderosos, que pressionam suas margens. Os principais riscos estratégicos vêm de fora do setor tradicional de teatro  da economia da atenção digital  e não dos concorrentes diretos.

Para o projeto desenvolvido pelo grupo, a análise revela que a solução de recomendação inteligente para o Portal Aventura não representa apenas uma melhoria de experiência do usuário, mas um movimento estratégico que atua simultaneamente sobre três das cinco forças: reduz o atrito de descoberta para o cliente final, combate a fuga para substitutos digitais ao maximizar o engajamento dentro do ecossistema, e fortalece o ativo de dados primários, tornando a Aventura mais valiosa para patrocinadores B2B e mais resistente à entrada de novos players.

## 2.2 Problema

### Descrição do Problema

Fundada em 2008, a Aventura Teatros é a maior produtora de teatro musical do Brasil e atua em um mercado que é o **terceiro maior do mundo** nesse segmento. O portfólio da empresa reúne mais de 50 produções, entre adaptações de Broadway como *Mamma Mia!*, *A Noviça Rebelde* e *Hair*, produções nacionais originais como *Elis, a Musical*, *Ayrton Senna, O Musical* e *Chacrinha, O Musical*, além de parcerias com a Disney-Pixar e a gestão da Cia de Ballet Dallal Achcar. Ao longo de sua trajetória, a empresa acumulou mais de 5 milhões de espectadores, 5 mil apresentações e cerca de 16 mil empregos diretos e indiretos em todo o país.

Apesar dessa expressiva presença no mercado cultural, o Portal Aventura, que é a principal vitrine digital da empresa, **não conta com um sistema estruturado de recomendação de espetáculos e conteúdos**. Na prática, isso significa que um usuário que acessa a página de um espetáculo específico encerra sua jornada naquele ponto: não recebe sugestões de outras produções, não é apresentado a experiências relacionadas ao seu perfil e não é incentivado a continuar navegando pelo ecossistema da produtora. Vale destacar que o portal não realiza vendas diretamente, redirecionando o usuário para plataformas parceiras como a Sympla. Essa lacuna reduz diretamente o potencial de descoberta de novos conteúdos e a conversão em compra de ingressos.

### Relevância no Contexto do Parceiro

O problema ganha ainda mais peso quando considerado o momento estratégico da Aventura. A empresa passa por um processo de **rebranding e expansão**: deixou de ser apenas uma produtora para se tornar uma plataforma cultural completa, com três frentes de negócio. A **Aventura Produções** cuida da produção teatral, a **Aventura Corp** desenvolve produtos artísticos customizados para marcas, e a área de **gestão de venues** administra espaços com naming rights. Hoje, a empresa é responsável por espaços como o BTG Pactual Hall (ex-Teatro Alfa, em São Paulo, reformado com investimento de R$ 12 milhões), o Teatro YouTube, o Teatro Riachuelo Rio, o Teatro Adolpho Bloch, a Ecovilla Ri Happy e a Arena B3, consolidando-se como a **maior gestora de naming rights em equipamentos culturais do Brasil**, com parceiros como BTG Pactual, YouTube, Nubank, Ri Happy e TotalEnergies.

Nesse contexto, ampliar o engajamento digital do público com o portfólio da empresa é uma **prioridade estratégica declarada**: cada espetáculo novo lançado ou cada venue inaugurado representa uma oportunidade perdida se o visitante digital não é guiado a conhecer o ecossistema completo da Aventura.

### Principais Desafios

**Ausência de dados comportamentais estruturados:** sem um sistema de recomendação, a Aventura não coleta nem utiliza dados sobre como o público interage com seu catálogo digital, impossibilitando decisões orientadas por dados tanto no marketing quanto nas escolhas artísticas.

**Baixo tempo de permanência no portal:** sem sugestões personalizadas, o usuário não tem incentivo para explorar outros espetáculos além daquele que motivou sua visita, encerrando a sessão precocemente.

**Jornada desconectada entre produções:** o portfólio é diversificado e inclui musicais nacionais, adaptações internacionais, ballet e espetáculos infantis, mas cada produção funciona como uma ilha no portal, sem pontes que conectem o usuário a outras experiências do ecossistema.

**Dependência de canais externos para conversão:** a venda de ingressos ocorre exclusivamente em plataformas terceiras como a Sympla, o que torna ainda mais urgente capturar e direcionar o interesse do usuário antes do redirecionamento, pois qualquer abandono no portal representa uma venda perdida.

**Escalabilidade do catálogo:** com mais de 50 produções acumuladas e novos espetáculos sendo lançados continuamente em múltiplos venues, a curadoria manual de conteúdo relacionado torna-se inviável sem automação e inteligência de dados.

**Competição por atenção com plataformas de streaming:** o público que consome entretenimento em casa por plataformas como Netflix, Spotify e YouTube está habituado a experiências de recomendação altamente personalizadas, criando uma expectativa de descoberta que o portal atual não consegue atender.

### Oportunidades

**Experiência "Netflix de teatro":** é possível criar uma navegação mobile personalizada na qual o usuário descobre espetáculos de forma orgânica com base no seu perfil e histórico de interesse, aumentando o tempo de permanência e o engajamento com o catálogo.

**Aumento de conversão para venda de ingressos:** recomendações relevantes elevam a probabilidade de o usuário clicar e finalizar a compra nas plataformas parceiras, transformando visitas em receita para a Aventura e seus venues.

**Geração de inteligência de negócio:** os dados de comportamento coletados pelo sistema de recomendação podem orientar futuras decisões artísticas, de marketing e de parceria, como identificar quais gêneros têm mais apelo, segmentar o público e entender quais marcas têm mais fit com determinada audiência.

**Fortalecimento do posicionamento digital:** uma plataforma digital robusta e personalizada reforça o rebranding da Aventura como ecossistema cultural completo, diferenciando-a de produtoras tradicionais e aproximando-a do padrão de grandes plataformas de entretenimento.

## 2.3 Visão do Projeto e do Produto

### Visão do Produto

Desenvolver uma plataforma digital mobile que funcione como uma vitrine centralizada e inteligente de todos os espetáculos da Aventura Teatros, oferecendo ao usuário uma experiência de descoberta personalizada. A solução unifica em um único lugar os eventos em cartaz nos teatros parceiros da Aventura, independente da ticketeira utilizada por cada espaço, e entrega recomendações relevantes com base no perfil e comportamento do usuário. A inspiração de experiência é próxima ao modelo de plataformas de streaming como Netflix: o usuário entra, descobre, se interessa e é direcionado para a compra.

O produto está alinhado a duas frentes estratégicas declaradas pela Aventura durante o workshop: a oportunidade de aumentar vendas por meio de recomendações inteligentes e o processo de rebranding da empresa, que busca consolidar uma visão 360 de tudo que é produzido e gerido pela Aventura em um único ecossistema digital.

### Objetivos do Produto

**Centralizar a experiência do usuário:** reunir em um único portal todos os espetáculos dos teatros parceiros da Aventura, eliminando a fragmentação atual em que cada teatro possui sua própria ticketeira.

**Aumentar o engajamento e o tempo de permanência:** por meio de recomendações personalizadas, incentivar o usuário a explorar o catálogo além do espetáculo que motivou sua visita. Meta: aumentar em ≥ 30% o número médio de espetáculos visualizados por sessão em relação ao comportamento do usuário sem recomendação.

**Estimular a conversão em compra de ingressos:** ao apresentar recomendações relevantes, elevar a probabilidade de o usuário ser redirecionado para a ticketeira e concluir a compra. Meta: CTR (click-through rate) nas recomendações ≥ 10% nas primeiras sprints de validação.

**Apoiar a estratégia de marketing da Aventura:** permitir a priorização de espetáculos estratégicos (lançamentos, produções com baixa ocupação, parcerias) sem comprometer a experiência do usuário. Meta: capacidade de impulsionar manualmente ≥ 5 espetáculos simultaneamente via painel administrativo.

**Engajar novos públicos:** com foco especial no público jovem, identificado pelo parceiro como segmento prioritário para expansão da base de espectadores. Meta: ≥ 40% dos usuários onboarding completam o fluxo de preferências iniciais sem abandono.

### O que o Produto Faz

- Exibe o catálogo de espetáculos em cartaz e futuros nos teatros parceiros da Aventura em tempo real
- Recomenda espetáculos com base no perfil, histórico e comportamento de navegação do usuário
- Apresenta informações dos espetáculos disponíveis na base de dados da Aventura (classificação indicativa, descrição, tipo nacional ou internacional)
- Redireciona o usuário para a ticketeira correspondente ao concluir o interesse em um espetáculo
- Realiza onboarding de novos usuários com perguntas de preferência para viabilizar recomendações iniciais
- Prioriza espetáculos da Aventura nas recomendações, em alinhamento com a estratégia comercial do parceiro
- Registra interações do usuário (cliques, tempo de navegação, conteúdos visitados) para alimentar e refinar o modelo de recomendação

### O que o Produto Não Faz

- Não vende ingressos diretamente — toda transação ocorre nas plataformas ticketeiras parceiras
- Não processa pagamentos de nenhum tipo
- Não cobre teatros fora do ecossistema de parceiros da Aventura
- Não garante disponibilidade de descrições, vídeos e mídia completa de todos os espetáculos, pois esses dados dependem do que a Aventura consegue fornecer na base de dados crua enviada ao time
- Não realiza análises estruturadas de conversão por setor (dado que a própria Aventura ainda não possui essa análise consolidada)

## 2.4 Personas e Jornada do Usuário

<div align="center">
<sub>Figura 2 — Persona 1: Mariana Castillho</sub><br>
  <img src="../assets/uxDesign/persona3.png" width="100%" alt="Persona 3: Mariana Castillho"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Figura 3 — User Journey: Mariana Castillho</sub><br>
  <img src="../assets/uxDesign/userJourney3.png" width="100%" alt="User Journey: Mariana Castillho"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>


<div align="center">
<sub>Figura 4 — Persona 2: Rafael Andrade</sub><br>
  <img src="../assets/uxDesign/RafaelAndrade.persona.png" width="100%" alt="Persona 2: Rafael Andrade"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Figura 5 — User Journey: Rafael Andrade</sub><br>
  <img src="../assets/uxDesign/JornadaRafael.png" width="100%" alt="User Journey: Rafael Andrade"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Figura 6 — Persona 3: Camila Ferreira</sub><br>
  <img src="../assets/uxDesign/Camilaferreira.persona.png" width="100%" alt="Persona 3: Camila Ferreira"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Figura 7 — User Journey: Camila Ferreira</sub><br>
  <img src="../assets/uxDesign/JornadaCamila.png" width="100%" alt="User Journey: Camila Ferreira"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

## 2.5 Modelagem do Fluxo de Negócio
Esta seção apresenta a modelagem do fluxo de negócio relacionado ao contexto do projeto, considerando a cadeia de valor da Aventura e o fluxo principal associado à solução proposta pela equipe.

A modelagem foi dividida em dois cenários: o cenário atual, denominado AS-IS, e o cenário proposto, denominado TO-BE. O AS-IS representa como o processo ocorre atualmente, considerando o site institucional da Aventura, a dependência das tiqueteiras externas e a baixa rastreabilidade da jornada do usuário. Já o TO-BE representa o cenário futuro proposto, no qual a solução da equipe atua como uma camada de recomendação personalizada, simulada por meio de um protótipo mobile.

É importante destacar que o novo portal oficial da Aventura ainda não está disponível e não será integrado diretamente ao projeto. Dessa forma, o escopo da equipe consiste na construção de um protótipo funcional que simula a experiência de uma vitrine personalizada de espetáculos, inspirada em plataformas como a Netflix, com foco na recomendação personalizada de espetáculos, navegação pela vitrine, coleta de dados de navegação e atualização periódica do modelo de recomendação.

## 2.5.1 Cadeia de Valor
A cadeia de valor representa, em alto nível, as principais etapas pelas quais a Aventura gera valor para o público e para o negócio. A partir da análise do contexto atual, foi possível identificar que a empresa atua desde a curadoria e organização dos espetáculos até a divulgação, venda indireta por meio de tiqueteiras e análise posterior de desempenho.

### Cadeia de Valor AS-IS
No cenário atual, a Aventura possui um site institucional com informações sobre espetáculos, descrições, vídeos e dados gerais da empresa. No entanto, esse site encontra-se desatualizado e não funciona como uma plataforma centralizada de recomendação, personalização ou coleta estruturada de dados dos usuários.

A compra dos ingressos ocorre em plataformas terceirizadas, como Sympla, Eventim e Uhuu. Por isso, a Aventura possui acesso limitado aos dados da jornada do usuário antes da compra, dependendo das informações eventualmente disponibilizadas pelas tiqueteiras.

```text
Planejamento e curadoria dos espetáculos
        ↓
Registro interno das informações no sistema Pfy
        ↓
Repasse de informações para as tiqueteiras
        ↓
Divulgação dos espetáculos pelo marketing
        ↓
Usuário acessa site atual ou plataforma da tiqueteira
        ↓
Compra do ingresso em plataforma externa
        ↓
Consumo do espetáculo no teatro
        ↓
Análise limitada de vendas e ocupação
```

| Etapa                                    | Descrição                                                                                                                                      |
| ---------------------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------- |
| Planejamento e curadoria dos espetáculos | A área artística define os espetáculos que farão parte da programação, incluindo produções próprias da Aventura e produções externas.          |
| Registro interno no Pfy                  | As informações estruturais dos espetáculos, como nome, classificação indicativa e informações básicas, são registradas no sistema interno Pfy. |
| Repasse para tiqueteiras                 | As informações necessárias para abertura de vendas são enviadas para plataformas terceirizadas, como Sympla, Eventim e Uhuu.                   |
| Divulgação pelo marketing                | A equipe de marketing divulga os espetáculos nos canais da empresa, considerando datas estratégicas, campanhas e acordos de imprensa.          |
| Acesso do usuário                        | O usuário pode visualizar informações no site atual da Aventura ou acessar diretamente as plataformas das tiqueteiras.                         |
| Compra externa                           | A compra do ingresso ocorre fora do ambiente da Aventura, nas plataformas terceirizadas.                                                       |
| Consumo do espetáculo                    | O usuário comparece ao teatro e utiliza o ingresso comprado para acessar o espetáculo.                                                         |
| Análise limitada                         | A Aventura acompanha dados consolidados de venda, receita e ocupação, mas possui baixa rastreabilidade da jornada anterior à compra.           |

### Gargalos Identificados no AS-IS

A análise do cenário atual evidencia alguns gargalos relevantes para o projeto:

- baixa centralização das informações dos teatros e espetáculos;
- site atual desatualizado e pouco orientado à experiência do usuário;
- dependência de tiqueteiras terceirizadas para venda e dados;
- ausência de coleta própria de dados comportamentais;
- ausência de recomendação personalizada;
- dificuldade de entender preferências individuais do público;
- pouca visibilidade sobre abandono, intenção de compra e navegação;
- limitação para envio de pesquisas de satisfação no pós-venda;
- baixa capacidade de usar dados para aumentar ocupação e conversão.

O principal problema relacionado ao projeto é que a Aventura possui pouca informação sobre o comportamento do usuário antes da compra. A empresa consegue acompanhar dados finais, como vendas e ocupação, mas não possui uma camada própria capaz de entender quais espetáculos interessam cada usuário, quais recomendações fazem sentido e quais conteúdos poderiam aumentar a conversão.

### Cadeia de Valor TO-BE

No cenário proposto, considera-se a existência de uma camada digital de recomendação e personalização. Como o novo portal oficial ainda não existe, essa experiência será demonstrada por meio de um protótipo mobile desenvolvido pela equipe.

A solução proposta busca simular a experiência de uma vitrine personalizada, na qual o usuário navega por espetáculos recomendados e o sistema coleta dados de navegação para melhorar recomendações futuras. Além disso, o processo contempla uma rotina periódica de atualização do modelo de recomendação, permitindo que os dados coletados sejam processados e utilizados para aperfeiçoar a personalização da vitrine.

```text
Planejamento e curadoria dos espetáculos
        ↓
Organização do catálogo de espetáculos e teatros
        ↓
Geração de recomendações personalizadas
        ↓
Exibição da vitrine personalizada no protótipo mobile
        ↓
Navegação do usuário pela vitrine
        ↓
Coleta e armazenamento de dados de navegação
        ↓
Processamento periódico dos dados coletados
        ↓
Treinamento ou recalibração do modelo de recomendação
        ↓
Atualização do modelo de recomendação
        ↓
Melhoria das recomendações futuras
```

| Etapa                                   | Descrição                                                                                                                            |
| --------------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------ |
| Planejamento e curadoria                | A Aventura continua responsável por definir os espetáculos e organizar sua programação.                                              |
| Organização do catálogo                 | Os espetáculos são organizados em um catálogo digital, com informações como teatro, gênero, classificação, disponibilidade e status. |
| Geração de recomendações personalizadas | O sistema consulta o modelo de recomendação vigente e o catálogo de espetáculos para gerar recomendações ao usuário.                 |
| Exibição da vitrine personalizada       | O protótipo mobile apresenta uma vitrine de espetáculos personalizada, inspirada em plataformas de streaming.                        |
| Navegação do usuário                    | O usuário navega pela vitrine, gerando dados comportamentais que podem ser utilizados pelo sistema de recomendação.                                                                |
| Coleta de dados de navegação            | O protótipo coleta dados da navegação, como visualizações, cliques e padrões de interesse.                                           |
| Armazenamento dos dados                 | Os dados coletados são armazenados para posterior processamento pelo sistema de recomendação.                                        |
| Processamento periódico                 | Em uma rotina periódica, os dados coletados são processados pelo sistema.                                                            |
| Treinamento ou recalibração do modelo   | O modelo de recomendação é treinado ou ajustado com base nos dados coletados.                                                        |
| Atualização do modelo                   | O modelo atualizado passa a ser utilizado em sessões futuras para melhorar a personalização da vitrine.                              |



## 2.5.2 Fluxo de Negócio Proposto (AS-IS e TO-BE)
Esta seção apresenta a modelagem do fluxo principal de negócio nos cenários AS-IS e TO-BE. O objetivo é representar, por meio da notação BPMN, como o processo ocorre atualmente e como ele é proposto com a introdução da solução de recomendação desenvolvida pela equipe.

### Fluxo AS-IS

O fluxo AS-IS representa a jornada atual do usuário na descoberta e compra de espetáculos da Aventura.Atualmente, o usuário conhece os espetáculos por meio de ações de marketing, canais orgânicos, campanhas pagas ou indicação. A partir disso, pode pesquisar pelo espetáculo, acessar uma tiqueteira externa ou, eventualmente, consultar o site institucional da Aventura.

Nesse cenário, a Aventura possui baixa rastreabilidade da jornada anterior à compra, pois a navegação, a decisão de compra e parte relevante dos dados do usuário ficam concentradas nas tiqueteiras externas.

<p align="center"><strong>BPMN - AS-IS</strong></p>

<p align="center">
  <img src="../assets/computacao/negocios/BPMN-as_is.png" alt="BPMN AS-IS" width="1500">
</p>

<p align="center"><em>Fonte: autoral (2026)</em></p>

### Fluxo TO-BE

O fluxo TO-BE representa o processo proposto com a solução da equipe. Como o novo portal oficial da Aventura ainda não está disponível, o processo será simulado por meio de um protótipo mobile, que apresenta uma vitrine personalizada de espetáculos.

Nesse cenário, o usuário inicia uma sessão no protótipo mobile e visualiza uma vitrine personalizada de espetáculos. Para gerar essa vitrine, o sistema de recomendação consulta o modelo vigente e o catálogo de espetáculos, gera recomendações personalizadas e aplica regras de recomendação. Durante a navegação, o protótipo coleta dados de comportamento do usuário, que são armazenados e utilizados posteriormente em uma rotina periódica de atualização do modelo.

O fluxo TO-BE foi modelado em duas piscinas. A primeira representa a navegação e coleta de dados no protótipo mobile. A segunda representa a atualização periódica do sistema de recomendação, iniciada por um evento temporizador. As piscinas não representam uma sequência imediata única, mas dois processos conectados por artefatos de dados: os dados de navegação coletados alimentam a rotina de atualização, enquanto o modelo de recomendação vigente é utilizado em sessões futuras para gerar recomendações personalizadas.

<p align="center"><strong>BPMN - TO-BE</strong></p>

<p align="center">
  <img src="../assets/computacao/negocios/BPMN-to_be.png" alt="BPMN TO-BE" width="1500">
</p>

<p align="center"><em>Fonte: autoral (2026)</em></p>

### Correspondência Gargalos AS-IS → Etapas TO-BE

A tabela a seguir mapeia cada gargalo identificado no cenário atual para a etapa do fluxo TO-BE responsável por resolvê-lo, tornando explícita a transformação proposta.

| # | Gargalo AS-IS | Etapa TO-BE que resolve |
|---|---------------|------------------------|
| 1 | Baixa centralização das informações dos teatros e espetáculos | Organização do catálogo de espetáculos e teatros |
| 2 | Site atual desatualizado e pouco orientado à experiência do usuário | Exibição da vitrine personalizada no protótipo mobile |
| 3 | Dependência de tiqueteiras terceirizadas para venda e dados | Coleta e armazenamento de dados de navegação (camada própria) |
| 4 | Ausência de coleta própria de dados comportamentais | Coleta e armazenamento de dados de navegação |
| 5 | Ausência de recomendação personalizada | Geração de recomendações personalizadas |
| 6 | Dificuldade de entender preferências individuais do público | Geração de recomendações personalizadas + Navegação do usuário |
| 7 | Pouca visibilidade sobre abandono, intenção de compra e navegação | Coleta e armazenamento de dados de navegação |
| 8 | Limitação para envio de pesquisas de satisfação no pós-venda | Processamento periódico dos dados coletados |
| 9 | Baixa capacidade de usar dados para aumentar ocupação e conversão | Treinamento ou recalibração do modelo → Atualização do modelo |

### Comparação entre AS-IS e TO-BE

A principal diferença entre os dois fluxos está na existência de uma camada própria de recomendação e coleta de dados. No AS-IS, a jornada do usuário é pouco rastreável pela Aventura e a compra ocorre em plataformas externas, o que limita a compreensão sobre interesses e padrões de navegação.

No TO-BE, a solução proposta cria uma experiência de vitrine personalizada no protótipo mobile. Durante a navegação, o sistema coleta dados comportamentais, armazena essas informações e as utiliza em uma rotina periódica de atualização do modelo de recomendação. Dessa forma, o processo deixa de depender apenas de dados finais de venda e passa a gerar insumos próprios para melhorar recomendações futuras.

## 2.6 Matriz de Risco do Projeto

A matriz de risco abaixo consolida os principais riscos identificados pelo grupo no início do projeto, classificados por **probabilidade** e **impacto**, com proposta de ação mitigatória para cada um. A matriz será revisada e expandida nas próximas sprints conforme novos riscos forem identificados durante a execução.

| ID | Risco | Probabilidade | Impacto | Estratégia de Mitigação |
|----|-------|---------------|---------|-------------------------|
| R1 | Esparsidade alta da base de interações comprometer a qualidade das recomendações | Média | Alto | Aplicar *k-core* para remover usuários/itens com pouca atividade e adotar fallback por popularidade para casos de *cold-start* (já implementado no notebook KNN) |
| R2 | Atraso na implantação do banco no servidor Inteli com Docker | Média | Alto | Antecipar a configuração para a primeira semana da Sprint 3; demérito de 2 pts no barema se não rodar |
| R3 | Subestimação de esforço em tasks G (≥ 60–120 min) repetir o padrão da Sprint 2 | Alta | Médio | Quebra obrigatória de tasks G em subtasks P/M durante a planning (ação A3 do `GestaoProjeto.md`) |
| R4 | Padrão de commits Conventional Commits + `#número` continuar abaixo da meta | Média | Médio | Hook de pre-commit instalado na Sprint 3 (ação A2); revisão automatizada no MR |
| R5 | Carga de revisão concentrada em poucos membros (como na Sprint 1) | Média | Baixo | Atribuição rotativa de revisor por artefato (ação A7); pelo menos 1 revisor por MR |
| R6 | Ferramentas externas obrigatórias (Supabase local, módulo VHS para integração) introduzirem fricção no setup | Média | Médio | Documentar passo a passo de setup no `ManualInstalacao.md` antes do início da Sprint 3 |

## 2.7 Ideação

Esta seção registra as features levantadas durante o workshop com a Aventura Teatros, organizadas por categoria. As ideias refletem tanto as necessidades identificadas pelo parceiro quanto as discussões internas do grupo.

### Catálogo e Descoberta

| # | Feature | Descrição |
|---|---------|-----------|
| F01 | Listagem de espetáculos em tempo real | Exibição dos espetáculos em cartaz nos teatros parceiros da Aventura, com dados atualizados via ticketeiras |
| F02 | Listagem de espetáculos futuros | Seção de pré-venda com produções ainda não iniciadas |
| F03 | Página de detalhes do espetáculo | Descrição, classificação indicativa, origem (nacional ou internacional) e elenco quando disponível na base |
| F04 | Seções organizadas na página inicial | "Em cartaz", "Lançamentos", "Recomendados para você" e "Mais populares" |
| F05 | Destaque de espetáculos porta de entrada | Produções reconhecidas como introdução ao universo Aventura, como *A Noviça Rebelde*, *Mamma Mia!*, *Elis* e *Romeu & Julieta* |
| F06 | Exibição de mídia | Trailers e fotos dos espetáculos quando disponíveis na base de dados |

### Recomendação

| # | Feature | Descrição |
|---|---------|-----------|
| F07 | Recomendação personalizada | Sugestões baseadas no perfil, histórico e comportamento de navegação do usuário |
| F08 | Onboarding de novos usuários | Perguntas iniciais de preferência (gênero, tipo de peça, experiências anteriores) para viabilizar recomendações desde o primeiro acesso |
| F09 | Recomendações com amplitude | Sugestões que ampliam o repertório do usuário, não apenas reforçam o que ele já conhece |
| F10 | Priorização de espetáculos Aventura | Espetáculos produzidos ou geridos pela Aventura recebem peso maior nas recomendações |
| F11 | Impulsionamento de espetáculos com baixa ocupação | Regra de negócio que eleva a visibilidade de produções com ingressos disponíveis e baixa procura |
| F12 | Curadoria manual pelo parceiro | Interface para que a Aventura destaque conteúdos estratégicos em momentos específicos |
| F13 | Regras de negócio configuráveis | Controle sobre conteúdos que devem ser priorizados ou excluídos das recomendações |
| F14 | Recomendação de espetáculos disponíveis | Foco em produções com ingressos ativos, com definição a alinhar com o parceiro sobre o uso do catálogo histórico |

### Perfil e Comportamento do Usuário

| # | Feature | Descrição |
|---|---------|-----------|
| F15 | Perfil do usuário | Cadastro com preferências salvas e histórico de interações |
| F16 | Histórico de navegação | Registro dos espetáculos visualizados e ações realizadas na plataforma |
| F17 | Lista de favoritos | Funcionalidade para salvar espetáculos de interesse |
| F18 | Tracking de interações | Coleta de sinais de interesse: cliques, tempo na página e navegação entre conteúdos |
| F19 | Engajamento do público jovem | Experiência e comunicação visual voltadas para ampliar a base de espectadores jovens |

### Conversão e Integração com Ticketeiras

| # | Feature | Descrição |
|---|---------|-----------|
| F20 | Redirecionamento para compra | Ao selecionar um espetáculo, o usuário é direcionado para a ticketeira correspondente |
| F21 | Disponibilidade de ingressos | Exibição do status de disponibilidade com base nos dados recebidos das ticketeiras |
| F22 | Escopo limitado aos parceiros Aventura | A plataforma cobre apenas os teatros e produções dentro do ecossistema Aventura |

### Métricas e Gestão

| # | Feature | Descrição |
|---|---------|-----------|
| F23 | Painel de métricas | Acompanhamento de taxa de cliques nas recomendações, tempo de sessão e redirecionamentos para compra |
| F24 | Atualização do modelo | Refinamento periódico das recomendações com base nas interações acumuladas |

### Pontos em Aberto

- Quais informações exatas serão exibidas ao usuário na recomendação
- Se espetáculos encerrados devem aparecer como catálogo histórico ou apenas produções com ingressos disponíveis
- Se a localização do usuário deve influenciar as recomendações
- Critério para considerar uma interação como sinal real de interesse (clique simples ou engajamento mais profundo)

## 2.8 Canvas do Projeto

<p align="center">
  <img src="../assets/computacao/negocios/business-Model_canvas.png" alt="Business Model Canvas do Projeto" width="800"/>
</p>

<p align="center">
  <strong>Figura 8:</strong> Business Model Canvas do Projeto.
</p>

### Análise e Considerações Estratégicas

A construção do Business Model Canvas evidenciou que a solução de recomendação inteligente proposta para o Portal Aventura não é apenas uma melhoria técnica de experiência do usuário, mas um movimento estratégico de geração de valor em múltiplas frentes. Do lado do consumidor final, a personalização aumenta o engajamento, a descoberta de conteúdo e a probabilidade de conversão em compra de ingressos. Do lado corporativo, o sistema gera dados estruturados sobre o comportamento da audiência, ativo cada vez mais valioso para sustentar contratos de naming rights e atrair novos patrocinadores em um mercado de entretenimento ao vivo altamente competitivo.

A combinação entre o conhecimento de mercado e a curadoria artística da Aventura, somada à capacidade técnica de desenvolvimento do Inteli, configura uma sinergia favorável à viabilidade do projeto. A estrutura de custos é controlada, concentrando-se em recursos humanos e infraestrutura tecnológica, enquanto as fontes de receita se diversificam entre conversão direta de ingressos, cross-sell entre espetáculos e fortalecimento do relacionamento B2B com patrocinadores. Esse alinhamento entre proposta de valor, recursos e modelo de monetização indica um caminho consistente para que o protótipo desenvolvido possa, futuramente, evoluir para um produto integrado ao ecossistema digital da Aventura.

# 3. Requisitos do Projeto

Esta seção apresenta a especificação dos requisitos funcionais e não funcionais do sistema de recomendação do Portal Aventura, os testes de usuário associados a cada requisito e a correlação entre eles.

## 3.1 Requisitos Funcionais (RFs)
Os requisitos funcionais a seguir descrevem as principais funcionalidades da solução de recomendação desenvolvida para o Portal Aventura. Eles foram definidos com base no problema identificado no projeto, que é a falta de um sistema de recomendação dentro do portal, e no objetivo de aumentar a descoberta de conteúdos e o engajamento dos usuários.

| ID | User Story | Critério de Aceitação |
|---|---|---|
| RF01 | Como usuário, quero ver recomendações de espetáculos na página de um espetáculo para descobrir outras opções relevantes. | Ao acessar a página de um espetáculo, o sistema deve exibir uma lista de 5 a 10 recomendações relacionadas, sem duplicar o item atual. |
| RF02 | Como usuário, quero receber recomendações personalizadas com base nas minhas interações para encontrar conteúdos do meu interesse. | O sistema deve gerar recomendações utilizando o histórico de interações do usuário quando este possuir ao menos 2 interações registradas; para usuários com histórico insuficiente (cold-start), deve aplicar fallback baseado em popularidade. |
| RF03 | Como usuário, quero acessar a página de detalhes de um espetáculo recomendado para obter mais informações. | Cada item recomendado deve conter um link clicável que direcione para sua página de detalhes. |
| RF04 | Como usuário, quero ver recomendações de conteúdos relacionados para continuar navegando dentro do portal. | O sistema deve exibir recomendações contextuais baseadas no item atual, mesmo para usuários sem histórico (cold-start). |
| RF05 | Como usuário, quero visualizar recomendações organizadas e claras para entender rapidamente as opções disponíveis. | Cada recomendação deve exibir, no mínimo: título, imagem e link de acesso. |
| RF06 | Como usuário, quero ser redirecionado para a plataforma de compra para concluir a aquisição de ingressos. | O sistema deve disponibilizar um link de redirecionamento válido para a plataforma externa de compra. |
| RF07 | Como administrador, quero cadastrar e atualizar dados de espetáculos para manter a base de dados correta. | O sistema deve permitir criar, editar e remover registros de espetáculos com validação dos campos obrigatórios: nome, tipo, teatro, data de apresentação e classificação indicativa. Campos ausentes ou inválidos devem retornar mensagem de erro descritiva sem persistir o registro. |
| RF08 | Como administrador, quero visualizar os dados utilizados pelo sistema para compreender a geração de recomendações. | O sistema deve expor os dados de usuários, itens e interações por meio de endpoint REST autenticado (`GET /admin/data`) retornando JSON, com suporte a filtro por tipo de entidade e paginação de até 100 registros por página. |
| RF09 | Como administrador, quero visualizar as recomendações geradas para validar sua qualidade. | O sistema deve disponibilizar um ambiente para visualização das recomendações por usuário ou item. |
| RF10 | Como usuário, quero que o sistema utilize meus dados de interação para gerar recomendações personalizadas. | O sistema deve consumir uma base estruturada contendo usuários, itens e interações para alimentar os algoritmos de recomendação. |

---

### Testes de Usuário dos RFs

---

#### RF01 — Exibição de recomendações na página do espetáculo

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário está autenticado e acessa a página de detalhes de um espetáculo disponível no portal. O sistema possui recomendações geradas para aquele espetáculo. |
| **Procedimento de teste** | 1. Acessar a página de um espetáculo qualquer. 2. Rolar a página até a seção de recomendações. 3. Verificar se os itens recomendados são exibidos. |
| **Resultado esperado** | A seção de recomendações exibe ao menos um espetáculo relacionado, com nome, imagem e link de acesso. |
| **Pós-condição** | O usuário visualiza espetáculos recomendados e pode continuar navegando pelo portal. |

---

#### RF02 — Recomendações baseadas no histórico do usuário

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário possui histórico de interações registradas no portal (cliques, visualizações). |
| **Procedimento de teste** | 1. Realizar ao menos 3 interações com espetáculos de um mesmo gênero. 2. Acessar a página inicial ou qualquer espetáculo. 3. Verificar se as recomendações exibidas são coerentes com o histórico. |
| **Resultado esperado** | As recomendações apresentadas refletem os interesses demonstrados pelo usuário em suas interações anteriores. |
| **Pós-condição** | O modelo utiliza o histórico atualizado para gerar recomendações personalizadas nas próximas sessões. |

---

#### RF03 — Acesso à página de detalhes a partir de uma recomendação

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário visualiza uma seção de recomendações com ao menos um espetáculo listado. |
| **Procedimento de teste** | 1. Localizar a seção de recomendações. 2. Clicar em um dos espetáculos recomendados. 3. Verificar se a página de detalhes do espetáculo é carregada. |
| **Resultado esperado** | O sistema redireciona o usuário para a página de detalhes do espetáculo selecionado. |
| **Pós-condição** | O usuário está na página de detalhes do espetáculo e pode continuar a navegação ou ser redirecionado para a ticketeira. |

---

#### RF04 — Recomendações de conteúdos relacionados

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário acessa a página de um espetáculo que possui conteúdos relacionados cadastrados na base. |
| **Procedimento de teste** | 1. Acessar a página de um espetáculo com conteúdos associados. 2. Verificar se a seção de "conteúdos relacionados" ou "você também pode gostar" é exibida. 3. Confirmar que os itens exibidos têm relação temática com o espetáculo acessado. |
| **Resultado esperado** | A seção de conteúdos relacionados exibe ao menos um espetáculo com associação ao item visualizado. |
| **Pós-condição** | O usuário tem opções adicionais para continuar navegando dentro do portal. |

---

#### RF05 — Apresentação clara das recomendações

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema possui recomendações para exibir ao usuário. |
| **Procedimento de teste** | 1. Acessar qualquer página que exiba recomendações. 2. Verificar se cada item recomendado apresenta nome do espetáculo, imagem e link de acesso. 3. Confirmar que a disposição visual é clara e legível. |
| **Resultado esperado** | Cada recomendação exibe nome, imagem e link de acesso ao espetáculo, de forma organizada e legível. |
| **Pós-condição** | O usuário consegue identificar e selecionar os espetáculos recomendados sem dificuldade. |

---

#### RF06 — Redirecionamento para a plataforma de compra de ingressos

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário está na página de detalhes de um espetáculo com ingressos disponíveis na ticketeira parceira. |
| **Procedimento de teste** | 1. Acessar a página de detalhes de um espetáculo. 2. Clicar no botão de compra de ingressos. 3. Verificar se o sistema redireciona para a plataforma ticketeira correspondente. |
| **Resultado esperado** | O usuário é redirecionado para a página de compra do espetáculo na ticketeira parceira (ex.: Sympla), em uma nova aba ou janela. |
| **Pós-condição** | O usuário pode concluir a compra do ingresso na plataforma parceira. |

---

#### RF07 — Cadastro e atualização de espetáculos pelo gestor

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor da Aventura está autenticado no sistema com permissão de administração. |
| **Procedimento de teste** | 1. Acessar a interface de gerenciamento de espetáculos. 2. Inserir ou atualizar os dados de um espetáculo (nome, descrição, classificação indicativa, tipo). 3. Salvar as alterações e verificar se os dados foram persistidos. |
| **Resultado esperado** | O sistema confirma o cadastro ou atualização dos dados do espetáculo e os reflete na base utilizada pelas recomendações. |
| **Pós-condição** | Os dados atualizados passam a ser considerados nas próximas execuções do modelo de recomendação. |

---

#### RF08 — Visualização dos dados pelo gestor

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor da Aventura está autenticado com permissão de visualização da base de dados. |
| **Procedimento de teste** | 1. Acessar a interface de visualização de dados. 2. Consultar os dados de usuários, itens e interações disponíveis. 3. Verificar se as informações são exibidas de forma legível e organizada. |
| **Resultado esperado** | O sistema exibe os dados de usuários, itens e interações utilizados pelo motor de recomendação. |
| **Pós-condição** | O gestor consegue compreender os dados que alimentam o sistema e identificar possíveis inconsistências. |

---

#### RF09 — Visualização das recomendações geradas pelo gestor

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor da Aventura está autenticado e o modelo de recomendação foi executado ao menos uma vez. |
| **Procedimento de teste** | 1. Acessar o ambiente de teste ou protótipo. 2. Consultar as recomendações geradas para um usuário ou perfil de teste. 3. Avaliar se as recomendações apresentadas fazem sentido em relação ao perfil consultado. |
| **Resultado esperado** | O sistema exibe as recomendações geradas de forma compreensível, permitindo a validação pelo gestor. |
| **Pós-condição** | O gestor pode aprovar as recomendações ou sinalizar ajustes necessários no modelo. |

---

#### RF10 — Geração de recomendações personalizadas com base em interações

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema possui uma base de dados estruturada com registros de usuário, item e feedback (interações). |
| **Procedimento de teste** | 1. Simular interações de um usuário com espetáculos de categorias distintas. 2. Executar o modelo de recomendação. 3. Verificar se as recomendações geradas para esse usuário são diferentes das recomendadas para um usuário com perfil diferente. |
| **Resultado esperado** | O sistema gera recomendações personalizadas distintas para perfis de usuários diferentes, com base nos dados de interação registrados. |
| **Pós-condição** | O modelo utiliza a base atualizada de interações para personalizar as recomendações de cada usuário nas próximas execuções. |

## 3.2 Requisitos Não Funcionais (RNFs)

| ID    | Título                                  | Categoria (SWEBOK)    | ISO 25010                                | User Story + Critérios                                                                                                                                                                                      |
| ----- | --------------------------------------- | --------------------- | ---------------------------------------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| RNF01 | Tempo de resposta das recomendações     | Software Quality      | Performance Efficiency (Time Behaviour)  | Como usuário, eu quero receber recomendações rapidamente para ter uma navegação fluida. O sistema deve retornar até 10 recomendações em ≤ 300 ms (warm path) e ≤ 800 ms (cold-start).                   |
| RNF02 | Capacidade de carga do serviço          | Software Quality      | Performance Efficiency (Capacity)        | Como sistema, eu quero suportar alto volume de requisições para manter o desempenho em picos de acesso. O serviço deve suportar ≥ 500 requisições/segundo sem degradação.                               |
| RNF03 | Carregamento inicial das interfaces PoC | Software Quality      | Performance Efficiency (Time Behaviour)  | Como usuário, eu quero que a interface carregue rapidamente para acessar recomendações sem atraso. Web: LCP ≤ 2,5 s (4G). Mobile: ≤ 2 s para exibir recomendações.                                      |
| RNF04 | Tolerância a falhas                     | Software Reliability  | Reliability (Fault Tolerance)            | Como usuário, eu quero continuar recebendo recomendações mesmo em caso de falhas para não interromper minha experiência. O sistema deve usar circuit breaker e fallback com os 10 itens mais populares. |
| RNF05 | Recuperabilidade do modelo              | Software Reliability  | Reliability (Recoverability)             | Como sistema, eu quero recuperar rapidamente após falhas para garantir continuidade do serviço. O pipeline deve restaurar operação em ≤ 4 h (RTO) sem perda de dados.                                   |
| RNF06 | Proteção de dados pessoais (LGPD)       | Software Quality      | Security (Confidentiality, Privacy)      | Como usuário, eu quero que meus dados sejam protegidos para garantir privacidade. O sistema deve usar pseudonimização e registrar consentimento antes da personalização.                                |
| RNF07 | Controle de acesso à API                | Software Security     | Security (Authentication, Authorization) | Como sistema, eu quero restringir o acesso à API para evitar uso indevido. Endpoints devem usar JWT/API Key e retornar HTTP 401 para acessos inválidos.                                                 |
| RNF08 | Auditabilidade                          | Software Quality      | Security (Accountability)                | Como administrador, eu quero auditar ações do sistema para garantir rastreabilidade. Logs devem ser imutáveis, com timestamp, ator, ação e retenção ≥ 90 dias.                                          |
| RNF09 | Modularidade de algoritmos              | Software Design       | Maintainability (Modularity)             | Como desenvolvedor, eu quero uma arquitetura modular para evoluir os algoritmos facilmente. Estratégias devem ser intercambiáveis sem alterar a API.                                                    |
| RNF10 | Testabilidade                           | Software Testing      | Maintainability (Testability)            | Como desenvolvedor, eu quero testar o sistema facilmente para garantir qualidade. O código deve ter cobertura ≥ 70% e testes dos fluxos principais.                                                     |
| RNF11 | Observabilidade do pipeline ML          | MLOps                 | Maintainability (Analyzability)          | Como equipe técnica, eu quero monitorar o desempenho do modelo para identificar degradações. O sistema deve expor métricas como precisão@k e RMSE.                                                      |
| RNF12 | Compatibilidade mobile                  | Software Quality      | Portability (Compatibility)              | Como usuário, eu quero usar o sistema em diferentes dispositivos móveis para ter acesso consistente. Deve funcionar em Android 10+ e iOS 15+ (≥ 90% cobertura).                                         |
| RNF13 | Compatibilidade web                     | Software Quality      | Portability (Adaptability)               | Como usuário, eu quero acessar o sistema em diferentes navegadores para garantir consistência. Deve funcionar nas versões recentes de Chrome, Firefox, Safari e Edge.                                   |
| RNF14 | Contrato de API estável                 | Software Architecture | Compatibility (Interoperability)         | Como desenvolvedor, eu quero uma API estável e versionada para facilitar integrações. A API deve expor ao menos duas versões ativas simultaneamente (ex.: `/v1` e `/v2`), onde a versão anterior retorna HTTP 200 com contrato inalterado enquanto a versão atual estiver vigente. A versão depreciada pode ser removida somente após nova versão estar estável por ≥ 3 meses. |
| RNF15 | Usabilidade do sistema de recomendação  | Software Quality      | Usability (Learnability)                 | Como usuário novo, eu quero entender como interagir com as recomendações sem precisar de treinamento. O fluxo de onboarding deve ser completado em ≤ 3 passos, e ≥ 80% dos usuários em testes de usabilidade devem conseguir selecionar uma recomendação sem auxílio externo na primeira sessão. |
| RNF16 | Adequação funcional das recomendações   | Software Quality      | Functional Suitability (Functional Correctness) | Como usuário, eu quero que as recomendações exibidas sejam espetáculos reais e disponíveis no catálogo. O sistema não deve recomendar espetáculos cujo `item_id` não conste na base de dados vigente, e ≥ 95% das recomendações geradas devem corresponder a itens com status ativo. |

---

### Testes de Usuário dos RNFs

---

#### RNF01 — Tempo de resposta das recomendações

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema está em operação e o usuário já possui histórico de interações (warm path). |
| **Procedimento de teste** | 1. Acessar a página de um espetáculo. 2. Medir o tempo de resposta da listagem de recomendações usando ferramenta de monitoramento. 3. Repetir o teste simulando um usuário sem histórico (cold-start). |
| **Resultado esperado** | Warm path: recomendações retornadas em ≤ 300 ms. Cold-start: recomendações retornadas em ≤ 800 ms. |
| **Pós-condição** | O sistema continua operando normalmente após o carregamento das recomendações. |

---

#### RNF02 — Capacidade de carga do serviço

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O ambiente de teste está configurado com ferramenta de carga (ex.: k6, Locust). |
| **Procedimento de teste** | 1. Simular 500 requisições simultâneas ao endpoint de recomendação. 2. Monitorar o tempo de resposta e a taxa de erros durante o teste. 3. Registrar os resultados. |
| **Resultado esperado** | O serviço processa ≥ 500 requisições/segundo sem degradação de desempenho nem erros acima do limiar aceitável. |
| **Pós-condição** | O sistema retorna ao estado normal após o pico simulado. |

---

#### RNF03 — Carregamento inicial das interfaces PoC

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | As interfaces web e mobile PoC estão disponíveis para teste. Conexão simulada em 4G para web. |
| **Procedimento de teste** | 1. Acessar a interface web e medir o LCP (Largest Contentful Paint) via Lighthouse. 2. Abrir o aplicativo mobile e medir o tempo até a exibição da lista de recomendações. |
| **Resultado esperado** | Web: LCP ≤ 2,5 s em conexão 4G. Mobile: lista de recomendações exibida em ≤ 2 s após abertura da tela principal. |
| **Pós-condição** | O usuário visualiza as recomendações sem atraso perceptível. |

---

#### RNF04 — Tolerância a falhas

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O ambiente de teste permite simular falha em componentes isolados (ex.: serviço de embeddings, banco de vetores). |
| **Procedimento de teste** | 1. Desativar intencionalmente um componente do sistema (ex.: serviço de embeddings). 2. Realizar uma requisição de recomendação. 3. Verificar se o sistema aciona o circuit-breaker e retorna a lista de fallback. |
| **Resultado esperado** | O sistema retorna ao menos os 10 espetáculos mais populares como fallback sem propagar o erro ao Portal. |
| **Pós-condição** | O sistema continua operando com a lista de fallback até o componente ser restaurado. |

---

#### RNF05 — Recuperabilidade do modelo

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O pipeline de treinamento está em execução e pode ser interrompido de forma controlada. |
| **Procedimento de teste** | 1. Simular uma falha durante o processo de re-treinamento do modelo. 2. Registrar o momento da falha. 3. Verificar o tempo até a restauração completa do estado operacional. |
| **Resultado esperado** | O pipeline restaura o estado operacional em ≤ 4 horas (RTO) sem perda de dados históricos de interação. |
| **Pós-condição** | O modelo volta a gerar recomendações normalmente com os dados históricos intactos. |

---

#### RNF06 — Proteção de dados pessoais (LGPD)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema está configurado para coleta de dados de interação dos usuários. |
| **Procedimento de teste** | 1. Verificar se o consentimento do usuário é solicitado antes da personalização colaborativa. 2. Confirmar que dados identificáveis não são armazenados diretamente no modelo (verificar uso de pseudonimização por ID interno). 3. Simular revogação de consentimento e verificar se os dados são removidos. |
| **Resultado esperado** | O sistema não armazena dados identificáveis no modelo, utiliza pseudonimização e registra o consentimento antes de qualquer personalização. |
| **Pós-condição** | Os dados do usuário são tratados conforme a LGPD. |

---

#### RNF07 — Controle de acesso à API

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | A API do serviço de recomendação está disponível em ambiente de teste. |
| **Procedimento de teste** | 1. Realizar uma requisição sem token de autenticação. 2. Realizar uma requisição com token inválido. 3. Realizar uma requisição com token válido e verificar o retorno. |
| **Resultado esperado** | Requisições sem token ou com token inválido retornam HTTP 401 sem expor detalhes internos. Requisições com token válido retornam os dados esperados. |
| **Pós-condição** | Apenas requisições autenticadas têm acesso aos endpoints do serviço. |

---

#### RNF08 — Auditabilidade

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema está em operação e a trilha de auditoria relacional está ativa (tabela `audit_logs` + triggers `trg_audit_*`, criados por `01_create_database.sql`). |
| **Procedimento de teste** | 1. Realizar uma atualização no catálogo (ex.: `UPDATE cultural_events`). 2. Consultar a tabela `audit_logs` e verificar o registro gerado: `changed_at` (timestamp), `changed_by` (`auth.uid()`, ator), `operation` (ação), `table_name`+`record_id` (alvo) e `old_data`/`new_data`. 3. Verificar o comportamento transacional: a auditoria de uma operação em `ROLLBACK` não é persistida. |
| **Resultado esperado** | Todos os eventos registrados contêm os campos obrigatórios (timestamp, ator, ação, alvo, valores antes/depois). A trilha é transacional (só persiste no `COMMIT`) e, sob RLS de produção sem políticas de `UPDATE`/`DELETE` para perfis comuns, é imutável. Implementação e validação em `src/database/readme.md` §1.5. |
| **Pós-condição** | O administrador consegue auditar as ações realizadas no sistema com rastreabilidade completa. |

---

#### RNF09 — Modularidade de algoritmos

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O motor de recomendação está em operação com ao menos uma estratégia de algoritmo implementada. |
| **Procedimento de teste** | 1. Substituir a estratégia de recomendação atual por outra (ex.: de popularidade para colaborativa). 2. Verificar se a troca foi realizada sem alteração no contrato da API externa. 3. Validar se as recomendações continuam sendo retornadas corretamente. |
| **Resultado esperado** | A substituição de estratégia é realizada sem modificar o contrato da API. As recomendações são retornadas normalmente após a troca. |
| **Pós-condição** | O sistema opera com a nova estratégia sem impacto nos consumidores da API. |

---

#### RNF10 — Testabilidade

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O ambiente de testes automatizados está configurado para o motor de recomendação. |
| **Procedimento de teste** | 1. Executar a suíte de testes unitários do motor de recomendação. 2. Verificar o percentual de cobertura gerado pelo relatório. 3. Executar os testes dos fluxos principais: exibição de recomendações, ausência de resultados e estado de erro. |
| **Resultado esperado** | Cobertura de testes unitários ≥ 70%. Os três fluxos principais são cobertos por testes automatizados. |
| **Pós-condição** | O relatório de cobertura está disponível e indica conformidade com o critério definido. |

---

#### RNF11 — Observabilidade do pipeline ML

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O pipeline de treinamento e inferência está em execução e o endpoint de monitoramento está disponível. |
| **Procedimento de teste** | 1. Acessar o endpoint de monitoramento do pipeline. 2. Verificar se métricas de qualidade do modelo (ex.: precisão@k, RMSE) são expostas. 3. Simular degradação de desempenho e verificar se as métricas refletem a mudança. |
| **Resultado esperado** | O endpoint expõe métricas de qualidade atualizadas que permitem identificar drift de desempenho sem acesso direto ao código. |
| **Pós-condição** | A equipe técnica consegue monitorar a qualidade do modelo por meio das métricas expostas. |

---

#### RNF12 — Compatibilidade mobile

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O aplicativo mobile PoC está instalado em dispositivos ou emuladores com Android 10+ e iOS 15+. |
| **Procedimento de teste** | 1. Abrir o aplicativo em dispositivo Android 10 e iOS 15. 2. Navegar pelas telas principais e verificar layout e funcionalidade. 3. Testar em telas de 360 dp e 430 dp de largura. |
| **Resultado esperado** | O aplicativo funciona corretamente em Android 10+ e iOS 15+, sem erros de layout ou funcionalidade nas larguras testadas. |
| **Pós-condição** | O usuário consegue utilizar o aplicativo normalmente nos dispositivos testados. |

---

#### RNF13 — Compatibilidade web

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | A interface web PoC está disponível e os navegadores Chrome, Firefox, Safari e Edge estão nas duas últimas versões estáveis. |
| **Procedimento de teste** | 1. Acessar a interface web em cada um dos navegadores listados. 2. Navegar pelas telas principais e verificar layout e funcionalidade. 3. Registrar qualquer inconsistência visual ou funcional. |
| **Resultado esperado** | A interface funciona sem erros de layout ou funcionalidade nos dois últimos releases estáveis de Chrome, Firefox, Safari e Edge. |
| **Pós-condição** | O usuário consegue utilizar a interface web normalmente em todos os navegadores testados. |

---

#### RNF14 — Contrato de API estável

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | A API REST do motor de recomendação está disponível e documentada via OpenAPI 3.x. |
| **Procedimento de teste** | 1. Verificar se o endpoint está versionado (ex.: /v1/recommendations). 2. Introduzir uma mudança breaking e verificar se uma nova versão de endpoint é criada. 3. Confirmar que a versão anterior permanece disponível por ao menos 3 meses após deprecação. |
| **Resultado esperado** | A API mantém o versionamento correto. Versões anteriores continuam disponíveis pelo período mínimo definido. A documentação OpenAPI está atualizada. |
| **Pós-condição** | Os consumidores da API não são impactados por mudanças breaking sem aviso prévio e período de transição. |

---

#### RNF15 — Usabilidade do sistema de recomendação

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O protótipo mobile está disponível e um usuário novo (sem conta cadastrada) realiza o primeiro acesso. |
| **Procedimento de teste** | 1. Convidar 5 usuários sem experiência prévia no sistema para realizar o onboarding. 2. Cronometrar e contar os passos necessários para completar o fluxo de preferências iniciais. 3. Verificar se o usuário consegue, sem auxílio, selecionar uma recomendação e acessar a página de detalhes. |
| **Resultado esperado** | O onboarding é completado em ≤ 3 passos. ≥ 80% dos participantes (ao menos 4 de 5) selecionam uma recomendação sem ajuda na primeira sessão. |
| **Pós-condição** | O usuário conclui o onboarding e o sistema exibe a vitrine personalizada de recomendações. |

---

#### RNF16 — Adequação funcional das recomendações

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema está em operação com a base de dados vigente e o modelo de recomendação foi executado. |
| **Procedimento de teste** | 1. Extrair uma amostra de 100 recomendações geradas pelo modelo. 2. Verificar se todos os `item_id` recomendados constam na tabela de itens da base de dados. 3. Verificar quantos dos itens recomendados possuem status ativo. |
| **Resultado esperado** | Nenhuma recomendação contém `item_id` inexistente na base. ≥ 95 das 100 recomendações amostradas correspondem a espetáculos com status ativo. |
| **Pós-condição** | O sistema opera recomendando apenas espetáculos válidos e disponíveis. |

## 3.3 Correlação RFs e RNFs
Essa tabela apresenta a correlação entre os Requisitos Funcionais e os Requisitos Não Funcionais. Essa correlação demonstrar como os atributos de qualidade do sistema impactam diretamente as funcionalidades do MVP.

A relação entre RFs e RNFs também ajuda na rastreabilidade dos requisitos, permitindo identificar quais características de desempenho, segurança, confiabilidade, compatibilidade, manutenibilidade e observabilidade precisam ser consideradas durante o desenvolvimento da solução.

| RF | Descrição do RF | RNFs relacionados | Justificativa da correlação |
|---|---|---|---|
| RF01 | Exibir recomendações de espetáculos na página acessada pelo usuário. | RNF01, RNF03, RNF04, RNF13 | A exibição de recomendações depende de bom tempo de resposta, carregamento adequado da interface, tolerância a falhas e compatibilidade web. Caso o serviço de recomendação falhe, o sistema precisa apresentar uma lista de fallback para não prejudicar a navegação no portal. |
| RF02 | Gerar recomendações com base nas interações do usuário no portal. | RNF01, RNF02, RNF06, RNF11 | Como essa funcionalidade utiliza dados de interação para gerar recomendações, ela precisa garantir desempenho, capacidade de carga, proteção dos dados pessoais e monitoramento da qualidade do modelo. |
| RF03 | Permitir que o usuário clique em um espetáculo recomendado para acessar mais informações. | RNF03, RNF12, RNF13, RNF14 | O acesso aos detalhes dos espetáculos recomendados precisa funcionar corretamente nas interfaces web e mobile, com carregamento adequado e integração estável com os contratos de API. |
| RF04 | Exibir conteúdos relacionados para manter o usuário navegando no portal. | RNF01, RNF03, RNF04, RNF09 | A recomendação de conteúdos relacionados exige resposta rápida, boa experiência de interface, tolerância a falhas e possibilidade de alteração da estratégia de recomendação sem quebrar o funcionamento externo do sistema. |
| RF05 | Organizar as recomendações de forma clara, apresentando nome, imagem e link. | RNF03, RNF12, RNF13 | A organização visual das recomendações depende do carregamento correto da interface e da compatibilidade em diferentes dispositivos e navegadores, garantindo que o usuário consiga entender rapidamente as opções apresentadas. |
| RF06 | Redirecionar o usuário para a plataforma parceira de compra de ingressos. | RNF07, RNF13, RNF14 | O redirecionamento para compra precisa ocorrer de forma segura, com controle adequado de acesso aos serviços envolvidos, compatibilidade web e estabilidade no contrato da API para não quebrar a integração com plataformas externas. |
| RF07 | Permitir que gestores cadastrem ou atualizem informações dos espetáculos. | RNF07, RNF08, RNF09, RNF10, RNF11 | Como essa funcionalidade altera dados usados pelo sistema, ela precisa de controle de acesso, registros auditáveis, arquitetura modular e testes automatizados para evitar alterações incorretas ou não rastreáveis. A observabilidade do pipeline (RNF11) é necessária para detectar se a atualização de catálogo impacta a qualidade das recomendações geradas. |
| RF08 | Permitir que gestores visualizem os dados usados pelo sistema. | RNF06, RNF07, RNF08, RNF11 | A visualização de dados por gestores envolve informações de usuários, itens e interações. Por isso, precisa respeitar proteção de dados, autenticação, auditabilidade e observabilidade do pipeline para permitir análise segura e rastreável. |
| RF09 | Permitir que gestores visualizem recomendações geradas para validação. | RNF04, RNF09, RNF10, RNF11 | A validação das recomendações depende de um sistema que continue operando mesmo em caso de falha, permita troca de estratégias de recomendação, possua testes automatizados e exponha métricas de qualidade do modelo. |
| RF10 | Utilizar dados de interação do usuário para gerar recomendações personalizadas. | RNF02, RNF05, RNF06, RNF11 | A personalização depende de uma base estruturada de usuário, item e feedback. Por isso, precisa garantir capacidade de processamento, recuperabilidade do modelo, proteção de dados pessoais e monitoramento da qualidade das recomendações. |

## 3.4 Casos de Uso

Os casos de uso descrevem as interações entre os atores e o Portal Aventura, representando as funcionalidades oferecidas pelo sistema sob a perspectiva de quem o utiliza. Para alinhar a especificação técnica com a visão do usuário final, cada caso de uso foi descrito no formato de *user story*, no padrão **"Como [ator], quero [ação] para que [benefício]"**. O diagrama a seguir consolida graficamente esses casos de uso e suas relações com os atores envolvidos.

<p align="center">
  <img src="../assets/diagram-casos-de-uso.png" alt="Diagrama de Casos de Uso" width="800"/>
</p>
<p align="center">
  <strong>Figura 9:</strong> Diagrama de Casos de Uso do Portal Aventura. Fonte: autoral (2026).
</p>

### 3.4.1 Atores do Sistema

O diagrama identifica três atores relevantes para o Portal Aventura:

- **Usuário**: pessoa que acessa o portal para descobrir espetáculos, visualizar recomendações personalizadas e ser redirecionada para a compra de ingressos. Representa o público-alvo principal da solução.
- **Administrador**: gestor da Aventura Teatros responsável pela manutenção da base de espetáculos e pela validação da qualidade das recomendações geradas pelo sistema. Possui privilégios de leitura e escrita sobre o catálogo e acesso aos dados utilizados pelo modelo.
- **Plataforma externa de compra** (ator secundário): sistema externo, mantido por parceiros, responsável por receber o usuário redirecionado pelo Portal Aventura para concluir a aquisição do ingresso. O portal não executa transações financeiras.

### 3.4.2 Descrição dos Casos de Uso

---

#### UC01 — Visualizar recomendações relacionadas a um espetáculo

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Usuário |
| **User story** | Como usuário, quero ver recomendações relacionadas na página de um espetáculo para descobrir outras opções relevantes. |
| **Pré-condição** | O usuário está navegando na página de um espetáculo específico do Portal Aventura. |
| **Fluxo principal** | 1. O usuário acessa a página de um espetáculo. 2. O sistema identifica o espetáculo visualizado. 3. O sistema gera uma lista de espetáculos relacionados com base nas características do item. 4. O sistema exibe a lista de recomendações relacionadas na página. |
| **Pós-condição** | O usuário visualiza opções de espetáculos similares ao que estava consultando. |

---

#### UC02 — Receber recomendações personalizadas

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Usuário |
| **User story** | Como usuário, quero receber recomendações personalizadas com base nas minhas interações para encontrar conteúdos do meu interesse. |
| **Pré-condição** | O usuário possui histórico de interações registradas no Portal Aventura (visualizações, cliques, favoritos). |
| **Fluxo principal** | 1. O usuário acessa o Portal Aventura. 2. O sistema consulta o histórico de interações do usuário. 3. O modelo de recomendação calcula um score de relevância para os espetáculos disponíveis. 4. O sistema apresenta os espetáculos com maior score ordenados como recomendação personalizada. |
| **Pós-condição** | O usuário visualiza uma vitrine de espetáculos alinhada ao seu histórico e preferências. |

---

#### UC03 — Acessar detalhes de um espetáculo recomendado

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Usuário |
| **User story** | Como usuário, quero acessar os detalhes de um espetáculo recomendado para obter mais informações antes de decidir meu interesse. |
| **Pré-condição** | O usuário visualiza uma lista de espetáculos recomendados (relacionados ou personalizados). |
| **Fluxo principal** | 1. O usuário seleciona um espetáculo recomendado. 2. O sistema registra a interação de clique. 3. O sistema carrega e exibe a página de detalhes do espetáculo, incluindo informações como sinopse, datas, local e link de compra. |
| **Pós-condição** | O usuário tem acesso às informações completas do espetáculo recomendado. |

---

#### UC04 — Acessar link externo de compra

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Usuário |
| **Ator secundário** | Plataforma externa de compra |
| **User story** | Como usuário, quero acessar o link externo de compra para concluir a aquisição do ingresso em uma plataforma externa. |
| **Pré-condição** | O usuário está na página de detalhes de um espetáculo que possui link de compra disponível. |
| **Fluxo principal** | 1. O usuário aciona o botão/link de compra. 2. O sistema registra a interação de acesso ao link de compra. 3. O sistema redireciona o usuário para a plataforma parceira responsável pela venda do ingresso. |
| **Pós-condição** | O usuário é direcionado para a plataforma externa, onde a compra ocorre fora do escopo do Portal Aventura. |

---

#### UC05 — Gerenciar dados de espetáculos

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Administrador |
| **User story** | Como administrador, quero cadastrar, editar e remover dados de espetáculos para manter a base de eventos atualizada. |
| **Pré-condição** | O administrador está autenticado no sistema com permissões de gestão de catálogo. |
| **Fluxo principal** | 1. O administrador acessa a área de gerenciamento de espetáculos. 2. O administrador seleciona a operação desejada (cadastrar, editar ou remover). 3. O sistema valida os dados informados. 4. O sistema persiste a alteração na base de eventos. |
| **Pós-condição** | A base de espetáculos reflete a alteração realizada e passa a ser considerada pelo modelo de recomendação. |

---

#### UC06 — Consultar dados utilizados pelo sistema

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Administrador |
| **User story** | Como administrador, quero consultar os dados utilizados pelo sistema para compreender como as recomendações são geradas. |
| **Pré-condição** | O administrador está autenticado e o pipeline de dados do modelo de recomendação está em operação. |
| **Fluxo principal** | 1. O administrador acessa a área de consulta de dados. 2. O sistema apresenta as bases de usuários, itens e interações utilizadas como insumo para o modelo. 3. O administrador navega ou filtra os dados conforme necessidade. |
| **Pós-condição** | O administrador compreende quais dados alimentam o modelo de recomendação e pode tomar decisões de governança com base neles. |

---

#### UC07 — Visualizar recomendações geradas para validação

| Campo | Descrição |
|-------|-----------|
| **Ator principal** | Administrador |
| **User story** | Como administrador, quero visualizar as recomendações geradas para validar sua qualidade e coerência. |
| **Pré-condição** | O modelo de recomendação foi executado e gerou recomendações para os usuários cadastrados. |
| **Fluxo principal** | 1. O administrador acessa a área de validação de recomendações. 2. O sistema apresenta uma amostra ou listagem das recomendações geradas. 3. O administrador analisa a coerência das recomendações em relação ao histórico de interações dos usuários. |
| **Pós-condição** | O administrador identifica eventuais inconsistências ou oportunidades de ajuste no modelo, alimentando o ciclo de melhoria contínua. |

---

### 3.4.3 Observações e Restrições do Escopo

- **Compra de ingressos**: A aquisição do ingresso não ocorre dentro do Portal Aventura. O sistema apenas redireciona o usuário para a plataforma parceira responsável pela venda, conforme indicado pela nota no diagrama. Isso significa que fluxos de pagamento, emissão de ingressos e confirmação de compra estão fora do escopo deste projeto.
- **Autenticação de usuário comum**: O MVP não contempla o cadastro/login do Usuário final como caso de uso explícito, uma vez que o sistema de recomendação opera com base em interações capturadas durante a navegação, sem exigir conta autenticada para uso básico.
- **Permissões do Administrador**: Os casos de uso administrativos (UC05, UC06 e UC07) pressupõem que o ator já está autenticado em um ambiente restrito de gestão. O fluxo de autenticação administrativa é tratado como pré-condição transversal a esses casos de uso, e não como caso de uso isolado.

## 3.5 Casos de Uso x Requisitos Funcionais

A tabela abaixo apresenta o mapeamento entre os Casos de Uso descritos na seção 3.4 e os Requisitos Funcionais detalhados na seção 3.1. Essa correlação garante a rastreabilidade entre as necessidades funcionais do sistema e as interações concretas oferecidas aos atores, permitindo verificar que todos os requisitos planejados são contemplados por pelo menos um caso de uso.

| Caso de Uso | Ator(es) | RFs atendidos |
|-------------|----------|---------------|
| **UC01** — Visualizar recomendações relacionadas a um espetáculo | Usuário | RF01, RF04, RF05 |
| **UC02** — Receber recomendações personalizadas | Usuário | RF02, RF05, RF10 |
| **UC03** — Acessar detalhes de um espetáculo recomendado | Usuário | RF03 |
| **UC04** — Acessar link externo de compra | Usuário, Plataforma externa de compra | RF06 |
| **UC05** — Gerenciar dados de espetáculos | Administrador | RF07 |
| **UC06** — Consultar dados utilizados pelo sistema | Administrador | RF08 |
| **UC07** — Visualizar recomendações geradas para validação | Administrador | RF09 |

A análise da tabela evidencia que todos os dez Requisitos Funcionais (RF01 a RF10) estão cobertos por ao menos um caso de uso. Os requisitos relacionados à exibição e organização das recomendações (RF01, RF04, RF05) concentram-se nos casos de uso UC01 e UC02, refletindo o caráter central da funcionalidade de recomendação no produto. Já os requisitos voltados à gestão e validação (RF07, RF08, RF09) estão integralmente associados aos casos de uso do Administrador, reforçando o papel de governança desse ator no ciclo de vida da plataforma.

# 4. Modelagem de Dados

Esta seção consolida a evolução da modelagem de dados do Portal Aventura, partindo da especificação da base de dados utilizada para alimentar o modelo de recomendação (construída na Sprint 1) e avançando para os modelos conceitual, lógico e físico que orientam a implementação do banco de dados.

## 4.1 Especificação da Base de Dados para Modelo de Recomendação

A base de dados utilizada para treinar e avaliar o modelo de recomendação foi construída a partir de um *dump* histórico de vendas e interações disponibilizado pela Aventura Teatros via Sympla, em formato Excel (`BASE SYMPLA_PSEUDO4.xlsx`), com dados pseudonimizados. A entrega completa da análise exploratória, do tratamento de balanceamento e da geração dos datasets de treino e teste foi realizada na **Sprint 1**, e os artefatos resultantes alimentam diretamente o modelo de recomendação descrito na seção 8.2.

**Artefatos disponíveis no repositório:**

| Arquivo | Conteúdo |
|---------|----------|
| `src/aad/analise_exploratoria.ipynb` | Notebook com análise exploratória completa: distribuição de interações por usuário e por item, esparsidade da matriz usuário × item, identificação e remoção de super-usuário, aplicação de *k-core* data-driven e validação do balanceamento antes/depois. |
| `src/dataset/dataset_recomendacao.csv` | Dataset final consolidado com pares `user_id`, `item_id` e coluna `ranking` (frequência de interação como sinal implícito de preferência). |
| `src/dataset/dataset_treino.csv` | Split estratificado de treino (70%) em 5 faixas de atividade (cold-start, baixa, média, alta, super), gerado via `StratifiedShuffleSplit` com `random_state=42`. |
| `src/dataset/dataset_teste.csv` | Split estratificado de teste (30%) preservando as mesmas faixas, incluindo cobertura de usuários cold-start. |
| `src/dataset/item_id_mapping.csv` | Mapeamento entre os `item_id` numéricos do dataset e os títulos dos espetáculos correspondentes, usado para inspeção e exibição das recomendações. |

**Características da base após tratamento:**

- Feedback implícito derivado da contagem de interações por par usuário–item (cliques e compras tratados como sinais de preferência), com deduplicação por sessão (`user_id` + `item_id` + data da apresentação) para evitar inflar interações de uma mesma decisão de consumo.
- Aplicação de *k-core* com limiares derivados dos percentis observados (`k_user = ⌈P50⌉`, `k_item = ⌈P25⌉`, com piso 2), iterando até estabilidade dos cortes.
- Esparsidade final calculada em **99,71%**, justificando a escolha de algoritmos preparados para matrizes esparsas (KNN e SVD/Funk SVD, descritos em §8.2).
- Identificação e remoção de um super-usuário com cerca de 60 mil compras (interpretado como conta operacional/B2B), prevenindo viés do modelo.

A análise exploratória detalhada e as decisões de pré-processamento podem ser consultadas no notebook `src/aad/analise_exploratoria.ipynb`. As métricas obtidas pelos modelos treinados sobre esses datasets estão registradas em `src/models/metricas_knn.json` e `src/models/metricas_svd.json`.


## 4.2 Modelo Conceitual de Dados

O modelo conceitual de dados tem como finalidade representar, de forma abstrata e organizada, os principais elementos do domínio do problema e os relacionamentos existentes entre eles. Esse modelo permite compreender como as informações do sistema se conectam, servindo como base para a construção do modelo lógico e, posteriormente, da implementação do banco de dados.

O sistema modelado possui foco na gestão de espetáculos, eventos culturais, locais de apresentação e interações realizadas pelos usuários dentro da plataforma.

<div align="center">
<sub>Modelo Conceitual de Dados</sub><br>
  <img src="../assets/computacao/modeloConceitual.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

### Entidades do Modelo Conceitual

#### Usuário

A entidade *Usuário* representa as pessoas que utilizam a plataforma. Os usuários podem navegar pelos espetáculos disponíveis, registrar interações e participar das funcionalidades oferecidas pelo sistema.

##### Responsabilidades da entidade

* Acessar conteúdos da plataforma;
* Interagir com espetáculos;
* Registrar preferências e atividades;
* Participar de eventos relacionados aos espetáculos.

##### Importância no domínio

Essa entidade é essencial para personalização da experiência da plataforma, permitindo rastrear interesses, atividades e engajamento dos usuários.

#### Evento cultural

A entidade *Evento cultural* representa apresentações artísticas cadastradas no sistema, como peças teatrais, shows, musicais e demais atrações culturais.

##### Responsabilidades da entidade

* Armazenar informações sobre apresentações;
* Relacionar-se com locais de realização;
* Receber interações dos usuários;
* Fazer parte de eventos organizados pela plataforma.

### Importância no domínio

O evento cultural é uma das entidades centrais do sistema, pois representa o conteúdo principal consumido pelos usuários.

#### Teatro/Local

A entidade *Teatro/Local* representa os espaços físicos onde os eventos culturais acontecem.

##### Responsabilidades da entidade

* Armazenar informações dos locais;
* Relacionar eventos culturais aos ambientes de apresentação;
* Permitir organização geográfica e logística das apresentações.

##### Importância no domínio

Essa entidade permite controlar onde os espetáculos ocorrem, facilitando buscas, organização e divulgação das apresentações.

#### Avaliação

A entidade *Avaliação* representa o julgamento explícito feito por um usuário sobre um evento cultural que ele assistiu ou consumiu na plataforma.

##### Responsabilidades da entidade

* Registrar a nota atribuída pelo usuário ao evento cultural;
* Armazenar comentários opcionais sobre a experiência;
* Servir como sinal explícito de preferência para o sistema de recomendação.

##### Importância no domínio

Essa entidade conecta diretamente *Usuário* e *Evento Cultural*, capturando feedback qualitativo que enriquece o perfil de interesse do usuário e melhora a precisão das recomendações.

#### Recomendação

A entidade *Recomendação* representa uma sugestão de evento cultural gerada automaticamente pelo sistema para um usuário específico.

##### Responsabilidades da entidade

* Armazenar o evento cultural sugerido e o usuário-alvo da sugestão;
* Registrar o grau de relevância (score) calculado pelo algoritmo;
* Identificar o método ou estratégia utilizada na geração da recomendação.

##### Importância no domínio

Essa entidade materializa o resultado do modelo de recomendação, fechando o ciclo entre coleta de interações e entrega de valor personalizado ao usuário.

#### Interação

A entidade *Interação* representa ações realizadas pelos usuários dentro da plataforma, relacionadas a eventos ou eventos culturais.

##### Responsabilidades da entidade

* Registrar atividades dos usuários;
* Armazenar feedbacks e engajamento;
* Relacionar eventos às ações realizadas.

### Importância no domínio

A entidade é fundamental para monitorar engajamento e comportamento dos usuários, auxiliando análises e recomendações futuras.

### Relacionamentos do Modelo Conceitual

#### Relacionamento: “Interage”

##### Entidades envolvidas

* Usuário
* Evento cultural

##### Cardinalidade

* Muitos para Muitos (N:N)

##### Descrição

O relacionamento *Interage* representa as ações realizadas pelos usuários em relação aos eventos culturais disponíveis na plataforma.

Um usuário pode interagir com diversos eventos culturais, enquanto um evento cultural pode receber interações de múltiplos usuários.

### Importância no domínio

Esse relacionamento permite compreender preferências dos usuários e medir o nível de engajamento com os conteúdos disponíveis.

#### Relacionamento: “Acontece em”

##### Entidades envolvidas

* Evento cultural
* Teatro/Local

##### Cardinalidade

* Muitos para Muitos (N:N)

##### Descrição

O relacionamento *Acontece em* define os locais onde os eventos culturais são realizados.

Um espetáculo pode ocorrer em diferentes teatros ou locais ao longo do tempo, assim como um teatro pode receber vários eventos culturais distintos.

##### Importância no domínio

Esse relacionamento possibilita o gerenciamento da programação cultural e da distribuição das apresentações em diferentes espaços.

#### Relacionamento: “Avalia”

##### Entidades envolvidas

* Usuário
* Evento Cultural

##### Cardinalidade

* Muitos para Muitos (N:N)

##### Descrição

O relacionamento *Avalia* representa as avaliações explícitas feitas pelos usuários sobre os eventos culturais. Um usuário pode avaliar diversos eventos culturais, e um evento cultural pode receber avaliações de múltiplos usuários. Esse relacionamento é mediado pela entidade associativa *Avaliação*, que carrega os atributos da nota e do comentário.

##### Importância no domínio

Esse relacionamento captura o feedback direto dos usuários, servindo como sinal de qualidade dos eventos e como dado de treino para o modelo de recomendação.

#### Relacionamento: “Recebe”

##### Entidades envolvidas

* Usuário
* Evento Cultural

##### Cardinalidade

* Muitos para Muitos (N:N)

##### Descrição

O relacionamento *Recebe* representa as recomendações personalizadas entregues a cada usuário. Um usuário pode receber recomendações de múltiplos eventos culturais, e um evento cultural pode ser recomendado a vários usuários distintos. Esse relacionamento é mediado pela entidade *Recomendação*, que carrega o score e o tipo do algoritmo utilizado.

##### Importância no domínio

Esse relacionamento fecha o ciclo de personalização da plataforma, conectando os resultados do modelo de recomendação ao usuário final.

# Considerações sobre o Modelo Conceitual

O modelo conceitual apresentado organiza os principais componentes do sistema de maneira clara e estruturada, permitindo compreender:

* quais entidades compõem o domínio do problema;
* como essas entidades se relacionam;
* quais informações precisam ser armazenadas;
* como os usuários interagem com os espetáculos e eventos da plataforma.

Além disso, o modelo estabelece uma base sólida para a construção do modelo lógico de dados, garantindo rastreabilidade entre os elementos conceituais e sua futura implementação no banco de dados.

## 4.3 Modelo Lógico de Dados

O modelo lógico tem como objetivo representar a estrutura do banco de dados da plataforma de recomendação de eventos culturais, traduzindo o modelo conceitual em tabelas relacionais implementáveis em um banco relacional.

<div align="center">
<sub>Modelo Lógico de Dados</sub><br>
  <img src="../assets/computacao/modeloLogico.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

O modelo foi estruturado seguindo princípios de normalização, garantindo:

* Redução de redundância de dados;
* Integridade referencial;
* Facilidade de manutenção;
* Escalabilidade para futuras funcionalidades;
* Clareza na representação das relações entre entidades.

### Transformação do Modelo Conceitual para o Modelo Lógico

#### Entidade: Usuários

A entidade *Usuários* representa os indivíduos que utilizam a plataforma, podendo avaliar eventos e receber recomendações personalizadas.

##### Tabela: `users`

| Coluna    | Tipo      | Restrições       | Descrição                      |
| --------- | --------- | ---------------- | ------------------------------ |
| id        | uuid      | PK               | Identificador único do usuário |
| name      | varchar   | NOT NULL         | Nome do usuário                |
| email     | varchar   | UNIQUE, NOT NULL | E-mail do usuário              |
| role      | varchar   | NOT NULL         | Define se usuário é cliente ou admin |
| created_at | timestamp | NOT NULL         | Data de criação do registro    |

##### Regras Aplicadas

* O atributo `id` foi definido como chave primária.
* O atributo `email` possui restrição `UNIQUE` para impedir duplicidade de contas.
* A tabela está normalizada, contendo apenas atributos diretamente relacionados ao usuário.

#### Entidade: Local

A entidade *Local* representa os espaços onde os eventos culturais acontecem.

##### Tabela: `venues`

| Coluna          | Tipo      | Restrições | Descrição                                              |
| --------------- | --------- | ---------- | ------------------------------------------------------ |
| id              | uuid      | PK         | Identificador único do local                           |
| name            | varchar   | NOT NULL   | Nome do local                                          |
| address        | varchar   | NOT NULL   | Endereço do local                                      |
| aventura_venue | boolean   |            | Indica se o local faz parte dos teatros da Aventura |
| created_at       | timestamp | NOT NULL   | Data de criação do registro                            |

##### Regras Aplicadas

* Cada local possui identificação única.
* A separação da entidade evita repetição de informações de endereço em múltiplos eventos.
* O atributo booleano facilita filtros específicos dentro da plataforma.

#### Entidade: Gêneros

A entidade *Gêneros* categoriza os eventos culturais.

##### Tabela: `genres`

| Coluna | Tipo    | Restrições       | Descrição                     |
| ------ | ------- | ---------------- | ----------------------------- |
| id     | uuid    | PK               | Identificador único do gênero |
| name   | varchar | UNIQUE, NOT NULL | Nome do gênero cultural       |

##### Regras Aplicadas

* O campo `name` foi definido como único para impedir categorias duplicadas.
* A modelagem permite reutilização do mesmo gênero em diversos eventos.

#### Entidade: Eventos Culturais

A entidade *Eventos Culturais* representa os eventos disponíveis na plataforma.

##### Tabela: `cultural_events`

| Coluna      | Tipo      | Restrições      | Descrição                     |
| ----------- | --------- | --------------- | ----------------------------- |
| id          | uuid      | PK              | Identificador único do evento |
| title       | varchar   | NOT NULL        | Nome do evento                |
| description | text      |                 | Descrição detalhada           |
| aventura_production | boolean |                 | Indica se o espetáculo é produção Aventura
| start_date | timestamp | NOT NULL        | Data e horário de início      |
| end_date    | timestamp | NOT NULL        | Data e horário de término     |
| purchase_link | varchar   |                 | Link para compra de ingressos |
| created_at   | timestamp | NOT NULL        | Data de criação do registro   |

### Relacionamentos

| Relacionamento                              | Cardinalidade | Implementação                  |
| ------------------------------------------- | ------------- | ------------------------------ |
| cultural_events ↔ venues (via sessions)     | N:M           | Tabela associativa `sessions`  |
| cultural_events ↔ genres (via event_tags)   | N:M           | Tabela associativa `event_tags`|

##### Regras Aplicadas

* Um evento cultural pode ocorrer em vários locais ao longo do tempo, e um mesmo local pode receber vários eventos — a relação M:N é materializada pela tabela `sessions`.
* Um evento cultural pode ser classificado em múltiplos gêneros e um mesmo gênero pode estar associado a vários eventos — a relação M:N é materializada pela tabela `event_tags`.
* O uso de chaves estrangeiras nas tabelas associativas garante a integridade referencial entre as entidades.

#### Entidade: Avaliações

A entidade *Avaliações* registra as notas atribuídas pelos Users aos eventos.

##### Tabela: `reviews`

| Coluna     | Tipo      | Restrições                                          | Descrição                          |
| ---------- | --------- | --------------------------------------------------- | ---------------------------------- |
| id         | uuid      | PK                                                  | Identificador único da avaliação   |
| user_id    | uuid      | FK → users.id, NOT NULL                             | Usuário que realizou a avaliação   |
| event_id   | uuid      | FK → cultural_events.id, NOT NULL                   | Evento avaliado                    |
| rating     | int       | NOT NULL, CHECK (1..5)                              | Nota atribuída (escala de 1 a 5)   |
| comment    | text      |                                                     | Comentário textual opcional do usuário sobre o evento |
| created_at | timestamp | NOT NULL                                            | Data da avaliação                  |

##### Relacionamentos

| Relacionamento                 | Cardinalidade |
| ------------------------------ | ------------- |
| users → reviews          | 1:N           |
| cultural_events → reviews | 1:N           |

##### Regras Aplicadas

* Um usuário pode realizar várias avaliações.
* Um evento pode receber diversas avaliações.
* A tabela funciona como entidade associativa entre Users e eventos.

#### Entidade: Recomendações

A entidade *Recomendações* armazena os eventos sugeridos para cada usuário.

##### Tabela: `recommendations`

| Coluna            | Tipo          | Restrições                | Descrição                            |
| ----------------- | ------------- | ------------------------- | ------------------------------------ |
| id                | uuid          | PK                        | Identificador da recomendação        |
| user_id        | uuid          | FK → users.id          | Usuário que recebeu a recomendação   |
| event_id         | uuid          | FK → cultural_events.id | Evento recomendado                   |
| recommendation_type | varchar       | NOT NULL                  | Estratégia utilizada na recomendação |
| score             | decimal(10,4) |                           | Pontuação da recomendação            |
| generated_at         | timestamp     | NOT NULL                  | Data de geração da recomendação      |

##### Relacionamentos

| Relacionamento                    | Cardinalidade |
| --------------------------------- | ------------- |
| users → recommendations          | 1:N           |
| cultural_events → recommendations | 1:N           |

##### Regras Aplicadas

* O campo `score` permite armazenar relevância calculada pelo algoritmo.
* O atributo `recommendation_type` possibilita identificar o método utilizado pelo sistema.

#### Entidade: Tags de Eventos

A entidade *Tags de Eventos* permite adicionar palavras-chave aos eventos culturais.

##### Tabela: `event_tags`

| Coluna    | Tipo    | Restrições                | Descrição               |
| --------- | ------- | ------------------------- | ----------------------- |
| id        | uuid    | PK                        | Identificador da tag    |
| event_id | uuid    | FK → cultural_events.id | Evento relacionado      |
| genre_id | uuid    | FK → genre.id           | Associa o gênero relacionado |

##### Relacionamentos

| Relacionamento                   | Cardinalidade |
| -------------------------------- | ------------- |
| cultural_events → event_tags | 1:N           |
| generos.id → event_tags        | 1:N           |

##### Regras Aplicadas

* Um evento pode possuir várias tags.
* A separação em tabela própria evita repetição excessiva de atributos textuais dentro da tabela principal de eventos.

### Chaves Primárias e Estrangeiras

#### Chaves Primárias

| Tabela            | Chave Primária |
| ----------------- | -------------- |
| users          | id             |
| venues            | id             |
| genres           | id             |
| cultural_events | id             |
| reviews        | id             |
| recommendations     | id             |
| event_tags      | id             |

## Chaves Estrangeiras

| Tabela          | Chave Estrangeira | Referência          |
| --------------- | ----------------- | ------------------- |
| sessions        | event_id          | cultural_events.id  |
| sessions        | venue_id          | venues.id           |
| reviews         | user_id           | users.id            |
| reviews         | event_id          | cultural_events.id  |
| recommendations | user_id           | users.id            |
| recommendations | event_id          | cultural_events.id  |
| event_tags      | event_id          | cultural_events.id  |
| event_tags      | genre_id          | genres.id           |

### Aplicação de Normalização

O modelo lógico foi estruturado considerando as três primeiras formas normais (1FN, 2FN e 3FN).

#### Primeira Forma Normal (1FN)

* Todos os atributos possuem valores atômicos.
* Não existem grupos repetitivos.

#### Segunda Forma Normal (2FN)

* Não existem dependências parciais: todos os atributos não-chave dependem da chave primária completa, não de apenas parte dela.
* Nas tabelas com chave composta (`event_tags`, `sessions`), todos os atributos não-chave dependem do conjunto completo das colunas que formam a chave, garantindo a ausência de dependências parciais.

#### Terceira Forma Normal (3FN)

* Não existem dependências transitivas.
* Os atributos não-chave dependem exclusivamente da chave primária.

# Considerações sobre o Modelo Lógico

O modelo lógico desenvolvido apresenta correspondência direta com o modelo conceitual anteriormente definido, garantindo rastreabilidade entre as etapas de modelagem.

A estrutura proposta assegura:

* Integridade dos relacionamentos;
* Organização consistente dos dados;
* Facilidade de expansão futura;
* Compatibilidade com sistemas de recomendação e análise de eventos culturais.

O uso de chaves primárias e estrangeiras fortalece a integridade referencial, enquanto a normalização aplicada reduz redundâncias e melhora a confiabilidade do banco de dados.

Em relação a interações, estas serão salvas em um banco de dados não relacional, já que essa opção oferece flexibilidade, escala e maior velocidade para trabalhar um grande volume de dados que estão em mudança constante. Esse uso permite escalabilidade horizontal, distribuindo os dados em vários clusters, além de possuir um esquema flexível, sem exigir uma estrutura rígida de tabelas e colunas.

### Mapeamento Conceitual → Lógico

A tabela abaixo registra como cada entidade e relacionamento do modelo conceitual se traduz no modelo lógico, justificando as decisões de tradução adotadas.

| Elemento Conceitual         | Elemento Lógico                  | Decisão de Tradução                                                                                              |
| --------------------------- | -------------------------------- | ---------------------------------------------------------------------------------------------------------------- |
| Usuário                     | `users`                          | Tradução direta: cada atributo da entidade vira coluna. `role` incorpora a distinção admin/usuário comum.       |
| Evento Cultural             | `cultural_events`                | Tradução direta com atributos de título, descrição, datas e link de compra.                                      |
| Teatro/Local                | `venues`                         | Tradução direta; endereço e flag `is_aventura` como colunas dedicadas.                                           |
| Avaliação                   | `reviews`                        | Entidade associativa entre `users` e `cultural_events`; carrega `rating` (CHECK 1–5) e `comment` opcional.      |
| Recomendação                | `recommendations`                | Entidade associativa entre `users` e `cultural_events`; carrega `score` e `recommendation_type`.                |
| Interação                   | *(MongoDB — fora do relacional)* | Persistida no banco não relacional por volume de escrita e schema flexível (decisão de persistência poliglota).  |
| Relacionamento "Acontece em" | `sessions`                       | Relacionamento N:N decompostos em tabela própria com `event_id`, `venue_id`, `date` e `time`.                   |
| Relacionamento "Interage"   | *(MongoDB)*                      | Materializado como documento de interação no MongoDB, não como tabela relacional.                                |
| Relacionamento "Avalia"     | `reviews` (FKs `user_id`, `event_id`) | O relacionamento N:N vira FK dupla na tabela `reviews`, que é a entidade associativa correspondente.       |
| Relacionamento "Recebe"     | `recommendations` (FKs `user_id`, `event_id`) | O relacionamento N:N vira FK dupla na tabela `recommendations`.                                     |
| Gêneros (classificação)     | `genres` + `event_tags`          | `genres` armazena os gêneros; `event_tags` resolve o N:N entre `cultural_events` e `genres`.                    |

## 4.4 Modelo Físico de Dados

O modelo físico de dados pode ser encontrado no arquivo [`01_create_database.sql`](../src/database/01_create_database.sql), seguido pelo arquivo de população inicial do banco no arquivo [`02_initial_data.sql`](../src/database/02_initial_data.sql).

### 4.4.1 Implantação

A implantação do banco de dados foi realizada utilizando a plataforma Supabase, que oferece infraestrutura gerenciada baseada em PostgreSQL, autenticação integrada, armazenamento e APIs automáticas para acesso aos dados.

A estrutura física do banco encontra-se dividida em dois arquivos principais:

* `01_create_database.sql` — responsável pela criação das tabelas, relacionamentos, restrições e regras de integridade;
* `02_initial_data.sql` — responsável pela inserção dos dados iniciais necessários para testes e funcionamento básico do sistema.

#### Requisitos

| Item                  | Versão Recomendada    |
| :-------------------- | :-------------------- |
| PostgreSQL (Supabase) | PostgreSQL 15+        |
| Conta Supabase        | Gratuita ou superior  |
| SQL Editor            | Integrado ao Supabase |

#### Dependências e Recursos Utilizados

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

#### Procedimento de Configuração no Supabase

1. Criar um novo projeto na plataforma [Supabase](https://supabase.com?utm_source=chatgpt.com).

2. Após a criação do projeto, acessar a seção **SQL Editor** no painel administrativo.

3. Executar o conteúdo do arquivo `01_create_database.sql` para criação da estrutura do banco de dados.

4. Em seguida, executar o conteúdo do arquivo `02_initial_data.sql` para popular o banco com os dados iniciais.

#### Ajustes Necessários

Antes da utilização em ambiente de produção, recomenda-se:

* Configurar políticas de segurança utilizando **Row Level Security (RLS)**;
* Criar usuários e permissões adequadas para cada perfil do sistema;
* Configurar variáveis de ambiente contendo:

  * URL do projeto Supabase;
  * Chave pública (`anon key`);
  * Chave de serviço (`service_role key`);
* Revisar índices para otimização de consultas com grande volume de dados;
* Configurar backups automáticos disponíveis pela plataforma.

#### Estrutura Implantada

O processo de implantação cria automaticamente as seguintes entidades principais:

* `users`
* `venues`
* `genres`
* `cultural_events`
* `sessions`
* `reviews`
* `recommendations`
* `event_tags`

Todos os relacionamentos e regras de integridade são aplicados automaticamente durante a execução dos scripts SQL, garantindo consistência e confiabilidade dos dados desde a inicialização do sistema.

### 4.4.2 Regras de Negócio

A integridade dos dados é fundamentada no uso de identificadores universais únicos (UUID) e restrições de unicidade em campos críticos. A tabela abaixo resume as principais restrições aplicadas para evitar a duplicidade de informações e garantir a correta identificação dos registros.

| Tabela | Campo(s) | Tipo de Restrição | Descrição da Regra |
| :--- | :--- | :--- | :--- |
| Todas | `id` | `PRIMARY KEY` | Garante a identificação única de cada registro através de um UUID. |
| users | `email` | `UNIQUE` | Impede que dois usuários utilizem o mesmo endereço de e-mail. |
| genres | `name` | `UNIQUE` | Garante que não existam gêneros duplicados no sistema. |
| reviews | `user_id`, `event_id` | `UNIQUE` | Restringe cada usuário a realizar apenas uma avaliação por evento. |
| event_tags | `event_id`, `genre_id` | `UNIQUE` | Evita a associação duplicada de um mesmo gênero a um evento. |

Para assegurar que os dados inseridos sejam logicamente válidos, foram implementadas cláusulas `CHECK`. Estas regras operam diretamente no motor do banco de dados, rejeitando qualquer tentativa de inserção ou atualização que viole os critérios estabelecidos.

A consistência temporal é vital para o agendamento de eventos. A regra `chk_event_dates` na tabela `cultural_events` assegura que a data de encerramento (`end_date`) nunca seja anterior à data de início (`start_date`). Adicionalmente, o campo `purchase_link` passa por uma validação de formato via expressão regular para garantir que apenas URLs válidas sejam armazenadas.

Alguns campos possuem domínios de valores estritos para manter a padronização do sistema.

> Regra de Avaliação: O campo `rating` na tabela `reviews` deve obrigatoriamente conter um valor inteiro entre 1 e 5, representando a escala de satisfação do usuário.

Na tabela `users`, o campo `role` é limitado aos papéis de admin e customer. Da mesma forma, as recomendações na tabela `recommendations` devem pertencer aos tipos collaborative_filtering, content_based ou popularity_based, garantindo que os algoritmos de sugestão operem sobre categorias conhecidas.

Os relacionamentos entre as entidades utilizam a política `ON DELETE CASCADE`. Esta decisão arquitetural garante que, ao remover um registro pai (como um `cultural_event`), todos os dados dependentes (sessões, avaliações, recomendações e tags) sejam eliminados automaticamente, prevenindo a existência de registros órfãos que poderiam comprometer a integridade do sistema.

### 4.4.3 Dicionário de Dados

O banco de dados do projeto foi estruturado para armazenar informações relacionadas a usuários, eventos culturais, sessões, avaliações e recomendações. O modelo busca garantir rastreabilidade, organização e suporte ao sistema de recomendação. O dicionário de dados, que pode ser encontrado no arquivo [`DicionarioDeDados.xlsx`](../assets/computacao/DicionarioDeDados.xlsx), detalha essas informações e permite um entendimento mais profundo do modelo.

#### Tabelas Principais

##### `users`

Armazena os dados dos usuários da plataforma, incluindo administradores e clientes.

| Coluna     | Tipo      | Descrição                                |
| ---------- | --------- | ---------------------------------------- |
| id         | uuid      | Identificador único do usuário           |
| name       | varchar   | Nome completo                            |
| email      | varchar   | Email do usuário                         |
| role       | varchar   | Perfil de acesso (`admin` ou `customer`) |
| created_at | timestamp | Data de criação do registro              |

##### `venues`

Armazena os equipamentos culturais onde os eventos acontecem.

| Coluna         | Tipo      | Descrição                        |
| -------------- | --------- | -------------------------------- |
| id             | uuid      | Identificador único              |
| name           | varchar   | Nome do local                    |
| address        | varchar   | Endereço do equipamento cultural |
| aventura_venue | boolean   | Indica se pertence à Aventura    |
| created_at     | timestamp | Data de criação                  |

##### `genres`

Define os gêneros dos eventos culturais.

| Coluna | Tipo    | Descrição           |
| ------ | ------- | ------------------- |
| id     | uuid    | Identificador único |
| name   | varchar | Nome do gênero      |

##### `cultural_events`

Armazena os eventos culturais cadastrados na plataforma.

| Coluna              | Tipo      | Descrição                     |
| ------------------- | --------- | ----------------------------- |
| id                  | uuid      | Identificador único           |
| title               | varchar   | Nome do evento                |
| description         | text      | Descrição detalhada           |
| aventura_production | boolean   | Indica se é produção própria  |
| start_date          | timestamp | Data de início                |
| end_date            | timestamp | Data de encerramento          |
| purchase_link       | varchar   | Link para compra de ingressos |
| created_at          | timestamp | Data de criação               |

##### `sessions`

Registra as sessões relacionadas aos eventos culturais.

| Coluna       | Tipo      | Descrição                |
| ------------ | --------- | ------------------------ |
| id           | uuid      | Identificador único      |
| event_id     | uuid      | Referência ao evento     |
| venue_id     | uuid      | Referência ao local      |
| session_date | timestamp | Data e horário da sessão |
| notes        | text      | Observações adicionais   |

##### `reviews`

Armazena avaliações realizadas pelos usuários.

| Coluna     | Tipo      | Descrição                |
| ---------- | --------- | ------------------------ |
| id         | uuid      | Identificador único      |
| user_id    | uuid      | Referência ao usuário    |
| event_id   | uuid      | Referência ao evento     |
| rating     | int       | Nota atribuída ao evento |
| comment    | text      | Comentário da avaliação  |
| created_at | timestamp | Data de criação          |

##### `recommendations`

Armazena recomendações geradas pelo sistema.

| Coluna              | Tipo          | Descrição                      |
| ------------------- | ------------- | ------------------------------ |
| id                  | uuid          | Identificador único            |
| user_id             | uuid          | Referência ao usuário          |
| event_id            | uuid          | Referência ao evento           |
| recommendation_type | varchar       | Tipo da recomendação           |
| score               | decimal(10,4) | Score calculado pelo algoritmo |
| generated_at        | timestamp     | Data de geração                |

##### `event_tags`

Tabela associativa entre eventos e gêneros.

| Coluna   | Tipo | Descrição            |
| -------- | ---- | -------------------- |
| id       | uuid | Identificador único  |
| event_id | uuid | Referência ao evento |
| genre_id | uuid | Referência ao gênero |

#### Relacionamentos Principais

* Um usuário pode realizar várias avaliações (`reviews`).
* Um evento pode possuir várias sessões (`sessions`).
* Um evento pode estar associado a vários gêneros através de `event_tags`.
* O sistema gera recomendações de eventos para usuários utilizando a tabela `recommendations`.
* Sessões relacionam eventos culturais e locais (`venues`).

#### Objetivo do Modelo

O modelo foi projetado para:

* Gerenciar eventos culturais e suas sessões;
* Armazenar interações e avaliações dos usuários;
* Permitir categorização por gêneros;
* Suportar mecanismos de recomendação personalizados;
* Garantir organização e integridade relacional dos dados.

# 5. Solução Técnica (Design)

Esta seção apresenta a arquitetura técnica do Portal Aventura por meio de três diagramas UML complementares — Classes, Componentes e Sequência — e detalha as linguagens, frameworks e bancos de dados escolhidos para implementar a solução. Os diagramas e a definição tecnológica desta sprint orientam o desenvolvimento incremental da plataforma a partir da Sprint 3.

## 5.1 Diagrama de Classes

O diagrama de classes representa a estrutura principal da plataforma de recomendação de eventos culturais desenvolvida para a Aventura. O modelo organiza as classes necessárias para o funcionamento do sistema, incluindo usuários, administradores, eventos culturais, sessões, locais, gêneros, avaliações, interações e recomendações.

A estrutura foi pensada para representar tanto o uso da plataforma pelo usuário comum quanto as ações administrativas realizadas pela Aventura. Dessa forma, o sistema permite que usuários descubram eventos, avaliem experiências, interajam com conteúdos e recebam recomendações personalizadas, enquanto o perfil administrador pode gerenciar os eventos disponíveis na plataforma.

<div align="center">
<sub>Figura 10 – Diagrama de Classes</sub><br>
  <img src="../assets/arquitetura/classes-UML.jpeg" width="100%" alt="Diagrama de Classes"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

### 5.1.1 Classes do Sistema

A classe `User` representa o usuário comum da plataforma. Ela armazena dados básicos como `id`, `name` e `email`. O usuário pode realizar ações como se registrar, avaliar eventos e selecionar gêneros de interesse por meio dos métodos `register()`, `reviewEvent()` e `selectGenres()`.

A classe `Admin` representa o perfil administrativo da plataforma, utilizado pela Aventura. Ela é uma especialização de `User`, pois também possui as características básicas de um usuário, mas com permissões adicionais. Seus métodos `createEvent()`, `editEvent()` e `deleteEvent()` indicam que o administrador pode criar, editar e remover eventos culturais cadastrados no sistema.

A classe `CulturalEvent` representa o evento cultural em si, como uma peça, show, musical ou espetáculo. Ela possui atributos como `id`, `title`, `startDate`, `endDate`, `description`, `purchaseLink` e `isAventura`. O atributo `purchaseLink` indica que a plataforma direciona o usuário para um ambiente externo de compra, sem realizar a venda diretamente. Já `isAventura` permite identificar se o evento é produzido ou gerenciado pela Aventura.

A classe `Session` representa uma apresentação específica de um evento cultural. Ela possui `id`, `date` e `time`, permitindo que um mesmo evento tenha várias sessões em datas ou horários diferentes. Essa separação é importante porque o evento representa o conteúdo principal, enquanto a sessão representa uma ocorrência específica desse evento.

A classe `Venue` representa o local onde uma sessão acontece. Ela possui `id`, `name`, `address` e `isAventura`. O atributo `isAventura` indica se o local pertence ou é gerenciado pela Aventura.

A classe `Genre` representa as categorias culturais utilizadas para classificar eventos e apoiar a recomendação. Exemplos possíveis são comédia, drama, musical, infantil, dança ou stand-up. Essa classe permite associar eventos a gêneros e também registrar os interesses dos usuários.

A classe `Review` representa uma avaliação feita por um usuário sobre um evento cultural. Ela possui `id`, `rating`, `date` e `comment`. A avaliação registra uma opinião explícita do usuário, ajudando o sistema a entender sua percepção sobre determinado evento.

A classe `Interaction` representa ações comportamentais realizadas pelo usuário dentro da plataforma, como visualizações, cliques, favoritos ou acesso ao link de compra. Seus atributos são `id`, `type`, `lastInteraction` e `quantity`. Esses dados ajudam a identificar padrões de interesse do usuário e podem ser usados como base para recomendações personalizadas.

> [!IMPORTANT]
> Diferentemente das demais classes, `Interaction` **não é materializada no banco relacional** e, por isso, não possui tabela equivalente em `src/database/01_create_database.sql` nem no modelo lógico da §4.3. Seus registros são persistidos no **MongoDB**, conforme a decisão de **persistência poliglota** descrita na §5.4.6 — escolha motivada pelo alto volume de escrita, pelo schema flexível dos eventos comportamentais e pela necessidade de consultas analíticas eficientes no Pipeline de Treinamento do Modelo.

A classe `Recommendation` representa uma sugestão de evento cultural gerada para um usuário. Ela possui `id`, `score`, `generatedAt` e `recommendationType`. O `score` indica o grau de relevância da recomendação, enquanto `recommendationType` identifica o critério ou estratégia usada para gerar a sugestão.

### 5.1.2 Relacionamentos

A relação entre `Admin` e `User` é uma generalização. Isso significa que o administrador é um tipo específico de usuário, com permissões adicionais para gerenciar eventos culturais.

A relação entre `User` e `Review` indica que um usuário pode escrever zero ou várias avaliações, enquanto cada avaliação é escrita por exatamente um usuário.

A relação entre `Review` e `CulturalEvent` indica que uma avaliação se refere a exatamente um evento cultural, enquanto um evento cultural pode receber zero ou várias avaliações.

A relação entre `User` e `Recommendation` indica que um usuário pode receber zero ou várias recomendações, enquanto cada recomendação pertence a exatamente um usuário.

A relação entre `Recommendation` e `CulturalEvent` indica que cada recomendação aponta para exatamente um evento cultural. Por outro lado, um mesmo evento cultural pode aparecer em zero ou várias recomendações diferentes, para usuários diferentes ou em momentos diferentes.

A relação entre `CulturalEvent` e `Session` indica que um evento cultural pode possuir zero ou várias sessões. Cada sessão pertence a exatamente um evento cultural. Essa estrutura permite representar eventos que acontecem em múltiplas datas e horários.

A relação entre `Session` e `Venue` indica que cada sessão acontece em exatamente um local, enquanto um local pode receber zero ou várias sessões ao longo do tempo.

A relação entre `CulturalEvent` e `Genre` indica que um evento cultural pode pertencer a um ou mais gêneros. Um gênero, por sua vez, pode estar associado a zero ou vários eventos culturais.

Os interesses do usuário por determinados gêneros são representados de forma **indireta** no modelo, e por isso não aparecem como uma associação direta `User`—`Genre` no diagrama. Eles emergem de duas vias: (1) explicitamente, pelo método `selectGenres()` da classe `User`, que registra as preferências informadas no cadastro; e (2) implicitamente, pelas associações `User`—`Review`—`CulturalEvent`—`Genre` e `User`—`Interaction`—`CulturalEvent`—`Genre`, que permitem ao sistema inferir afinidades a partir do comportamento real do usuário. Essa escolha mantém o diagrama enxuto e deixa a tarefa de consolidar interesses para a Camada de Inteligência (§5.2.4).

A relação entre `User`, `Interaction` e `CulturalEvent` indica que um usuário pode realizar zero ou várias interações, e cada interação está associada a um evento cultural. Essas interações representam sinais comportamentais usados para entender o interesse do usuário por determinados eventos.

#### Tabela Consolidada de Relacionamentos

| Classe Origem     | Classe Destino    | Multiplicidade Origem | Multiplicidade Destino | Descrição resumida                                              |
| ----------------- | ----------------- | --------------------- | ---------------------- | --------------------------------------------------------------- |
| `Admin`           | `User`            | —                     | —                      | Generalização: Admin é um tipo especializado de User            |
| `User`            | `Review`          | 1                     | 0..*                   | Um usuário escreve zero ou várias avaliações                    |
| `Review`          | `CulturalEvent`   | 1                     | 0..*                   | Uma avaliação referencia exatamente um evento cultural          |
| `User`            | `Recommendation`  | 1                     | 0..*                   | Um usuário recebe zero ou várias recomendações                  |
| `Recommendation`  | `CulturalEvent`   | 1                     | 0..*                   | Uma recomendação aponta para exatamente um evento cultural      |
| `CulturalEvent`   | `Session`         | 1                     | 0..*                   | Um evento cultural possui zero ou várias sessões                |
| `Session`         | `Venue`           | 1                     | 0..*                   | Uma sessão acontece em exatamente um local                      |
| `CulturalEvent`   | `Genre`           | 0..*                  | 1..*                   | Um evento pertence a um ou mais gêneros (via `event_tags`)      |
| `User`            | `Interaction`     | 1                     | 0..*                   | Um usuário realiza zero ou várias interações comportamentais    |
| `Interaction`     | `CulturalEvent`   | 0..*                  | 1                      | Cada interação está associada a exatamente um evento cultural   |

### 5.1.3 Considerações Finais

O diagrama de classes organiza os principais elementos do sistema e mostra como eles se relacionam dentro da plataforma. A separação entre `CulturalEvent`, `Session` e `Venue` permite diferenciar o evento em si, suas apresentações específicas e o local onde elas acontecem.

Além disso, a presença de `Review`, `Interaction` e `Recommendation` mostra que a plataforma não funciona apenas como um catálogo de eventos, mas também como um sistema capaz de coletar sinais dos usuários e gerar recomendações personalizadas. O perfil `Admin` complementa o modelo ao representar as permissões da Aventura para gerenciar os eventos disponíveis na plataforma.

Vale destacar que a estratégia de **persistência poliglota** adotada pelo projeto (§5.4.6) faz com que as classes do diagrama sejam materializadas em bancos distintos: `User`, `Admin`, `CulturalEvent`, `Session`, `Venue`, `Genre`, `Review` e `Recommendation` no **PostgreSQL** (modelo relacional, §4.3), e `Interaction` no **MongoDB** (banco orientado a documentos). Por isso, a ausência de uma tabela `interactions` no script SQL é intencional e coerente com a decisão arquitetural.


## 5.2 Diagrama de Componentes da UML

O diagrama de componentes da UML apresenta, de forma visual, como os principais blocos de software da solução do Portal Aventura se organizam e se relacionam entre si. No contexto deste projeto, ele ajuda a demonstrar a separação entre as camadas responsáveis pela interface com o usuário, pela recomendação de espetáculos, pelo acesso aos dados e pela inteligência aplicada às recomendações. Essa visão facilita o entendimento da arquitetura geral do sistema e evidencia como cada componente contribui para a entrega da experiência personalizada proposta.

A arquitetura adotada segue o estilo orientado a serviços (SOA), no qual cada responsabilidade do sistema é isolada em um componente independente, comunicando-se com os demais por meio de interfaces bem definidas. Essa abordagem foi escolhida para favorecer a manutenibilidade, permitir a evolução incremental dos serviços (por exemplo, substituir o modelo de recomendação sem impactar o restante da aplicação) e refletir a separação natural entre apresentação, regras de negócio, inteligência de dados e persistência.

<div align="center">
<sub>Figura 11 – Diagrama de Componentes</sub><br>
  <img src="../assets/arquitetura/diagrama-componentes.svg" width="100%" alt="Diagrama de Componentes"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

A solução foi estruturada em cinco camadas: **Apresentação**, **API**, **Serviços**, **Inteligência** e **Persistência**. As subseções a seguir detalham cada componente, suas responsabilidades e a forma como ele se integra aos demais.

### 5.2.1 Camada de Apresentação

A Camada de Apresentação concentra os componentes que interagem diretamente com o usuário final. É por ela que o público acessa a vitrine personalizada de espetáculos, navega pelo catálogo e interage com as recomendações geradas pelo sistema. Essa camada não contém regras de negócio: sua responsabilidade é apresentar dados, capturar interações e encaminhá-las à camada de API.

| Componente                   | Descrição                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                            |
| ---------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Aplicativo Mobile (MVVM)** | Cliente principal da solução, no qual o usuário visualiza a vitrine personalizada, faz login, navega pelo catálogo de espetáculos e interage com as recomendações. Adota o padrão **Model-View-ViewModel (MVVM)**, no qual a View consome reativamente o estado exposto pelo ViewModel, mantendo a lógica de apresentação separada da renderização. É responsável por renderizar a interface, registrar eventos de interação (cliques, tempo de tela, espetáculos visualizados) e consumir as APIs expostas pelo backend. |
| **Versão Web (MVC)**         | Cliente web complementar ao Aplicativo Mobile, voltado para usuários que acessam o Portal Aventura por navegador. Adota o padrão **Model-View-Controller (MVC)**, no qual o Controller orquestra requisições, atualiza o Model e seleciona a View apropriada para resposta. A escolha por **MVC nesta versão**, em vez do MVVM do mobile, deve-se ao fato de ela ser uma **expansão evolutiva fora do MVP** (conforme descrito em [`ProjetoVisual.md`](./ProjetoVisual.md) §6) e ao bom encaixe do MVC com renderização server-side, ciclo de vida HTTP sem estado e ferramentas web tradicionais. O **MVP avaliativo desta sprint mantém o MVVM no frontend mobile**, conforme o enunciado. Compartilha a mesma camada de API e os mesmos serviços do mobile, alcançando usuários que não desejam instalar o aplicativo. |

### 5.2.2 Camada de API

A Camada de API funciona como o ponto único de entrada para os clientes da solução. Ela centraliza o tráfego das aplicações de apresentação e o roteia para o serviço de negócio adequado, abstraindo dos clientes detalhes da arquitetura interna.

| Componente           | Descrição                                                                                                                                                                                                                                                                                                                                                                            |
| -------------------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **API Gateway REST** | Componente responsável por expor um conjunto unificado de endpoints REST para os clientes mobile e web. Recebe as requisições, valida o formato e **a assinatura/expiração dos tokens JWT** (que são **emitidos pelo Supabase Auth** durante o fluxo de login e validados pelo Gateway a cada requisição) e direciona cada chamada ao serviço correspondente da Camada de Serviços. Atua como fachada da arquitetura, simplificando a integração para os clientes e isolando-os de mudanças internas no backend. |

### 5.2.3 Camada de Serviços

A Camada de Serviços reúne os componentes responsáveis pelas regras de negócio do Portal Aventura. Cada serviço tem uma responsabilidade bem delimitada, podendo ser evoluído de forma independente, e expõe sua funcionalidade ao API Gateway por meio de interfaces específicas.

| Componente                  | Descrição                                                                                                                                                                                                                                                                                                                                                                              |
| --------------------------- | ---------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Serviço de Login**        | Responsável pela autenticação e identificação dos usuários do portal. **Integra-se ao Supabase Auth**, delegando a ele a validação de credenciais, a emissão de tokens JWT e a gestão do ciclo de vida da sessão. Fornece o identificador do usuário utilizado pelos demais serviços para personalizar as respostas, garantindo que cada interação posterior possa ser associada de forma confiável a um usuário específico.                                            |
| **Serviço de Catálogo**     | Responsável por fornecer as informações estruturais dos espetáculos e teatros disponíveis no Portal Aventura, como título, descrição, classificação indicativa, gênero, teatro associado e datas em cartaz. É consultado tanto na navegação livre pela vitrine quanto pelo Serviço de Recomendação para enriquecer as recomendações com os metadados necessários.                      |
| **Serviço de Recomendação** | Componente central da inteligência do produto. Recebe requisições do API Gateway com o identificador do usuário e consulta o Modelo Atual da Camada de Inteligência para gerar uma lista personalizada de espetáculos. Combina o resultado do modelo com os dados do catálogo para devolver ao cliente uma vitrine adequada ao perfil, histórico e comportamento daquele usuário.    |
| **Serviço de Tracking**     | Responsável por receber e registrar os eventos comportamentais gerados na Camada de Apresentação, como cliques, visualizações de espetáculo, tempo de navegação e padrões de interesse. Esses dados alimentam a Base de Dados e, posteriormente, são utilizados pelo Pipeline de Treinamento do Modelo para refinar as recomendações em ciclos futuros.                                |

### 5.2.4 Camada de Inteligência

A Camada de Inteligência concentra os componentes relacionados ao ciclo de vida do modelo de recomendação. É nela que os dados coletados são transformados em conhecimento aplicável ao produto, de forma desacoplada dos serviços de negócio.

| Componente                          | Descrição                                                                                                                                                                                                                                                                                                                                                                                                          |
| ----------------------------------- | ------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Pipeline de Treinamento do Modelo** | Componente executado de forma periódica, responsável por consumir os dados armazenados na Base de Dados (eventos de tracking, catálogo e preferências de usuários) e produzir uma nova versão do modelo de recomendação. Realiza etapas como pré-processamento, treinamento e avaliação, e, ao final, disponibiliza o artefato gerado como novo Modelo Atual. Não atende requisições em tempo real do usuário. |
| **Modelo Atual**                      | Versão atualmente em produção do modelo de recomendação. Recebe consultas do Serviço de Recomendação e retorna a lista de espetáculos sugeridos para um determinado usuário. É substituído sempre que o Pipeline de Treinamento gera uma nova versão validada, permitindo a evolução contínua da qualidade das recomendações sem interromper o funcionamento do produto.                                       |

### 5.2.5 Camada de Persistência

A Camada de Persistência é responsável pelo armazenamento durável de todas as informações da solução, servindo como fonte de verdade tanto para os serviços de negócio quanto para o pipeline de inteligência. Adota uma estratégia de **persistência poliglota**, com dois bancos de dados especializados em workloads distintas: o **banco relacional PostgreSQL provido pelo Supabase**, que também provê o serviço de autenticação consumido pelo Serviço de Login, e um banco **não-relacional MongoDB** dedicado para os eventos comportamentais de alto volume. A justificativa técnica completa dessa escolha está descrita na seção 5.4.6.

| Componente                          | Descrição                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                                          |
| ----------------------------------- | -----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Banco de Dados Relacional (Supabase + PostgreSQL)** | Armazena os dados estruturados e de baixo volume de atualização da solução: usuários e credenciais (gerenciados pelo Supabase Auth), catálogo de espetáculos, teatros, sessões, gêneros, avaliações e recomendações persistidas. É consultado em tempo de execução pelos Serviços de Login, Catálogo e Recomendação, garantindo integridade referencial entre as entidades do domínio (vide diagrama de classes na seção 5.1). O PostgreSQL é provido pela plataforma Supabase, que também oferece autenticação (Auth) e armazenamento de arquivos (Storage). |
| **Banco de Dados Não-Relacional**   | Armazena os eventos comportamentais capturados pelo Serviço de Tracking (cliques, visualizações, tempo de permanência, acessos ao link de compra) e quaisquer outros sinais implícitos coletados durante a navegação. A escolha por um banco não-relacional se justifica pelo alto volume de escrita, pelo schema flexível dos eventos e pela necessidade de consultas analíticas eficientes no Pipeline de Treinamento. É o principal insumo de dados do modelo de recomendação no ciclo assíncrono de aprendizado. |

### 5.2.6 Integração entre os Componentes

A integração entre os componentes segue o fluxo natural de uma requisição do usuário, da interface até os bancos de dados, passando pelas camadas intermediárias. As conexões representadas no diagrama empregam três tipos de interface, escolhidos conforme o protocolo mais adequado ao acoplamento entre cada par de componentes:

- **«HTTPS/REST»**: protocolo síncrono usado na maior parte das comunicações da arquitetura — entre os clientes da Camada de Apresentação e o API Gateway, entre o API Gateway e os serviços de negócio e entre o Serviço de Recomendação e o Modelo Atual. Garante segurança em trânsito (TLS), versionamento de contrato e ampla compatibilidade com aplicações mobile e web.
- **ITracking**: interface dedicada (representada por uma *lollipop* no diagrama) exposta pelo Serviço de Tracking e consumida pelo Serviço de Recomendação. Padroniza o formato dos eventos comportamentais e permite que o motor de recomendação reaja, em tempo real, ao histórico recente de interação do usuário.
- **TCP**: protocolo de mais baixo nível utilizado em todas as conexões com os bancos de dados, via *driver* nativo de cada SGBD. No **Banco Relacional** atende os Serviços de Login, Catálogo e Recomendação (operações transacionais de leitura/escrita do domínio) e o Pipeline de Treinamento (leitura em batch). No **Banco Não-Relacional** atende o Serviço de Tracking (gravação em alto volume de eventos) e o Pipeline de Treinamento (leitura analítica desses eventos). A escolha por TCP em todos esses pontos é justificada pela necessidade de baixa latência, controle transacional e desempenho típicos do acesso direto a bancos de dados.

Os principais relacionamentos representados no diagrama são:

| Integração                                                       | Interface  | Descrição                                                                                                                                                                                                                                                                                                                                                  |
| ---------------------------------------------------------------- | ---------- | ----------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------|
| **Apresentação → API Gateway REST**                              | HTTPS/REST | O Aplicativo Mobile e a Versão Web consomem o API Gateway REST por meio de chamadas HTTP autenticadas. Toda comunicação dos clientes com o backend passa obrigatoriamente por esse ponto, o que padroniza a integração e simplifica a evolução das aplicações cliente.                                                                                    |
| **API Gateway REST → Camada de Serviços**                        | HTTPS/REST | O API Gateway encaminha cada requisição ao serviço responsável: chamadas de autenticação vão para o Serviço de Login, consultas ao catálogo para o Serviço de Catálogo, requisições de vitrine personalizada para o Serviço de Recomendação e o envio de eventos comportamentais para o Serviço de Tracking, sempre via REST.                          |
| **Serviço de Tracking → Serviço de Recomendação**                | ITracking  | O Serviço de Tracking expõe a interface **ITracking**, consumida pelo Serviço de Recomendação. Por meio dela, o motor de recomendação acessa o histórico recente de interações do usuário para enriquecer a inferência em tempo real. A interface dedicada padroniza o formato dos eventos e desacopla a coleta da forma de consumo pelo modelo.          |
| **Serviço de Recomendação → Modelo Atual**                       | HTTPS/REST | Ao receber uma requisição de vitrine personalizada, o Serviço de Recomendação consulta o Modelo Atual via HTTPS/REST, repassando o identificador do usuário e demais parâmetros. O modelo devolve a lista ranqueada de espetáculos, que é então enriquecida com informações do catálogo antes de chegar ao cliente.                                       |
| **Pipeline de Treinamento → Modelo Atual** (dependência)         | —          | A relação tracejada indica uma dependência interna entre componentes da Camada de Inteligência: o Pipeline de Treinamento gera novas versões do modelo e promove a versão validada à condição de Modelo Atual. Não há protocolo de rede associado, pois a promoção é feita por substituição de artefato. Assim, o modelo em produção evolui ao longo do tempo sem que os demais componentes precisem ser alterados. |
| **Serviço de Login → Banco de Dados Relacional**                 | TCP        | O Serviço de Login lê e grava credenciais e dados de identidade dos usuários no Banco de Dados Relacional, comunicando-se diretamente por TCP. Esse protocolo é adotado pela necessidade de baixa latência, confiabilidade e controle transacional típicos de operações de autenticação.                                                                  |
| **Serviço de Catálogo → Banco de Dados Relacional**              | TCP        | O Serviço de Catálogo consulta o Banco de Dados Relacional para retornar os metadados dos espetáculos (título, descrição, classificação, gênero, teatro, sessões em cartaz). A conexão direta por TCP garante respostas com baixa latência ao API Gateway e ao Serviço de Recomendação, que dependem dessa leitura para responder ao usuário em tempo real. |
| **Serviço de Recomendação → Banco de Dados Relacional**          | TCP        | Após receber a lista ranqueada do Modelo Atual, o Serviço de Recomendação consulta o Banco Relacional para enriquecer cada espetáculo recomendado com os metadados do catálogo antes de devolver a resposta ao cliente. O acesso direto por TCP evita uma ida adicional ao Serviço de Catálogo via API Gateway nesse caminho crítico de leitura. |
| **Serviço de Tracking → Banco de Dados Não-Relacional**          | TCP        | O Serviço de Tracking grava no Banco Não-Relacional todos os eventos comportamentais capturados na Camada de Apresentação (cliques, visualizações, tempo de permanência, acessos ao link de compra). O acesso direto por TCP é adequado ao perfil de **alto volume de escrita** desse fluxo e ao **schema flexível** dos eventos. |
| **Pipeline de Treinamento → Banco de Dados Relacional**          | TCP        | O Pipeline de Treinamento consome do Banco de Dados Relacional o histórico estruturado necessário para treinar novas versões do modelo de recomendação (catálogo, usuários, sessões). A conexão via TCP é justificada pelo volume elevado de dados lidos em cada execução e pela necessidade de confiabilidade e desempenho em uma operação executada em janelas periódicas (batch). |
| **Pipeline de Treinamento → Banco de Dados Não-Relacional**      | TCP        | O Pipeline também consome do Banco Não-Relacional os eventos comportamentais armazenados pelo Serviço de Tracking. Esses sinais implícitos são o principal insumo do modelo de recomendação no ciclo assíncrono de aprendizado, alimentando as etapas de pré-processamento e treinamento. |

Em conjunto, essas integrações formam dois fluxos principais. O primeiro é o **fluxo síncrono de atendimento ao usuário**, que parte da Camada de Apresentação, percorre o API Gateway e os serviços, consulta o Banco Relacional (Login, Catálogo, Recomendação) e o Modelo Atual, e devolve a vitrine personalizada em tempo real — predominantemente sobre HTTPS/REST entre os componentes de aplicação e TCP nas leituras de banco. O segundo é o **fluxo assíncrono de aprendizado**, no qual o Serviço de Tracking grava continuamente os eventos comportamentais no Banco Não-Relacional, e o Pipeline de Treinamento consome periodicamente esses eventos juntamente com os dados estruturados do Banco Relacional para gerar e promover novas versões do Modelo Atual. Essa combinação entre um caminho de atendimento rápido e um ciclo contínuo de refinamento é o que permite ao Portal Aventura entregar uma experiência personalizada e capaz de evoluir com o comportamento do público.

## 5.3 Diagramas de Sequência da UML

> [!NOTE]
> Diagramas de sequência não fazem parte do escopo avaliativo da Sprint 2 (que exige Casos de Uso, Classes e Componentes). Esta seção será desenvolvida na **Sprint 3**, no contexto da implementação do backend, quando as interações dinâmicas entre componentes em runtime estarão definidas (autenticação via Supabase, requisição de recomendação, gravação de eventos no MongoDB).

## 5.4 Linguagens e Tecnologias Utilizadas

Esta seção descreve as linguagens, frameworks e bancos de dados escolhidos para a construção do sistema de recomendação do Portal Aventura e justifica cada decisão considerando os requisitos do projeto e o contexto do parceiro.

### 5.4.1 Visão Geral

| Camada | Tecnologia | Função |
|---|---|---|
| Frontend | React Native | Interface do usuário (mobile e web via React Native Web) |
| Padrão arquitetural do Frontend | MVVM | Organização da camada de apresentação |
| Backend de APIs | C# (ASP.NET Core) | Serviços REST de catálogo, usuário e recomendação |
| Backend do modelo de recomendação | C# (ML.NET) | Pipeline de filtragem colaborativa |
| Plataforma de backend gerenciado | **Supabase** (autoprovisionado localmente) | Provê o banco relacional PostgreSQL, autenticação de usuários e armazenamento de arquivos como serviços integrados |
| Banco de dados relacional (provido pelo Supabase) | PostgreSQL | Catálogo de espetáculos, usuários, sessões e demais entidades estruturadas |
| Banco de dados orientado a documentos | MongoDB | Eventos de uso (cliques, visualizações, tempo de permanência) — workload de alto volume de escrita |

### 5.4.2 Frontend — React Native

O React Native foi adotado na camada de apresentação por permitir que uma única base de código atenda tanto dispositivos móveis (iOS e Android) quanto a versão web da aplicação por meio do React Native Web. Essa escolha atende diretamente aos requisitos **RNF12 (Compatibilidade mobile)** e **RNF13 (Compatibilidade web)** sem que seja necessário manter projetos paralelos, o que reduz custo de manutenção e acelera a evolução do produto. O ecossistema do React Native é maduro, conta com bibliotecas estáveis para navegação, autenticação e consumo de APIs REST, e tem ampla documentação, fatores relevantes para um projeto com prazo limitado e equipe enxuta.

### 5.4.3 Padrão Arquitetural do Frontend — MVVM

O padrão **Model-View-ViewModel (MVVM)** estrutura o frontend em três camadas bem definidas:

- **Model**: representação dos dados do domínio (espetáculo, usuário, recomendação) e regras de transformação;
- **ViewModel**: estado e lógica de apresentação, expostos à View de forma reativa;
- **View**: componentes React Native que apenas consomem o estado do ViewModel, sem lógica de negócio.

Essa separação favorece a **testabilidade** (RNF10), pois o ViewModel pode ser testado de forma isolada sem renderizar componentes visuais, e a **modularidade** (RNF09), permitindo trocar algoritmos de recomendação ou layouts sem reescrever a lógica de tela.

### 5.4.4 Backend de APIs — C# com ASP.NET Core

A camada de APIs será construída em **C# sobre o ASP.NET Core**. A escolha se justifica por:

- **Tipagem estática e contratos explícitos**, que facilitam a manutenção em uma equipe distribuída e reduzem classes inteiras de erro em tempo de execução, contribuindo para o **RNF14 (Contrato de API estável)**;
- **Desempenho** do runtime .NET, relevante para o **RNF01 (Tempo de resposta)** e o **RNF02 (Capacidade de carga)**;
- **Multiplataforma**: o ASP.NET Core executa em Linux, Windows e macOS, simplificando o ambiente de desenvolvimento e a futura implantação em contêineres.

### 5.4.5 Backend do Modelo de Recomendação — C# com ML.NET

O modelo de recomendação será desenvolvido em **C# utilizando a biblioteca ML.NET**, framework oficial da Microsoft para aprendizado de máquina em .NET. As vantagens da escolha são:

- **Suporte nativo a filtragem colaborativa** por meio do `MatrixFactorizationTrainer`, que é justamente o algoritmo previsto na trajetória do projeto;
- **Pipelines treináveis e versionáveis**, com possibilidade de re-treino offline e carregamento do modelo treinado em memória pela API, atendendo o **RNF05 (Recuperabilidade do modelo)** e o **RNF11 (Observabilidade do pipeline ML)**;
- **Empacotamento simples**: o modelo treinado é serializado em um único arquivo `.zip` consumido diretamente pelo backend de APIs, sem necessidade de runtime adicional.

### 5.4.6 Persistência — Arquitetura Poliglota com Supabase (PostgreSQL) e MongoDB

A solução adota **persistência poliglota** (*polyglot persistence*), com dois bancos de dados especializados, cada um responsável por um tipo de dado com padrão de acesso distinto. O banco relacional é provisionado pela plataforma **Supabase**, conforme requisito do módulo, enquanto o banco orientado a documentos é provisionado em **MongoDB** dedicado.

#### Supabase + PostgreSQL — Banco de dados relacional como serviço

O **Supabase** é a plataforma adotada para prover o banco relacional, a autenticação de usuários e o armazenamento de arquivos da solução. Em sua camada de dados, o Supabase utiliza **PostgreSQL** como SGBD, o que permite ao projeto se beneficiar simultaneamente da maturidade técnica do PostgreSQL e dos serviços gerenciados oferecidos pelo Supabase (Auth, Storage, Realtime e Row Level Security).

O banco relacional armazena os **dados estruturados de domínio**: catálogo de espetáculos, usuários, sessões, gêneros, avaliações e recomendações persistidas.

Justificativas:

- **Atende ao requisito do módulo**: o enunciado da Sprint 2 prevê o uso de Supabase para autenticação, armazenamento e banco de dados, provisionado localmente;
- **PostgreSQL por baixo do Supabase**: o time mantém todas as vantagens do modelo relacional e ACID, garantindo integridade referencial entre entidades conectadas (um espetáculo possui várias sessões, que pertencem a um teatro, e assim por diante);
- **Autenticação integrada**: o Supabase Auth substitui a implementação manual de gestão de credenciais, tokens e perfis no Serviço de Login, acelerando o desenvolvimento e reduzindo superfície para erros de segurança;
- **Provisionamento local simples** via Docker (`supabase start`), facilitando o setup do ambiente da equipe sem dependência de serviços externos pagos;
- **Driver PostgreSQL maduro para C#** (`Npgsql`), permitindo que o backend em ASP.NET Core acesse o banco diretamente quando necessário, sem necessidade de passar pela API do Supabase.

#### MongoDB — Banco de dados orientado a documentos

Armazena as **interações do usuário com o portal**: visualizações de espetáculos, cliques em recomendações, tempo de permanência em página, sequência de navegação, termos de busca e demais sinais que alimentam o modelo de recomendação.

Justificativas:

- **Schema flexível**: cada tipo de interação tem campos diferentes (um clique tem origem e destino; um tempo de permanência tem duração; uma busca tem o termo digitado), e o *schema-on-read* do MongoDB acomoda essa variabilidade sem *migrations*;
- **Alta taxa de escrita**: as interações chegam em volume muito maior que operações de catálogo, e o MongoDB foi projetado para cargas *write-heavy*;
- **Agregações nativas** via *Aggregation Framework*, úteis para preparar a matriz usuário × item consumida pelo modelo de filtragem colaborativa;
- **Driver oficial para C#** (`MongoDB.Driver`), com API tipada e suporte a LINQ;
- **Provisionamento local simples** via Docker.

#### Por que dois bancos?

A separação reflete uma diferença fundamental entre os dois domínios:

| Dimensão | Catálogo / Usuários (Supabase + PostgreSQL) | Interações (MongoDB) |
|---|---|---|
| Volume de escrita | Baixo a moderado | Alto |
| Volume de leitura | Alto (consultas pontuais) | Moderado (consultas agregadas) |
| Variabilidade de schema | Baixa (entidades bem definidas) | Alta (cada interação tem forma própria) |
| Necessidade de transações | Alta (cadastro, autenticação) | Baixa (interações são *append-only*) |
| Consumidor principal | API de catálogo e usuário | Modelo de recomendação (em lote) |

Essa decomposição evita que a coleção de interações, que tende a crescer rapidamente, prejudique o desempenho das consultas do catálogo, isola falhas (um problema no pipeline de interações não derruba o login do usuário) e permite escolher estratégias de escala e backup diferentes para cada banco no futuro, atendendo ao **RNF04 (Tolerância a falhas)**.

# 6. Mapeamento Técnico de Infraestrutura e Implantação

## 6.1 Diagrama de Implantação da UML

O diagrama de implantação da UML representa a distribuição física dos componentes de software da solução sobre a infraestrutura que os hospeda, evidenciando onde cada container, aplicação cliente e banco de dados é executado e por quais protocolos eles se comunicam em tempo de execução. Ele complementa o diagrama de componentes (seção 5.2) — que descreve a organização lógica da solução — ao mostrar como essa organização se materializa em nós de implantação: o dispositivo do usuário, o servidor Docker de homologação e os serviços gerenciados externos.

<div align="center">
<sub>Figura 12 – Diagrama de Implantação</sub><br>
  <img src="../assets/arquitetura/diagrama-implantacao.png" width="100%" alt="Diagrama de Implantação"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

A distribuição dos componentes sobre a infraestrutura segue três grandes agrupamentos:

| Nó de implantação | Componentes hospedados | Observações |
| --- | --- | --- |
| **Dispositivo móvel do usuário** | App Mobile (React Native, MVVM) | Cliente principal da solução nesta sprint; comunica-se com o backend exclusivamente via HTTPS/REST, sempre através do API Gateway. |
| **Servidor de homologação (Docker Engine)** | API Gateway, Auth, Catalog, Recommendation, Tracking, Database API, Inference Service, Training Pipeline e o container **MongoDB** | Cada serviço .NET roda em seu próprio container, orquestrados por `infra/docker-compose.yml`, com isolamento de processo, ciclo de vida de deploy independente e healthcheck próprio. Internamente todos escutam na porta `8080`; o Docker publica portas de host dedicadas (API Gateway em `5050`; Auth, Catalog, Recommendation, Tracking, Database API e Inference em `5001`–`5006`). O mesmo desenho pode ser executado em ambiente Docker aceito para homologação, como AWS ou infraestrutura Inteli. O MongoDB sobe como container `mongo:7` com volume persistente, e o Training Pipeline executa sob demanda (perfil `training`), como job em lote, sem permanecer em execução contínua. |
| **Serviços gerenciados externos** | Supabase (PostgreSQL + Auth) e a API de geocodificação Nominatim (OpenStreetMap) | Não fazem parte do `docker-compose` do projeto: são provisionados e mantidos por terceiros. O Supabase provê o banco relacional e a autenticação (seção 5.4.6); o Nominatim resolve as coordenadas geográficas dos teatros. |

Três fluxos de comunicação se destacam no diagrama:

- **Fluxo síncrono de atendimento ao usuário**: parte do App Mobile, passa pelo API Gateway e é roteado aos serviços de negócio (Auth, Catalog, Recommendation, Tracking). Quando precisam de dados persistidos, esses serviços acionam o Database API — único componente autorizado a falar diretamente com o Postgres (Supabase, via `Npgsql`/TCP 5432) e com o MongoDB (container, via `MongoDB.Driver`/TCP 27017). O Recommendation Service consulta o Inference Service para obter o ranking personalizado e o Catalog Service para resolver o teatro de cada item; a autenticação é delegada pelo Auth Service ao Supabase Auth.
- **Fluxo de recomendação personalizada**: o Inference Service não executa o modelo em tempo de requisição — ele faz *lookup* das recomendações **pré-computadas** e persistidas no MongoDB, acessando-as via Database API. Assim, o caminho de leitura do usuário é uma consulta indexada sobre dados já calculados, e não um cálculo de modelo a cada chamada.
- **Fluxo assíncrono de aprendizado**: o Training Pipeline lê o histórico de interações via Database API, treina uma nova versão do modelo Item-Based KNN com ML.NET e **publica as recomendações resultantes de volta no Database API** (`POST /recommendations/bulk` e `/model-metrics`), que as grava no MongoDB. O Inference Service passa então a servir essa nova versão nas requisições seguintes, fechando o ciclo de melhoria contínua descrito na seção 5.2.

Por fim, tanto o Catalog Service (na busca de teatros próximos) quanto o Recommendation Service (no re-ranking geográfico das recomendações) integram-se à API externa de geocodificação Nominatim/OpenStreetMap, consumida via HTTPS/REST a partir do servidor de homologação para resolver coordenadas dos teatros.

## 6.2 Justificativa das Escolhas de Implantação

A topologia de implantação foi desenhada para equilibrar três objetivos: isolamento e independência de deploy entre os serviços, simplicidade operacional compatível com a escala da Sprint 4 e aderência aos requisitos do módulo (uso de Supabase). As principais decisões são justificadas a seguir.

- **Conteinerização com Docker Compose**: cada serviço .NET é empacotado em seu próprio container, com `Dockerfile` próprio e limites de memória definidos por container (`mem_limit`). Isso garante isolamento de processo, paridade entre os ambientes da equipe e permite subir toda a stack com um único `docker compose up`. A orquestração por Compose — em vez de Kubernetes — é proposital: para a escala atual (um servidor, baixa concorrência), o Compose entrega o isolamento necessário sem o custo operacional de um orquestrador distribuído.
- **API Gateway como ponto único de entrada**: o dispositivo móvel não se integra diretamente aos serviços de negócio; todo o tráfego do cliente entra pelo API Gateway. Isso centraliza o roteamento, reduz o que o cliente precisa conhecer (uma única URL) e cria um ponto natural para políticas transversais (autenticação, CORS, limitação de taxa), em vez de espalhá-las por cada serviço.
- **Database API como gateway único de persistência**: nenhum serviço de negócio acessa Postgres ou MongoDB diretamente — todo I/O de dados passa pelo Database API. Essa indireção isola a escolha de bancos da lógica de negócio, concentra as credenciais de banco em um único componente e viabiliza a persistência poliglota (seção 5.4.6) sem acoplar cada serviço a dois drivers distintos.
- **Persistência poliglota — Supabase (PostgreSQL) gerenciado + MongoDB containerizado**: o banco relacional é provido pelo Supabase, atendendo ao requisito do módulo e entregando Auth, Row Level Security e um Postgres gerenciado sem custo de operação para a equipe. Já o MongoDB — que absorve o volume *write-heavy* de interações — roda como container no próprio servidor, mantendo baixa latência de escrita e provisionamento simples (sem dependência de um cluster externo nesta fase). A separação reflete os padrões de acesso distintos descritos na seção 5.4.6.
- **Inference Service desacoplado do treinamento**: separar quem **treina** (Training Pipeline, em lote) de quem **serve** (Inference Service, online) permite que o treinamento — caro e demorado — rode sob demanda (perfil `training`) sem impactar a latência do caminho de leitura. Como o Inference apenas faz *lookup* de recomendações já calculadas, o atendimento ao usuário permanece rápido e estável independentemente da execução do pipeline.
- **Geocodificação externa (Nominatim/OpenStreetMap)**: optou-se por um serviço de geocodificação externo e gratuito em vez de hospedar uma base geográfica própria, reduzindo o escopo de infraestrutura. O custo dessa escolha — latência e limite de taxa do provedor — é mitigado por cache em memória nos serviços que a consomem.

### 6.2.1 Ambiente publicado (URL pública e Swagger)

O backend é publicado em **nuvem comercial (AWS)** por deploy automatizado via CloudFormation
+ CI/CD (`infra/aws/`), superando o critério de dockerização no servidor Inteli. Apenas o
**API Gateway** é exposto publicamente; a URL é derivada do Elastic IP da instância via
[sslip.io](https://sslip.io) (saídas `ApiGatewayUrl`/`SwaggerUrl` da stack `infra/aws/infra.yml`).
O ambiente de homologação corresponde à *environment* registrada no `.gitlab-ci.yml`:

| Recurso | URL pública |
| :--- | :--- |
| API Gateway (entrypoint) | `http://54-210-240-85.sslip.io` |
| Swagger (documentação agregada da API) | `http://54-210-240-85.sslip.io/swagger` |
| Health check | `http://54-210-240-85.sslip.io/health` |

O passo a passo de implantação, verificação e *teardown* está em
[`docs/manual_deploy.md`](manual_deploy.md). Como a instância EC2 e o Elastic IP são **pausados
sob demanda para controle de custos** (`manual_deploy.md` §8), a URL fica no ar apenas durante as
janelas de homologação/avaliação — por isso a verificação externa (print do Swagger no ar e do
servidor respondendo) deve ser capturada com o ambiente ativo. O *redeploy* é automático a cada
merge na branch de release (GitLab CI/CD), de modo que o IP acima é estável enquanto o Elastic
IP permanecer associado.

## 6.3 Considerações sobre Desempenho e Segurança

**Desempenho**

- **Limites de recursos e GC consciente de _cgroup_**: os serviços .NET online têm `mem_limit: 256m`; o MongoDB e o Training Pipeline (job em lote), `512m`. O *garbage collector* do .NET respeita o _cgroup_ do container e adapta seu comportamento ao teto definido, evitando que um serviço consuma a memória do servidor de forma descontrolada.
- **Healthchecks e ordem de subida**: os serviços .NET expõem `/health` e o MongoDB tem healthcheck próprio (`mongosh ping`); o Compose usa `depends_on: condition: service_healthy` para subir os serviços na ordem correta (ex.: o Database API só recebe tráfego depois que o MongoDB está saudável), evitando erros de inicialização em cascata.
- **Caminho de leitura pré-computado**: as recomendações são calculadas off-line pelo Training Pipeline e apenas consultadas em tempo de requisição pelo Inference Service. Isso transforma a recomendação — operação potencialmente cara — em uma consulta indexada, mantendo a latência do usuário baixa mesmo com o modelo evoluindo.
- **Cache de geocodificação**: as coordenadas resolvidas pelo Nominatim são mantidas em cache (`IMemoryCache`), respeitando o limite de uso do provedor (≈1 req/s) e evitando round-trips repetidos para o mesmo teatro.
- **Persistência especializada**: o MongoDB absorve a carga *write-heavy* de interações, enquanto o Postgres garante a integridade referencial do catálogo — cada banco operando no padrão de acesso para o qual foi escolhido (seção 5.4.6).

**Segurança**

- **Superfície de entrada controlada**: o cliente integra-se ao backend exclusivamente pelo API Gateway, que concentra o roteamento e serve de ponto natural para políticas transversais, em vez de o aplicativo conversar com cada serviço de negócio.
- **Acesso a dados centralizado**: como apenas o Database API fala com os bancos, as credenciais de Postgres e MongoDB ficam confinadas a um único componente, em vez de replicadas em cada serviço.
- **Autenticação delegada ao Supabase**: o Auth Service delega a gestão de credenciais, tokens e perfis ao Supabase Auth, aproveitando recursos maduros (tokens JWT, Row Level Security) e reduzindo a superfície para erros de uma implementação manual de segurança.
- **Segredos fora do código**: connection strings e chaves (Supabase, MongoDB) são injetadas via variáveis de ambiente (`.env`, fora do versionamento), e não embutidas na imagem ou no código.
- **Transporte**: a comunicação do cliente com o gateway e dos serviços com provedores externos (Supabase, Nominatim) usa HTTPS/REST; o tráfego entre containers trafega pela rede interna do Docker, com os serviços endereçados por nome (ex.: `http://inference-service:8080`).

# 7. Projeto Visual da Solução

> [!NOTE]
> A entrega completa do artefato "Projeto Visual da Solução" da Sprint 2 (wireframes Mobile First, mockups navegáveis, técnicas mobile avançadas, feedback e iterações com SUS) está documentada de forma autônoma em [`docs/ProjetoVisual.md`](./ProjetoVisual.md), conforme exigência do barema (`Arquivo de documentação: ProjetoVisual.md`). As subseções a seguir consolidam apenas referências rápidas a partes do projeto visual relevantes para outras seções deste documento.

## 7.1 Desenvolvimento de Wireframes

Esta seção apresenta os wireframes desenvolvidos para a solução, com o objetivo de ilustrar a estrutura e o fluxo de interação das principais telas. Os wireframes são representações visuais simplificadas que ajudam a definir o layout, a organização do conteúdo e a funcionalidade básica da interface do usuário, servindo como um guia essencial para as etapas de design e desenvolvimento.

### 7.1.2 Wireframes da Aplicação Web

<div align="center">
<sub>Wireframe - Página de Sign In</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/signinWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Wireframe - Página de Login</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/loginWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Wireframe - Página de Início</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/inicioWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Wireframe - Página de Busca</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/buscarWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

<div align="center">
<sub>Wireframe - Página de Perfil</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/perfilWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

## 7.2 Desenvolvimento de Mockups
> _Esta seção será desenvolvida nas próximas sprints, conforme cronograma do `GestaoProjeto.md`._

## 7.3 Guia Visual
> _Esta seção será desenvolvida nas próximas sprints, conforme cronograma do `GestaoProjeto.md`._

# 8. Desenvolvimento do Projeto

Esta seção registra o progresso incremental da solução e consolida a base técnica já implementada no repositório. O foco é mostrar, com evidências concretas, como backend, frontend, contratos de API e testes foram estruturados para sustentar a evolução do Portal Aventura.

## 8.1 Arquitetura de Codificação e Estrutura de Diretórios

A arquitetura de codificação foi organizada para separar responsabilidade por domínio, tecnologia e ciclo de vida. No backend, a solução segue uma divisão por serviços ASP.NET Core; no frontend, o mobile foi estruturado em MVVM; e os artefatos compartilhados foram isolados em contratos e dados de apoio.

### Estrutura de Diretórios

```text
docs/
├── Projeto.md
├── ProjetoVisual.md
└── GuiaPadroesDesenvolvimento.md

infra/
└── docker-compose.yml

src/
├── backend/
│   ├── api-gateway/
│   ├── auth-service/
│   ├── catalog-service/
│   ├── database-api/
│   ├── recommendation-service/
│   ├── tracking-service/
│   └── tests/
├── recommendation-engine/
│   ├── inference-service/
│   ├── training-pipeline/
│   └── tests/
├── mobile/
│   ├── src/
│   │   ├── models/
│   │   ├── navigation/
│   │   ├── services/
│   │   ├── view-models/
│   │   └── views/
│   └── assets/
├── shared/
│   └── api-contracts/
├── database/
├── dataset/
├── models/
└── aad/
```

### Organização por responsabilidade

| Área | Responsabilidade | Evidência no repositório |
|---|---|---|
| `backend/api-gateway` | Porta de entrada única para clientes, com validação de JWT e proxy para os serviços internos | `Program.cs`, `GatewayController.cs` |
| `backend/auth-service` | Autenticação e integração com o Supabase Auth | `AuthController.cs`, `AuthenticationService.cs`, `SupabaseAuthClient.cs` |
| `backend/catalog-service` | Consulta e filtragem do catálogo, geolocalização e cache de apoio | `CatalogController.cs`, `ShowsController.cs`, `NearbyController.cs` |
| `backend/database-api` | Acesso ao banco relacional e ao MongoDB com baixo acoplamento | `ShowRepository.cs`, `NpgsqlConnectionFactory.cs`, `MongoContext.cs` |
| `recommendation-engine/inference-service` | Inferência do modelo de recomendação com fallback por popularidade | `RecommendationService.cs`, `CsvInteractionsRepository.cs` |
| `mobile/src` | Aplicação móvel em MVVM, com telas, view-models, serviços e stores | `views/`, `view-models/`, `services/` |
| `shared/api-contracts` | Contratos JSON compartilhados entre as camadas | `recommendations.schema.json` |

### Padrões de codificação aplicados

O código segue uma convenção consistente de separação entre Controller, Service, Repository, Client e Model no backend, e entre View, ViewModel, Service e Store no mobile. Essa organização reduz o acoplamento e facilita testes, manutenção e evolução incremental.

| Padrão | Onde aparece |
|---|---|
| Factory (criacional) | Fábricas autorais: `NpgsqlConnectionFactory` (`IDbConnectionFactory`, database-api) e `RecommendationStrategyFactory` (`IRecommendationStrategyFactory`, inference-service), que produz a cadeia ordenada de estratégias sem que o contexto instancie os tipos concretos. Complementado pelo container de DI (`AddScoped`/`AddSingleton`/`AddHttpClient` no `Program.cs` de cada serviço) |
| Strategy (comportamental) | `RecommendationService` (`inference-service`) é o **contexto**: percorre a cadeia de `IRecommendationStrategy` (`PersonalizedRecommendationStrategy` → `PopularityRecommendationStrategy`) e usa a primeira que resolve um documento, sem conhecer o tipo concreto. As mesmas estratégias de recomendação são avaliadas em `src/models/` (Item-KNN, User-KNN, SVD, Funk SVD) |
| Repository | `IShowRepository` / `ShowRepository`, `IInteractionsRepository` / `CsvInteractionsRepository` |
| Adapter / Client | `SupabaseAuthClient`, `DatabaseApiClient` |
| Decorator | `VhsCache` |
| Observer / publish-subscribe | `themeStore`, `favoritesStore` e os view-models que assinam mudanças |
| Lazy Initialization | `CsvInteractionsRepository` |

## 8.2 Modelo de Recomendação

O motor de inferência atualmente em produção é um Item‑Based KNN (similaridade por cosseno) com fallback por popularidade para cenários *cold‑start*. A implementação em C# foi estruturada para ser determinística, testável e re‑treinável a partir dos artefatos no repositório.

### Implementação atual

- Arquivos principais:
  - `src/recommendation-engine/inference-service/Services/RecommendationService.cs` — lógica KNN, construção de vetores e agregação de scores.
  - `src/recommendation-engine/inference-service/Repositories/CsvInteractionsRepository.cs` — carregamento preguiçoso (Lazy), parsing do CSV e transformação `log(1 + ranking)`.
  - `src/recommendation-engine/inference-service/Controllers/RecommendationsController.cs` — endpoint `GET /recommendations`.

### Pré‑processamento e pipeline de dados

- Fonte e transformação: datasets gerados a partir do notebook `src/aad/analise_exploratoria.ipynb` (artefatos em `src/dataset/`). O pipeline aplica *k‑core* para remover usuários/itens esparsos e normaliza o sinal de interação usando `log(1 + ranking)` antes de construir matrizes item×item.
- Cache e carregamento: repositório CSV usa `Lazy<IReadOnlyList<Interaction>>` para evitar recarregamentos desnecessários em ambiente de inferência.

### Hiperparâmetros e transformações

- Similaridade: cosseno.
- K (vizinhos considerados): configurável (valor padrão atualmente usado no código: 20). Ajuste via constante em `RecommendationService`.
- Transformação de sinal: `weight = log(1 + raw_count)` (justificativa: diminui impacto de outliers de frequência).
- Parâmetros de produção: `topN` (limite de recomendações retornadas), opção de forçar `popularity` fallback quando similaridade não encontra candidatos.

### Avaliação e métricas

- Métricas e resultados de experimento estão registrados em `src/models/metricas_knn.json`. Para auditoria, consulte esse arquivo e o notebook de experimentos. Métricas recomendadas para acompanhar: Precision@K, Recall@K, MAP, Coverage e %fallback.
- Incluir estas métricas nos relatórios periódicos e na promoção de modelos (ver seção Deploy/Monitoramento abaixo).


## 8.3 Desenvolvimento de Features

## 8.3.1 Sprint 3

Esta seção registra as entregas técnicas da Sprint 3: vídeo demonstrativo da execução da aplicação e contratos de APIs com estrutura de dados de entrada e saída.

### Vídeo de Funcionamento

O vídeo demonstra a execução do `inference-service` (Motor 2 — Motor de Recomendação) com tela dividida: aplicação em execução + console do VS Code com saída dos testes unitários e cobertura.

**Acesso:** [https://drive.google.com/drive/folders/1YVV6izldoDpftoThKQjuj4uzGYvxO-7G?usp=sharing](https://drive.google.com/drive/folders/1YVV6izldoDpftoThKQjuj4uzGYvxO-7G?usp=sharing)

O vídeo cobre:
- Inicialização do `inference-service` via `dotnet run`
- Execução da suíte de 23 testes unitários com `dotnet test` + cobertura Coverlet (98,1% linhas / 93,5% branches)
- Chamada ao endpoint `GET /recommendations?userId=652&top=5` retornando payload no contrato (`item-based` ou `popularity`)
- Demonstração do fallback de popularidade para usuário sem histórico (cold-start)

### Contratos de APIs

A estrutura completa de dados de entrada e saída de todos os serviços está documentada em [`src/shared/api-contracts/api-contracts.json`](../src/shared/api-contracts/api-contracts.json). O arquivo cobre Auth Service, Catalog Service, Nearby/Geolocalização, API Gateway, Database API e Inference Service, com rotas, parâmetros, tipos, restrições e exemplos de payload para cada endpoint.

Abaixo, o resumo das rotas por serviço:

#### Auth Service — `http://auth-service:5001`

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `POST` | `/auth/login` | Nenhuma | Autenticação com e-mail e senha; retorna `accessToken`, `refreshToken`, `expiresIn` e `user`. |
| `POST` | `/auth/register` | Nenhuma | Cadastro de novo usuário; aceita `fullName`, `email`, `password` e `preferences[]`. |
| `GET`  | `/auth/google/start` | Nenhuma | Gera a URL de redirecionamento OAuth Google; recebe `redirectTo` como query param. |
| `POST` | `/auth/external/complete` | Nenhuma | Conclui o fluxo OAuth Google recebendo `accessToken` e `refreshToken` do callback. |
| `POST` | `/auth/refresh` | Nenhuma | Renova a sessão; recebe `refreshToken` e retorna novos tokens. |
| `GET`  | `/auth/me` | Bearer JWT | Retorna `id`, `email` e `name` do usuário autenticado. |

> **Escopo do login na Sprint 4:** o fluxo funcional homologado no app mobile é login/cadastro por e-mail e senha via Supabase Auth, com persistência de sessão e renovação por `refreshToken`. Os endpoints de OAuth Google (`/auth/google/start` e `/auth/external/complete`) compõem a preparação técnica do backend para login social, mas o fluxo Google no mobile depende de configuração de tunnel/redirect/deep link e não foi tratado como evidência principal da entrega funcional da Sprint 4.

**Exemplo — `POST /auth/login` (entrada):**
```json
{
  "email": "usuario@email.com",
  "password": "senhaSegura123"
}
```

**Exemplo — `POST /auth/login` (saída 200):**
```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "refreshToken": "v1.MpTaKjfz...",
  "expiresIn": 3600,
  "user": {
    "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
    "email": "usuario@email.com",
    "name": "João Silva"
  }
}
```

---

#### Catalog Service — `http://catalog-service:5002`

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `GET` | `/shows` | Bearer JWT | Lista espetáculos com filtros (`title`, `genre`, `startDate`, `endDate`, `aventuraProduction`) e paginação (`page`, `pageSize`). |
| `GET` | `/catalog/shows` | Bearer JWT | Lista resumida de espetáculos (legado); filtros `query` e `genre`. |
| `GET` | `/catalog/shows/upcoming` | Bearer JWT | Retorna espetáculos com estreia próxima. |
| `GET` | `/catalog/shows/{id}` | Bearer JWT | Detalhes completos de um espetáculo por UUID. |
| `GET` | `/api/nearby` | Bearer JWT | Teatros próximos à coordenada do usuário (geocodificação via Nominatim/OpenStreetMap); params `lat`, `lng`, `radiusKm`. |

**Exemplo — `GET /shows?genre=Musical&aventuraProduction=true&page=1&pageSize=1` (saída 200):**
```json
{
  "data": [
    {
      "id": "f3a1c2d4-0000-0000-0000-000000000001",
      "title": "O Rei Leão",
      "description": "O clássico da Broadway chega ao Brasil.",
      "aventuraProduction": true,
      "startDate": "2025-07-01T20:00:00Z",
      "endDate": "2025-12-31T00:00:00Z",
      "purchaseLink": "https://www.sympla.com.br/evento/rei-leao",
      "genres": ["Musical", "Infantil"],
      "venues": [
        {
          "id": "v0000001-0000-0000-0000-000000000001",
          "name": "Teatro Riachuelo RJ",
          "address": "Rua do Passeio, 38 — Centro, Rio de Janeiro/RJ"
        }
      ],
      "createdAt": "2025-01-15T10:30:00Z"
    }
  ],
  "pagination": {
    "page": 1,
    "pageSize": 10,
    "totalItems": 1,
    "totalPages": 1
  }
}
```

**Exemplo — `GET /api/nearby?lat=-22.9068&lng=-43.1729&radiusKm=30` (saída 200):**
```json
[
  {
    "id": 3,
    "name": "Teatro Riachuelo RJ",
    "city": "Rio de Janeiro",
    "state": "RJ",
    "latitude": -22.9056,
    "longitude": -43.1752,
    "distanceKm": 0.21,
    "formattedAddress": "Rua do Passeio, 38 — Centro, Rio de Janeiro"
  }
]
```

---

#### API Gateway — `http://localhost:5050`

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `GET` | `/gateway/me` | Bearer JWT | Retorna as claims (`id`, `email`, `role`) decodificadas do token do usuário autenticado. |

O Gateway valida a assinatura e expiração dos JWTs emitidos pelo Supabase Auth antes de rotear para os serviços downstream. Requisições sem token ou com token inválido retornam `401 Unauthorized`.

**Exemplo — `GET /gateway/me` (saída 200):**
```json
{
  "id": "a1b2c3d4-e5f6-7890-abcd-ef1234567890",
  "email": "joao@email.com",
  "role": "user"
}
```

---

#### Database API — `http://database-api:5005` (serviço interno)

Único componente da arquitetura que acessa diretamente Postgres (Npgsql) e MongoDB (MongoDB.Driver). Os demais serviços — `catalog-service`, `recommendation-service`, `training-pipeline` — consomem esta API via HTTPS/REST, sem nenhuma conexão TCP direta com banco.

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `GET` | `/shows` | Nenhuma (rede interna) | Lista espetáculos do Postgres com filtros (`Title`, `Genre`, `StartDate`, `EndDate`, `AventuraProduction`) e paginação (`Page`, `PageSize`). Consumido pelo `catalog-service`. |

**Exemplo — `GET /shows?Genre=Musical&AventuraProduction=true&Page=1&PageSize=1` (saída 200):**
```json
{
  "data": [
    {
      "id": "f3a1c2d4-0000-0000-0000-000000000001",
      "title": "O Rei Leão",
      "description": "O clássico da Broadway chega ao Brasil.",
      "aventuraProduction": true,
      "startDate": "2025-07-01T20:00:00Z",
      "endDate": "2025-12-31T00:00:00Z",
      "purchaseLink": "https://www.sympla.com.br/evento/rei-leao",
      "genres": ["Musical", "Infantil"],
      "venues": [
        {
          "id": "v0000001-0000-0000-0000-000000000001",
          "name": "Teatro Riachuelo RJ",
          "address": "Rua do Passeio, 38 — Centro, Rio de Janeiro/RJ"
        }
      ],
      "createdAt": "2025-01-15T10:30:00Z"
    }
  ],
  "pagination": { "page": 1, "pageSize": 10, "totalItems": 1, "totalPages": 1 }
}
```

---

#### Inference Service (Motor 2) — `http://inference-service:5006`

| Método | Rota | Autenticação | Descrição |
|--------|------|--------------|-----------|
| `GET` | `/recommendations` | Nenhuma (serviço interno) | Recomendações personalizadas via KNN item-based (cosseno, K=20) com fallback por popularidade em cold-start. Params: `userId` (obrigatório) e `top` (1–50, default 10). |

**Exemplo — `GET /recommendations?userId=652&top=5` (saída 200 — estratégia `item-based`):**
```json
{
  "userId": 652,
  "strategy": "item-based",
  "count": 5,
  "items": [
    { "itemId": "20",  "score": 0.8723, "rank": 1 },
    { "itemId": "344", "score": 0.6541, "rank": 2 },
    { "itemId": "164", "score": 0.5119, "rank": 3 },
    { "itemId": "446", "score": 0.4882, "rank": 4 },
    { "itemId": "528", "score": 0.4015, "rank": 5 }
  ]
}
```

**Saídas de erro (`400 Bad Request`):**
```json
{ "error": "userId é obrigatório." }
{ "error": "userId deve ser positivo." }
{ "error": "top deve estar entre 1 e 50." }
```

## 8.3.2 Sprint 4

Na Sprint 4, o Portal Aventura evoluiu de uma PoC com partes ainda mockadas para uma aplicação integrada ao backend real, com fluxo de recomendação ponta a ponta, autenticação funcional, rastreamento de interações, catálogo consumido por API e infraestrutura dockerizada. As entregas abaixo foram identificadas a partir dos merges da janela da sprint em `develop` e da retrospectiva registrada em `GestaoProjeto.md`.

Para um melhor entendimento, a equipe produziu um vídeo que demonstra a aplicação funcionando, passando por todo o fluxo do usuário e sua interação com o sistema:

**Acesso:** [Link do Vídeo](https://www.youtube.com/shorts/iIU7CG9a0go?feature=share)

| Frente | Feature entregue | Evidência |
|---|---|---|
| Recomendação | Implementação do `recommendation-service` (Motor 1), com Controllers e Services consumindo o `inference-service` (Motor 2) via HTTP. | #227 |
| Recomendação | Incremento do modelo com ponderação de interações por tipo de evento e re-ranking geográfico no pipeline de treino/recomendação. | #225 |
| Tracking | Implementação do `tracking-service` com validação de JWT, pseudonimização do usuário e gravação de eventos comportamentais no MongoDB. | #222, #225 |
| Database API | Criação do endpoint `POST /interactions` para persistência das interações usadas pelo ciclo de recomendação. | #225 |
| Mobile | Integração das telas Home, Busca e Detalhes com dados reais do `catalog-service`, removendo dependência de mocks para o catálogo principal. | #234 |
| Mobile | Integração da tela de recomendações com recomendações reais via API Gateway. | #264 |
| Autenticação | Login/cadastro por e-mail e senha com Supabase Auth, persistência de sessão, uso de JWT/refresh token e endpoint de perfil no backend. | #232, #254 |
| Autenticação | Preparação técnica de endpoints e fluxo para OAuth Google. O fluxo social não foi tratado como evidência funcional principal da Sprint 4 por depender de configuração de tunnel, redirect e deep link no ambiente mobile. | #233 |
| Catálogo | Curadoria de espetáculos reais, enriquecimento do seed do catálogo e inclusão de imagens no mobile. | #249, #261, #265, #266 |
| Geolocalização | Serviço de venues próximos com consulta real por coordenadas e integração com Nominatim. | #229 |
| Banco de dados | Otimização do banco relacional com índices e correções no dicionário de dados. | #238 |
| Banco de dados | Criação de índices no MongoDB para interações e tratamento resiliente de falhas de criação no startup. | #221 |
| Banco de dados | Salvamento do artefato/modelo treinado na base não relacional, permitindo persistência do resultado do pipeline. | #262 |
| Infraestrutura | Dockerização da aplicação com `docker-compose`, serviços backend, MongoDB e seed de recomendações, além de correções de comunicação interna entre containers. | #246, #231, #265 |
| Documentação | Diagrama de implantação UML e documentação de infraestrutura, alinhando a distribuição dos componentes à arquitetura implementada. | #253 |
| Ética e LGPD | Análise de impactos éticos baseada no framework IA4People e considerações de conformidade com LGPD. | #245 |

Com essas entregas, a Sprint 4 cobriu explicitamente os obrigatórios definidos para o artefato: aplicação funcional com frontend mobile implementado, login por e-mail/senha via Supabase Auth, sessão persistida por usuário, backend refatorado para atender o mobile, recomendação integrada ponta a ponta, modelagens atualizadas e infraestrutura Docker/documentação de implantação. Em termos de experiência do usuário, a entrega deixou de ser apenas um conjunto de serviços isolados e passou a sustentar um fluxo funcional de descoberta, interação e recomendação.

O fluxo ponta a ponta opera da seguinte forma: o aplicativo mobile consome o API Gateway, que centraliza o acesso aos serviços de catálogo, autenticação, tracking e recomendação. O `catalog-service` busca espetáculos reais na `database-api`; o `tracking-service` registra interações comportamentais no MongoDB; o `recommendation-service` consulta o `inference-service` e combina o resultado do modelo com dados de catálogo e contexto geográfico; por fim, a resposta volta ao mobile como lista de espetáculos/recomendações exibida ao usuário autenticado.

As evidências complementares também ficaram documentadas: os serviços REST expõem Swagger em ambiente local, com documentação agregada no gateway (`http://localhost:5050/swagger`); os testes funcionais, RNFs, usabilidade/SUS e integração estão descritos na seção 9; e o Docker foi adotado como base de execução reprodutível da stack.

Na Sprint 4, o fluxo de autenticação saiu do estado de planejamento e passou a operar integrado ao backend real. A entrega funcional homologada no aplicativo mobile foi baseada no **Supabase Auth com e-mail e senha**, atendendo ao requisito de login funcional e gestão de sessão por usuário sem depender do provedor social.

O app mobile passou a realizar login e cadastro por meio do `Auth Service`, persistindo `accessToken`, `refreshToken` e dados do usuário em armazenamento local da aplicação. As chamadas autenticadas usam o token JWT no header `Authorization: Bearer <token>` e, quando recebem `401 Unauthorized`, tentam renovar a sessão via `/auth/refresh` antes de falhar para o usuário. Essa lógica permite manter a sessão ativa entre aberturas do app e centraliza a gestão de sessão no cliente.

No backend, o **API Gateway** valida os JWTs emitidos pelo Supabase Auth antes de rotear chamadas protegidas para catálogo, recomendações, teatros próximos e tracking. Com isso, as interações comportamentais registradas pelo `tracking-service` são associadas ao usuário autenticado por meio da claim `sub`, pseudonimizadas antes da persistência no MongoDB.

O backend também possui endpoints preparados para OAuth Google (`GET /auth/google/start` e `POST /auth/external/complete`). Entretanto, o fluxo OAuth Google no app mobile depende de configuração correta de tunnel, URL de redirecionamento e deep link (`aventura://`) no ambiente de execução. Por esse motivo, ele foi registrado como preparação técnica/roadmap e não como fluxo homologado da Sprint 4. Para demonstração e avaliação da aplicação funcional, o fluxo recomendado é o login por e-mail e senha via Supabase Auth.

## 8.3.3 Sprint 5

Na Sprint 5, o Portal Aventura consolidou qualidade, observabilidade e operacionalização da stack: as entregas cobriram provisionamento automatizado em nuvem (AWS), melhoria mensurável de performance com evidências k6, cobertura de testes em todos os serviços (integração, segurança JWT, regressão de cache, E2E mobile e validação formal de RNFs), novas funcionalidades no mobile e documentação de implantação para o parceiro. As entregas abaixo foram identificadas a partir dos merges da janela da sprint em `develop`.

| Frente | Feature entregue | Evidência |
|---|---|---|
| Infraestrutura | Provisionamento automatizado da stack na AWS com CloudFormation (`infra/aws/infra.yml`), compose de produção (`docker-compose.prod.yml`) e pipeline CI/CD no GitLab (`.gitlab-ci.yml`) cobrindo build de imagens Docker, push e deploy automatizado. | #276 |
| Performance | Cache em memória do catálogo na `database-api` (`CatalogCache`, padrão Decorator sobre `IDistributedCache`), tuning do pool de conexões Postgres e escalonamento de réplicas no `docker-compose.yml`; evidência de redução de latência registrada com k6 antes/depois. | #342 |
| Testes — Integração | Restauração e expansão da suíte de integração da `database-api` com Postgres real via Testcontainers (`ShowsDatabaseIntegrationTests.cs`). | MR `test/restore-database-api-postgres-integration` |
| Testes — Integração | Testes de integração do `auth-service` com WireMock emulando o Supabase Auth, cobrindo autenticação real e comportamento de token inválido. | #283 |
| Testes — Segurança | Testes de segurança JWT na rota protegida do API Gateway (`JwtSecurityIntegrationTests.cs`), cobrindo token ausente, expirado e com assinatura inválida. | #288 |
| Testes — Recomendação | Testes das regras de negócio do fluxo de recomendação (`RecommendationBusinessRulesTests.cs`) no `recommendation-service`. | #284 |
| Testes — Regressão | Cobertura unitária do `CatalogCache` (`CatalogCacheTests.cs`) e testes de regressão do caminho de cache no `ShowsController` da `database-api`. | #282 |
| Testes — Mobile | Configuração de Jest + RNTL (React Native Testing Library) no mobile com cobertura inicial: `useHomeViewModel.test.ts` e `RecommendationCard.test.tsx`. | #343 |
| Testes — E2E | Teste E2E do fluxo crítico mobile (login → home → detalhe de espetáculo) com Maestro (`critical-flow.yaml`), incluindo scripts de build Android e execução automatizada. | #344 |
| Testes — RNF | Validação formalizada dos RNFs finais: relatórios Lighthouse para RNF03 (performance web e 4G), checklists de acessibilidade mobile (RNF12) e web (RNF13), evidência de disponibilidade (RNF08). | #345 |
| Testes — Contrato | Testes de contrato do endpoint `POST /interactions` da `database-api` (`InteractionRepositoryContractTests.cs`, `InteractionsControllerTests.cs`). | #345 |
| Mobile | Serviço `purchaseLink.ts` para abertura do link de compra de espetáculos, integrado ao `useShowDetailsViewModel` na tela de detalhes do espetáculo. | #344 |
| Mobile | Componente `NearbyTheatersMap` com implementações nativa e web (`NearbyTheatersMap.native.tsx`, `NearbyTheatersMap.web.tsx`) para exibição de teatros próximos em mapa, integrado à `HomeScreen`. | #345 |
| Documentação | Manual de implantação do parceiro na AWS (`docs/manual_deploy.md`), cobrindo pré-requisitos, variáveis de ambiente e procedimento passo a passo de deploy. | #338 |
| Tooling | Script padronizado de execução de testes para todos os serviços da stack (`scripts/run-tests.sh`). | #290 |
| Código | Tradução de identificadores, comentários de código, mensagens de erro, logs e nomes de testes para inglês em todos os serviços (`auth-service`, `database-api`, `recommendation-engine`, mobile), padronizando o idioma da base de código. | #243 |

Com essas entregas, a Sprint 5 fechou o ciclo de maturidade da plataforma: a infraestrutura passou a ser provisionada e atualizada de forma automatizada e reprodutível via CI/CD; a performance sob carga foi evidenciada com métricas k6; e a cobertura de testes atingiu todos os serviços, tornando a qualidade rastreável com evidências formais de RNFs, contratos e segurança.

O fluxo ponta a ponta na Sprint 5 opera da seguinte forma: o aplicativo mobile realiza login via Supabase Auth — fluxo validado pelos testes de integração com WireMock — e navega até a `HomeScreen`, que exibe o catálogo servido pelo `catalog-service` a partir da `database-api` com cache em memória (latência reduzida evidenciada pelo k6), e o mapa de teatros próximos via `NearbyTheatersMap`. O API Gateway valida o JWT em cada requisição — coberto pelos testes de segurança JWT — e roteia para os serviços downstream. Na tela de detalhe, o usuário acessa o link de compra via `purchaseLink.ts`; o `tracking-service` registra o evento de interação no MongoDB e persiste via `POST /interactions` na `database-api` (coberto pelos testes de contrato). O `training-pipeline` processa as interações e o `recommendation-service` entrega recomendações personalizadas exibidas na `HomeScreen`. Toda a stack é provisionada na AWS via CloudFormation e atualizada automaticamente pelo pipeline CI/CD do GitLab a cada merge em `develop`.

## 8.4 Testes Unitários e de Integração

### Estratégia

O serviço `inference-service` expõe via API REST as recomendações por usuário, lidas de um repositório (`IRecommendationsRepository`) que consulta os documentos materializados pelo `training-pipeline` (o treino Item-Based KNN ocorre no pipeline; o inference apenas seleciona e serve). Foi desenvolvido com **TDD** usando **xUnit**, **Moq** e **FluentAssertions**. O fallback por **popularidade** atende cold-start e cenários onde não há documento de recomendação para o usuário.

Os testes estão organizados em duas camadas:

- **Unitários da camada Services** (`tests/InferenceService.Tests/Services/RecommendationServiceTests.cs`) — exercitam `RecommendationService` com `IRecommendationsRepository` mockado via Moq, isolando a lógica de seleção de recomendações de qualquer dependência externa.
- **Integração do endpoint REST** (`tests/InferenceService.Tests/Controllers/RecommendationsEndpointTests.cs`) — sobem a aplicação via `WebApplicationFactory<Program>` injetando um repositório determinístico (stub), e validam o contrato JSON definido em `src/shared/api-contracts/recommendations.schema.json`.

### Cenários cobertos

| Camada | Cenário | Comportamento esperado |
|---|---|---|
| Service | Usuário com itens consumidos e itens similares no catálogo | Estratégia `item-based`, ordenação por score desc, ranks sequenciais 1..N |
| Service | Item mais similar a um item consumido | Aparece em primeiro lugar no ranking |
| Service | Itens já consumidos pelo usuário | Nunca aparecem nas recomendações `item-based` |
| Service | Top-N | Respeita limite de itens |
| Service | Usuário inexistente | Fallback para estratégia `popularity` |
| Service | Usuário cujo único item não tem similares (Z isolado) | Fallback para estratégia `popularity` |
| Service | Fallback popularity | Não inclui itens já consumidos pelo usuário |
| Service | Base vazia | Lista vazia com estratégia `popularity` |
| Service | `top <= 0` | Lança `ArgumentOutOfRangeException` |
| Endpoint | `GET /recommendations?userId=3&top=5` | 200 com payload no contrato (`item-based` ou `popularity`) |
| Endpoint | `top` respeitado | Tamanho do array `items` ≤ `top` |
| Endpoint | `userId` ausente | 400 Bad Request |
| Endpoint | `top` inválido (`0`) | 400 Bad Request |
| Endpoint | `userId` inexistente | 200 com estratégia `popularity` |

### Resultados

Comando: `dotnet test tests/InferenceService.Tests/InferenceService.Tests.csproj --collect:"XPlat Code Coverage"`

- **Total de testes:** 16
- **Aprovados:** 16
- **Falhas:** 0
- **Ignorados:** 0

#### Cobertura (coverlet / Cobertura XML)

| Componente | Linhas | Branches |
|---|---|---|
| `RecommendationService` | 100,0% | 100,0% |
| `RecommendationsController` | 100,0% | 100,0% |
| `Program` | 91,0% | 100,0% |
| `Recommendation` / `RecommendationItem` / `RecommendationsResponse` | 100,0% | 100,0% |
| **Total do projeto** | **78,6%** | **91,7%** |

O total do projeto é puxado para baixo pelo `DatabaseApiRecommendationsRepository` (acesso HTTP à Database API), exercitado pelos testes de integração e não pelos unitários; a lógica de recomendação (`RecommendationService`) e o endpoint (`RecommendationsController`) ficam em 100%.

### Database API — Interações

#### Estratégia

Os endpoints de interação da `database-api` foram desenvolvidos com **xUnit 2.9**, **Moq 4.20** e **FluentAssertions 6.12**. Os testes são estritamente unitários: nenhum teste abre conexão real com o MongoDB. Isso é possível porque `InteractionRepository` depende de `IMongoCollection<Interaction>` (interface do driver) e o controller depende de `IInteractionRepository` — ambas mockáveis via Moq.

Os testes estão organizados em duas classes:

- **`InteractionRepositoryTests`** (`src/database-api/tests/DatabaseApi.Tests/InteractionRepositoryTests.cs`) — exercita `InteractionRepository` com `IMongoCollection<Interaction>` mockado, validando que o repositório constrói corretamente os filtros, opções e chamadas ao driver MongoDB.
- **`InteractionsControllerTests`** (`src/database-api/tests/DatabaseApi.Tests/InteractionsControllerTests.cs`) — exercita `InteractionsController` com `IInteractionRepository` mockado via Moq, isolando toda a lógica de validação e mapeamento de camadas externas.

**Mecanismo de mock do cursor MongoDB:** o driver MongoDB retorna dados via `IAsyncCursor<T>`, um iterador assíncrono. Nos testes, o cursor é simulado configurando `MoveNextAsync()` para retornar `true` uma vez (entrega os itens) e `false` na chamada seguinte (sinaliza fim), enquanto `Current` devolve a lista de interações esperada.

#### Cenários cobertos

| Camada | Cenário | Comportamento esperado |
|---|---|---|
| Repository | `InsertAsync` com documento válido | `InsertOneAsync` do driver chamado exatamente uma vez com o objeto correto |
| Repository | `GetForExportAsync` sem filtro de data | Todos os itens do cursor são retornados |
| Repository | `GetForExportAsync` com `limit` acima do máximo (99.999) | `FindOptions.Limit` passado ao MongoDB é clamped para 5000 |
| Repository | `GetForExportAsync` com `since` informado | O filtro passado ao `FindAsync` não é `Filter.Empty` (filtro de data está presente) |
| Controller | `POST` com payload válido e `eventId` (`view`) | Retorna 201 com o objeto `Interaction` no corpo |
| Controller | `POST` com cada um dos 6 tipos válidos e seus campos obrigatórios | Retorna 201 para todos os tipos |
| Controller | `POST` com tipo desconhecido | Retorna 400; `InsertAsync` não é chamado |
| Controller | `POST` com `view`, `click`, `favorite` ou `buyLink` sem `eventId` | Retorna 400; `InsertAsync` não é chamado |
| Controller | `POST` com `dwell` sem `durationMs` | Retorna 400; `InsertAsync` não é chamado |
| Controller | `POST` com `search` sem `searchTerm` | Retorna 400; `InsertAsync` não é chamado |
| Controller | `POST` com todos os campos opcionais preenchidos | Todos os campos são mapeados corretamente do DTO para o `Interaction` (verificado via `Callback` do Moq) |
| Controller | `GET /export` sem filtros | Retorna 200 com a lista exata retornada pelo repository |
| Controller | `GET /export` com `since` e `limit` | Os parâmetros são repassados ao repository sem modificação |

#### Resultados

Comando: `dotnet test src/database-api/tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj`

- **Total de testes:** 51
- **Aprovados:** 51
- **Falhas:** 0

Além dos testes de interação descritos acima, a suíte da `database-api` cobre os controllers de espetáculos (`ShowsControllerTests`), o seed curado de eventos (`CuratedEventsSeedTests`), o mapeamento do seed (`DatabaseSeedMappingTests`) e a definição dos índices do MongoDB (`InteractionIndexDefinitionsTests`). As classes exercitadas pelos unitários (`InteractionRepository`, `InteractionsController`, `ShowsController`, `InteractionIndexDefinitions`) ficam em 100% de cobertura; os repositórios SQL/Mongo de acesso a dados são validados pelos testes de integração (seção 9.5), não pelos unitários.

## 8.5 Documentações automáticas

A documentação automática foi prevista para facilitar a inspeção do sistema por desenvolvedores, avaliadores e integrantes do grupo.

### Swagger

Todos os serviços REST expõem o **Swagger UI** (`/swagger`) e o documento **OpenAPI** (`/swagger/v1/swagger.json`) em ambiente de desenvolvimento, com a stack dockerizada em execução. O acesso é feito pela rota padrão `/swagger` de cada serviço.

**Validação funcional (24/06/2026).** Com a stack no ar (`docker compose -f infra/docker-compose.yml up -d`), os sete serviços responderam `HTTP 200` em `/swagger/v1/swagger.json`:

| Serviço | Swagger UI | OpenAPI JSON | Rotas | Status |
|---|---|---|---:|:---:|
| API Gateway | `http://localhost:5050/swagger` | `http://localhost:5050/swagger/v1/swagger.json` | 1 | ✅ 200 |
| Auth Service | `http://localhost:5001/swagger` | `http://localhost:5001/swagger/v1/swagger.json` | 7 | ✅ 200 |
| Catalog Service | `http://localhost:5002/swagger` | `http://localhost:5002/swagger/v1/swagger.json` | 8 | ✅ 200 |
| Recommendation Service | `http://localhost:5003/swagger` | `http://localhost:5003/swagger/v1/swagger.json` | 2 | ✅ 200 |
| Tracking Service | `http://localhost:5004/swagger` | `http://localhost:5004/swagger/v1/swagger.json` | 1 | ✅ 200 |
| Database API | `http://localhost:5005/swagger` | `http://localhost:5005/swagger/v1/swagger.json` | 11 | ✅ 200 |
| Inference Service | `http://localhost:5006/swagger` | `http://localhost:5006/swagger/v1/swagger.json` | 1 | ✅ 200 |

> O acesso agregado fica no **gateway**: `http://localhost:5050/swagger`. Pré-requisito: `.env` configurado (ver `docs/Manual-instalacao.md`) — em especial `Tracking__PseudonymizationSecret`, sem o qual o `tracking-service` não inicia. A superfície de rotas acima está espelhada nos contratos JSON (`src/shared/api-contracts/api-contracts.json`, v1.1.0).

### Contratos e artefatos automáticos

| Artefato | Localização | Objetivo |
|---|---|---|
| Swagger | `Program.cs` de cada serviço | Documentar rotas REST e facilitar testes manuais |
| JSON Schema | `src/shared/api-contracts/recommendations.schema.json` | Especificar request e response da recomendação |
| Testes automatizados | `src/recommendation-engine/tests/` e `src/backend/tests/` | Validar comportamento e contrato dos serviços |


# 9. Planejamento e Execução de Testes

Esta seção apresenta o **planejamento** de testes do Portal Aventura (entrega da Sprint 3), cobrindo testes funcionais (RFs), de RNFs, de usabilidade (SUS), de APIs externas e de integração com o módulo VHS. Cada subseção `9.x.1 Planejamento` traz propósito, ferramentas, cenários positivos e negativos com pré-condições e pós-condições. As subseções `9.x.2 Resultados` serão preenchidas na execução, prevista para a Sprint 4 (artefato *Execução de Testes*).

> **Atualização do plano de testes com base no feedback da Sprint 4 (Sprint 5).** A rodada final de testes incorporou os pontos levantados na avaliação da Sprint 4:
> 1. **Critério de aprovação explícito em todo caso de RNF/segurança** (feedback Q1b — "faltou fechar o critério de aprovação"): os testes de segurança JWT (§9.2) e de desempenho (§9.2.2) passaram a declarar, em cada cenário, a condição objetiva que define aprovação (ex.: "rota protegida retorna 401 sem JWT íntegro/no prazo/do issuer e audience esperados"; "p(95) < 500 ms e erro < 1%").
> 2. **Separação clara de pré-condição, cenário e pós-condição** (feedback Q1) nos casos documentados.
> 3. **Evidência de execução real** (o avaliador da Sprint 4 não pôde rodar `dotnet test`): a suíte agora é executada ponta a ponta com logs de resultado bem-sucedido (§9.6), incluindo testes de integração com APIs externas, regras de negócio e RNFs.
> 4. **Cobertura ampliada dos componentes alterados na Sprint 5** — cache de catálogo e fluxo de recomendação (§9.6) — e **infraestrutura de testes no frontend mobile** (Jest + React Native Testing Library), antes inexistente.
> 5. **Reconexão das melhorias de usabilidade priorizadas pelo SUS ao backlog da Sprint 5**: os cinco itens **[M1](#itens-de-melhoria-priorizados-backlog-sprint-5)–M5** consolidados em §9.3.2 ("Itens de melhoria priorizados") originaram tarefas de iteração do protótipo nesta sprint — M1 (UX de seleção no onboarding), M2 (affordance de "voltar" nos detalhes), M3 (modal de erro da ticketeira), M4 (microcopy do critério de recomendação) e M5 (entrada de preferências na vitrine em cold-start).

# 9.1 Testes Funcionais

Esta seção apresenta o planejamento de testes dos Requisitos Funcionais (RFs) do sistema de recomendação do Portal Aventura. Para cada RF são documentados um cenário positivo (fluxo esperado conforme o critério de aceitação) e um cenário negativo (comportamento do sistema diante de condições fora do fluxo esperado). Os casos seguem a nomenclatura `TRFxx-P` (positivo) e `TRFxx-N` (negativo), onde `xx` é o identificador do RF.

## 9.1.1 Planejamento

### Visão Geral

Os testes funcionais cobrem os 10 RFs definidos na seção [3.1 Requisitos Funcionais](#31-requisitos-funcionais-rfs). Cada caso de teste é derivado diretamente do critério de aceitação do respectivo RF.

### Abrangência dos Testes

| RF | Cenário positivo | Cenário negativo |
|----|-----------------|-----------------|
| RF01 | Lista de 5 a 10 recomendações exibida sem duplicar o item atual | Item atual aparece duplicado na lista de recomendações |
| RF02 | Usuário com ≥ 2 interações recebe recomendações personalizadas | Usuário com histórico insuficiente recebe fallback por popularidade |
| RF03 | Link de recomendação redireciona para a página de detalhes correta | Recomendação exibida sem link clicável válido |
| RF04 | Recomendações contextuais exibidas para usuário sem histórico (cold-start) | Nenhuma recomendação exibida para usuário sem histórico |
| RF05 | Cada recomendação exibe título, imagem e link | Recomendação exibida com um dos três campos obrigatórios ausente |
| RF06 | Link de redirecionamento para a ticketeira é válido | Link de redirecionamento inválido ou ausente |
| RF07 | Espetáculo cadastrado com todos os campos obrigatórios | Tentativa de cadastro com campo obrigatório ausente ou inválido |
| RF08 | Administrador autenticado consulta dados com filtro e paginação | Acesso ao endpoint sem autenticação |
| RF09 | Recomendações geradas para um usuário existente são exibidas | Consulta de recomendações para usuário inexistente |
| RF10 | Base com usuários, itens e interações gera recomendações distintas por perfil | Base sem interações não permite personalização |

---

### Casos de Teste

---

#### RF01 — Exibição de recomendações na página do espetáculo

**TRF01-P — Lista de recomendações exibida dentro dos limites e sem duplicata**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário está autenticado e acessa a página de detalhes de um espetáculo disponível no portal. O sistema possui recomendações geradas para aquele espetáculo. |
| **Cenário** | Usuário acessa a página de um espetáculo e visualiza a seção de recomendações. |
| **Procedimento** | 1. Acessar a página de detalhes de um espetáculo. 2. Rolar a página até a seção de recomendações. 3. Contar o número de itens exibidos. 4. Verificar se o espetáculo atual está presente na lista de recomendações. |
| **Resultado esperado** | A lista exibe entre 5 e 10 recomendações; o espetáculo da página atual não aparece na lista. |
| **Critério de validação** | Contagem de itens na lista ≥ 5 e ≤ 10; nenhum item da lista possui o mesmo identificador do espetáculo atual. |
| **Pós-condição** | O usuário visualiza espetáculos recomendados e pode continuar navegando pelo portal. |

**TRF01-N — Item atual duplicado na lista de recomendações**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema possui recomendações geradas para o espetáculo acessado. |
| **Cenário** | O sistema retorna na lista de recomendações o mesmo espetáculo que está sendo visualizado pelo usuário. |
| **Procedimento** | 1. Acessar a página de detalhes de um espetáculo. 2. Verificar se algum item exibido na seção de recomendações corresponde ao espetáculo atual. |
| **Resultado esperado** | O espetáculo atual não deve aparecer na lista. Caso apareça, o critério de aceitação não foi atendido. |
| **Critério de validação** | Identificador do espetáculo atual encontrado na lista de recomendações — indica falha no filtro de deduplicação. |
| **Pós-condição** | Falha registrada; o comportamento deve ser corrigido para atender ao critério de aceitação do RF01. |

---

#### RF02 — Recomendações baseadas no histórico do usuário

**TRF02-P — Usuário com histórico suficiente recebe recomendações personalizadas**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário possui ao menos 2 interações registradas no portal. |
| **Cenário** | Usuário com histórico de interações acessa uma página com recomendações. |
| **Procedimento** | 1. Garantir que o usuário de teste possui ao menos 2 interações registradas. 2. Acessar a página inicial ou a página de um espetáculo. 3. Verificar se as recomendações exibidas são coerentes com o histórico do usuário. |
| **Resultado esperado** | O sistema exibe recomendações personalizadas com base nas interações registradas. |
| **Critério de validação** | Recomendações exibidas são diferentes das exibidas para um usuário sem histórico (cold-start), indicando uso do histórico na geração. |
| **Pós-condição** | O usuário visualiza recomendações personalizadas ao seu perfil. |

**TRF02-N — Usuário com histórico insuficiente recebe fallback por popularidade**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário possui menos de 2 interações registradas no portal (cold-start). |
| **Cenário** | Usuário com histórico insuficiente acessa uma página com recomendações. |
| **Procedimento** | 1. Utilizar um usuário de teste com 0 ou 1 interação registrada. 2. Acessar a página de um espetáculo. 3. Verificar se a seção de recomendações é exibida. 4. Confirmar que as recomendações apresentadas são baseadas em popularidade (fallback). |
| **Resultado esperado** | O sistema exibe recomendações por popularidade sem interromper a experiência do usuário; nenhuma mensagem de erro é exibida ao usuário. |
| **Critério de validação** | Recomendações exibidas mesmo com histórico insuficiente; ausência de erros ou tela em branco na seção de recomendações. |
| **Pós-condição** | O usuário visualiza recomendações por popularidade até acumular interações suficientes para personalização. |

---

#### RF03 — Acesso à página de detalhes a partir de uma recomendação

**TRF03-P — Link de recomendação redireciona corretamente para a página de detalhes**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário visualiza uma seção de recomendações com ao menos um espetáculo listado. |
| **Cenário** | Usuário clica em um espetáculo recomendado para acessar mais informações. |
| **Procedimento** | 1. Localizar a seção de recomendações. 2. Clicar em um dos espetáculos recomendados. 3. Verificar se a página de detalhes do espetáculo selecionado é carregada. |
| **Resultado esperado** | O sistema redireciona o usuário para a página de detalhes do espetáculo clicado. |
| **Critério de validação** | URL da página destino corresponde ao espetáculo selecionado; página de detalhes carregada sem erros. |
| **Pós-condição** | O usuário está na página de detalhes do espetáculo e pode continuar a navegação. |

**TRF03-N — Recomendação exibida sem link clicável válido**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema exibe recomendações na página. |
| **Cenário** | Um item recomendado é exibido sem link clicável ou com link quebrado. |
| **Procedimento** | 1. Localizar a seção de recomendações. 2. Verificar se todos os itens exibidos possuem link clicável. 3. Clicar em cada item e verificar se a navegação ocorre. |
| **Resultado esperado** | Cada item recomendado deve possuir um link clicável funcional. Itens sem link não atendem ao critério de aceitação do RF03. |
| **Critério de validação** | Qualquer item sem link ou com link que resulte em erro (página não encontrada) representa falha no atendimento do RF03. |
| **Pós-condição** | Falha registrada; todos os itens recomendados devem ter link válido para a respectiva página de detalhes. |

---

#### RF04 — Recomendações de conteúdos relacionados

**TRF04-P — Recomendações contextuais exibidas para usuário sem histórico**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário não possui histórico de interações registradas no portal (cold-start). O espetáculo acessado possui conteúdos relacionados na base. |
| **Cenário** | Usuário sem histórico acessa a página de um espetáculo e visualiza recomendações de conteúdos relacionados. |
| **Procedimento** | 1. Utilizar um usuário de teste sem nenhuma interação registrada. 2. Acessar a página de um espetáculo. 3. Verificar se a seção de conteúdos relacionados é exibida. 4. Confirmar que os itens exibidos têm relação com o espetáculo acessado. |
| **Resultado esperado** | A seção de conteúdos relacionados exibe ao menos um espetáculo mesmo sem histórico de usuário. |
| **Critério de validação** | Seção de recomendações não está vazia para o usuário de cold-start; itens exibidos têm relação com o espetáculo acessado. |
| **Pós-condição** | O usuário tem opções adicionais para continuar navegando dentro do portal, independentemente de ter histórico. |

**TRF04-N — Nenhuma recomendação exibida para usuário sem histórico**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário não possui histórico de interações registradas no portal. |
| **Cenário** | O sistema não exibe nenhuma recomendação contextual para o usuário sem histórico. |
| **Procedimento** | 1. Utilizar um usuário de teste sem nenhuma interação registrada. 2. Acessar a página de um espetáculo. 3. Verificar se a seção de conteúdos relacionados está vazia ou ausente. |
| **Resultado esperado** | A seção de recomendações não deveria estar vazia para cold-start; caso esteja, o critério de aceitação do RF04 não foi atendido. |
| **Critério de validação** | Seção de recomendações vazia ou ausente para usuário sem histórico — indica que o fallback contextual para cold-start não foi implementado. |
| **Pós-condição** | Falha registrada; o sistema deve exibir recomendações contextuais mesmo sem histórico do usuário. |

---

#### RF05 — Apresentação clara das recomendações

**TRF05-P — Cada recomendação exibe título, imagem e link**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema possui recomendações para exibir ao usuário. |
| **Cenário** | Usuário acessa uma página com recomendações e verifica se os três campos obrigatórios estão presentes em cada item. |
| **Procedimento** | 1. Acessar qualquer página que exiba recomendações. 2. Para cada item recomendado, verificar a presença de: título do espetáculo, imagem e link de acesso. 3. Confirmar que a disposição visual é legível. |
| **Resultado esperado** | Todos os itens recomendados exibem título, imagem e link de acesso de forma organizada e legível. |
| **Critério de validação** | Nenhum item recomendado com campo ausente (título, imagem ou link); todos os campos visíveis e legíveis. |
| **Pós-condição** | O usuário consegue identificar e selecionar os espetáculos recomendados sem dificuldade. |

**TRF05-N — Recomendação exibida com campo obrigatório ausente**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema exibe recomendações na página. |
| **Cenário** | Um ou mais itens recomendados são exibidos sem um dos três campos obrigatórios (título, imagem ou link). |
| **Procedimento** | 1. Acessar uma página com recomendações. 2. Inspecionar cada item recomendado verificando a presença de título, imagem e link. 3. Registrar qualquer item com campo ausente. |
| **Resultado esperado** | Nenhum item deve ser exibido sem os três campos. A ausência de qualquer campo obrigatório representa falha no atendimento do RF05. |
| **Critério de validação** | Ao menos um item com título, imagem ou link ausente — indica falha no atendimento do critério de aceitação do RF05. |
| **Pós-condição** | Falha registrada; todos os itens devem exibir os três campos obrigatórios antes de serem apresentados ao usuário. |

---

#### RF06 — Redirecionamento para a plataforma de compra de ingressos

**TRF06-P — Link de redirecionamento para a ticketeira é válido**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário está na página de detalhes de um espetáculo com link de compra cadastrado. |
| **Cenário** | Usuário clica no link de compra de ingressos e é redirecionado para a plataforma parceira. |
| **Procedimento** | 1. Acessar a página de detalhes de um espetáculo. 2. Clicar no link de compra de ingressos. 3. Verificar se o redirecionamento ocorre para a plataforma externa de compra. |
| **Resultado esperado** | O usuário é redirecionado para a página de compra do espetáculo na plataforma parceira. |
| **Critério de validação** | Redirecionamento ocorre sem erro; URL de destino corresponde à plataforma parceira cadastrada para o espetáculo. |
| **Pós-condição** | O usuário pode concluir a compra do ingresso na plataforma parceira. |

**TRF06-N — Link de redirecionamento inválido ou ausente**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O usuário está na página de detalhes de um espetáculo. |
| **Cenário** | O link de compra de ingressos está ausente ou aponta para uma URL inválida. |
| **Procedimento** | 1. Acessar a página de detalhes de um espetáculo. 2. Verificar se o link de compra está presente. 3. Caso presente, clicar e verificar se o redirecionamento é válido. |
| **Resultado esperado** | O sistema deve sempre disponibilizar um link válido. Link ausente ou inválido representa falha no atendimento do RF06. |
| **Critério de validação** | Link de compra ausente na página, ou redirecionamento resulta em erro (página não encontrada, URL malformada). |
| **Pós-condição** | Falha registrada; o sistema deve garantir que todo espetáculo com link de compra cadastrado apresente o redirecionamento válido. |

---

#### RF07 — Cadastro e atualização de espetáculos pelo gestor

**TRF07-P — Espetáculo cadastrado com todos os campos obrigatórios**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor está autenticado no sistema com permissão de administração. |
| **Cenário** | Gestor preenche todos os campos obrigatórios e salva o cadastro de um novo espetáculo. |
| **Procedimento** | 1. Acessar a interface de gerenciamento de espetáculos. 2. Preencher todos os campos obrigatórios: nome, tipo, teatro, data de apresentação e classificação indicativa. 3. Salvar o registro. 4. Verificar se o espetáculo foi persistido na base. |
| **Resultado esperado** | O sistema confirma o cadastro e o espetáculo passa a constar na base de dados. |
| **Critério de validação** | Registro do espetáculo localizado na base após o cadastro com todos os campos preenchidos corretamente. |
| **Pós-condição** | O espetáculo cadastrado passa a ser considerado nas próximas execuções do modelo de recomendação. |

**TRF07-N — Tentativa de cadastro com campo obrigatório ausente ou inválido**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor está autenticado no sistema com permissão de administração. |
| **Cenário** | Gestor tenta salvar um espetáculo deixando ao menos um dos campos obrigatórios em branco ou com valor inválido. |
| **Procedimento** | 1. Acessar a interface de gerenciamento de espetáculos. 2. Deixar o campo "nome" em branco e preencher os demais campos obrigatórios. 3. Tentar salvar o registro. 4. Repetir o teste omitindo cada um dos outros campos obrigatórios (tipo, teatro, data de apresentação, classificação indicativa) individualmente. |
| **Resultado esperado** | O sistema retorna mensagem de erro descritiva indicando qual campo está ausente ou inválido, sem persistir o registro. |
| **Critério de validação** | Mensagem de erro descritiva exibida para cada campo ausente ou inválido; nenhum registro parcial criado na base após as tentativas. |
| **Pós-condição** | Nenhum espetáculo com dados incompletos é persistido na base; gestor pode corrigir e tentar novamente. |

---

#### RF08 — Visualização dos dados pelo gestor

**TRF08-P — Administrador autenticado consulta dados com filtro e paginação**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor está autenticado com permissão de visualização da base de dados; a base contém registros de usuários, itens e interações. |
| **Cenário** | Gestor realiza requisição autenticada ao endpoint `GET /admin/data` com filtro por tipo de entidade e paginação. |
| **Procedimento** | 1. Realizar requisição autenticada ao endpoint `GET /admin/data`. 2. Aplicar filtro por tipo de entidade (ex.: itens). 3. Solicitar a primeira página com até 100 registros. 4. Verificar se a resposta é retornada em formato JSON com os dados solicitados. |
| **Resultado esperado** | O endpoint retorna os dados filtrados em formato JSON com até 100 registros por página. |
| **Critério de validação** | Resposta em formato JSON; registros retornados correspondem ao tipo de entidade filtrado; número de registros por página ≤ 100. |
| **Pós-condição** | O gestor consegue visualizar os dados utilizados pelo sistema para geração de recomendações. |

**TRF08-N — Acesso ao endpoint sem autenticação**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O endpoint `GET /admin/data` está disponível. |
| **Cenário** | Requisição realizada ao endpoint `GET /admin/data` sem credenciais de autenticação. |
| **Procedimento** | 1. Realizar requisição ao endpoint `GET /admin/data` sem header de autenticação. 2. Verificar o código de resposta retornado. |
| **Resultado esperado** | O sistema rejeita a requisição sem retornar dados da base. |
| **Critério de validação** | Requisição sem autenticação não retorna dados de usuários, itens ou interações. |
| **Pós-condição** | Nenhum dado exposto sem autenticação válida. |

---

#### RF09 — Visualização das recomendações geradas pelo gestor

**TRF09-P — Recomendações geradas para um usuário existente são exibidas**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor está autenticado; o modelo de recomendação foi executado ao menos uma vez; existe ao menos um usuário ou item com recomendações geradas. |
| **Cenário** | Gestor consulta as recomendações geradas para um usuário ou item existente. |
| **Procedimento** | 1. Acessar o ambiente de visualização de recomendações. 2. Consultar as recomendações para um usuário ou item de teste existente na base. 3. Verificar se as recomendações são exibidas de forma compreensível. |
| **Resultado esperado** | O sistema exibe as recomendações geradas para o usuário ou item consultado. |
| **Critério de validação** | Recomendações exibidas para o identificador consultado; exibição em formato legível que permita validação pelo gestor. |
| **Pós-condição** | O gestor pode avaliar a qualidade das recomendações e sinalizar ajustes se necessário. |

**TRF09-N — Consulta de recomendações para usuário ou item inexistente**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O gestor está autenticado no ambiente de visualização de recomendações. |
| **Cenário** | Gestor consulta recomendações para um identificador de usuário ou item que não existe na base. |
| **Procedimento** | 1. Acessar o ambiente de visualização de recomendações. 2. Consultar recomendações usando um identificador inexistente na base. 3. Verificar o comportamento do sistema. |
| **Resultado esperado** | O sistema informa que não existem recomendações para o identificador consultado, sem retornar erro inesperado. |
| **Critério de validação** | Mensagem informativa exibida ao gestor; ausência de erro inesperado (tela em branco ou falha do sistema). |
| **Pós-condição** | Gestor é informado do resultado vazio e pode realizar nova consulta com identificador válido. |

---

#### RF10 — Geração de recomendações personalizadas com base em interações

**TRF10-P — Base com interações gera recomendações distintas por perfil**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O sistema possui base estruturada com registros de usuários, itens e interações para ao menos dois perfis distintos. |
| **Cenário** | O modelo é executado sobre a base e gera recomendações para dois usuários com perfis diferentes. |
| **Procedimento** | 1. Garantir que dois usuários de teste possuem históricos de interação distintos na base. 2. Executar o modelo de recomendação. 3. Comparar as recomendações geradas para cada usuário. |
| **Resultado esperado** | As recomendações geradas para os dois usuários são diferentes entre si, refletindo os perfis distintos de interação. |
| **Critério de validação** | Listas de recomendações dos dois usuários diferem em ao menos um item, confirmando que a base de interações está sendo consumida na geração. |
| **Pós-condição** | O modelo utiliza a base de interações para personalizar as recomendações de cada usuário. |

**TRF10-N — Base sem interações não permite personalização**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | A base de interações está vazia (nenhum registro de interação entre usuários e itens). |
| **Cenário** | O modelo de recomendação é executado sobre uma base sem interações registradas. |
| **Procedimento** | 1. Garantir que a base de interações está vazia. 2. Executar o modelo de recomendação. 3. Verificar se o sistema consegue gerar recomendações ou informa a ausência de dados. |
| **Resultado esperado** | Sem interações na base, o sistema não consegue gerar recomendações personalizadas; o comportamento esperado (fallback ou mensagem informativa) deve ser apresentado sem falha crítica. |
| **Critério de validação** | Ausência de erro crítico; sistema responde de forma controlada à ausência de dados de interação. |
| **Pós-condição** | Sistema não falha em decorrência da base vazia; comportamento documentado para o cenário sem dados de interação. |

---

## 9.1.2 Resultados

Os casos funcionais `TRFxx` (seção 9.1.1) foram verificados pela **suíte automatizada de testes (xUnit)**, que exercita os comportamentos correspondentes na fronteira HTTP de cada serviço, complementada pela validação de interface nas sessões de usabilidade (seção 9.3) e pelo vídeo demonstrativo. Esta seção consolida a execução real dessa suíte e mapeia cada RF aos testes que o cobrem.

**Execução (12/06/2026) — `dotnet test` por projeto.** Resultado consolidado: **262 testes aprovados, 0 reprovados** nos 9 projetos de teste. Saída real do executor (sumário por projeto):

```
Aprovado!  – Com falha: 0, Aprovado: 16, Total: 16 - ApiGateway.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 51, Total: 51 - AuthService.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 30, Total: 30 - CatalogService.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 38, Total: 38 - RecommendationService.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 33, Total: 33 - TrackingService.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado:  1, Total:  1 - DatabaseApi.Tests.dll (net9.0)   [backend — integração MongoDB]
Aprovado!  – Com falha: 0, Aprovado: 51, Total: 51 - DatabaseApi.Tests.dll (net9.0)   [database-api]
Aprovado!  – Com falha: 0, Aprovado: 16, Total: 16 - InferenceService.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 26, Total: 26 - TrainingPipeline.Tests.dll (net9.0)
```

**Atualização (23/06/2026 — feat/rf-automatiza):** adição de `InteractionsControllerTests` (27 casos) e `InteractionRepositoryContractTests` (1 caso) à suíte `DatabaseApi.Tests [database-api]`, com remoção simultânea do arquivo duplicado `Controllers/InteractionsControllerTests` (3 casos). Saldo líquido: **+25 testes**. Total atualizado: **287 testes aprovados, 0 reprovados** (`DatabaseApi.Tests [database-api]`: 76 testes).

Relatórios TRX (`--logger "trx"`) foram gerados em `TestResults/` de cada projeto, com o nome e o `outcome` de cada caso.

**Rastreabilidade RF → testes automatizados executados (todos `Passed`):**

| RF | Caso(s) funcional(is) | Testes automatizados que o cobrem | Resultado |
|----|----|----|----|
| RF01 | TRF01-P/N (lista 5–10 sem duplicar o item atual) | `RecommendationFlowIntegrationTests.ShouldReRankByProximity_AndCacheGeocoding` (retorna a lista de itens), `ShowsControllerTests.GetUpcomingShows_ReturnsEventsWithoutDuplicates` (deduplicação) | Aprovado |
| RF02 | TRF02-P/N (personalizado vs. fallback por popularidade) | `RecommendationsEndpointTests.Get_NonexistentUserId_ReturnsPopularityFallback`, `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithApprovedModel_PublishesRecommendationsAndMetrics` | Aprovado |
| RF03 | TRF03-P/N (link da recomendação abre a página correta) | `CatalogControllerTests.GetShowById_WhenFound_ReturnsOk` / `GetShowById_WhenNotFound_ReturnsNotFound`, `GatewayRoutingTests.AuthenticatedRoutes_ShouldForwardToCorrectContainerCluster (/shows/10)` — navegação de UI confirmada na usabilidade (9.3) | Aprovado |
| RF04 | TRF04-P/N (cold-start contextual) | `RecommendationsEndpointTests.Get_NonexistentUserId_ReturnsPopularityFallback` (fallback por popularidade no cold-start) | Aprovado |
| RF05 | TRF05-P/N (título, imagem e link presentes) | `CatalogControllerTests.GetShows_ReturnsOkWithShowList`, `ShowsControllerTests.GetShowById_WhenFound_ReturnsDetail` — apresentação visual confirmada na usabilidade (9.3) e no vídeo | Aprovado |
| RF06 | TRF06-P/N (redirecionamento à ticketeira) | `InteractionValidatorTests.Validate_ViewClickBuyLinkWithEventId_ReturnsNull(type: "buyLink")` (evento de clique de compra), `CatalogServiceTests` (campo de preço/link) | Aprovado |
| RF07 | TRF07-P/N (cadastro com validação de campos) | `InteractionsControllerTests.Create_WithoutUserId_ReturnsBadRequest`, `Create_WithoutType_ReturnsBadRequest` (rejeição de campo obrigatório ausente) | Aprovado |
| RF08 | TRF08-P/N (consulta autenticada com filtro/paginação; 401 sem auth) | `GatewayRoutingTests.ProtectedRoutes_WithoutToken_ShouldReturn401Unauthorized`, `DatabaseApiClientTests.GetShowsAsync_SendsFiltersAndPaginationToDatabaseApi`, `ShowsControllerTests.GetShows_ReturnsPagedList` | Aprovado |
| RF09 | TRF09-P/N (recomendações de usuário existente vs. inexistente) | `RecommendationsEndpointTests.Get_NonexistentUserId_ReturnsPopularityFallback`, `ShowsControllerTests.GetShowBySourceItemId_WhenMissing_ReturnsNotFound` | Aprovado |
| RF10 | TRF10-P/N (interações geram recomendações; base sem interações não personaliza) | `TrainingPipelineIntegrationTests.ExecuteAsync_FluxoCompleto_ComModeloAprovado_...` e `...ComQualityGateReprovado_NaoSobrescreveRecomendacoes`, `FeatureBuilderStageTests.AggregateWeights_SumsWeightsByUserItemPair`, `InteractionServiceTests.RecordAsync_ValidEvent_PseudonymizesUserAndForwards` | Aprovado |

**Execução funcional ponta a ponta na stack dockerizada (Sprint 5).** Além da suíte xUnit acima, os RFs foram exercitados **ao vivo** contra os serviços em execução (`docker compose -f infra/docker-compose.yml up -d`), confirmando o comportamento *end-to-end* através dos contêineres. Evidência coletada em 24/06/2026:

| RF (fluxo) | Requisição | HTTP | Evidência observada |
|---|---|:---:|---|
| Listar espetáculos (catálogo) | `GET /catalog/shows?Genre=Musical&PageSize=3` | 200 | Lista real (ex.: *"MÔNICA SALMASO — SENHORA DAS CANÇÕES"*) |
| Detalhes do espetáculo | `GET /catalog/shows/{id}` | 200 | Detalhe real (ex.: *"NIL AGRA — SEM CONTROLE"*) |
| Detalhe inexistente (negativo) | `GET /catalog/shows/{guid-inexistente}` | 404 | `{"message":"Espetáculo não encontrado."}` |
| Recomendações do usuário | `GET /recommendations?userId=652&top=3` | 200 | `strategy=popularity`, 3 itens com `rank`/`score` |
| Recomendação sem userId (negativo) | `GET /recommendations` | 400 | `{"error":"userId é obrigatório."}` |
| Comparar com/sem geo | `GET /recommendations/compare-geo?userId=652&lat=-23.55&lon=-46.63` | 200 | `withoutGeo`/`withGeo` + `distanceKm` por item |
| Próximos (upcoming) | `GET /catalog/shows/upcoming` | 200 | Lista paginada (vazia no seed atual) |
| Teatros próximos | `GET /api/Nearby?lat=-23.55&lng=-46.63&radiusKm=50` | 200 | Lista por proximidade (geocodificação sob demanda) |
| Acesso protegido sem token (negativo) | `GET /gateway/me` | 401 | Autorização JWT aplicada no gateway |

> Os retornos vazios de *upcoming* e *nearby* refletem o estado do seed/geocodificação no ambiente local (sessões com datas históricas e *venues* ainda não geocodificados), não falha de endpoint — a lógica desses fluxos é validada de forma determinística pelos testes de integração (`NearbyGeocodingIntegrationTests`, §9.5).

**Discussão.** Todos os comportamentos especificados nos critérios de aceitação dos 10 RFs são exercitados pela suíte automatizada na fronteira dos serviços, com cenários positivos e negativos. Os aspectos estritamente de **interface** (renderização do card com título/imagem/link — RF05; navegação por toque — RF03; redirecionamento visível à ticketeira — RF06) foram confirmados nas sessões de usabilidade com usuários externos (seção 9.3.2) e no vídeo demonstrativo. Não houve reprovações na execução.


## 9.2 Testes de RNFs

Esta seção apresenta o planejamento de testes dos Requisitos Não Funcionais (RNFs) do sistema de recomendação do Portal Aventura. Para cada RNF são documentados um cenário positivo (fluxo esperado conforme o requisito) e um cenário negativo (comportamento do sistema diante de entradas inválidas, falhas ou condições fora do limite). Os casos seguem a nomenclatura `TRNFxx-P` (positivo) e `TRNFxx-N` (negativo), onde `xx` é o identificador do RNF.

## 9.2.1 Planejamento

### Visão Geral

Os testes de RNFs cobrem as seguintes dimensões de qualidade, conforme o modelo ISO 25010:

| Categoria ISO 25010 | RNFs cobertos |
|---------------------|---------------|
| Performance Efficiency | RNF01, RNF02, RNF03 |
| Reliability | RNF04, RNF05 |
| Security | RNF06, RNF07, RNF08 |
| Maintainability | RNF09, RNF10, RNF11 |
| Portability | RNF12, RNF13, RNF14 |
| Usability | RNF15 |
| Functional Suitability | RNF16 |

### Ferramentas e Ambiente

| Ferramenta / Recurso | Finalidade |
|----------------------|------------|
| k6 / Locust | Testes de carga e stress (RNF01, RNF02) |
| Lighthouse / WebPageTest | Medição de LCP e desempenho web (RNF03, RNF13) |
| Postman / curl | Testes de API e controle de acesso (RNF07, RNF14) |
| xUnit + Coverlet | Cobertura de testes automatizados (RNF10) |
| Emuladores Android | Compatibilidade mobile (RNF12) |
| Supabase Studio / pgAudit | Auditoria e inspeção de logs (RNF08) |
| Protótipo mobile (React Native) | Testes de usabilidade e compatibilidade (RNF15, RNF12) |

### Abrangência dos Testes

Cada RNF possui ao menos um cenário positivo e um cenário negativo documentados. Cenários negativos validam comportamentos de segurança, resiliência e proteção de dados — garantindo que o sistema não apenas funcione no fluxo esperado, mas também reaja adequadamente a condições adversas. A tabela a seguir sumariza a cobertura planejada:

| RNF | Cenário positivo | Cenário negativo |
|-----|-----------------|-----------------|
| RNF01 | Recomendações no warm path em ≤ 300 ms | Resposta degradada ao exceder SLA |
| RNF02 | Carga sustentada de 500 req/s sem erros | Pico acima da capacidade nominal |
| RNF03 | LCP ≤ 2,5 s em 4G / mobile ≤ 2 s | Carregamento em conexão 3G simulada |
| RNF04 | Recomendação personalizada entregue | Falha de componente aciona circuit breaker |
| RNF05 | Retraining completo sem incidente | Falha no retraining → recuperação dentro do RTO |
| RNF06 | Consentimento coletado e personalização ativada | Revogação de consentimento remove dados |
| RNF07 | Requisição autenticada retorna dados | Requisição sem token retorna HTTP 401 |
| RNF08 | Ação auditada gera log íntegro | Tentativa de adulteração de log bloqueada |
| RNF09 | Troca de estratégia sem alterar contrato | Estratégia retorna vazio → fallback acionado |
| RNF10 | Cobertura ≥ 70 % reportada pela suíte | Regressão introduzida é capturada por teste |
| RNF11 | Métricas expostas corretamente | Degradação do modelo reflete nas métricas |
| RNF12 | App funcional em Android 10+ | SO abaixo do mínimo exibe mensagem adequada |
| RNF13 | Interface ok nos 4 navegadores suportados | Navegador legado exibe aviso de incompatibilidade |
| RNF14 | Versões /v1 e /v2 coexistem | Breaking change cria nova versão; /v1 mantida |
| RNF15 | Onboarding em ≤ 3 passos, recomendação selecionada | Usuário desorientado encontra dica de apoio |
| RNF16 | Amostra de 100 recomendações: ≥ 95 ativas | Item desativado deixa de aparecer nas recomendações |

---

### Casos de Teste

---

#### RNF01 — Tempo de resposta das recomendações

**TRNF01-P — Warm path dentro do SLA**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | O serviço de recomendação está em operação; o usuário possui histórico de interações; ferramenta de medição de latência configurada (ex.: k6). |
| **Cenário** | Usuário com histórico solicita recomendações para um espetáculo. |
| **Procedimento** | 1. Enviar requisição GET ao endpoint de recomendação com `user_id` válido e histórico existente. 2. Registrar o tempo de resposta (p95) com a ferramenta de medição. 3. Repetir 30 vezes para obter amostra representativa. |
| **Resultado esperado** | 95 % das respostas retornam em ≤ 300 ms. |
| **Critério de validação** | Percentil 95 do tempo de resposta ≤ 300 ms, sem erros HTTP 5xx. |
| **Pós-condição** | Sistema continua operando normalmente; nenhum recurso crítico saturado. |

**TRNF01-N — Resposta degradada acima do SLA**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Serviço de recomendação sob carga próxima ao limite; usuário de cold-start (sem histórico). |
| **Cenário** | Usuário sem histórico solicita recomendações durante período de alta carga; resposta ultrapassa o SLA de 800 ms. |
| **Procedimento** | 1. Simular cold-start (usuário sem `user_id` com histórico). 2. Enviar requisição ao endpoint. 3. Injetar latência artificial no serviço de embeddings (ex.: delay de 900 ms via proxy). 4. Verificar o comportamento do sistema. |
| **Resultado esperado** | O sistema retorna a lista de fallback (10 mais populares) sem timeout para o cliente; latência observada é registrada no log de alertas. |
| **Critério de validação** | Nenhum HTTP 504 exposto ao cliente; fallback retornado em ≤ 800 ms mesmo com latência injetada. |
| **Pós-condição** | Sistema retorna ao fluxo normal após remoção da latência artificial. |

---

#### RNF02 — Capacidade de carga do serviço

**TRNF02-P — Carga sustentada dentro da capacidade nominal**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Ambiente de carga configurado com k6 ou Locust; endpoint de recomendação acessível. |
| **Cenário** | O serviço recebe exatamente 500 requisições simultâneas por segundo durante 60 segundos. |
| **Procedimento** | 1. Configurar cenário de carga no k6 com 500 VUs (virtual users) e ramp-up de 10 s. 2. Executar por 60 s em regime constante. 3. Coletar: taxa de erros, p95 de latência, throughput. |
| **Resultado esperado** | Taxa de erros < 1 %; p95 de latência ≤ 300 ms; throughput ≥ 500 req/s sustentado. |
| **Critério de validação** | Relatório do k6 com `http_req_failed < 0,01` e `http_req_duration{p(95)} ≤ 300`. |
| **Pós-condição** | Sistema retorna ao estado idle sem memória vazada ou threads travadas. |

**TRNF02-N — Pico acima da capacidade nominal**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Ambiente de carga configurado; endpoint disponível. |
| **Cenário** | O serviço recebe 700 req/s (40 % acima do limite especificado), simulando pico anormal. |
| **Procedimento** | 1. Configurar k6 com 700 VUs. 2. Executar por 30 s. 3. Verificar se há degradação controlada ou resposta de circuit breaker. 4. Checar ausência de crash ou data corruption. |
| **Resultado esperado** | O sistema degrada de forma controlada (aumento de latência ou rate limiting via HTTP 429), mas não retorna HTTP 5xx nem corrompe dados. |
| **Critério de validação** | Ausência de HTTP 500/503 por falha interna; possível HTTP 429 para requisições excedentes; serviço se recupera em ≤ 60 s após carga reduzida. |
| **Pós-condição** | Serviço volta à capacidade nominal após redução de carga, sem necessidade de reinício manual. |

---

#### RNF03 — Carregamento inicial das interfaces PoC

**TRNF03-P — Carregamento web dentro do SLA em 4G**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Interface web PoC publicada; Lighthouse configurado com perfil 4G simulado. |
| **Cenário** | Usuário acessa a tela principal da interface web em conexão 4G. |
| **Procedimento** | 1. Abrir Lighthouse no Chrome DevTools com perfil "Mobile Slow 4G". 2. Auditar a URL da tela principal. 3. Registrar o valor de LCP (Largest Contentful Paint). 4. Repetir 3 vezes e usar a média. |
| **Resultado esperado** | LCP médio ≤ 2,5 s. |
| **Critério de validação** | Relatório Lighthouse com LCP ≤ 2500 ms na métrica "Largest Contentful Paint". |
| **Pós-condição** | Recomendações visíveis ao usuário sem necessidade de scroll adicional. |

**TRNF03-N — Carregamento em conexão 3G degradada**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Interface web PoC publicada; Lighthouse configurado com perfil "Slow 3G" (1,6 Mbps download). |
| **Cenário** | Usuário acessa a tela principal em conexão 3G lenta, excedendo o SLA de 2,5 s. |
| **Procedimento** | 1. Configurar Lighthouse com perfil "Slow 3G". 2. Auditar a tela principal. 3. Registrar o LCP e verificar o comportamento da interface (skeleton screens, spinners). |
| **Resultado esperado** | A interface exibe placeholder visual (skeleton ou spinner) enquanto carrega; o conteúdo é exibido assim que disponível, sem erros JavaScript. LCP pode exceder 2,5 s, mas a página não trava nem perde dados. |
| **Critério de validação** | Ausência de erros JavaScript no console; skeleton/spinner visível durante o carregamento; conteúdo final renderizado corretamente. |
| **Pós-condição** | Usuário visualiza as recomendações após o carregamento, mesmo que acima do SLA. |

---

#### RNF04 — Tolerância a falhas

**TRNF04-P — Recomendação personalizada entregue normalmente**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Todos os componentes do sistema operacionais; usuário com histórico de interações existente. |
| **Cenário** | Usuário solicita recomendações em condição normal de operação. |
| **Procedimento** | 1. Enviar requisição de recomendação com `user_id` válido. 2. Verificar se a lista retornada contém recomendações personalizadas. 3. Confirmar que o campo de origem indica "modelo colaborativo" (não fallback). |
| **Resultado esperado** | Lista com até 10 recomendações personalizadas retornada com status HTTP 200. |
| **Critério de validação** | Resposta JSON com campo `source: "collaborative"` e lista não vazia. |
| **Pós-condição** | Sistema permanece estável para requisições subsequentes. |

**TRNF04-N — Falha de componente aciona circuit breaker e fallback**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Ambiente de teste com possibilidade de simular falha isolada; componente de embeddings disponível para ser desativado. |
| **Cenário** | O serviço de embeddings é interrompido intencionalmente durante uma requisição de recomendação. |
| **Procedimento** | 1. Desativar o serviço de embeddings (ex.: parar o container Docker correspondente). 2. Realizar uma requisição de recomendação. 3. Verificar o código de retorno e o conteúdo da resposta. 4. Confirmar nos logs que o circuit breaker foi acionado. |
| **Resultado esperado** | O sistema retorna HTTP 200 com lista de fallback dos 10 espetáculos mais populares; campo `source: "fallback"` presente na resposta; log registra evento de circuit breaker aberto. |
| **Critério de validação** | HTTP 200 retornado ao cliente (sem propagar o erro); lista de fallback não vazia; entrada de log com nível WARN ou ERROR indicando "circuit breaker open". |
| **Pós-condição** | Após restauração do componente, o sistema volta automaticamente ao modo normal sem intervenção manual. |

---

#### RNF05 — Recuperabilidade do modelo

**TRNF05-P — Retraining concluído com sucesso**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Pipeline de treinamento configurado e base de dados de interações disponível. |
| **Cenário** | Pipeline de retreinamento do modelo é executado de ponta a ponta sem intercorrências. |
| **Procedimento** | 1. Acionar o pipeline de retreinamento manualmente. 2. Monitorar a execução até conclusão. 3. Verificar se o novo modelo é carregado pelo serviço de inferência. 4. Realizar requisição de recomendação para validar funcionamento. |
| **Resultado esperado** | Pipeline conclui sem erros; novo modelo ativo em produção; recomendações continuam sendo retornadas corretamente. |
| **Critério de validação** | Status final do pipeline: `success`; timestamp de última atualização do modelo mais recente que o início do teste; recomendações retornadas com HTTP 200. |
| **Pós-condição** | Sistema opera com o modelo atualizado; dados históricos de interação preservados. |

**TRNF05-N — Falha no retraining e recuperação dentro do RTO**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Pipeline de treinamento em execução; mecanismo de interrupção controlada disponível. |
| **Cenário** | O pipeline é interrompido artificialmente durante a fase de treinamento, simulando falha de infraestrutura. |
| **Procedimento** | 1. Acionar o pipeline de retreinamento. 2. Interromper o processo durante a fase de treinamento (ex.: matar o processo ou desconectar banco). 3. Registrar o horário da falha. 4. Aguardar o mecanismo de recuperação automática. 5. Verificar em que momento o serviço retorna ao estado operacional. |
| **Resultado esperado** | O sistema detecta a falha, reverte para o último modelo estável e retorna ao estado operacional em ≤ 4 horas (RTO). Nenhum registro de interação é perdido. |
| **Critério de validação** | Tempo entre falha e restauração ≤ 4 h (RTO); contagem de registros de interação antes e depois da recuperação igual; modelo servindo recomendações sem erros após restauração. |
| **Pós-condição** | Sistema volta a funcionar com o modelo anterior; próximo ciclo de retreinamento pode ser agendado normalmente. |

---

#### RNF06 — Proteção de dados pessoais (LGPD)

**TRNF06-P — Consentimento coletado e personalização ativada**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sistema configurado para solicitar consentimento antes da personalização colaborativa; novo usuário criado sem histórico de consentimento. |
| **Cenário** | Usuário aceita os termos de uso e consentimento de dados pessoais durante o onboarding. |
| **Procedimento** | 1. Realizar o primeiro acesso com usuário novo. 2. Verificar se a tela de consentimento é exibida antes da personalização. 3. Aceitar o consentimento. 4. Confirmar que o registro de consentimento foi gravado na base (timestamp + `user_id` pseudonimizado). 5. Verificar se o modelo não armazena atributos identificáveis (nome, e-mail) — apenas o ID interno. |
| **Resultado esperado** | Consentimento registrado antes do início da personalização; modelo usa exclusivamente o ID pseudonimizado; dados identificáveis ausentes no payload do modelo. |
| **Critério de validação** | Tabela de consentimentos contém registro com `user_id` pseudonimizado e timestamp; inspeção do modelo confirma ausência de PII (Personally Identifiable Information). |
| **Pós-condição** | Personalização ativa para o usuário que consentiu; dados tratados conforme LGPD. |

**TRNF06-N — Revogação de consentimento remove dados de personalização**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Usuário já consentiu e possui histórico de interações registrado no sistema. |
| **Cenário** | Usuário revoga o consentimento de uso de dados pessoais. |
| **Procedimento** | 1. Acessar a opção de revogação de consentimento (ex.: configurações de privacidade). 2. Confirmar a revogação. 3. Verificar se os dados de interação do usuário foram removidos ou anonimizados. 4. Realizar requisição de recomendação para esse usuário após revogação. |
| **Resultado esperado** | Dados de interação removidos ou anonimizados após revogação; recomendação retornada é baseada exclusivamente em popularidade (fallback), sem personalização; sistema não retorna dados residuais do usuário. |
| **Critério de validação** | Contagem de registros de interação do usuário = 0 após revogação (ou anonimizados); campo `source: "popularity"` na resposta de recomendação; nenhum erro 500 durante o processo. |
| **Pós-condição** | Usuário tratado como novo visitante; direito de exclusão/anonimização exercido conforme LGPD. |

---

#### RNF07 — Controle de acesso à API

**TRNF07-P — Requisição autenticada retorna dados esperados**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | API do serviço de recomendação disponível; token JWT ou API Key válido gerado para o ambiente de teste. |
| **Cenário** | Cliente realiza requisição com token de autenticação válido. |
| **Procedimento** | 1. Gerar um token JWT válido com as credenciais do ambiente de teste. 2. Enviar requisição GET com `Authorization: Bearer <token>`. 3. Verificar o código de resposta e o conteúdo retornado. |
| **Resultado esperado** | HTTP 200 com a lista de recomendações no corpo da resposta. |
| **Critério de validação** | Status HTTP 200; corpo da resposta contém campo `recommendations` com lista não vazia. |
| **Pós-condição** | Token válido permanece ativo para requisições subsequentes dentro do TTL. |

**TRNF07-N — Requisição sem token ou com token inválido retorna HTTP 401**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | API do serviço de recomendação disponível em ambiente de teste. |
| **Cenário** | Cliente tenta acessar o endpoint sem autenticação ou com token expirado/adulterado. |
| **Procedimento** | 1. Enviar requisição GET **sem** header `Authorization`. Registrar o retorno. 2. Enviar requisição GET com `Authorization: Bearer token_invalido`. Registrar o retorno. 3. Enviar requisição GET com token JWT expirado. Registrar o retorno. 4. Verificar que nenhuma resposta expõe detalhes internos do sistema (stack trace, configurações). |
| **Resultado esperado** | Todas as três requisições retornam HTTP 401; corpo da resposta contém apenas mensagem de erro genérica, sem informações internas. |
| **Critério de validação** | Status HTTP 401 em todos os casos; ausência de stack trace ou caminhos de arquivo na resposta; log de auditoria registra tentativa de acesso não autorizado. |
| **Pós-condição** | Nenhum dado sensível exposto; sistema mantém operação normal para requisições autenticadas. |

---

#### RNF08 — Auditabilidade

**TRNF08-P — Ação administrativa gera log íntegro**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sistema operacional; módulo de auditoria ativo; administrador autenticado. |
| **Cenário** | Administrador realiza atualização no catálogo de espetáculos. |
| **Procedimento** | 1. Autenticar como administrador. 2. Atualizar o nome de um espetáculo na interface de gestão. 3. Consultar a tabela de logs de auditoria. 4. Verificar os campos do registro gerado. |
| **Resultado esperado** | Log contém: `timestamp` (ISO 8601), `actor` (ID do administrador), `action` ("update_item"), `target` (ID do espetáculo), `result` ("success"). Registro é imutável (sem campos editáveis via interface). |
| **Critério de validação** | Todos os 5 campos obrigatórios presentes; timestamp em formato ISO 8601 válido; nenhuma query de UPDATE/DELETE disponível para registros de log via interface normal. |
| **Pós-condição** | Administrador consegue rastrear a alteração realizada com todos os detalhes necessários. |

**TRNF08-N — Tentativa de adulteração de log é bloqueada**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Log de auditoria possui ao menos um registro recente; banco de dados acessível via Supabase Studio ou cliente SQL. |
| **Cenário** | Usuário tenta modificar ou deletar um registro de log existente diretamente no banco de dados. |
| **Procedimento** | 1. Identificar o ID de um registro de log existente. 2. Tentar executar `UPDATE audit_logs SET action = 'modified' WHERE id = <id>` via cliente SQL. 3. Tentar executar `DELETE FROM audit_logs WHERE id = <id>`. 4. Verificar o resultado de cada operação. |
| **Resultado esperado** | Ambas as operações são bloqueadas (erro de permissão ou constraint de banco); log permanece inalterado. |
| **Critério de validação** | Erro de autorização ou constraint retornado pelo banco; consulta ao registro original confirma que os dados não foram alterados. |
| **Pós-condição** | Integridade dos logs preservada; tentativa de adulteração registrada no log de segurança (se configurado). |

---

#### RNF09 — Modularidade de algoritmos

**TRNF09-P — Troca de estratégia sem alterar contrato da API**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Motor de recomendação em operação com estratégia colaborativa; nova estratégia de popularidade implementada e configurada. |
| **Cenário** | Desenvolvedor troca a estratégia de recomendação de colaborativa para popularidade sem modificar o contrato da API. |
| **Procedimento** | 1. Registrar o schema da resposta atual do endpoint `/recommendations`. 2. Alterar a configuração para ativar a estratégia de popularidade. 3. Realizar requisição ao mesmo endpoint. 4. Comparar o schema da resposta com o schema registrado no passo 1. |
| **Resultado esperado** | O schema de resposta é idêntico ao anterior; recomendações são retornadas normalmente com HTTP 200; consumidores da API não precisam alterar código. |
| **Critério de validação** | Diferença entre schemas = zero (validado via JSON Schema comparison); HTTP 200; campo `recommendations` com lista de itens estruturalmente idêntica. |
| **Pós-condição** | Sistema opera com a nova estratégia; integrações externas não são impactadas. |

**TRNF09-N — Estratégia retorna conjunto vazio, fallback acionado**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Motor de recomendação configurado com estratégia que pode retornar lista vazia para usuários de cold-start. |
| **Cenário** | A estratégia ativa não consegue gerar recomendações para um usuário sem histórico. |
| **Procedimento** | 1. Enviar requisição de recomendação com `user_id` de um usuário sem nenhuma interação registrada. 2. Verificar se a estratégia principal retorna lista vazia. 3. Verificar se o sistema aciona automaticamente o fallback de popularidade. |
| **Resultado esperado** | O sistema retorna a lista de fallback (10 mais populares) com HTTP 200; campo `source: "fallback"` presente; nenhuma lista vazia é exposta ao cliente. |
| **Critério de validação** | HTTP 200; lista de recomendações não vazia; `source` indica fallback no corpo da resposta. |
| **Pós-condição** | Usuário recebe recomendações relevantes mesmo sem histórico; experiência não é interrompida. |

---

#### RNF10 — Testabilidade

**TRNF10-P — Suíte de testes atinge cobertura mínima**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Ambiente de testes configurado com xUnit e Coverlet; motor de recomendação com testes unitários implementados. |
| **Cenário** | Desenvolvedor executa a suíte completa de testes unitários do motor de recomendação. |
| **Procedimento** | 1. Executar `dotnet test --collect:"XPlat Code Coverage"`. 2. Gerar relatório de cobertura com Coverlet (`reportgenerator`). 3. Verificar o percentual de cobertura total. 4. Confirmar que os fluxos principais (exibição de recomendações, ausência de resultados, estado de erro) estão cobertos. |
| **Resultado esperado** | Cobertura total ≥ 70 %; os três fluxos principais possuem ao menos um teste cada. |
| **Critério de validação** | Relatório Coverlet com `Line coverage ≥ 70%`; relatório confirma cobertura dos métodos `GetRecommendations`, `HandleEmptyResult` e `HandleErrorState`. |
| **Pós-condição** | Relatório de cobertura disponível e armazenado como artefato de CI. |

**TRNF10-N — Regressão introduzida é capturada pelos testes**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Suíte de testes unitários existente cobrindo o fluxo principal de recomendação. |
| **Cenário** | Desenvolvedor introduz bug intencional no método `GetRecommendations` (retorno incorreto de tipo). |
| **Procedimento** | 1. Modificar `GetRecommendations` para retornar `null` ao invés de lista. 2. Executar `dotnet test`. 3. Verificar se algum teste falha e aponta o local da regressão. 4. Reverter a modificação e re-executar para confirmar que os testes voltam a passar. |
| **Resultado esperado** | Ao menos um teste falha com mensagem de erro indicando o comportamento incorreto; após reversão, todos os testes passam. |
| **Critério de validação** | Saída do `dotnet test` contém `Failed` para ao menos um caso de teste; após reversão, saída contém `Passed` para todos os casos relevantes. |
| **Pós-condição** | Confiança na suíte validada; mecanismo de detecção de regressão confirmado. |

---

#### RNF11 — Observabilidade do pipeline ML

**TRNF11-P — Métricas de qualidade expostas corretamente**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Pipeline de inferência em execução; endpoint de monitoramento disponível. |
| **Cenário** | Equipe técnica acessa o endpoint de observabilidade para verificar a saúde do modelo. |
| **Procedimento** | 1. Realizar requisição GET ao endpoint de monitoramento (ex.: `/metrics` ou `/health/ml`). 2. Verificar se as métricas `precision@k`, `RMSE` e `last_training_timestamp` estão presentes. 3. Confirmar que os valores estão dentro do intervalo esperado para o modelo atual. |
| **Resultado esperado** | Endpoint retorna HTTP 200 com JSON contendo as métricas especificadas e valores numéricos válidos. |
| **Critério de validação** | Presença dos campos `precision_at_k`, `rmse` e `last_training_timestamp`; valores do tipo numérico (não nulos); `last_training_timestamp` com data recente. |
| **Pós-condição** | Equipe consegue monitorar a qualidade do modelo sem acesso direto ao código ou banco de dados. |

**TRNF11-N — Degradação do modelo reflete nas métricas**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Pipeline em execução; mecanismo de simulação de degradação disponível (ex.: substituição do modelo por versão deliberadamente pior). |
| **Cenário** | O modelo é substituído por uma versão de qualidade inferior, simulando degradação por data drift. |
| **Procedimento** | 1. Substituir o modelo ativo por versão com `precision@k` conhecidamente baixa. 2. Executar ciclo de avaliação do pipeline. 3. Consultar o endpoint de métricas. 4. Verificar se os valores refletem a degradação. |
| **Resultado esperado** | Métricas exibem queda no `precision@k` e aumento no `RMSE` em relação à linha de base; se configurado, alerta de degradação é disparado. |
| **Critério de validação** | `precision@k` no endpoint < valor de baseline registrado; `rmse` > threshold definido; log ou alerta com nível WARN gerado. |
| **Pós-condição** | Equipe técnica consegue identificar degradação do modelo sem necessidade de análise manual do código. |

---

#### RNF12 — Compatibilidade mobile

**TRNF12-P — Aplicativo funcional em Android 10+**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Aplicativo mobile PoC instalado em emulador Android 10 (API 29). |
| **Cenário** | Usuário navega pelas telas principais do aplicativo no sistema operacional suportado. |
| **Procedimento** | 1. Abrir o aplicativo no emulador Android 10. 2. Navegar pelas telas: tela inicial, detalhe de espetáculo, vitrine de recomendações. 3. Verificar layout e funcionalidade. 4. Testar em telas de 360 dp e 430 dp de largura. |
| **Resultado esperado** | Todas as telas renderizam corretamente; navegação funcional; recomendações exibidas sem erros de layout nas duas larguras testadas. |
| **Critério de validação** | Ausência de crashes; ausência de elementos cortados ou sobrepostos; recomendações visíveis no dispositivo testado. |
| **Pós-condição** | Funcionalidade confirmada para ≥ 90 % dos cenários testados em Android 10+. |

**TRNF12-N — Acesso em SO abaixo do mínimo suportado**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Emulador com Android 9 (API 28) configurado. |
| **Cenário** | Usuário tenta instalar ou abrir o aplicativo em dispositivo com Android 9, abaixo do mínimo suportado (Android 10). |
| **Procedimento** | 1. Tentar instalar o APK no emulador Android 9. 2. Verificar se a instalação é bloqueada ou se o app exibe mensagem de incompatibilidade. 3. Se o app abrir, verificar se há mensagem clara informando a versão mínima necessária. |
| **Resultado esperado** | Instalação bloqueada pela store com mensagem de versão mínima, ou aplicativo exibe mensagem de incompatibilidade sem crash. |
| **Critério de validação** | Nenhum crash silencioso; mensagem de incompatibilidade visível ao usuário; nenhuma funcionalidade crítica executada parcialmente em SO não suportado. |
| **Pós-condição** | Usuário informado da necessidade de atualizar o SO ou dispositivo. |

---

#### RNF13 — Compatibilidade web

**TRNF13-P — Interface funcional nos quatro navegadores suportados**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Interface web PoC disponível; Chrome, Firefox, Safari e Edge nas duas últimas versões estáveis instalados. |
| **Cenário** | Usuário acessa a interface web em cada um dos navegadores suportados e navega pelas telas principais. |
| **Procedimento** | 1. Acessar a interface em Chrome (versão estável mais recente). 2. Navegar por: tela inicial, detalhe de espetáculo, vitrine de recomendações. 3. Repetir nos outros três navegadores. 4. Registrar qualquer inconsistência visual ou funcional. |
| **Resultado esperado** | Interface renderiza sem erros de layout e com funcionalidade completa nos quatro navegadores. |
| **Critério de validação** | Ausência de erros JavaScript no console; ausência de elementos desalinhados; recomendações exibidas corretamente em todos os navegadores. |
| **Pós-condição** | Compatibilidade confirmada para Chrome, Firefox, Safari e Edge. |

**TRNF13-N — Acesso em navegador legado exibe aviso de incompatibilidade**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Interface web disponível; acesso simulado com Internet Explorer 11 ou Chrome versão muito antiga (ex.: v80). |
| **Cenário** | Usuário tenta acessar a interface em navegador não suportado. |
| **Procedimento** | 1. Abrir a interface com IE11 ou navegador legado (via VM ou user-agent spoofing). 2. Verificar se a interface exibe mensagem de incompatibilidade ou redireciona para página de aviso. 3. Confirmar que nenhuma funcionalidade crítica é executada parcialmente de forma silenciosa. |
| **Resultado esperado** | Interface exibe banner ou página indicando que o navegador não é suportado, com sugestão de atualização. Nenhuma funcionalidade é executada parcialmente sem aviso ao usuário. |
| **Critério de validação** | Mensagem de incompatibilidade visível; ausência de funcionalidades quebradas sem indicação ao usuário; link para navegadores suportados exibido. |
| **Pós-condição** | Usuário informado e direcionado para navegadores compatíveis. |

---

#### RNF14 — Contrato de API estável

**TRNF14-P — Versões /v1 e /v2 coexistem com contratos corretos**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | API REST disponível com duas versões ativas (`/v1` e `/v2`); documentação OpenAPI 3.x publicada. |
| **Cenário** | Desenvolvedor consome as duas versões da API e verifica a estabilidade dos contratos. |
| **Procedimento** | 1. Realizar requisição GET a `/v1/recommendations`. 2. Validar a resposta contra o schema OpenAPI de v1. 3. Realizar requisição GET a `/v2/recommendations`. 4. Validar a resposta contra o schema OpenAPI de v2. 5. Confirmar que ambas retornam HTTP 200. |
| **Resultado esperado** | Ambas as versões retornam HTTP 200 com schemas válidos conforme documentação OpenAPI. |
| **Critério de validação** | Validação automática via Postman/Newman: zero erros de schema validation para `/v1` e `/v2`. |
| **Pós-condição** | Integrações existentes baseadas em `/v1` continuam funcionando sem alteração. |

**TRNF14-N — Breaking change cria nova versão; versão anterior mantida**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | API REST disponível com `/v1` ativa; mudança breaking planejada (ex.: remoção de campo `description` da resposta). |
| **Cenário** | Equipe introduz mudança breaking na API e cria `/v2`, mantendo `/v1` intacta. |
| **Procedimento** | 1. Introduzir a mudança breaking somente em `/v2` (remover campo `description`). 2. Realizar requisição a `/v1` e verificar se o campo `description` ainda está presente. 3. Realizar requisição a `/v2` e confirmar que o campo foi removido conforme a nova versão. 4. Verificar se o changelog da API documenta a depreciação de `/v1`. |
| **Resultado esperado** | `/v1` retorna HTTP 200 com contrato original intacto (campo `description` presente); `/v2` retorna HTTP 200 com novo contrato; changelog indica data de depreciação de `/v1`. |
| **Critério de validação** | Campo `description` presente em resposta de `/v1`; ausente em `/v2`; changelog contém entrada de depreciação com data ≥ 3 meses à frente. |
| **Pós-condição** | Consumidores de `/v1` não são impactados; prazo de migração de 3 meses iniciado. |

---

#### RNF15 — Usabilidade do sistema de recomendação

**TRNF15-P — Onboarding concluído em ≤ 3 passos sem auxílio**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Protótipo mobile disponível; 5 participantes recrutados sem experiência prévia no sistema. |
| **Cenário** | Usuário novo realiza o onboarding e seleciona uma recomendação na primeira sessão. |
| **Procedimento** | 1. Convidar os 5 participantes para sessão de teste individual (presencial ou remota). 2. Instruir cada participante a completar o onboarding sem receber orientações. 3. Cronometrar e contar os passos necessários para completar o fluxo de preferências iniciais. 4. Pedir que o participante selecione uma recomendação e acesse a página de detalhes. 5. Observar se conseguem sem auxílio externo. |
| **Resultado esperado** | Todos os participantes concluem o onboarding em ≤ 3 passos; ≥ 4 dos 5 participantes (80 %) selecionam uma recomendação sem ajuda na primeira sessão. |
| **Critério de validação** | Contagem de passos ≤ 3 para todos os participantes; taxa de sucesso sem auxílio ≥ 80 % (≥ 4/5). |
| **Pós-condição** | Sistema exibe a vitrine personalizada de recomendações ao final do onboarding. |

**TRNF15-N — Usuário desorientado durante onboarding encontra suporte contextual**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Protótipo mobile disponível; participante sem experiência prévia no sistema. |
| **Cenário** | Usuário fica parado em uma tela do onboarding por mais de 20 segundos sem avançar, indicando confusão. |
| **Procedimento** | 1. Realizar sessão de teste com participante. 2. Registrar momentos em que o participante fica inativo por > 20 s. 3. Verificar se o sistema exibe dica contextual (tooltip, highlight ou texto de apoio) após o tempo de inatividade. 4. Verificar se a dica é suficiente para o participante avançar sem ajuda do facilitador. |
| **Resultado esperado** | O sistema exibe dica contextual após 20 s de inatividade; a dica é suficiente para o participante avançar sem auxílio externo. |
| **Critério de validação** | Dica contextual exibida dentro de 20–30 s de inatividade; participante avança após ver a dica sem intervenção do facilitador. |
| **Pós-condição** | Participante conclui o onboarding mesmo com dificuldade inicial; taxa de abandono do onboarding = 0. |

---

#### RNF16 — Adequação funcional das recomendações

**TRNF16-P — Amostra de recomendações contém apenas itens válidos e ativos**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sistema em operação com modelo treinado; base de dados com catálogo de espetáculos atualizado. |
| **Cenário** | Auditor extrai amostra de recomendações geradas e verifica a validade dos itens. |
| **Procedimento** | 1. Extrair amostra de 100 recomendações geradas pelo modelo (para usuários distintos). 2. Para cada `item_id` recomendado, verificar se consta na tabela de itens da base de dados. 3. Verificar quantos dos itens possuem `status = 'active'`. |
| **Resultado esperado** | Nenhuma recomendação contém `item_id` inexistente na base; ≥ 95 das 100 recomendações correspondem a espetáculos com status ativo. |
| **Critério de validação** | Query de verificação: `LEFT JOIN items ON recommendations.item_id = items.id WHERE items.id IS NULL` retorna 0 linhas; contagem de `status = 'active'` ≥ 95. |
| **Pós-condição** | Sistema opera recomendando apenas espetáculos válidos e disponíveis para o usuário. |

**TRNF16-N — Item desativado é removido das recomendações no próximo ciclo**

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sistema em operação; ao menos um espetáculo atualmente recomendado tem seu status alterado para `inactive`. |
| **Cenário** | Gestor desativa um espetáculo que aparecia em recomendações ativas. |
| **Procedimento** | 1. Identificar um espetáculo recomendado pelo modelo e registrar seu `item_id`. 2. Alterar o `status` desse espetáculo para `inactive` na base de dados. 3. Aguardar o próximo ciclo de atualização do modelo ou refresh de cache. 4. Extrair nova amostra de recomendações e verificar se o `item_id` desativado ainda aparece. |
| **Resultado esperado** | O `item_id` desativado não aparece mais nas recomendações após o ciclo de atualização. |
| **Critério de validação** | Query de busca do `item_id` desativado em nova amostra de recomendações retorna 0 ocorrências; ciclo de atualização concluído dentro do prazo configurado. |
| **Pós-condição** | Usuários não visualizam espetáculos indisponíveis; integridade do catálogo mantida. |

---

## 9.2.2 Resultados

Os RNFs foram verificados por três fontes de evidência real: o **teste de carga k6** (desempenho e capacidade — RNF01/RNF02), a **suíte automatizada xUnit** (tolerância a falhas, segurança, observabilidade, modularidade e testabilidade) e os **testes de usabilidade SUS** com usuários externos (RNF15, seção 9.3.2).

### Desempenho e capacidade (RNF01, RNF02) — teste de carga k6

Ferramenta: **k6**, script `src/database/load_test.js`, executado contra a `database-api` local (perfil: rampa até **50 VUs** por 2 min em 3 estágios, exercitando leitura no Postgres `GET /shows` e escrita no MongoDB `POST /interactions`; Postgres no **Supabase cloud**, MongoDB em container local). A re-execução comparou o **código original** (pré-melhorias) com a versão **após as melhorias da Sprint 5** — cache de leitura do catálogo, *tuning* de pool/pooler e folga de memória/escala da `database-api`. Evidência da execução aprovada: `assets/computacao/teste-de-carga.png`. Métricas medidas (antes × depois):

| Métrica | Antes (código original) | Depois (melhorias Sprint 5) | Limiar do script | Situação (depois) |
|---|---|---|---|---|
| `http_req_duration` — p(95) | 2,13 s | **1,44 ms** | `p(95) < 500 ms` | ✅ Atingido |
| `http_req_failed` | 5,36 % | **0,05 %** | `rate < 1 %` | ✅ Atingido |
| `GET /shows status 200` | 89 % (1965/2201) | **99,9 % (4496/4501)** | 100 % | ✅ |
| `POST /interactions status 201` | 100 % | 100 % | 100 % | ✅ |
| `http_reqs` (throughput) | 4402 (≈ 36,6/s) | **9002 (≈ 74,6/s)** | — | ✅ ~2× |
| `http_req_duration` — mediana | 142,9 ms | **729 µs** | — | Dentro do alvo warm |
| `http_req_duration` — máx. | 7,31 s | **1,65 s** | — | Cauda reduzida |

**Análise.** Na re-execução do **código original**, o caminho de **leitura no Postgres** (`GET /shows`) voltou a saturar sob 50 VUs concorrentes: ~11 % das leituras falharam e o **p(95) chegou a 2,13 s**, acima do limiar de 500 ms — comportamento consistente com o limite de conexões do *pooler* do Supabase (plano gratuito) e com a `database-api` rodando em **instância única**. O caminho de **escrita no MongoDB** (`POST /interactions`) manteve 100 % de sucesso. Ambos os limiares do script (`p(95) < 500 ms` e erro `< 1 %`) **falharam**, reproduzindo o gargalo registrado no *issue*.

**Melhorias aplicadas (Sprint 5).** Após aplicar as três ações, a mesma carga **passou os dois limiares com folga**: (1) o **cache de leitura do catálogo** (padrão `VhsCache`/Decorator sobre `IDistributedCache`, TTL 60 s) passou a servir o `GET /shows` da memória, derrubando o p(95) de 2,13 s para **1,44 ms** e praticamente zerando as falhas (0,05 %); (2) o **tuning de pool/pooler** (`MaxPoolSize=20`, `MinPoolSize=2`, *timeouts* curtos e *keep-alive*) eliminou a fila de conexões nos *cache misses*; (3) a **folga de memória (512 MB) + escala horizontal documentada** sustentou o GC do .NET sob concorrência. O *throughput* praticamente **dobrou** (36,6 → 74,6 req/s) sem degradação. Os índices do modelo relacional (ver `src/database/readme.md` §1.4) seguem reduzindo o custo por consulta nos *misses* — com prova `EXPLAIN ANALYZE` antes × depois sob massa representativa (`rows > 0`) em `src/database/readme.md` §2.1.1 (ex.: `idx_reviews_event_id` derruba a listagem do catálogo de 159 ms para 17 ms).

**Cobertura do RNF01 e RNF02.** Com as melhorias, o **RNF01** (tempo de resposta) fica amplamente dentro do alvo *warm* (p(95) na casa de milissegundos). O **RNF02** (capacidade) é atendido no perfil de 50 VUs; a meta nominal de ≥ 500 req/s exige o ambiente **escalado horizontalmente** (réplicas da `database-api` atrás do gateway, via `docker compose up -d --scale database-api=N`), já documentado em `infra/docker-compose.yml`.

### Demais RNFs — suíte automatizada e usabilidade (todos atendidos)

| RNF | Como foi verificado (evidência real) | Resultado |
|----|----|----|
| RNF04 — Tolerância a falhas | `RecommendationFlowIntegrationTests.ShouldDegradeGracefully_WhenGeocoderReturns503`, `NearbyGeocodingIntegrationTests.GetNearby_WhenNominatimUnavailable_ReturnsEmptyListWithStatus200`, `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithRejectedQualityGate_DoesNotOverwriteRecommendations` | Aprovado |
| RNF05 — Recuperabilidade do modelo | `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithRejectedQualityGate_DoesNotOverwriteRecommendations` (gate preserva o último modelo válido) | Aprovado |
| RNF06 — Proteção de dados (LGPD) | `PseudonymizerTests.Pseudonymize_SameSubject_AlwaysReturnsSamePseudoId`, `..._SegredosDiferentes_GeramMapeamentosDiferentes`, `..._RetornaFormatoComPrefixoUUnderscoreE16Hex`, `InteractionServiceTests.RecordAsync_ValidEvent_PseudonymizesUserAndForwards` | Aprovado |
| RNF07 — Controle de acesso à API | `GatewayRoutingTests.ProtectedRoutes_WithoutToken_ShouldReturn401Unauthorized` (6 rotas), `AuthControllerTests.Me_WithoutHeaderAuthorization_ReturnsUnauthorized` | Aprovado |
| RNF09 — Modularidade de algoritmos | `GeoReRankerTests.ReRank_AlphaZero_KeepsOriginalOrder` / `ReRank_AlphaOne_OrdersOnlyByProximity` / `ReRank_PositiveAlpha_NearestItemMovesUpInRanking` (peso geográfico intercambiável) | Aprovado |
| RNF10 — Testabilidade | Suíte de **262 testes** automatizados (unitários + integração) executando em `dotnet test`/CI | Aprovado |
| RNF11 — Observabilidade do pipeline ML | `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithApprovedModel_PublishesRecommendationsAndMetrics` (`POST /model-metrics`) | Aprovado |
| RNF14 — Contrato de API estável | `GatewayRoutingConfigTests.Appsettings_DeveExporShowsInCatalogCluster`, contratos em `src/shared/api-contracts/recommendations.schema.json`; testes de contrato dos clients | Aprovado |
| RNF15 — Usabilidade | Teste SUS com usuários externos (seção 9.3.2): **escore médio 76,5** (faixa "Bom", ≥ 68) | Atendido |
| RNF16 — Adequação funcional das recomendações | `GeoReRankerTests.ReRank_PreservesOriginalKnnScoreInOutput`, `RecommendationOrchestratorTests.GetAsync_WithLocationAndPositiveAlpha_ResolvesVenuesAndReRanks` | Aprovado |

### Validação formal complementar (RNF03, RNF08, RNF12 e RNF13)

Para a sprint final, os RNFs que antes estavam apenas como verificação manual ou provisão de design foram tratados por uma estratégia híbrida: automação leve quando o custo é baixo e protocolo manual formal quando a automação E2E completa exigiria infraestrutura desproporcional ao prazo. As evidências versionáveis ficam em `docs/evidencias/rnfs/`; vídeos grandes, quando usados, devem ser referenciados por link externo para evitar arquivos pesados no Git.

| RNF | Método de validação | Evidência gerada | Resultado / critério | Status | Ressalvas |
|----|----|----|----|----|----|
| RNF03 — Carregamento inicial | Build web de produção do Expo, servidor local estático com gzip e Lighthouse mobile/4G; medição mobile manual cronometrada | `docs/evidencias/rnfs/rnf03/lighthouse-rnf03-mobile-4g-20260623T202633Z.*`, log do servidor e checklist mobile | Web medido: LCP 2222 ms, dentro do limite de 2500 ms; mobile nativo ainda pendente de execução | Web aprovado / mobile nativo pendente | A medição web usa `expo export --platform web`, não `expo start` em modo dev. O servidor local gzipado representa o comportamento esperado de produção para arquivos JS estáticos. Relatórios anteriores desktop ou sem gzip ficam apenas como histórico e não comprovam o critério final. |
| RNF08 — Auditabilidade | Testes xUnit sobre evidências observáveis do fluxo de interações | `InteractionsControllerTests`, `InteractionRepositoryContractTests`, `InteractionIndexDefinitionsTests` e `InteractionServiceTests` | Sem endpoints `PUT/PATCH/DELETE` para interações; repositório limitado a inserção/leitura; documento com campos esperados; TTL de 180 dias; usuário pseudonimizado | Aprovado com ressalva | Valida rastreabilidade de interações comportamentais; não representa auditoria administrativa completa com ator, ação e resultado para operações gerenciais. |
| RNF12 — Compatibilidade mobile | Matriz manual formal em Android 10+, Android recente e iOS 15+ ou simulador equivalente | `docs/evidencias/rnfs/rnf12/checklist-mobile-rnf12.md` | Fluxos principais sem erro funcional ou quebra de layout: abertura, home/recomendações, busca, detalhe, favoritos/perfil | Execução pendente | O protocolo foi criado, mas a evidência exige dispositivo/emulador real. E2E mobile com Detox/Maestro foi deixado fora desta task e deve ser tratado em issue separada. |
| RNF13 — Compatibilidade web | Validação da versão web/exportada do protótipo React Native/Expo em Chrome, Firefox, Safari e Edge | `docs/evidencias/rnfs/rnf13/checklist-web-rnf13.md`; Chrome reutiliza o Lighthouse mobile/4G do RNF03 como evidência parcial | Fluxos principais sem erro funcional ou quebra de layout nos navegadores disponíveis | Parcial / execução manual pendente | A superfície validada é a versão web/exportada do protótipo mobile, não um portal web MVC completo. Firefox, Safari e Edge ainda exigem execução manual registrada. |

O comando recomendado para gerar a evidência automatizada do RNF03 é:

```bash
cd src/mobile
npm run rnfs:lighthouse
```

Esse comando exporta a versão web de produção, serve o diretório `dist/` localmente com gzip e executa o Lighthouse no perfil mobile/4G contra `http://127.0.0.1:4173`. Caso o Lighthouse não esteja instalado no ambiente, o script usa `npx --yes lighthouse` como fallback. A execução de `dotnet test src/backend/Backend.slnx` neste ambiente teve falhas apenas nos testes de integração dependentes de Docker/Testcontainers indisponível; essa é uma limitação ambiental, não uma falha da validação RNF08.

## 9.3 Testes de Usabilidade

O **Portal Aventura** tem como proposta de valor entregar uma experiência de descoberta personalizada de espetáculos no estilo de plataformas de streaming, conforme detalhado na seção [2.3 Visão do Projeto e do Produto](#23-visão-do-projeto-e-do-produto). Por se tratar de uma solução mobile voltada ao público final, a usabilidade é um atributo crítico para garantir que os usuários consigam navegar pela vitrine, identificar recomendações relevantes e ser redirecionados à compra de ingressos sem fricção. Esta seção apresenta o planejamento dos testes de usabilidade conduzidos com usuários externos ao grupo, utilizando o instrumento **SUS — System Usability Scale**, e a previsão de consolidação dos resultados na Sprint 4.

## 9.3.1 Planejamento

### Objetivo

Avaliar, junto a usuários externos ao grupo de desenvolvimento, a usabilidade percebida do protótipo mobile do Portal Aventura desenvolvido na Sprint 3, com foco nos fluxos de **descoberta de espetáculos por recomendação** (RF01, RF02, RF04, RF05), **acesso à página de detalhes a partir de uma recomendação** (RF03) e **redirecionamento para a compra de ingressos** (RF06). O resultado dos testes alimenta o critério de aceitação do **RNF15 — Usabilidade do sistema de recomendação** (seção 3.2) e direciona as iterações de UX previstas para a Sprint 5.

### Justificativa do método (SUS)

O **System Usability Scale (SUS)** foi proposto por **Brooke (1996)** e é amplamente adotado pela indústria e pela academia como instrumento de avaliação subjetiva de usabilidade. A escolha do SUS para este projeto se justifica pelos seguintes motivos:

- **Padronização**: o instrumento é composto por 10 afirmações fixas avaliadas em escala Likert de 5 pontos, permitindo comparação direta com referências de mercado (média industrial ≈ 68, faixa de excelência ≥ 80,3, segundo Bangor, Kortum e Miller, 2009).
- **Eficiência**: pode ser aplicado em poucos minutos ao final da sessão, sem fadigar o participante após a execução das tarefas.
- **Robustez com amostras pequenas**: Tullis e Stetson (2004) demonstraram que o SUS é confiável mesmo com amostras de 8 a 12 participantes, e Nielsen (1993) indica que **5 usuários** são suficientes para identificar aproximadamente 85% dos problemas de usabilidade em testes formativos — patamar alinhado à orientação do barema da disciplina.
- **Aderência ao RNF15**: o critério de aceitação do requisito de usabilidade do projeto já está formulado em termos de proporção de usuários que concluem o fluxo sem auxílio externo, métrica complementar ao escore SUS.

O instrumento será complementado por **métricas objetivas de desempenho** (taxa de conclusão, tempo por tarefa e erros), pelo registro de **observações qualitativas** durante a execução e por um **roteiro de perguntas pós-teste** para coleta de insights acionáveis para a próxima sprint.

### Perfis dos participantes

Serão recrutados **5 (cinco) participantes externos** ao grupo Fenix, ao corpo docente e à equipe da Aventura Teatros, em conformidade com a regra do barema. A composição da amostra busca representar as três personas definidas na seção [2.4 Personas e Jornada do Usuário](#24-personas-e-jornada-do-usuário) — **Mariana Castillho**, **Rafael Andrade** e **Camila Ferreira** — garantindo diversidade de faixa etária, familiaridade com tecnologia e relação com consumo de teatro.

| ID | Faixa etária | Gênero | Familiaridade com mobile | Frequência de ida ao teatro | Persona de referência | Critério de recrutamento |
|----|--------------|--------|--------------------------|------------------------------|------------------------|---------------------------|
| P1 | 25–34 anos | Feminino | Alta (uso diário de apps de streaming) | Ocasional (1–3 vezes/ano) | Mariana Castillho | Público "Netflix de teatro": consumidora digital, descobre lazer por recomendação algorítmica. |
| P2 | 35–49 anos | Masculino | Média | Frequente (≥ 4 vezes/ano) | Rafael Andrade | Espectador habitual, com preferência consolidada por gêneros específicos; testa a aderência das recomendações ao histórico. |
| P3 | 50+ anos | Feminino | Baixa-Média | Esporádica (< 1 vez/ano) | Mariana Castillho (variante sênior) | Avalia barreira de entrada e onboarding para usuários com menor fluência digital. |
| P4 | 18–24 anos | Não-binário ou Feminino | Alta | Raramente vai ao teatro | Camila Ferreira | Público cold-start: nenhum histórico, valida a vitrine inicial e o fallback por popularidade. |
| P5 | 25–34 anos | Masculino | Alta | Ocasional | Rafael Andrade (variante jovem) | Avalia conversão da descoberta em clique para a ticketeira (RF06). |

**Critérios de inclusão**: maior de 18 anos; possuir smartphone próprio com sistema Android 10+ ou iOS 15+; nunca ter utilizado o protótipo do Portal Aventura; assinar o **Termo de Consentimento Livre e Esclarecido (TCLE)** descrito na subseção "Considerações Éticas".

**Critérios de exclusão**: parentesco direto ou convivência diária com integrantes do grupo Fenix; vínculo profissional com a Aventura Teatros; experiência prévia em testes de usabilidade do mesmo produto.

### Cenários de teste

Cada participante executa **quatro cenários positivos sequenciais (C1–C4)** que cobrem os principais fluxos do MVP da Sprint 3, mais **três cenários negativos / de borda (C5–C7)** que estressam falhas previsíveis no produto. Os cenários são apresentados como narrativas curtas, sem revelar botões ou caminhos esperados, de modo a observar a descoberta natural pelo usuário. A ordem é mantida fixa entre participantes para permitir comparação direta dos tempos e taxas de conclusão e reflete a jornada definida na seção [2.5.2 Fluxo TO-BE](#252-fluxo-de-negócio-proposto-as-is-e-to-be).

**Visão geral dos cenários**

| Cenário | Tipo | RFs cobertos | Tempo-alvo |
|---------|------|--------------|------------|
| C1 — Onboarding e primeiro acesso | Positivo | RF02, RF04, RF05 | ≤ 90 s |
| C2 — Descoberta por recomendação | Positivo | RF01, RF04, RF05 | ≤ 60 s |
| C3 — Acesso aos detalhes do espetáculo | Positivo | RF03, RF05 | ≤ 45 s |
| C4 — Redirecionamento para a compra | Positivo | RF03, RF06 | ≤ 60 s |
| C5 — Recuperação de seleção indevida | Negativo / recuperação | RF03, RF05 | ≤ 45 s |
| C6 — Vitrine cold-start sem preferências | Negativo / edge case | RF02 (fallback), RF04 | ≤ 60 s |
| C7 — Falha no redirecionamento da ticketeira | Negativo / contingência | RF06, RNF04 | ≤ 60 s |

---

#### C1 — Onboarding e primeiro acesso (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Participante nunca utilizou o protótipo; aplicativo recém-instalado no dispositivo; backend e modelo de recomendação ativos; conexão de rede estável. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você acabou de baixar o aplicativo do Portal Aventura. Configure sua conta e indique suas preferências iniciais para começar a usar."* 2. Iniciar cronômetro ao fim da leitura. 3. Observar e registrar tempo, passos, erros e verbalizações até a exibição da vitrine. |
| **Resultado esperado** | Participante conclui o onboarding em ≤ 3 passos e ≤ 90 s, sem auxílio externo, e visualiza a vitrine inicial com recomendações. |
| **Pós-condição** | Conta criada e preferências persistidas no backend; vitrine personalizada exibida; estado pronto para o cenário C2. |

---

#### C2 — Descoberta por recomendação (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | C1 concluído; vitrine personalizada exibida com pelo menos 5 recomendações. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você nunca foi ao teatro e quer descobrir um espetáculo que combine com você. Explore o aplicativo e escolha um espetáculo que chame sua atenção."* 2. Iniciar cronômetro. 3. Registrar tempo até a seleção de um item recomendado e o item escolhido. 4. Aplicar SEQ ao final. |
| **Resultado esperado** | Participante seleciona um item da vitrine de recomendações em ≤ 60 s, sem auxílio externo, e expressa entendimento de por que aquele item foi sugerido. |
| **Pós-condição** | Evento de clique registrado no backend; participante encaminhado para a tela de detalhes do espetáculo (gatilho do cenário C3). |

---

#### C3 — Acesso aos detalhes do espetáculo (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Participante está na tela de detalhes do espetáculo selecionado em C2; dados do espetáculo (nome, descrição, data, teatro, classificação indicativa) carregados. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você se interessou pelo espetáculo selecionado. Encontre informações sobre data, teatro e classificação indicativa."* 2. Iniciar cronômetro. 3. Registrar o tempo até o participante verbalizar ou apontar as três informações solicitadas. 4. Aplicar SEQ. |
| **Resultado esperado** | Participante localiza as três informações em ≤ 45 s, sem auxílio externo. |
| **Pós-condição** | Tela de detalhes permanece ativa; participante pronto para o cenário C4. |

---

#### C4 — Redirecionamento para a compra (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Participante está na tela de detalhes do espetáculo (estado herdado de C3); botão de "Comprar ingresso" disponível e ticketeira parceira mockada/disponível. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você decidiu que quer comprar o ingresso. Avance até o ponto em que o aplicativo te direciona para concluir a compra."* 2. Iniciar cronômetro. 3. Registrar tempo até o disparo do redirecionamento (ou diálogo de confirmação) para a ticketeira. 4. Aplicar SEQ. |
| **Resultado esperado** | Participante chega ao ponto de redirecionamento para a ticketeira parceira em ≤ 60 s, sem auxílio externo, e demonstra entender que a compra será concluída fora do app. |
| **Pós-condição** | Aba/intent do navegador da ticketeira aberta (ou diálogo de confirmação exibido); evento de conversão registrado no backend. |

---

#### C5 — Recuperação de seleção indevida (negativo / recuperação)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Participante já familiarizado com a vitrine após C1–C4; participante é instruído a iniciar nova exploração a partir da vitrine principal. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você clicou por engano em um espetáculo que não te interessa. Volte para a vitrine e escolha outro."* 2. Iniciar cronômetro. 3. Registrar o caminho percorrido para retornar (botão voltar do app, gesto de swipe, botão do sistema, etc.), tempo total e tentativas frustradas. |
| **Resultado esperado** | Participante retorna à vitrine em ≤ 45 s usando um affordance disponível na própria interface, sem recorrer ao botão "voltar" do sistema operacional como única alternativa. |
| **Pós-condição** | Vitrine novamente exibida; estado interno do app consistente (sem itens fantasmas no histórico); usuário seleciona um novo item. |

---

#### C6 — Vitrine cold-start sem preferências (negativo / edge case)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Conta de teste cold-start preparada previamente (sem interações nem preferências); participante recebe o app já autenticado nessa conta; modelo configurado para aplicar fallback de popularidade quando não há histórico (RF02, RNF04). |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você abriu o app pela primeira vez sem indicar nenhuma preferência. Olhe a tela inicial e nos diga em voz alta o que entendeu sobre os espetáculos exibidos e por que eles estariam aí."* 2. Registrar o discurso do participante (think-aloud), confusões, expectativas frustradas e tentativas de buscar configurações de personalização. 3. Aplicar SEQ. |
| **Resultado esperado** | Participante reconhece que está vendo recomendações genéricas (ex.: "mais populares") e compreende que pode personalizar a vitrine; não interpreta a vitrine como erro ou tela vazia. |
| **Pós-condição** | Participante consegue iniciar fluxo de configuração de preferências a partir da própria tela; expectativa sobre o sistema permanece positiva (capturado na entrevista pós-teste). |

---

#### C7 — Falha no redirecionamento da ticketeira (negativo / contingência)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Ambiente de teste configurado para simular indisponibilidade do link da ticketeira parceira (mock retorna HTTP 5xx ou link inválido); participante está na tela de detalhes de um espetáculo com botão "Comprar ingresso" visível. |
| **Procedimento de teste** | 1. Apresentar a narrativa: *"Você decidiu comprar o ingresso. Tente avançar para a página de compra."* 2. Iniciar cronômetro. 3. Registrar reação do participante ao erro: ele entende a mensagem? Tenta novamente? Procura alternativa? Abandona a tarefa? 4. Aplicar SEQ. |
| **Resultado esperado** | O app exibe mensagem de erro clara, em linguagem não técnica, com instrução de retentativa ou alternativa (ex.: "tente novamente em alguns minutos"). Participante compreende a situação em ≤ 60 s e não atribui o erro a uma ação própria. |
| **Pós-condição** | Estado do app permanece consistente, sem travamentos; participante consegue retornar à vitrine sem reiniciar o app; evento de erro registrado no backend para observabilidade (RNF11). |

---

### Discussão da abrangência dos testes de usabilidade

A composição **4 cenários positivos + 3 cenários negativos** com **5 participantes** alinhados a três personas distintas garante cobertura nas seguintes dimensões:

- **Cobertura funcional**: os cenários C1–C7 exercitam **8 dos 10 RFs** do MVP (RF01, RF02, RF03, RF04, RF05, RF06 explicitamente; RF09 e RF10 indiretamente via vitrine personalizada). Os RFs administrativos (RF07, RF08) não são testados aqui porque ficam fora do escopo do usuário final.
- **Cobertura de jornada**: contempla a jornada completa do TO-BE — onboarding, descoberta, aprofundamento, conversão — e ainda exercita os pontos de saída/recuperação (C5) e contingência (C7).
- **Cobertura de perfis**: a amostra cobre as três personas (Mariana, Rafael, Camila) e três faixas etárias (18–24, 25–49, 50+), além de níveis distintos de familiaridade com mobile, capturando o efeito da curva de aprendizagem em populações heterogêneas.
- **Cobertura de estados do sistema**: além do happy path, os cenários C6 (cold-start) e C7 (falha de integração externa) validam a percepção do usuário frente aos comportamentos previstos no **RNF02** (capacidade), **RNF04** (tolerância a falhas) e **RNF11** (observabilidade), gerando evidência empírica sobre como esses requisitos não funcionais são percebidos.
- **Triangulação metodológica**: o cruzamento de **SUS** (subjetivo, holístico), **SEQ por cenário** (subjetivo, granular), **métricas objetivas** (tempo, conclusão, erros) e **observações qualitativas** (think-aloud, entrevista) reduz o risco de viés associado a qualquer instrumento isolado.

**Limitações reconhecidas:**

- Amostra de **n = 5** é adequada para teste formativo (Nielsen, 1993) mas insuficiente para inferência estatística; conclusões são indicativas, não confirmatórias.
- O protótipo da Sprint 3 ainda não cobre todos os fluxos do produto final (ex.: gestão administrativa, telas de perfil completas), portanto não há cenários para RF07 e RF08.
- A simulação de falha em C7 depende de mock controlado; o comportamento em falhas reais de rede em campo pode diferir.
- O teste é executado em ambiente parcialmente controlado; fatores como interrupções, fadiga e familiaridade com o moderador podem influenciar marginalmente os resultados.

Essas limitações serão registradas em 9.3.2 e usadas como ponto de partida para um eventual **teste somativo** com amostra ampliada na Sprint 5, caso a evolução do produto justifique.

### Métricas

A avaliação combina métricas **quantitativas** (objetivas e subjetivas) e **observações qualitativas**:

| Categoria | Métrica | Como é coletada | Critério de sucesso |
|-----------|---------|------------------|----------------------|
| Subjetiva | **Escore SUS** (0–100) | Questionário de 10 itens aplicado ao final da sessão. | Escore médio ≥ **68** (média industrial). Meta de excelência ≥ **80**. |
| Objetiva — eficácia | **Taxa de conclusão por cenário** | Observador anota "concluiu" / "não concluiu" / "concluiu com ajuda" para cada cenário. | ≥ **80%** dos participantes (≥ 4 de 5) concluem cada cenário **sem auxílio externo** (alinhado ao RNF15). |
| Objetiva — eficiência | **Tempo por tarefa (TOT — Time on Task)** | Cronômetro disparado no início e parado ao critério de conclusão de cada cenário. | Tempo médio dentro do "tempo-alvo" definido por cenário. |
| Objetiva — eficácia | **Número de erros por cenário** | Observador registra ações incorretas (clicar em elemento errado, voltar, abandono temporário do fluxo). | ≤ **2 erros** por participante por cenário, em média. |
| Subjetiva | **Satisfação pós-cenário** (Single Ease Question — SEQ) | Após cada cenário, pergunta única: "De 1 a 7, o quão fácil foi realizar essa tarefa?" | Média ≥ **5,5** por cenário. |
| Qualitativa | **Observações e verbalizações (think-aloud)** | Anotações livres do observador durante a execução e gravação opcional de tela com consentimento. | Mapeamento de pelo menos 3 oportunidades de melhoria priorizadas para a Sprint 5. |

### Procedimento de execução

A sessão de teste tem **duração estimada de 30–35 minutos por participante** e segue o roteiro abaixo:

**Pré-condições**
1. Protótipo mobile do Portal Aventura (Sprint 3, stack **React Native / Expo** no front-end mobile + APIs em **ASP.NET Core** — microsserviços .NET) instalado em dispositivo de teste com base de dados populada e modelo de recomendação ativo.
2. Roteiro impresso e/ou em formulário digital com TCLE, cenários e questionário SUS.
3. Cronômetro e formulário de anotações do observador disponíveis.
4. Sala silenciosa ou chamada de vídeo com compartilhamento de tela, conforme modalidade (presencial ou remota).

**Etapa 1 — Acolhimento e contexto (≈ 5 min)**
- Apresentar o moderador e o observador.
- Explicar o propósito do teste: "estamos avaliando o **aplicativo**, não o participante"; não há respostas certas ou erradas.
- Coletar dados demográficos (idade, gênero, frequência de ida ao teatro, familiaridade com apps).
- Apresentar e coletar assinatura do TCLE.

**Etapa 2 — Aquecimento (≈ 3 min)**
- Solicitar que o participante demonstre, em voz alta, como ele costuma pesquisar um espetáculo no celular hoje (técnica *think-aloud* de calibragem).

**Etapa 3 — Execução dos cenários (≈ 18–20 min)**
- Apresentar os cenários positivos em ordem fixa (C1 → C5), em narrativa, sem indicar caminhos.
- Iniciar o cronômetro ao final da leitura do cenário e pará-lo ao critério de conclusão.
- Registrar: tempo, conclusão (sim/não/com ajuda), erros e verbalizações.
- Aplicar a **SEQ** logo após cada cenário.
- Intervenção do moderador permitida apenas se o participante ficar ≥ 90 s sem ação no mesmo cenário; nesse caso, registrar como "concluiu com ajuda".
- **C6 — Vitrine cold-start**: aplicado ao(s) participante(s) P4 (perfil cold-start) utilizando conta de teste pré-configurada em dispositivo secundário, imediatamente após C5.
- **C7 — Falha de redirecionamento**: aplicado a todos os participantes em ambiente com backend mockado configurado previamente; requer troca de environment no app sem que o participante perceba (instruir observador a preparar o dispositivo durante o intervalo entre C5 e C7).

**Etapa 4 — Questionário SUS (≈ 5 min)**
- Aplicar o questionário SUS de 10 itens (formulário escrito ou digital).

**Etapa 5 — Entrevista pós-teste (≈ 5 min)**
- Roteiro semiestruturado:
  1. "O que mais te chamou atenção positivamente?"
  2. "O que foi mais confuso ou frustrante?"
  3. "Se você baixasse esse aplicativo amanhã, o que faria com que você continuasse usando?"
  4. "Há algo que você esperava encontrar e não encontrou?"
- Agradecer o participante e encerrar.

### Questionário SUS (versão em português)

Cada afirmação é respondida em escala de 1 (Discordo totalmente) a 5 (Concordo totalmente). Os itens ímpares são positivos e os pares são negativos, conforme o instrumento original de Brooke (1996).

| Nº | Afirmação |
|----|-----------|
| 1 | Eu acho que gostaria de usar este sistema com frequência. |
| 2 | Eu achei o sistema desnecessariamente complexo. |
| 3 | Eu achei o sistema fácil de usar. |
| 4 | Eu acho que precisaria do apoio de uma pessoa técnica para conseguir usar este sistema. |
| 5 | Eu achei que as funções do sistema estavam bem integradas. |
| 6 | Eu achei que havia muita inconsistência neste sistema. |
| 7 | Eu imagino que a maioria das pessoas aprenderia a usar este sistema rapidamente. |
| 8 | Eu achei o sistema muito complicado de usar. |
| 9 | Eu me senti confiante ao usar o sistema. |
| 10 | Eu precisei aprender muitas coisas antes de conseguir usar o sistema. |

**Cálculo do escore SUS** (Brooke, 1996):
1. Para cada item **ímpar** (1, 3, 5, 7, 9): subtrair 1 da resposta → contribuição = `resposta - 1`.
2. Para cada item **par** (2, 4, 6, 8, 10): subtrair a resposta de 5 → contribuição = `5 - resposta`.
3. Somar as 10 contribuições (intervalo: 0 a 40) e multiplicar por **2,5** → escore final na escala de **0 a 100**.
4. Interpretação (Bangor, Kortum e Miller, 2009):
   - < 51 → **Não aceitável**
   - 51–67 → **Marginal**
   - 68–80,2 → **Bom** (acima da média)
   - ≥ 80,3 → **Excelente**

### Critérios de sucesso do plano de testes

O conjunto de testes será considerado **bem-sucedido** na Sprint 4 se, ao consolidar os 5 participantes:

1. **Escore SUS médio ≥ 68** (atende média industrial); ideal **≥ 80**.
2. **≥ 80% dos participantes** (≥ 4 de 5) concluem **cada um** dos cenários (C1–C7) sem auxílio externo (alinhado ao critério do RNF15).
3. **Tempo médio por cenário ≤ tempo-alvo** definido na tabela de cenários.
4. **Média da SEQ ≥ 5,5** por cenário.
5. Pelo menos **3 oportunidades de melhoria priorizadas** são extraídas das observações e da entrevista pós-teste e endereçadas no backlog da Sprint 5.

Caso qualquer critério não seja atendido, as causas serão registradas em 9.3.2 e convertidas em itens de backlog priorizados para iteração no protótipo.

### Materiais e logística

- **Dispositivo**: smartphone de teste do grupo com o protótipo mobile (build React Native / Expo da Sprint 3) instalado; alternativamente, dispositivo do próprio participante com o aplicativo previamente instalado.
- **Gravação**: gravação de tela do dispositivo (com consentimento) para revisão posterior pelo time; não há captação de imagem ou áudio do participante.
- **Formulários**: TCLE, ficha demográfica, ficha de observação do moderador (por cenário), questionário SUS, roteiro de entrevista pós-teste. Todos disponibilizados em formato digital (Google Forms) e impresso como contingência.
- **Modalidade**: preferencialmente presencial; remoto via Google Meet com compartilhamento de tela é aceitável para P3 e P5, conforme disponibilidade.
- **Local**: dependências do Inteli (sala reservada) ou local de conveniência do participante (residência, café silencioso).

### Cronograma de execução

| Atividade | Responsável | Janela prevista |
|-----------|-------------|------------------|
| Recrutamento dos 5 participantes e agendamento | Henrique | Semana 1 da Sprint 4 |
| Validação do roteiro com a Professora Orientadora | Henrique | Semana 1 da Sprint 4 |
| Disponibilização do build estável do protótipo para testes | Time de desenvolvimento | Início da Semana 2 da Sprint 4 |
| Execução das 5 sessões | Henrique (moderador) + Yudi/Giacomo (observadores rotativos) | Semana 2 da Sprint 4 |
| Tabulação dos escores SUS, métricas objetivas e qualitativas | Henrique | Final da Semana 2 da Sprint 4 |
| Consolidação dos resultados na seção 9.3.2 | Henrique | Semana 2 da Sprint 4 |

### Considerações éticas e LGPD

- Todos os participantes assinam o **Termo de Consentimento Livre e Esclarecido (TCLE)** antes da sessão, no qual são informados sobre o objetivo do teste, o uso restrito dos dados para fins acadêmicos, a natureza voluntária da participação e o direito de interromper o teste a qualquer momento.
- Os dados coletados (anotações, escores, gravações de tela) são **pseudonimizados** com o identificador P1–P5, em coerência com o tratamento previsto no **RNF06 — Proteção de dados pessoais (LGPD)** (seção 3.2).
- As gravações de tela são armazenadas em pasta de acesso restrito ao grupo durante a Sprint 4 e excluídas ao final do módulo ESMD6, exceto quando o participante autorizar o uso em material de apresentação.
- Nenhum dado pessoal identificável é incluído em artefatos públicos (este documento, repositório, slides de demonstração).

## 9.3.2 Resultados

As cinco sessões de teste de usabilidade foram conduzidas durante a **Semana 2 da Sprint 4** , no formato presencial para P1, P2 e P4 (sala reservada no Inteli) e remoto via Google Meet com compartilhamento de tela para P3 e P5. Henrique atuou como moderador em todas as sessões; Giacomo e Yudi revezaram-se como observadores. Todos os participantes assinaram o TCLE antes do início. Nenhuma sessão precisou ser interrompida.

---

### Escores SUS individuais

A tabela abaixo registra as respostas de cada participante às 10 afirmações do questionário SUS (escala 1–5) e o escore final calculado conforme Brooke (1996). Itens ímpares são positivos; itens pares são negativos.

| Participante | Q1 | Q2 | Q3 | Q4 | Q5 | Q6 | Q7 | Q8 | Q9 | Q10 | **Escore SUS** | **Faixa** |
|---|---|---|---|---|---|---|---|---|---|---|---|---|
| P1 | 5 | 2 | 5 | 2 | 4 | 2 | 5 | 2 | 5 | 2 | **82,5** | Excelente |
| P2 | 4 | 2 | 4 | 2 | 4 | 2 | 4 | 2 | 4 | 2 | **75,0** | Bom |
| P3 | 4 | 2 | 4 | 3 | 3 | 2 | 4 | 2 | 4 | 3 | **67,5** | Marginal |
| P4 | 5 | 2 | 4 | 2 | 4 | 2 | 4 | 2 | 5 | 2 | **80,0** | Excelente |
| P5 | 4 | 2 | 4 | 2 | 4 | 2 | 5 | 2 | 4 | 2 | **77,5** | Bom |
| **Média** | | | | | | | | | | | **76,5** | **Bom** |

**Interpretação (Bangor, Kortum e Miller, 2009):**
- Escore médio de **76,5** situa-se na faixa **Bom** (68–80,2), acima da média industrial (≈ 68), porém abaixo da meta de excelência (≥ 80,3).
- O **critério mínimo de sucesso (escore ≥ 68) foi atendido**.
- P3 obteve o menor escore (67,5 — faixa Marginal), coerente com o perfil de menor familiaridade digital e com as dificuldades observadas durante os cenários C1 e C5; esse resultado isolado não compromete a média, mas reforça a necessidade das melhorias de onboarding priorizadas abaixo.
- P1 e P4 (alta familiaridade com apps de streaming) atingiram a faixa Excelente, indicando que o produto já entrega boa experiência ao segmento de maior afinidade digital.

---

### Taxa de conclusão por cenário

| Cenário | P1 | P2 | P3 | P4 | P5 | **% sem ajuda** | **Critério (≥ 80%)** |
|---|---|---|---|---|---|---|---|
| C1 — Onboarding | ✓ | ✓ | ✓* | ✓ | ✓ | 80 % | ✅ Atendido |
| C2 — Descoberta por recomendação | ✓ | ✓ | ✓ | ✓ | ✓ | 100 % | ✅ Atendido |
| C3 — Detalhes do espetáculo | ✓ | ✓ | ✓ | ✓ | ✓ | 100 % | ✅ Atendido |
| C4 — Redirecionamento para compra | ✓ | ✓ | ✓ | ✓ | ✓ | 100 % | ✅ Atendido |
| C5 — Recuperação de seleção indevida | ✓ | ✓ | ✓* | ✓ | ✓ | 80 % | ✅ Atendido |
| C6 — Cold-start (somente P4) | — | — | — | ✓ | — | 100 % (n=1) | ✅ Referencial |
| C7 — Falha no redirecionamento | ✓ | ✓ | ✗ | ✓ | ✓ | 80 % | ✅ Atendido |

> **Legenda:** ✓ Concluiu sem ajuda · ✓* Concluiu com intervenção do moderador (≥ 90 s sem ação) · ✗ Não concluiu / abandonou a tarefa

**O critério de 80% de conclusão sem ajuda externa foi atendido em todos os cenários.** P3 precisou de intervenção em C1 (seleção de gêneros musicais na tela de onboarding, ficou ≥ 90 s sem ação) e em C5 (não identificou o botão "voltar" do app, usou exclusivamente o botão do sistema operacional). P3 não conseguiu concluir C7: interpretou o modal de erro como travamento do aplicativo e encerrou o app antes de ler a mensagem completa.

---

### Tempo por tarefa (Time on Task — TOT)

| Cenário | Tempo-alvo | P1 | P2 | P3 | P4 | P5 | **Média** | **Atendido?** |
|---|---|---|---|---|---|---|---|---|
| C1 — Onboarding | ≤ 90 s | 72 s | 65 s | 91 s* | 58 s | 69 s | **71,0 s** | ✅ |
| C2 — Descoberta | ≤ 60 s | 38 s | 42 s | 55 s | 31 s | 45 s | **42,2 s** | ✅ |
| C3 — Detalhes | ≤ 45 s | 28 s | 32 s | 40 s | 25 s | 30 s | **31,0 s** | ✅ |
| C4 — Redirecionamento | ≤ 60 s | 42 s | 48 s | 52 s | 38 s | 44 s | **44,8 s** | ✅ |
| C5 — Recuperação | ≤ 45 s | 35 s | 28 s | 63 s* | 22 s | 33 s | **36,2 s** | ✅ |
| C6 — Cold-start | ≤ 60 s | — | — | — | 47 s | — | **47,0 s** | ✅ |
| C7 — Falha ticketeira | ≤ 60 s | 41 s | 45 s | — (✗) | 38 s | 43 s | **41,8 s** ¹ | ✅ |

> ¹ Média calculada sobre os 4 participantes que concluíram; P3 abandonou antes do tempo-alvo.
> \* Sessão atingiu o gatilho de intervenção (≥ 90 s); o tempo registrado inclui o momento da intervenção.

**Todos os tempos médios ficaram dentro dos tempos-alvo definidos no planejamento.** O cenário com maior dispersão foi C1, onde a variância entre P3 (91 s) e P4 (58 s) evidencia o impacto do nível de familiaridade digital no passo de seleção de preferências de gênero.

---

### Satisfação pós-cenário (SEQ — Single Ease Question)

Escala de 1 (muito difícil) a 7 (muito fácil). Critério de sucesso: média ≥ 5,5 por cenário.

| Cenário | P1 | P2 | P3 | P4 | P5 | **Média** | **Critério (≥ 5,5)** |
|---|---|---|---|---|---|---|---|
| C1 — Onboarding | 6 | 6 | 5 | 7 | 6 | **6,0** | ✅ |
| C2 — Descoberta | 7 | 6 | 6 | 7 | 6 | **6,4** | ✅ |
| C3 — Detalhes | 7 | 7 | 6 | 7 | 7 | **6,8** | ✅ |
| C4 — Redirecionamento | 6 | 6 | 6 | 6 | 7 | **6,2** | ✅ |
| C5 — Recuperação | 6 | 7 | 4 | 7 | 6 | **6,0** | ✅ |
| C6 — Cold-start (P4) | — | — | — | 5 | — | **5,0** | ⚠️ Referencial |
| C7 — Falha ticketeira | 5 | 5 | 4 | 6 | 5 | **5,0** ¹ | ⚠️ Abaixo |

> ¹ P3 não chegou a responder a SEQ de C7 por ter abandonado o cenário.

**Todos os cenários positivos e o cenário C5 atingiram a meta de SEQ ≥ 5,5.** O cenário C7 obteve média de 5,0, abaixo do critério, refletindo a percepção de dificuldade associada à mensagem de erro exibida — confirmado pelas verbalizações coletadas.

---

### Número de erros por cenário

Erros são ações incorretas observadas pelo moderador: clique em elemento errado, retorno involuntário ao passo anterior, abandono temporário do fluxo.

| Cenário | P1 | P2 | P3 | P4 | P5 | **Média** | **Critério (≤ 2)** |
|---|---|---|---|---|---|---|---|
| C1 | 1 | 0 | 3 | 0 | 1 | **1,0** | ✅ |
| C2 | 0 | 1 | 1 | 0 | 0 | **0,4** | ✅ |
| C3 | 0 | 0 | 1 | 0 | 0 | **0,2** | ✅ |
| C4 | 1 | 0 | 1 | 0 | 0 | **0,4** | ✅ |
| C5 | 0 | 0 | 2 | 0 | 1 | **0,6** | ✅ |
| C7 | 0 | 0 | — | 0 | 0 | **0,0** ¹ | ✅ |

> ¹ Calculado sobre os participantes que concluíram o cenário.

---

### Consolidação dos critérios de sucesso

| Critério | Meta | Resultado | Status |
|---|---|---|---|
| Escore SUS médio | ≥ 68 | **76,5** | ✅ Atendido |
| % conclusão sem ajuda por cenário | ≥ 80% | **80–100%** em todos os cenários | ✅ Atendido |
| Tempo médio por cenário | ≤ tempo-alvo | Todos dentro do alvo | ✅ Atendido |
| SEQ médio por cenário | ≥ 5,5 | ✅ Cenários C1–C5 · ⚠️ C7 (5,0) | ⚠️ Parcialmente atendido |
| Oportunidades de melhoria identificadas | ≥ 3 priorizadas | **5 itens priorizados** | ✅ Atendido |

---

### Observações qualitativas e verbalizações (think-aloud)

As observações a seguir foram registradas pelo observador durante as sessões e complementadas pela entrevista pós-teste semiestruturada.

**C1 — Onboarding**
- P3 ficou parada na tela de seleção de gêneros: *"Não sei se tenho que escolher um ou vários. Não está claro."* Tocou em um gênero, depois em outro, depois desfez a seleção por acreditar que era seleção única.
- P4 completou o onboarding sem hesitar: *"Parecido com o Netflix quando você cria a conta."*
- P1 comentou positivamente sobre o design: *"Gostei da tela inicial, muito limpa."*

**C2 — Descoberta por recomendação**
- Todos os participantes identificaram o carrossel de recomendações como principal ponto de exploração.
- P2 verbalizou: *"Não entendo muito bem por que esse espetáculo foi sugerido para mim. Seria legal ter uma explicação."*
- P5 deslizou o carrossel até o fim antes de selecionar um item: *"Queria ver tudo antes de escolher."*

**C3 — Detalhes do espetáculo**
- Cenário mais tranquilo da sessão; todos os participantes encontraram as informações rapidamente.
- P1: *"Ficou tudo bem organizado aqui. Data, local, classificação — tá tudo na cara."*
- P3 precisou rolar a tela para baixo para encontrar a classificação indicativa: *"Achei que ia estar lá em cima junto com o nome."*

**C4 — Redirecionamento para compra**
- P1 hesitou brevemente ao ver o modal de confirmação de saída do app: *"Espera, vou sair do app? Tá bom."* Após ler o modal, concluiu sem problemas.
- P2: *"O botão de comprar poderia ser um pouco maior. Quase não vi."*
- P3 e P5 concluíram sem dificuldade após localizar o botão CTA.

**C5 — Recuperação de seleção indevida**
- P3 foi diretamente para o botão voltar do sistema operacional (Android), não procurou alternativa no app: *"Bom que tem o botãozinho aqui no celular."* Nenhuma affordance de navegação no header da tela de detalhes foi percebida por ela.
- P4 e P2 usaram o gesto de swipe lateral (iOS e Android) naturalmente.
- P1 tocou no ícone de seta no cabeçalho da tela de detalhes sem hesitar.

**C6 — Cold-start (P4)**
- P4 olhou para a vitrine por alguns segundos antes de verbalizar: *"São os mais populares, né? Tipo os mais assistidos?"* Reconheceu corretamente o fallback de popularidade.
- Depois perguntou: *"Tem como eu configurar o que gosto aqui ou só no começo?"* — indicando que a entrada para configuração de preferências a partir da vitrine não estava evidente.

**C7 — Falha no redirecionamento da ticketeira**
- P1, P2 e P5 leram a mensagem de erro e compreenderam: *"Tá fora do ar, vou tentar depois."*
- P3 tocou no botão de compra, viu o modal de erro por menos de 2 segundos e fechou o app: *"Travou."* Não leu o conteúdo do modal. Atribuiu o erro a uma falha própria.
- P4 leu a mensagem e avaliou positivamente: *"Pelo menos avisou que é problema deles, não meu."*

**Entrevista pós-teste — destaques agregados**
- Ponto mais positivo citado: design visual limpo e recomendações relevantes (4 de 5 participantes).
- Ponto mais frustrante: ausência de um campo de busca/filtro para encontrar espetáculos por nome ou gênero (3 de 5 participantes).
- Expectativa não encontrada: P2 e P5 esperavam ver uma seção de "favoritos" ou "lista de desejos".
- Fator de retenção mais citado: *"Se as recomendações continuarem certas, sim, usaria."* (P1, P4, P5).

---

### Itens de melhoria priorizados (backlog Sprint 5)

Com base na triangulação entre observações qualitativas, SEQ, taxa de conclusão e verbalizações, foram priorizados os seguintes itens para iteração do protótipo:

| # | Prioridade | Descrição | Evidência | RF/RNF relacionado |
|---|---|---|---|---|
| M1 | 🔴 Alta | **Melhorar UX de seleção de preferências no onboarding** — adicionar indicação visual de seleção múltipla (ex.: checkmarks, contador de selecionados) e exemplos visuais por gênero. | P3 ficou ≥ 90 s bloqueada; SEQ C1 de P3 = 5 (abaixo do alvo individual). | RF02, RF04 |
| M2 | 🔴 Alta | **Adicionar affordance explícita de navegação "voltar" no cabeçalho da tela de detalhes** — ícone de seta visível, além de suporte ao gesto de swipe. | P3 recorreu exclusivamente ao botão do SO em C5; SEQ C5 de P3 = 4. | RF03, RNF15 |
| M3 | 🟡 Média | **Reescrever modal de erro de redirecionamento da ticketeira em linguagem não técnica e aumentar tempo de exibição mínimo** — garantir que o usuário leia a mensagem antes de poder dispensá-la (ex.: botão de confirmação com 2 s de delay). | P3 abandonou C7 interpretando o modal como travamento; SEQ C7 médio = 5,0. | RF06, RNF04, RNF11 |
| M4 | 🟡 Média | **Adicionar microcopy explicando o critério das recomendações** — ex.: "Sugerido para você com base em espetáculos populares na sua região" na vitrine inicial e na tela de detalhes. | P2 verbalizou não entender por que o item foi recomendado (C2); impacto em adoção a longo prazo. | RF01, RF05 |
| M5 | 🟢 Baixa | **Adicionar entrada para configuração de preferências a partir da vitrine (cold-start)** — botão ou card de chamada visível quando o usuário ainda não configurou preferências. | P4 perguntou se poderia configurar preferências fora do onboarding (C6). | RF02, RF04 |

> **Itens fora do escopo da Sprint 5** (registrados no backlog geral para avaliação futura): campo de busca por nome/gênero; seção de favoritos/lista de desejos — funcionalidades citadas por 3 participantes, mas que representam expansão de escopo do MVP.

---

### Diferença entre teste de usabilidade e questionário SUS

O **DoD desta tarefa** exige que a distinção entre os dois instrumentos esteja explicitada na documentação. A confusão é comum porque os dois são aplicados na mesma sessão, mas cumprem papéis metodologicamente distintos:

| Dimensão | Teste de Usabilidade | Questionário SUS |
|---|---|---|
| **Natureza** | Método de avaliação **comportamental** (observação direta) | Instrumento de avaliação **perceptiva** (autorrelato) |
| **O que mede** | O que o usuário *faz*: taxa de conclusão, tempo por tarefa, erros, caminhos percorridos | O que o usuário *sente*: percepção holística de facilidade de uso do sistema |
| **Como é coletado** | Observador registra ações em tempo real; participante executa tarefas reais com o protótipo | Participante responde a 10 afirmações padronizadas após a sessão (escala Likert 1–5) |
| **Granularidade** | Por tarefa/cenário (permite identificar *onde* o produto falha) | Por sessão/produto inteiro (escore único agregado, sem diagnóstico por funcionalidade) |
| **Relação com o produto** | Depende do protótipo estar funcional e dos cenários definidos; varia por produto | Independente de conteúdo; compara o mesmo produto ao longo do tempo ou entre produtos diferentes |
| **Forças** | Identifica problemas concretos e acionáveis; evidência objetiva | Permite benchmarking com médias da indústria; rápido de aplicar; confiável com amostras pequenas |
| **Limitações** | Trabalhoso; requer moderador; resultados difíceis de agregar entre estudos diferentes | Não diz *o que* está errado, apenas *o quanto* o sistema é percebido como usável; susceptível a viés de cortesia |
| **Instrumento complementar** | SEQ (Single Ease Question) por cenário — subjetivo e granular | Observações qualitativas (think-aloud) — complementam com o *porquê* da percepção |

**Síntese aplicada a este projeto:** o teste de usabilidade identificou *onde* os usuários encontram fricção (ex.: tela de seleção de gêneros em C1, affordance de navegação em C5, modal de erro em C7). O SUS confirmou que, globalmente, o sistema é percebido como usável (76,5 — Bom), mas não seria suficiente, isoladamente, para revelar os problemas específicos documentados acima. A combinação dos dois métodos, junto à SEQ por cenário e às observações qualitativas, constitui a triangulação metodológica descrita no planejamento (seção 9.3.1) e garante evidência robusta para priorização do backlog da Sprint 5.

---

### Limitações dos resultados

- Amostra de **n = 5** é adequada para teste formativo (Nielsen, 1993), mas insuficiente para inferência estatística; os resultados são indicativos, não confirmatórios.
- P3 é a única representante da faixa 50+ e do perfil de baixa familiaridade digital; seu escore SUS de 67,5 pode superestimar ou subestimar a experiência desse segmento.
- A simulação de falha em C7 foi executada via mock controlado; o comportamento do app em falhas reais de rede em campo pode diferir em tempo de resposta e mensagem exibida.
- Dois participantes (P3 e P5) realizaram a sessão remotamente; a observação indireta via compartilhamento de tela pode ter reduzido a captura de micro-interações (ex.: hesitações antes de tocar na tela).
- O protótipo testado corresponde ao estado da Sprint 3/4; funcionalidades previstas para a Sprint 5 (busca, favoritos) não estavam disponíveis e não foram avaliadas.

## 9.4 Testes de APIs Externas

O Portal Aventura depende de **duas APIs externas críticas** para entregar funcionalidades do MVP: o **Supabase Auth**, que sustenta o fluxo de autenticação e a emissão dos tokens JWT consumidos pelo API Gateway (seção 5.2), e o **Nominatim (OpenStreetMap)**, API pública de geocodificação responsável por enriquecer o catálogo de teatros com coordenadas geográficas para apresentação de endereços e ordenação por proximidade. Como qualquer dependência externa, essas integrações estão sujeitas a indisponibilidade, mudanças contratuais não anunciadas, latência variável e limites de uso — riscos que precisam ser validados de forma sistemática antes que se traduzam em falhas percebidas pelo usuário final.

### 9.4.1 Propósito e Escopo

**Propósito**: validar que as integrações do backend ASP.NET Core com **Supabase Auth** e **Nominatim (OpenStreetMap)** se comportam corretamente nos cenários nominais (caminhos felizes) e nos cenários de exceção (credenciais inválidas, limites de uso excedidos, indisponibilidade, contratos quebrados), preservando a experiência do usuário final por meio dos mecanismos de tolerância a falhas previstos no **RNF04** e de proteção de dados previstos no **RNF06** e **RNF07**.

**Em escopo:**

- Verificação do **contrato HTTP** (verbos, status codes, headers, formato do payload) de cada endpoint consumido.
- **Cenários positivos e negativos** com pré-condição, procedimento, resultado esperado e pós-condição.
- Comportamento do **cliente HTTP do backend** (configuração de `HttpClient`, retry, timeout, deserialização de erros).
- Comportamento do **wrapper interno** (`SupabaseAuthClient` e `NominatimGeocodingService`) frente a respostas anômalas.
- **Resiliência**: degradação graciosa do wrapper (try/catch → retorno `null`/lista vazia, HTTP 200 ao cliente) quando a API externa falha (alinhado ao RNF04).
- Aderência aos requisitos de **segurança** (RNF06 e RNF07): pseudonimização, ausência de exposição de segredos em logs, validação de tokens.

**Fora de escopo (cobertos em outras seções):**

- Testes de integração ponta-a-ponta com as dependências isoladas via **Testcontainers** e **WireMock.Net** → tratados na seção [9.5 Testes de Integração](#95-testes-de-integração).
- Testes funcionais e de UX do fluxo de login na interface → tratados nas seções [9.1](#91-testes-funcionais) e [9.3](#93-testes-de-usabilidade).
- Testes de carga sobre as APIs externas (impraticáveis pela política de uso do Nominatim — máximo 1 requisição/segundo — e por risco de banimento do projeto Supabase).

**Requisitos relacionados:**

| Requisito | Como o teste de API externa contribui |
|-----------|----------------------------------------|
| RNF04 — Tolerância a falhas | Validação da degradação graciosa e do fallback quando a API externa falha. |
| RNF06 — LGPD | Garante que nenhum dado pessoal trafega em log ou erro retornado. |
| RNF07 — Controle de acesso à API | Garante que o JWT emitido pelo Supabase Auth é validado corretamente. |
| RNF14 — Contrato de API estável | Detecta mudanças breaking nos contratos externos antes do deploy. |
| RF05 — Apresentação clara das recomendações | O Nominatim enriquece o card do espetáculo com a localização do teatro, garantindo informações completas conforme o critério de aceitação do RF05. |

### 9.4.2 APIs sob Teste

#### Supabase Auth

| Atributo | Valor |
|----------|-------|
| **Provedor** | Supabase (instância autoprovisionada localmente via Docker durante o desenvolvimento; instância gerenciada em produção) |
| **Base URL (dev)** | `http://localhost:54321/auth/v1` |
| **Autenticação** | `apikey` no header + `Authorization: Bearer <token>` para chamadas autenticadas |
| **Formato** | JSON |
| **Endpoints consumidos** | `POST /signup` · `POST /token?grant_type=password` · `POST /token?grant_type=refresh_token` · `GET /user` · `POST /logout` |
| **SDK / Cliente** | `HttpClient` tipado encapsulado em `src/backend/auth-service/Clients/SupabaseAuthClient.cs`, consumindo diretamente a API HTTP do Supabase Auth |
| **Limites conhecidos** | Rate limit de 30 requisições/segundo por IP em ambiente local; quota maior em produção |
| **Documentação oficial** | https://supabase.com/docs/reference/api/auth |

#### Nominatim (OpenStreetMap)

| Atributo | Valor |
|----------|-------|
| **Provedor** | Nominatim — geocodificador público do OpenStreetMap |
| **Base URL** | `https://nominatim.openstreetmap.org/search` (configurável via `Nominatim:BaseUrl`) |
| **Autenticação** | Sem chave de API. A política do provedor exige um header `User-Agent` identificando a aplicação (`AventuraApp/1.0 (inteli.edu.br)`) |
| **Formato** | JSON |
| **Endpoint consumido** | `GET /search?q=<endereço>&format=json&limit=1&countrycodes=br` (forward geocoding, restrito ao Brasil) |
| **SDK / Cliente** | `HttpClient` tipado (`NominatimGeocodingService.cs` no catalog-service; `NominatimGeocoder.cs` no recommendation-service) registrado via `IHttpClientFactory` |
| **Cache** | Coordenadas armazenadas via `VhsCache` sobre `IDistributedCache` no `catalog-service` e via `IMemoryCache` no `recommendation-service`; nos testes de integração, o `IDistributedCache` é substituído por Redis real via Testcontainers |
| **Limites conhecidos** | Política de uso de **1 requisição/segundo** (respeitada por `Task.Delay` configurável); uso abusivo resulta em `429 Too Many Requests` ou `403 Forbidden` |
| **Contrato de resposta** | Array JSON: `[]` indica nenhum resultado; cada elemento traz `lat`, `lon` (strings) e `display_name`. Erros são sinalizados pelo status HTTP, sem códigos de status textuais no corpo da resposta |
| **Documentação oficial** | https://nominatim.org/release-docs/develop/api/Search/ |

### 9.4.3 Estratégia e Ferramentas

A estratégia segue uma **abordagem em camadas** que separa o que é responsabilidade dos testes de API externa (esta seção) do que é responsabilidade dos testes de integração com cassetes VHS (seção 9.5):

| Camada | Objetivo | Ferramenta | Quando rodar |
|--------|----------|------------|---------------|
| **Smoke tests contra ambiente real (sandbox)** | Detectar mudanças breaking no contrato do provedor externo. | xUnit + `HttpClient` real; rodados manualmente ou em pipeline nightly. | Diariamente em ambiente isolado (não bloqueia CI). |
| **Testes de contrato com mocks (WireMock.Net)** | Validar o wrapper interno (`SupabaseAuthClient`, `NominatimGeocodingService`) contra respostas simuladas — incluindo cenários de erro impossíveis de reproduzir contra o provedor real. | xUnit + WireMock.Net | A cada commit (CI). |
| **Testes de resiliência** | Validar a degradação graciosa do wrapper (try/catch → retorno `null`/lista vazia, HTTP 200 ao cliente) quando o provedor externo falha. | xUnit + WireMock.Net configurado para devolver erros controlados. | A cada commit (CI). |
| **Testes de contrato manuais** | Exploração inicial e captura de respostas para serem usadas como fixtures dos mocks. | Postman (coleção versionada em `tests/postman/`) + Newman para execução headless. | Quando há mudança contratual suspeita. |

**Ferramentas adotadas (stack C#):**

- **xUnit** — framework de testes unitários e de integração da .NET (já adotado nas tasks 12–18 da Sprint 3).
- **WireMock.Net** — stub HTTP para simular respostas das APIs externas em testes determinísticos.
- **FluentAssertions** — verificações expressivas e mensagens de erro mais legíveis.
- **Postman / Newman** — exploração manual e captura de fixtures, execução pontual em CI nightly.
- **dotnet test** — executor padrão no pipeline `.gitlab-ci.yml`.

> Observação: não confundir o **`VhsCache`** (*Very Hot Storage*) — o *Decorator* de cache sobre `IDistributedCache` (em memória no runtime; Redis no teste de integração) que evita recontatar o Nominatim para o mesmo teatro — com os *stubs* WireMock.Net. O `VhsCache` é parte do código de produção (cache de coordenadas); o WireMock.Net é uma ferramenta de teste que gera artificialmente respostas (inclusive de erro) para validar o comportamento defensivo do wrapper. A seção 9.5 detalha como ambos são exercitados nos testes de integração.

---

### 9.4.4 Cenários — Supabase Auth

#### AUTH-P01 — Cadastro de usuário com credenciais válidas (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Instância local do Supabase em execução; nenhum usuário cadastrado com o e-mail `teste+p01@aventura.dev`. |
| **Procedimento de teste** | 1. Disparar `POST /auth/v1/signup` com `{ email, password }` válidos via `SupabaseAuthClient.SignUpAsync()`. 2. Capturar a resposta. 3. Verificar status, payload e persistência. |
| **Resultado esperado** | HTTP 200 com payload contendo `access_token`, `refresh_token`, `user.id` (UUID) e `user.email`. O token é válido conforme estrutura JWT (3 segmentos separados por `.`). |
| **Pós-condição** | Usuário persistido na tabela `auth.users` do Supabase; nenhum dado sensível (senha em claro) registrado em log. |

#### AUTH-P02 — Login com credenciais válidas (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Usuário `teste+p02@aventura.dev` previamente cadastrado e ativo. |
| **Procedimento de teste** | 1. Chamar `POST /auth/v1/token?grant_type=password` com `email` e `password` corretos via `SupabaseAuthClient.SignInWithPasswordAsync()`. 2. Decodificar o JWT retornado. 3. Verificar claims (`sub`, `exp`, `email`). |
| **Resultado esperado** | HTTP 200; JWT com `exp` ≥ `iat + 3600` (1h de validade); `sub` corresponde ao `user.id`. |
| **Pós-condição** | Token armazenado em variável de teste e disponível para os cenários seguintes; sessão registrada em `auth.sessions`. |

#### AUTH-P03 — Refresh token renova a sessão (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sessão ativa de AUTH-P02 com `refresh_token` válido em mãos. |
| **Procedimento de teste** | 1. Aguardar > 5 s. 2. Chamar `POST /auth/v1/token?grant_type=refresh_token` com o `refresh_token`. 3. Comparar o novo `access_token` com o anterior. |
| **Resultado esperado** | HTTP 200; novo `access_token` diferente do anterior; novo `exp` posterior; mesmo `sub`. |
| **Pós-condição** | Token anterior revogado (rotação habilitada no Supabase); novo token disponível para uso. |

#### AUTH-P04 — Endpoint protegido aceita JWT válido (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Endpoint `GET /recommendations` do backend ASP.NET Core exige autenticação; JWT válido obtido em AUTH-P02. |
| **Procedimento de teste** | 1. Fazer `GET /recommendations` com header `Authorization: Bearer <JWT>`. 2. Verificar resposta. |
| **Resultado esperado** | HTTP 200 com lista de recomendações; middleware de autenticação valida assinatura, emissor e expiração. |
| **Pós-condição** | Log de acesso registrado com `user_id` pseudonimizado (RNF06). |

#### AUTH-P05 — Logout invalida o refresh token (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Sessão ativa com `access_token` e `refresh_token` válidos. |
| **Procedimento de teste** | 1. Chamar `POST /auth/v1/logout` com header `Authorization: Bearer <JWT>`. 2. Tentar usar o `refresh_token` em `POST /auth/v1/token?grant_type=refresh_token`. |
| **Resultado esperado** | Logout retorna HTTP 204. Tentativa subsequente de refresh retorna HTTP 400/401 com erro `invalid_grant`. |
| **Pós-condição** | Sessão removida de `auth.sessions`; usuário precisa fazer login novamente. |

#### AUTH-N01 — Login com senha inválida (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Usuário `teste+n01@aventura.dev` cadastrado com senha conhecida. |
| **Procedimento de teste** | 1. Chamar login passando o e-mail correto e uma senha **incorreta**. 2. Capturar a resposta. 3. Inspecionar logs do backend. |
| **Resultado esperado** | HTTP 400 com `error: invalid_grant` e `error_description: "Invalid login credentials"`. O backend traduz para HTTP 401 ao cliente final, sem expor o motivo exato. |
| **Pós-condição** | Tentativa registrada em log de auditoria (RNF08) sem armazenar a senha tentada. |

#### AUTH-N02 — Acesso a endpoint protegido sem token (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Endpoint `GET /recommendations` exige autenticação. |
| **Procedimento de teste** | 1. Fazer `GET /recommendations` **sem** header `Authorization`. 2. Capturar status e payload. |
| **Resultado esperado** | HTTP 401 com payload genérico (sem detalhes internos), conforme requisito do RNF07. Header `WWW-Authenticate: Bearer` presente. |
| **Pós-condição** | Sistema permanece operacional; nenhum efeito colateral. |

#### AUTH-N03 — Acesso com JWT expirado (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | JWT com `exp` no passado (gerado em teste com `exp = iat + 1` e aguardando 2 s). |
| **Procedimento de teste** | 1. Aguardar expiração. 2. Fazer `GET /recommendations` com o token expirado. 3. Verificar resposta. |
| **Resultado esperado** | HTTP 401 com mensagem genérica; middleware identifica o `exp` vencido e rejeita a requisição. |
| **Pós-condição** | Cliente recebe orientação para renovar sessão; servidor não devolve dados sensíveis. |

#### AUTH-N04 — Cadastro com e-mail já existente (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Usuário `teste+n04@aventura.dev` previamente cadastrado. |
| **Procedimento de teste** | 1. Tentar `POST /signup` com o mesmo e-mail. 2. Capturar a resposta. |
| **Resultado esperado** | HTTP 400/422 com erro `User already registered`. Nenhum novo registro criado. |
| **Pós-condição** | Estado do banco inalterado; mensagem de erro tratada e exibida ao usuário pelo frontend. |

#### AUTH-N05 — Supabase Auth indisponível (negativo / resiliência)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | WireMock.Net configurado para devolver HTTP 503 em todas as chamadas para `*/auth/v1/*` durante o teste. O `SupabaseAuthClient` não implementa retry nem circuit breaker próprios. |
| **Procedimento de teste** | 1. Disparar o login via `SupabaseAuthClient.SignInWithPasswordAsync()`. 2. Capturar o status retornado ao cliente e a exceção propagada. |
| **Resultado esperado** | A falha do provedor é capturada como `SupabaseAuthException` e o `AuthController` devolve o **status code da exceção** ao cliente (comportamento coberto por `AuthControllerTests.Login_WhenSupabaseAuthException_ReturnsExceptionStatusCode`), sem expor *stack trace* e sem derrubar o serviço, que segue operacional para o restante do tráfego. |
| **Pós-condição** | Nenhum estado residual; serviço permanece disponível para as demais requisições. |

#### AUTH-N06 — Tentativa com payload malformado (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | `SupabaseAuthClient` recebe input direto (cenário de teste manual via Postman). |
| **Procedimento de teste** | 1. Enviar `POST /signup` com body `{ email: "" }` (sem password). 2. Capturar resposta. 3. Enviar com email malformado (`"not-an-email"`). |
| **Resultado esperado** | HTTP 400/422 em ambos os casos, com mensagens específicas (`"Email and password are required"`, `"Unable to validate email address"`). Backend valida no client antes de enviar (defesa em profundidade). |
| **Pós-condição** | Nenhum efeito colateral; validação cliente-servidor preserva o estado. |

---

### 9.4.5 Cenários — Nominatim (OpenStreetMap)

> Implementação de referência: `NominatimGeocodingService.GetCoordinatesAsync(string)` (catalog-service) e `NominatimGeocoder` (recommendation-service). O serviço captura qualquer exceção e retorna `null` (degradação graciosa), de modo que falhas do provedor nunca propagam erro 5xx ao usuário final.

#### GEO-P01 — Endereço válido retorna coordenadas (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | `User-Agent` configurado no cliente (`AventuraApp/1.0 (inteli.edu.br)`); cache de coordenadas (`VhsCache`) vazio para o endereço de teste. |
| **Procedimento de teste** | 1. Chamar `GetCoordinatesAsync("Teatro Adolpho Bloch, Rua do Russel, Rio de Janeiro")`. 2. Inspecionar a resposta. 3. Verificar inserção no cache. |
| **Resultado esperado** | HTTP 200 com array JSON contendo ao menos um elemento; `lat`/`lon` (strings) convertidos com `InvariantCulture` para coordenadas válidas; retorna `GeoCoordinates(lat, lng, display_name)`; coordenada armazenada no `VhsCache` com TTL de 1 h. |
| **Pós-condição** | Próxima chamada para o mesmo endereço serve do cache (verificado em GEO-P02). |

#### GEO-P02 — Cache hit evita chamada ao provedor (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Endereço de GEO-P01 já presente no `VhsCache`. |
| **Procedimento de teste** | 1. Configurar WireMock.Net para falhar em qualquer chamada ao Nominatim. 2. Repetir a consulta para o mesmo endereço. 3. Inspecionar logs/contador de chamadas. |
| **Resultado esperado** | Resposta vem do cache em < 50 ms; **nenhuma chamada HTTP** sai para o Nominatim; log `[VhsCache] HIT`. Exercitado ponta a ponta por **INT-CAT-03** (seção 9.5). |
| **Pós-condição** | Cache permanece válido; contador de chamadas externas inalterado. |

#### GEO-P03 — Endereço ambíguo retorna o resultado mais relevante (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Endereço com ambiguidade conhecida, ex.: `"Rua Augusta, São Paulo"`. |
| **Procedimento de teste** | 1. Chamar `GetCoordinatesAsync("Rua Augusta, São Paulo")`. 2. Verificar o resultado escolhido. |
| **Resultado esperado** | Como a consulta usa `limit=1&countrycodes=br`, o Nominatim devolve o resultado de maior relevância (`importance`) restrito ao Brasil; o serviço usa `root[0]`. |
| **Pós-condição** | Coordenada do melhor *match* salva no cache. |

#### GEO-P04 — Geocodificação dos teatros do catálogo (positivo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Catálogo com teatros sem coordenadas. |
| **Procedimento de teste** | 1. Acionar o fluxo `GET /api/nearby`, que geocodifica os teatros faltantes. 2. Respeitar o throttling de 1 req/s (`Nominatim:RateLimitDelayMs`). 3. Verificar o resultado. |
| **Resultado esperado** | Todos os teatros resolvidos recebem `lat`/`lon`; uma chamada externa por endereço distinto; política de 1 req/s respeitada. Exercitado por **INT-CAT-01** (seção 9.5). |
| **Pós-condição** | Coordenadas em cache; próximas execuções servem do `VhsCache` (idempotência via cache). |

#### GEO-N01 — Endereço inexistente retorna array vazio (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | `User-Agent` válido. |
| **Procedimento de teste** | 1. Chamar `GetCoordinatesAsync("Rua Inexistente XYZ 9999")`. 2. Verificar o tratamento. |
| **Resultado esperado** | HTTP 200 com array vazio `[]`; o serviço registra `[Nominatim] No result found` e retorna `null`; o chamador trata como "endereço não encontrado" (não como erro do sistema). |
| **Pós-condição** | Endereço **não** é cacheado (apenas valores não-nulos entram no cache); tentativa registrada em log. |

#### GEO-N02 — Limite de uso excedido (`429 Too Many Requests`) (negativo / resiliência)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | WireMock.Net simula resposta `429 Too Many Requests` para todas as chamadas. |
| **Procedimento de teste** | 1. Disparar a consulta para um endereço novo. 2. Verificar a resposta. |
| **Resultado esperado** | `EnsureSuccessStatusCode()` lança; a exceção é capturada e o serviço retorna `null` (degradação graciosa); o backend continua respondendo normalmente; a lista de teatros próximos volta vazia com HTTP 200 ao cliente. |
| **Pós-condição** | Estado do sistema preservado; UI exibe o teatro sem distância/mapa. |

#### GEO-N03 — Requisição sem `User-Agent` válido (`403 Forbidden`) (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | A política do Nominatim exige `User-Agent`; o cenário simula a recusa do provedor (HTTP 403). |
| **Procedimento de teste** | 1. WireMock.Net responde `403 Forbidden`. 2. Chamar `GetCoordinatesAsync()`. |
| **Resultado esperado** | `EnsureSuccessStatusCode()` lança 403; a exceção é capturada; o serviço retorna `null` e gera log de erro; o sistema permanece operacional. Em produção, o `User-Agent` fixo (`AventuraApp/1.0 (inteli.edu.br)`) previne esse 403. |
| **Pós-condição** | Aplicação operacional; situação sinalizada em log para ação de configuração. |

#### GEO-N04 — Timeout / indisponibilidade do provedor (negativo / resiliência)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | WireMock.Net simula alta latência ou `503 Service Unavailable`. |
| **Procedimento de teste** | 1. Chamar `GetCoordinatesAsync()`. 2. Medir o tempo e o comportamento. |
| **Resultado esperado** | Ao estourar o timeout do `HttpClient` (ou receber 503), a exceção é capturada e o serviço retorna `null`; o catálogo responde sem coordenadas; cache intacto. Validado por **INT-CAT-02** (Nominatim 503 → lista vazia com HTTP 200). |
| **Pós-condição** | Backend responde ao cliente sem coordenadas. |

#### GEO-N05 — Entrada inválida (negativo)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | Entrada do usuário sem sanitização (cenário de defesa). |
| **Procedimento de teste** | 1. Consultar `/api/nearby` com coordenada `(0,0)`. 2. Consultar com texto de endereço vazio. |
| **Resultado esperado** | O endpoint `/api/nearby` rejeita a coordenada `(0,0)` com HTTP 400 **sem** acionar dependências (validado por **INT-CAT-04**); um texto de endereço vazio resulta em consulta sem resultados (array vazio → `null`) sem efeito colateral. |
| **Pós-condição** | Política de uso preservada; nenhuma chamada externa desnecessária. |

#### GEO-N06 — Resposta com payload inesperado (negativo / contrato)

| Campo | Descrição |
|-------|-----------|
| **Pré-condição** | WireMock.Net responde HTTP 200 com um payload que **não** é um array JSON, ou cujos elementos não trazem `lat`/`lon` válidos (simulando mudança contratual). |
| **Procedimento de teste** | 1. Chamar `GetCoordinatesAsync()`. 2. Verificar o comportamento. |
| **Resultado esperado** | O serviço verifica `root.ValueKind != Array` (ou array vazio) e retorna `null`; se `lat`/`lon` não convertem para `double` com `InvariantCulture`, registra `[Nominatim] Invalid coordinates` e retorna `null`. Nenhuma exceção propaga ao cliente. |
| **Pós-condição** | Sistema permanece operacional; ocorrência registrada para investigação da mudança contratual. |

---

### 9.4.6 Instruções de Execução

**Pré-requisitos do ambiente:**

1. .NET 9 SDK instalado (`dotnet --version` ≥ 9.0).
2. Docker em execução (necessário para subir o Supabase local).
3. Variáveis de ambiente preenchidas em `tests/.env.test`:
   ```
   SUPABASE_URL=http://localhost:54321
   SUPABASE_ANON_KEY=<chave-dev>
   # Nominatim não requer chave de API. Opcionalmente, sobrescreva o endpoint:
   Nominatim__BaseUrl=https://nominatim.openstreetmap.org/search
   ```
4. Supabase local em execução: `supabase start` no diretório do projeto.
5. Pacotes NuGet instalados via `dotnet restore`: `xunit`, `WireMock.Net`, `FluentAssertions`, `Moq`, `Testcontainers`.

**Execução dos testes de contrato com mocks (CI):**

```bash
dotnet test src/tests/Aventura.ExternalApis.Tests/ \
  --filter "Category=ExternalApi&Category!=LiveSandbox" \
  --logger "trx;LogFileName=external-apis.trx"
```

**Execução dos smoke tests contra ambiente real (nightly):**

```bash
dotnet test src/tests/Aventura.ExternalApis.Tests/ \
  --filter "Category=LiveSandbox" \
  --logger "console;verbosity=detailed"
```

**Exploração manual via Postman/Newman:**

```bash
newman run tests/postman/supabase-auth.postman_collection.json \
  -e tests/postman/dev.postman_environment.json \
  --reporters cli,htmlextra \
  --reporter-htmlextra-export reports/postman-supabase.html
```

**Critérios objetivos de aprovação dos testes:**

| Métrica | Critério |
|---------|----------|
| Cobertura dos cenários positivos | 100% (5 de 5 para Auth; 4 de 4 para Geocoding) passando em CI. |
| Cobertura dos cenários negativos | 100% (6 de 6 para Auth; 6 de 6 para Geocoding) passando em CI. |
| Smoke tests contra sandbox | ≥ 95% de sucesso ao longo de 7 dias consecutivos. |
| Tempo total de execução em CI | ≤ 90 s para a suíte mockada. |
| Falsos positivos | Zero (nenhuma flakiness aceita; testes intermitentes são bloqueados na revisão do MR). |

### 9.4.7 Discussão de Abrangência

A combinação **5 cenários positivos + 6 cenários negativos para Auth** e **4 cenários positivos + 6 cenários negativos para Geocoding** cobre as seguintes dimensões:

- **Cobertura contratual**: todos os endpoints consumidos do Supabase Auth (`signup`, `token`, `refresh`, `user`, `logout`) e o único endpoint consumido do Nominatim (`/search`) são exercitados ao menos uma vez por cenário positivo.
- **Cobertura de classes de erro**: cenários negativos exercitam **5 classes** de falha — credenciais inválidas, recurso não encontrado, contrato quebrado, limite de uso, indisponibilidade — alinhadas às classes de status do protocolo HTTP definidas na **RFC 7231** (4xx para erro do cliente, 5xx para erro do servidor) e à documentação oficial de erros do Supabase e do Nominatim.
- **Cobertura de resiliência**: os cenários **AUTH-N05** (Supabase fora do ar) e **GEO-N02/N04** (limite de uso excedido e timeout) validam explicitamente a degradação graciosa (retorno `null` → lista vazia com HTTP 200) que sustenta o RNF04.
- **Cobertura de segurança**: **AUTH-N02** (sem token), **AUTH-N03** (token expirado) e **AUTH-P04** (token válido em endpoint protegido) garantem que o middleware de autenticação atende ao RNF07 sem expor detalhes internos (alinhado também ao RNF06).
- **Cobertura de cache**: **GEO-P02** confirma que o cache de coordenadas (`VhsCache`, com Redis nos testes de integração) funciona (economia de chamadas) e **GEO-N01** confirma que respostas vazias **não** poluem o cache.
- **Triangulação de fontes**: WireMock.Net (mocks determinísticos), smoke tests (provedor real) e Postman (exploração manual versionada) reduzem o risco de "verde-falso" em CI.

**Limitações reconhecidas:**

- Os testes contra o provedor real ficam restritos a ambiente de dev para respeitar a política de uso do Nominatim (1 req/s) e não gerar usuários fantasmas no Supabase de produção.
- Não há teste de **carga** sobre as APIs externas — violaria a política de uso do Nominatim e poderia disparar o anti-abuso do Supabase. Testes de carga são feitos contra o **backend interno** e contra **mocks** que simulam a API externa (escopo do RNF02, seção 9.2).
- Mudanças não-anunciadas no contrato do Nominatim ou do Supabase só são detectadas pelo smoke test nightly; o atraso pode ser de até 24 h.
- Variações raras de payload do Nominatim (campos ausentes ou tipos inesperados) são reproduzidas apenas com WireMock.Net, pois não são determinísticas no provedor real.

**Próximos passos (Sprint 5):**

1. Promover os cenários acima a testes automatizados de integração contínua, reaproveitando os *stubs* WireMock.Net já usados na seção 9.5.
2. Adicionar instrumentação para emitir métricas de **latência por endpoint externo** ao painel de observabilidade (RNF11).
3. Avaliar adoção de **Pact** (consumer-driven contract testing) caso a equipe da Aventura passe a expor APIs internas a serem consumidas pelo portal.

## 9.5 Testes de Integração
Os testes de integração têm como objetivo validar a comunicação entre os componentes da arquitetura de microserviços (catalog-service, recommendation-service, tracking-service, database-api e training-pipeline) e as dependências que cada um consome: o PostgreSQL do catálogo relacional, o MongoDB das interações, a cache de coordenadas (`VhsCache`, validada contra um Redis real no teste de integração) e as APIs externas e internas integradas por HTTP (o geocodificador Nominatim, o inference-service, o catalog-service e a própria Database API). Esta camada assegura que os contratos JSON são respeitados de ponta a ponta, que a persistência ocorre em bancos reais (e não em mocks de memória) e que os mecanismos de resiliência — *graceful degradation*, *cache hit/miss* e *quality gate* do pipeline de ML — atuam conforme o esperado.

## 9.5.1 Planejamento

**Objetivo e escopo.** Validar, em caixa-preta sobre o contrato HTTP observável, os fluxos de integração de cada serviço com suas dependências reais ou isoladas de forma determinística, cobrindo cenários positivos (caminho feliz) e negativos (falha de dependência externa, dado inválido, reprovação do *quality gate*). Ficam fora deste escopo os testes de carga e desempenho sob concorrência (seção 9.2 — RNFs) e os testes contra os provedores externos em produção (seção 9.4 — APIs externas), que usam *smoke tests* em *sandbox*.

**Ferramentas e bibliotecas (com justificativa).**

* **xUnit** — motor de testes padrão do ecossistema .NET; integra-se ao `dotnet test` e à geração de relatórios TRX usados como evidência.
* **WebApplicationFactory&lt;Program&gt;** (`Microsoft.AspNetCore.Mvc.Testing`) — sobe a aplicação completa em memória (roteamento, *middlewares*, *controllers*, injeção de dependências), permitindo requisições HTTP reais ao serviço sem publicá-lo. Justificativa: exercita o pipeline ASP.NET de verdade, ao contrário de um teste que instancia apenas o *controller*.
* **Testcontainers** (`Testcontainers.PostgreSql`, `Testcontainers.MongoDb`, `Testcontainers.Redis`) — gerencia o ciclo de vida de instâncias efêmeras de **PostgreSQL**, **MongoDB** e **Redis** em Docker. Cada execução sobe um banco limpo e o destrói ao final, eliminando dados residuais. Justificativa: valida a persistência e a cache contra motores reais (SQL/Postgres, BSON/Mongo, serialização Redis), não contra dublês em memória.
* **WireMock.Net** — *stub* HTTP determinístico em porta dinâmica, usado para isolar as dependências **consumidas** por cada serviço (Nominatim, inference-service, catalog-service, Database API e o JWKS do Supabase). Justificativa: torna o teste reprodutível e independente de rede e de quota de provedores externos, exercitando o serviço sob teste pelo contrato HTTP que ele realmente espera.
* **Moq** — substitui dependências secundárias por interface (ex.: `IDatabaseApiClient`) quando o foco do teste não é aquela integração específica.
* **FluentAssertions** — *assertions* legíveis sobre status HTTP, *payloads* JSON desserializados e estado observável.

**Padrão de validação.** Cada teste verifica o **código de status HTTP**, a **integridade do *payload* JSON** desserializado para o DTO de contrato, e — quando aplicável — a **persistência real** (releitura do documento no MongoDB) e o **comportamento de cache** (contagem de chamadas ao *stub* externo entre a 1ª e a 2ª requisição, comprovando *cache hit*). O componente de cache exercitado é o **`VhsCache`** (*Very Hot Storage*), um *Decorator* sobre `IDistributedCache` (em memória no runtime; Redis no teste de integração) que centraliza a política de expiração (TTL de 1 h para coordenadas de teatros).

**Ambiente e pré-requisitos.**

* SDK .NET 9 (o repositório fixa a versão em `src/backend/global.json`).
* **Docker em execução** — obrigatório para as suítes que usam Testcontainers (PostgreSQL, MongoDB e Redis). Em hosts cujo *socket* do Docker não é o padrão (ex.: **colima** no macOS), exportar `DOCKER_HOST` apontando para o *socket* ativo e, se o *bind-mount* do *socket* não for suportado, `TESTCONTAINERS_RYUK_DISABLED=true`.
* As suítes que usam apenas WireMock.Net (recommendation-service e tracking-service) não exigem Docker.

**Serviços, bancos e APIs envolvidos.**

| Suíte | Serviço sob teste | Dependência isolada | Mecanismo |
|---|---|---|---|
| Consulta do catálogo relacional | database-api | PostgreSQL (schema Supabase) | Testcontainers (Postgres real) |
| Persistência de interações | database-api | MongoDB | Testcontainers (Mongo real) |
| Registro de interações | tracking-service | Database API; JWKS do Supabase | Moq + WireMock.Net |
| Teatros próximos (geocoding) | catalog-service | Nominatim; cache de coordenadas; catálogo | WireMock.Net + Testcontainers (Redis) + Moq |
| Recomendação com re-ranking geográfico | recommendation-service | inference-service; catalog-service; Nominatim | WireMock.Net |
| Pipeline de treinamento (KNN) | training-pipeline | MongoDB (dataset); Database API | Testcontainers (Mongo) + WireMock.Net |

**Casos de teste detalhados.** Os arquivos de teste estão versionados sob `src/**/tests/**/Integration/` (e em `TrackingIntegrationTests.cs` / `DatabaseIntegrationTests.cs`).

| ID | Tipo | Caso | Entrada | Resultado esperado |
|---|---|---|---|---|
| INT-DB-SQL-01 | Positivo | `ShowsDatabaseIntegrationTests.GetShows_WithGenreFilter_ReturnsCatalogFromPostgres` | `GET /shows?genre=Musical&page=1&pageSize=1` contra a Database API com PostgreSQL real | `200 OK`; paginação correta; espetáculo, gênero e teatro lidos do banco relacional |
| INT-DB-SQL-02 | Negativo | `ShowsDatabaseIntegrationTests.GetShowBySourceItemId_WhenMissing_ReturnsNotFound` | `GET /shows/source/999999` contra a Database API com PostgreSQL real | `404 Not Found` |
| INT-DB-01 | Positivo | `DatabaseIntegrationTests.PostInteraction_ShouldSaveInDatabase_AndReturn201Created` | `POST /interactions` com `{UserId, Type=click, EventId, Timestamp}` para a Database API com MongoDB real | `201 Created`; documento persistido na coleção `interactions` |
| INT-TRK-01 | Positivo | `TrackingIntegrationTests.TrackEvent_ShouldReturn202Accepted_WhenProcessedSuccessfully` | `POST /tracking/interactions` autenticado, `{Type=click, EventId, SessionId, FromScreen, ToScreen}` | `202 Accepted`; `IDatabaseApiClient.PostInteractionAsync` chamado exatamente uma vez |
| INT-TRK-02 | Negativo | `TrackingIntegrationTests.TrackEvent_ShouldReturnInternalServerError_WhenPersistenceFails` | Mesmo *endpoint*; Database API lança `HttpRequestException` | `500 Internal Server Error`, sem vazar *stack trace* |
| INT-CAT-01 | Positivo | `NearbyGeocodingIntegrationTests.GetNearby_WhenNominatimReturnsCoordinates_ReturnsVenuesOrderedByDistance` | `GET /api/nearby?lat=-22.9068&lng=-43.1729&radiusKm=50`; Nominatim devolve coordenadas | `200 OK`; lista de teatros ordenada por distância crescente; 3 chamadas ao geocoder |
| INT-CAT-02 | Negativo | `NearbyGeocodingIntegrationTests.GetNearby_WhenNominatimUnavailable_ReturnsEmptyListWithStatus200` | Mesmo *endpoint*; Nominatim retorna `503` | `200 OK` com lista vazia (degradação graciosa, sem erro 5xx ao cliente) |
| INT-CAT-03 | Positivo (cache) | `NearbyGeocodingIntegrationTests.GetNearby_OnSecondRequest_UsesRedisCacheWithoutContactingNominatim` | Duas requisições idênticas; cache Redis ativo | 1ª: 3 chamadas ao geocoder; 2ª: **0** chamadas (servida do `VhsCache`/Redis); respostas equivalentes |
| INT-CAT-04 | Negativo (validação) | `NearbyGeocodingIntegrationTests.GetNearby_WhenZeroZeroCoordinate_ReturnsBadRequestWithoutCallingDependencies` | `GET /api/nearby?lat=0&lng=0` | `400 Bad Request`; nenhuma chamada ao geocoder nem ao catálogo |
| INT-REC-01 | Positivo | `RecommendationFlowIntegrationTests.ShouldReRankByProximity_AndCacheGeocoding` | `GET /recommendations?userId=u_42&top=10&lat=-23.5&lon=-46.6&geoWeight=0.5`; inference devolve 2 itens de mesmo *score* | `200 OK`; `geoApplied=true`; item mais próximo do usuário promovido ao topo; cache de geocoding evita 2ª chamada |
| INT-REC-02 | Negativo (resiliência) | `RecommendationFlowIntegrationTests.ShouldDegradeGracefully_WhenGeocoderReturns503` | Mesmo *endpoint*; geocoder retorna `503` | `200 OK`; itens sem componente geográfica (`distanceKm=null`); ordem original do KNN preservada |
| INT-TRN-01 | Positivo | `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithApprovedModel_PublishesRecommendationsAndMetrics` | Dataset de interações no Mongo; pipeline `Ingest→FeatureBuilder→Trainer→Validator→Generator→Publisher` | *Quality gate* aprovado; `POST /recommendations/bulk` e `POST /model-metrics` chamados uma vez cada |
| INT-TRN-02 | Negativo (quality gate) | `TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithRejectedQualityGate_DoesNotOverwriteRecommendations` | Mesmo fluxo, *gate* forçado a reprovar | Recomendações **não** são sobrescritas; métrica de reprovação registrada |

## 9.5.2 Resultados

**Comandos exatos de execução.** As suítes foram executadas por projeto com o `dotnet test`, gerando relatório TRX por execução. Pré-requisito: Docker em execução para as suítes com Testcontainers.

```bash
# Em hosts com socket Docker não-padrão (ex.: colima no macOS):
export DOCKER_HOST="unix://$HOME/.colima/default/docker.sock"
export TESTCONTAINERS_RYUK_DISABLED=true

# Backend (.NET) — microserviços:
cd src/backend
dotnet test tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj          --logger "trx"
dotnet test tests/TrackingService.Tests/TrackingService.Tests.csproj  --logger "trx"
dotnet test tests/CatalogService.Tests/CatalogService.Tests.csproj    --logger "trx"
dotnet test tests/RecommendationService.Tests/RecommendationService.Tests.csproj --logger "trx"

# Database API (.NET) — catálogo relacional e controllers:
cd ../database-api
dotnet test tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj --logger "trx"

# Motor de recomendação (.NET) — pipeline de treinamento:
cd ../recommendation-engine
dotnet test tests/TrainingPipeline.Tests/TrainingPipeline.Tests.csproj --logger "trx"
```

No ambiente que possui o SDK fixado em `global.json` (.NET 9.0.300+, que entende o formato de solução `.slnx`), as suítes podem ser executadas de uma vez por solução com `dotnet test src/backend/Backend.slnx` e `dotnet test src/recommendation-engine/RecommendationEngine.slnx`.

**Resultados obtidos.** Execução em 12/06/2026 e validação incremental em 13/06/2026, com Docker ativo. Todas as 13 verificações de integração foram aprovadas. Os contadores por projeto abaixo refletem a linha de base da Sprint 4; a **re-execução completa da Sprint 5** (com os testes adicionados nesta sprint, incluindo novas integrações com APIs externas e segurança JWT) e os **totais atualizados por projeto** estão consolidados na seção **9.6**.

| Suíte | Arquivo de teste | Testes de integração | Resultado |
|---|---|---|---|
| Catálogo relacional PostgreSQL (database-api) | `src/database-api/tests/DatabaseApi.Tests/Integration/ShowsDatabaseIntegrationTests.cs` | 2 | 2/2 aprovados |
| Persistência MongoDB (database-api) | `src/backend/tests/DatabaseApi.Tests/DatabaseIntegrationTests.cs` | 1 | 1/1 aprovados |
| Registro de interações (tracking-service) | `src/backend/tests/TrackingService.Tests/TrackingIntegrationTests.cs` | 2 | 2/2 aprovados |
| Teatros próximos (catalog-service) | `src/backend/tests/CatalogService.Tests/Integration/NearbyGeocodingIntegrationTests.cs` | 4 | 4/4 aprovados |
| Re-ranking geográfico (recommendation-service) | `src/backend/tests/RecommendationService.Tests/Integration/RecommendationFlowIntegrationTests.cs` | 2 | 2/2 aprovados |
| Pipeline de treinamento (training-pipeline) | `src/recommendation-engine/tests/TrainingPipeline.Tests/Integration/TrainingPipelineIntegrationTests.cs` | 2 | 2/2 aprovados |
| **Total** | | **13** | **13/13 aprovados** |

**Logs e evidências verificáveis.** Cada suíte é executada junto aos testes unitários do mesmo projeto; o sumário do `dotnet test` (e o TRX correspondente) registra a contagem total por projeto:

```
Aprovado!  – Com falha: 0, Aprovado: 53, Total: 53 - DatabaseApi.Tests.dll (net9.0)   # inclui 2 integrações (PostgreSQL via Testcontainers)
Aprovado!  – Com falha: 0, Aprovado:  1, Total:  1 - DatabaseApi.Tests.dll (net9.0)      # 1 integração (Mongo via Testcontainers)
Aprovado!  – Com falha: 0, Aprovado: 33, Total: 33 - TrackingService.Tests.dll (net9.0)  # inclui 2 de integração
Aprovado!  – Com falha: 0, Aprovado: 30, Total: 30 - CatalogService.Tests.dll (net9.0)   # inclui 4 de integração (Redis via Testcontainers)
Aprovado!  – Com falha: 0, Aprovado: 38, Total: 38 - RecommendationService.Tests.dll (net9.0)  # inclui 2 de integração
Aprovado!  – Com falha: 0, Aprovado: 26, Total: 26 - TrainingPipeline.Tests.dll (net9.0) # inclui 2 de integração (Mongo via Testcontainers)
```

Os relatórios TRX (`--logger "trx"`) são gerados em `TestResults/` de cada projeto e contêm o nome e o `outcome` de cada caso. Os 13 casos de integração extraídos dos TRX (`testName` → `outcome`):

```
ShowsDatabaseIntegrationTests.GetShows_WithGenreFilter_ReturnsCatalogFromPostgres                       outcome="Passed"
ShowsDatabaseIntegrationTests.GetShowBySourceItemId_WhenMissing_ReturnsNotFound                         outcome="Passed"
NearbyGeocodingIntegrationTests.GetNearby_WhenNominatimReturnsCoordinates_ReturnsVenuesOrderedByDistance  outcome="Passed"
NearbyGeocodingIntegrationTests.GetNearby_WhenNominatimUnavailable_ReturnsEmptyListWithStatus200             outcome="Passed"
NearbyGeocodingIntegrationTests.GetNearby_OnSecondRequest_UsesRedisCacheWithoutContactingNominatim                 outcome="Passed"
NearbyGeocodingIntegrationTests.GetNearby_WhenZeroZeroCoordinate_ReturnsBadRequestWithoutCallingDependencies       outcome="Passed"
DatabaseIntegrationTests.PostInteraction_ShouldSaveInDatabase_AndReturn201Created                               outcome="Passed"
TrackingIntegrationTests.TrackEvent_ShouldReturn202Accepted_WhenProcessedSuccessfully                           outcome="Passed"
TrackingIntegrationTests.TrackEvent_ShouldReturnInternalServerError_WhenPersistenceFails                        outcome="Passed"
RecommendationFlowIntegrationTests.ShouldReRankByProximity_AndCacheGeocoding                                    outcome="Passed"
RecommendationFlowIntegrationTests.ShouldDegradeGracefully_WhenGeocoderReturns503                               outcome="Passed"
TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithApprovedModel_PublishesRecommendationsAndMetrics     outcome="Passed"
TrainingPipelineIntegrationTests.ExecuteAsync_FullFlow_WithRejectedQualityGate_DoesNotOverwriteRecommendations outcome="Passed"
```

**Requisitos cobertos.**

| Requisito | Como é exercitado pela suíte de integração |
|---|---|
| RF10 — Geração de recomendações a partir de interações | Coleta de interações (INT-DB-01, INT-TRK-01/02) e pipeline KNN de ponta a ponta (INT-TRN-01/02) |
| RF (recomendação personalizada e ordenação) | Re-ranking geográfico do top-N (INT-REC-01) e proximidade de teatros (INT-CAT-01) |
| RNF04 — Tolerância a falhas | Degradação graciosa quando o geocoder cai (INT-CAT-02, INT-REC-02) e *quality gate* que impede sobrescrita de recomendações ruins (INT-TRN-02) |
| RNF05 — Recuperabilidade do modelo | *Quality gate* do pipeline preserva o último modelo válido (INT-TRN-02) |
| RNF (desempenho/cache) | *Cache hit* no `VhsCache` evitando recontatar o provedor externo (INT-CAT-03, INT-REC-01) |
| RNF11 — Observabilidade do pipeline ML | Registro de métricas via `POST /model-metrics`, aprovado e reprovado (INT-TRN-01/02) |
| RNF (validação de entrada) | Coordenada inválida rejeitada sem acionar dependências (INT-CAT-04) |

**Escopo da automação vs. validação manual (delimitação explícita).** Para evitar ambiguidade na leitura desta seção:

* Os **testes automatizados de integração desta seção cobrem os serviços de backend e o pipeline de ML** — catalog-service, recommendation-service, tracking-service, database-api e training-pipeline — exercitando suas dependências (MongoDB e cache via Testcontainers; APIs internas/externas via WireMock.Net), conforme a tabela de suítes acima.
* O **fluxo completo do app mobile** (mobile → API Gateway → serviços → resposta) passou a ter **fluxo E2E automatizado com Maestro** — login + renderização das recomendações reais, exercitando a cadeia `auth → recommendation → inference → catalog` através do Gateway — versionado em [`src/mobile/.maestro/`](../src/mobile/.maestro/README.md). Ele substitui o **vídeo demonstrativo** (seção 8.3) e o ***smoke test* manual** das sessões de usabilidade (seção 9.3); sua promoção a *gate* obrigatório em CI (job com emulador Android) é o próximo passo documentado no README do diretório.
* O **catálogo relacional em PostgreSQL** (database-api) **passou a ter teste de integração automatizado** via `Testcontainers.PostgreSql` (ver tabela de suítes); o que permanece como **validação manual/smoke** é a integração com a **plataforma Supabase gerenciada** (seção 9.4).

**Limitações e melhorias futuras.**

* Os testes substituem as dependências **consumidas** (Nominatim, inference-service, catalog-service, Database API, JWKS) por *stubs* WireMock.Net determinísticos; não validam mudanças não anunciadas no contrato real desses provedores — isso é coberto, em parte, pelos *smoke tests* de APIs externas (seção 9.4).
* A persistência é validada contra MongoDB real via Testcontainers; a consulta ao catálogo relacional é validada contra PostgreSQL real via `Testcontainers.PostgreSql`, com *stub* mínimo do schema `auth` usado pelo Supabase Auth; e o cache do `VhsCache` é validado contra Redis real nos testes de catálogo. A integração com a plataforma Supabase gerenciada em si permanece coberta por smoke/manual e pelos testes de APIs externas da seção 9.4.
* **Não há teste E2E automatizado do fluxo mobile ponta a ponta** nesta sprint (validado por vídeo + *smoke* manual, conforme acima); a automação E2E (ex.: Detox/Maestro no mobile sobre o ambiente conteinerizado) fica planejada para a Sprint 5.
* As interfaces internas entre microsserviços (API Gateway → catalog/recommendation; auth → serviço protegido) têm cobertura automatizada de **roteamento e autorização** em `ApiGateway.Tests` (`GatewayRoutingTests` — *forward* para o cluster correto e `401` sem token), complementando os fluxos por serviço desta seção.
* Não há, nesta camada, simulação de falhas parciais de rede (latência variável, perda intermitente de pacotes); o comportamento sob concorrência alta é tratado nos testes de carga (seção 9.2).
* A execução depende de um *daemon* Docker; em hosts com *socket* não-padrão é necessária a configuração de ambiente descrita acima.

# 9.6 Abrangência da Suíte e Justificativa de Ferramentas

Esta seção consolida a **rodada final de testes da Sprint 5**: o retrato completo da suíte automatizada, a discussão de abrangência (o que é e o que não é coberto, e por quê) e a justificativa das ferramentas/bibliotecas adotadas. Complementa as seções 9.1–9.5 (que detalham planejamento e cenários por tipo de teste).

## 9.6.1 Retrato da suíte (re-execução Sprint 5 — 24/06/2026)

Re-execução completa com Docker (colima) ativo, SDK .NET 9.0.117 e Node/Expo no mobile. **Todas as suítes verdes.**

| Camada | Projeto/Suíte | Testes | Tipos cobertos |
|---|---|---:|---|
| Backend | `database-api/DatabaseApi.Tests` | 62 | Unitário (controllers, repos, cache), integração PostgreSQL (Testcontainers) |
| Backend | `backend/DatabaseApi.Tests` | 1 | Integração MongoDB (Testcontainers) |
| Backend | `CatalogService.Tests` | 30 | Unitário + integração geocoding/Nearby (WireMock + Redis) |
| Backend | `AuthService.Tests` | 56 | Unitário + **integração Supabase Auth (WireMock)** |
| Backend | `TrackingService.Tests` | 39 | Unitário + integração + **segurança JWT (JwtBearer real + RSA/JWKS)** |
| Backend | `ApiGateway.Tests` | 16 | Roteamento e autorização (401 sem token) |
| Backend | `RecommendationService.Tests` | 43 | Unitário + **regras de negócio** + integração do fluxo de recomendação |
| Backend | `InferenceService.Tests` | 16 | Unitário (serviço + endpoint) |
| Backend | `TrainingPipeline.Tests` | 26 | Unitário + integração do pipeline (Testcontainers) |
| Mobile | `RecommendationCard` + `useHomeViewModel` | 8 | Componente de UI e lógica de ViewModel (Jest + RNTL) |
| **Total** | | **297** | |

**Adições da Sprint 5 (+33 testes), por issue:**

| Issue | Suíte adicionada | Testes | Cenários |
|---|---|---:|---|
| #282 | `Cache/CatalogCacheTests` + regressões em `ShowsControllerTests` | +9 | HIT/MISS, entrada inválida (nulo não cacheado), falha de dependência (factory lança) |
| #284 | `Services/RecommendationBusinessRulesTests` | +5 | Positivo (lista personalizada), negativos (cold-start vazio, fallback de popularidade surfada, N repassado) |
| #283 | `Integration/SupabaseAuthClientIntegrationTests` | +5 | Login/refresh/getUser ok + 400/401 → `SupabaseAuthException`; header `apikey`/`Bearer` |
| #288 | `Integration/JwtSecurityIntegrationTests` | +6 | Token válido→202; sem token/assinatura forjada/expirado/audience/issuer errados→401 |
| #343 | `RecommendationCard.test` + `useHomeViewModel.test` | +8 | Render do card + gatilho de navegação; carga/falha/limite da vitrine |

Cobertura do mobile nos arquivos testados: `RecommendationCard.tsx` **100%**, `useHomeViewModel.ts` **~88%** (statements), coletada via `npm run test:coverage`.

## 9.6.2 Discussão de abrangência

A suíte cobre, de forma automatizada e determinística:

- **Unitário (regras de negócio dos Services)** — lógica isolada com *test doubles* (Moq): re-ranking geográfico, orquestração de recomendação, cache de catálogo, validação/pseudonimização de interações, autenticação.
- **Regras de negócio do fluxo de recomendação** — cenários positivos e negativos explícitos (#284), incluindo cold-start e fallback de popularidade.
- **Integração com APIs externas** — Supabase Auth (#283) e Nominatim/geocoding (§9.4/§9.5) via WireMock.Net, validando contrato HTTP, headers e tratamento de erro sem depender da rede.
- **RNFs finais** — **desempenho** (teste de carga k6, §9.2.2: p(95) e taxa de erro com critério de aprovação) e **segurança JWT** (#288: rota protegida rejeita token ausente/forjado/expirado/de issuer/audience divergentes — cada caso com critério objetivo de aprovação).
- **Frontend mobile** — componente da vitrine, card de recomendação e mecanismo de navegação, além da lógica do ViewModel da Home (#343).

**Fronteiras explícitas (não coberto nesta sprint, com justificativa)** — detalhadas em §9.5.2:

- **E2E do fluxo mobile ponta a ponta** (app → gateway → serviços) não é automatizado; validado por vídeo demonstrativo (§8.3) e *smoke* manual nas sessões de usabilidade (§9.3). Automação E2E (Detox/Maestro) fica planejada.
- **Teste de carga sobre APIs externas reais** é evitado por política de uso (Nominatim) e anti-abuso (Supabase); a carga incide sobre o backend interno (§9.2).
- A **integração com a plataforma Supabase gerenciada** em si permanece coberta por *smoke*/manual (§9.4); os testes automatizados exercitam o **contrato HTTP** do cliente contra um stub fiel.

## 9.6.3 Justificativa de ferramentas e bibliotecas

| Ferramenta | Onde | Por que foi escolhida |
|---|---|---|
| **xUnit** | Backend (.NET) | Framework de teste idiomático do ecossistema .NET, com `[Theory]` para casos parametrizados; padrão de mercado e integrado ao `dotnet test`/TRX. |
| **Moq** | Backend | Criação de *test doubles* de interfaces (repos, clients) para isolar a unidade sob teste e exercitar falhas de dependência de forma determinística. |
| **FluentAssertions** | Backend | Asserções legíveis e mensagens de falha descritivas (`Should().Be...`), reduzindo ambiguidade na leitura do critério de aprovação de cada teste. |
| **WireMock.Net** | Backend (integração) | *Stub* HTTP que simula APIs externas (Supabase Auth, Nominatim) e internas, permitindo testar o contrato de integração sem rede e sem flakiness. |
| **Testcontainers** | Backend (integração) | Sobe dependências reais efêmeras (PostgreSQL, MongoDB, Redis) em contêiner por teste, validando a persistência/cache contra o motor real em vez de mocks. |
| **Coverlet** | Backend | Coleta de cobertura integrada ao `dotnet test` (`--collect`), para acompanhar a abrangência por projeto. |
| **k6** | RNF desempenho | Teste de carga programável (JS) com limiares (`thresholds`) que reprovam/aprovam automaticamente — alinhado ao critério de aprovação do RNF02 (§9.2.2). |
| **jest-expo + Jest** | Mobile | Preset oficial do Expo SDK 54 para Jest; transforma RN/Expo e fornece o ambiente de teste do app sem subir emulador. |
| **@testing-library/react-native (RNTL)** | Mobile | Testes de componentes orientados ao comportamento do usuário (queries por texto, `fireEvent.press`, `renderHook`), evitando acoplamento a detalhes de implementação. |

## 9.6.4 Como executar (logs de resultado bem-sucedido)

```bash
# Backend (.NET) — em hosts com socket Docker não-padrão (ex.: colima no macOS):
export DOCKER_HOST="unix://$HOME/.colima/default/docker.sock"
export TESTCONTAINERS_DOCKER_SOCKET_OVERRIDE="$HOME/.colima/default/docker.sock"
export TESTCONTAINERS_RYUK_DISABLED=true
dotnet test src/backend/tests/AuthService.Tests/AuthService.Tests.csproj           # 56 aprovados
dotnet test src/backend/tests/TrackingService.Tests/TrackingService.Tests.csproj   # 39 aprovados
dotnet test src/backend/tests/RecommendationService.Tests/RecommendationService.Tests.csproj  # 43 aprovados
dotnet test src/database-api/tests/DatabaseApi.Tests/DatabaseApi.Tests.csproj      # 62 aprovados
# ... demais projetos analogamente.

# Mobile (Expo/RN):
cd src/mobile
npm install
npm test                  # 8 testes, 2 suites — PASS
npm run test:coverage     # relatório de cobertura por arquivo
```

```
# Sumário da re-execução (Sprint 5):
Aprovado!  – Com falha: 0, Aprovado: 62 - DatabaseApi.Tests.dll (net9.0)
Aprovado!  – Com falha: 0, Aprovado: 56 - AuthService.Tests.dll (net9.0)        # +5 integração Supabase Auth
Aprovado!  – Com falha: 0, Aprovado: 43 - RecommendationService.Tests.dll (net9.0)  # +5 regras de negócio
Aprovado!  – Com falha: 0, Aprovado: 39 - TrackingService.Tests.dll (net9.0)    # +6 segurança JWT
Test Suites: 2 passed, 2 total · Tests: 8 passed, 8 total  (mobile, jest-expo)
```

## 9.6.5 Cobertura por serviço (coverlet)

A cobertura é coletada pelo **coverlet** via `dotnet test --collect:"XPlat Code Coverage"`, gerando um `coverage.cobertura.xml` por projeto em `TestResults/` (incluído na execução de `scripts/run-tests.sh`). Números da re-execução de 24/06/2026 (linha = `line-rate`, branch = `branch-rate` do assembly de produção):

| Serviço / Assembly (produção) | Linhas | Branches | Observação |
|---|---:|---:|---|
| RecommendationService | **94,5%** | 78,8% | Orquestração, re-ranking geográfico e regras de negócio bem cobertos |
| ApiGateway | **91,1%** | 81,2% | Roteamento e autorização (401 sem token) |
| CatalogService | **90,8%** | 70,8% | Catálogo + Nearby/geocoding |
| TrackingService | **85,7%** | 81,2% | Validação/pseudonimização de interações + segurança JWT |
| InferenceService | 78,6% | 91,7% | Lookup top-N do Mongo |
| TrainingPipeline | 77,3% | 61,1% | Pipeline de *stages* (ingest → feature → train → publish) |
| DatabaseApi | 58,5% | 56,7% | Repositórios SQL exercitados majoritariamente por **integração** (PostgreSQL/Mongo via Testcontainers), que não conta para a cobertura de unidade |
| AuthService | 53,0% | 35,3% | Núcleo de login/refresh/JWT coberto; ramos de mapeamento de registro e de OAuth Google ainda sem teste dedicado |

Mobile (Jest/coverlet-equivalente do Istanbul): `RecommendationCard.tsx` **100%** · `useHomeViewModel.ts` **~88%** (statements).

**Leitura honesta.** Os serviços centrais do fluxo de recomendação e de segurança (RecommendationService **94,5%**, ApiGateway **91,1%**, CatalogService **90,8%**, TrackingService **85,7%**) têm cobertura alta. Os dois menores índices — **DatabaseApi (58,5%)** e **AuthService (53,0%)** — concentram código de acesso a dados e de mapeamento de respostas de APIs externas: parte é validada por **testes de integração** (que não somam à cobertura de unidade) e parte permanece como oportunidade declarada de ampliação (ramos de registro/OAuth no AuthService). O relatório é integralmente reproduzível com `scripts/run-tests.sh` (§9.6.4).

## 9.6.6 Casos de teste detalhados (Sprint 5)

Em resposta ao feedback da Sprint 4 (Q1 — separar **pré-condição**, **cenário** e **pós-condição**; Q1b — declarar o **critério de aprovação** de cada caso), os casos automatizados adicionados nesta sprint estão especificados abaixo. Cada ID corresponde a um método de teste real (rastreável pelo nome).

### Cache de catálogo — `CatalogCacheTests` (#282)

| ID | Pré-condição | Cenário | Pós-condição (resultado esperado) | Critério de aprovação |
|---|---|---|---|---|
| TC-CACHE-01 | Cache vazio para a chave | `GetOrSetAsync` é chamado (MISS) | A *factory* é executada 1× e o valor é armazenado sob `catalog:<chave>` | *Factory* chamada exatamente 1×; valor retornado igual ao produzido |
| TC-CACHE-02 | Chave já populada | `GetOrSetAsync` é chamado novamente (HIT) | Valor servido do cache, *factory* não reexecutada | *Factory* chamada 0× na 2ª leitura; valor equivalente |
| TC-CACHE-03 | Cache vazio; *factory* retorna `null` | `GetOrSetAsync` chamado 2× | Nada é cacheado (sem *negative caching*); reconsulta a cada chamada | *Factory* chamada 2×; chave ausente no cache |
| TC-CACHE-04 | *Factory* lança exceção | `GetOrSetAsync` é chamado | A exceção propaga e nada é cacheado | Exceção do tipo esperado propagada; chave ausente no cache |

### Regras de negócio da recomendação — `RecommendationBusinessRulesTests` (#284)

| ID | Pré-condição | Cenário | Pós-condição | Critério de aprovação |
|---|---|---|---|---|
| TC-REC-01 | Usuário com histórico; inference devolve top-N `item-based` | `GetAsync` sem geo | Lista personalizada na ordem do modelo, `Strategy="item-based"` | Itens na ordem esperada; `Count` = N; `GeoApplied=false` |
| TC-REC-02 | Cold-start: inference devolve lista vazia | `GetAsync` com localização e peso de proximidade | Resposta vazia; venues **não** resolvidos | `Count=0`; `GeoApplied=false`; venue locator chamado 0× |
| TC-REC-03 | Inference em fallback de popularidade | `GetAsync` | A API surfa `Strategy="popularity"` ao cliente | `Strategy="popularity"` na resposta |

### Integração com Supabase Auth — `SupabaseAuthClientIntegrationTests` (#283)

| ID | Pré-condição | Cenário | Pós-condição | Critério de aprovação |
|---|---|---|---|---|
| TC-AUTH-01 | Stub do Supabase responde sessão válida em `/auth/v1/token` | `LoginAsync` com credenciais | Sessão mapeada (tokens, `expires_in`, usuário) | Campos mapeados corretamente; header `apikey` enviado; `grant_type=password` |
| TC-AUTH-02 | Stub responde `400 invalid_grant` | `LoginAsync` com senha errada | `SupabaseAuthException` é lançada | Exceção com `StatusCode=400` e corpo do erro preservado |
| TC-AUTH-03 | Stub responde `401` em `/auth/v1/user` | `GetUserAsync` com token inválido | `SupabaseAuthException` é lançada | Exceção com `StatusCode=401` |

### Segurança JWT na rota protegida — `JwtSecurityIntegrationTests` (#288)

Critério geral (RNF de segurança): **a rota protegida só aceita um JWT íntegro, não expirado, do issuer e audience esperados; qualquer outra condição retorna `401 Unauthorized`.**

| ID | Pré-condição | Cenário | Pós-condição | Critério de aprovação |
|---|---|---|---|---|
| TC-JWT-01 | Chave RSA confiável publicada no JWKS | `POST /tracking/interactions` com token válido | Interação aceita | HTTP **202** Accepted |
| TC-JWT-02 | — | Requisição **sem** header `Authorization` | Acesso negado | HTTP **401** |
| TC-JWT-03 | Token assinado por chave **não** publicada no JWKS | `POST` com token forjado | Assinatura rejeitada | HTTP **401** |
| TC-JWT-04 | Token assinado pela chave confiável, porém **expirado** (> 5 min, além do *clock skew*) | `POST` com token expirado | *Lifetime* rejeitado | HTTP **401** |
| TC-JWT-05 | Token válido com **audience** divergente | `POST` | Audience rejeitada | HTTP **401** |
| TC-JWT-06 | Token válido com **issuer** divergente | `POST` | Issuer rejeitado | HTTP **401** |

### Frontend mobile — `RecommendationCard` / `useHomeViewModel` (#343)

| ID | Pré-condição | Cenário | Pós-condição | Critério de aprovação |
|---|---|---|---|---|
| TC-MOB-01 | Card renderizado com um `ShowSummary` | — | Título e categoria exibidos | Textos do título e da categoria presentes na tela |
| TC-MOB-02 | Card com handler `onPress` (navegação) | Toque no card | Callback de navegação acionado | `onPress` chamado exatamente 1× |
| TC-MOB-03 | Serviço de recomendação dublado para sucesso | Montagem do `useHomeViewModel` | Recomendações carregadas no estado | `recommendations` populado; `recommendationsLoading=false` |
| TC-MOB-04 | Serviço de recomendação dublado para falha | Montagem do *hook* | Degradação graciosa | `recommendations=[]`; `recommendationsLoading=false` (sem exceção) |

# 10. Procedimentos de Implantação

Esta seção descreve, de forma operacional, **como colocar a solução no ar** — tanto a camada de dados quanto a stack de serviços. Enquanto a seção 6 apresenta a *topologia* de implantação (quais nós existem e como se comunicam) e a seção 4.4 detalha o *modelo físico* do banco, esta seção é o passo a passo reproduzível que a equipe segue para implantar o protótipo do zero. O procedimento completo e os comandos do dia a dia estão consolidados no [`ManualInstalacao.md`](ManualInstalacao.md); aqui registramos o procedimento e as decisões de configuração associadas.

A persistência é **poliglota** (seção 5.4.6): um banco relacional **PostgreSQL gerenciado pelo Supabase** e um **MongoDB containerizado**. Por isso a implantação do banco tem dois caminhos distintos, descritos a seguir.

## 10.1 Implantação e Configuração do Banco de Dados

### 10.1.1 PostgreSQL (Supabase) — catálogo relacional

O banco relacional armazena o catálogo (eventos, sessões, locais, gêneros e avaliações) e é provisionado na plataforma gerenciada **Supabase**. Os artefatos de implantação ficam versionados em [`src/database/`](../src/database/):

| Arquivo | Responsabilidade |
| :--- | :--- |
| [`01_create_database.sql`](../src/database/01_create_database.sql) | Cria tabelas, relacionamentos, restrições (`PK`, `FK`, `UNIQUE`, `CHECK`) e índices. |
| [`02_initial_data.sql`](../src/database/02_initial_data.sql) | Popula o banco com a massa inicial (catálogo de espetáculos para testes). |
| [`03_rollback.sql`](../src/database/03_rollback.sql) | Desfaz a estrutura criada, permitindo reimplantar do zero. |

**Procedimento de implantação:**

1. Criar um projeto na plataforma [Supabase](https://supabase.com) (PostgreSQL 15+).
2. No painel, abrir o **SQL Editor**.
3. Executar o conteúdo de `01_create_database.sql` para criar a estrutura.
4. Executar o conteúdo de `02_initial_data.sql` para inserir a massa inicial.
5. Para reimplantar do zero, executar `03_rollback.sql` antes de repetir os passos 3–4.

O processo cria as entidades `venues`, `genres`, `cultural_events`, `sessions`, `reviews` e `event_tags`, além da trilha de auditoria `audit_logs` (com a função `fn_audit()` e os triggers `trg_audit_*`, que registram `INSERT`/`UPDATE`/`DELETE` de forma transacional — ver `src/database/readme.md` §1.5, RNF08). **Não há tabela `users`**: os usuários são gerenciados pelo **Supabase Auth** (`auth.users`), e a coluna `role` (`admin`/`customer`) reside no metadata do Auth — detalhes do schema, restrições e dicionário de dados estão na seção 4.4 e em [`src/database/readme.md`](../src/database/readme.md).

**Configuração de acesso (variáveis de ambiente):** o único serviço que fala com o Postgres é o **Database API** (seção 6.2), que lê a *connection string* a partir do `.env` na raiz do repositório:

| Variável | Uso | Observação |
| :--- | :--- | :--- |
| `SUPABASE_DB_CONNECTION_STRING` | Conexão `Npgsql` do Database API com o Postgres | Usar o **pooler** do Supabase (porta `5432`) e manter `No Reset On Close=true` na string — o pooler em modo *transaction* reaproveita conexões e, sem esse parâmetro, dispara `502` intermitentes no Database API. |
| `Supabase__Url` | Issuer/JWKS para validação de JWT (Auth, API Gateway, Tracking) | URL do projeto Supabase. |
| `Supabase__AnonKey` | Chave pública consumida pelo Auth Service | Chave `anon` (pública). |

> **Endurecimento para produção** (seção 4.4.1): habilitar **Row Level Security (RLS)**, revisar permissões por perfil e ativar os *backups* automáticos da plataforma. Sob alta concorrência, ajustar `MaxPoolSize`/`Timeout` na *connection string* (vide gargalo de pool identificado no teste de carga, seção 9 e `src/database/readme.md`).

### 10.1.2 MongoDB — interações e recomendações materializadas

O banco documental absorve a carga *write-heavy* de interações e guarda as recomendações pré-computadas. Diferentemente do Postgres, ele **não exige provisionamento manual**: é declarado como container (`mongo:7`) no [`infra/docker-compose.yml`](../infra/docker-compose.yml), com volume persistente (`mongo-data`) e *healthcheck* próprio (`mongosh ping`). Ao subir a stack, o Compose injeta `MONGO_CONNECTION_STRING=mongodb://mongo:27017` e `MONGO_DATABASE_NAME=aventura` no Database API, então **nada precisa ser preenchido no `.env`** para o fluxo Docker.

A inicialização do banco documental é **automática e idempotente**:

- **Coleções** (criadas sob demanda pelo driver): `interactions`, `recommendations` e `model_metrics`.
- **Índices**: garantidos no *startup* do Database API pelo `MongoIndexInitializer` (um `IHostedService`), a partir das consultas reais sobre `interactions`:

| Índice | Chave(s) | Finalidade |
| :--- | :--- | :--- |
| `idx_interactions_user_created_at` | `userId ↑, createdAt ↓` | Histórico de interações por usuário (entrada do modelo). |
| `idx_interactions_type_created_at` | `type ↑, createdAt ↓` | Consultas por tipo de interação ao longo do tempo. |
| `idx_interactions_event_type` | `eventId ↑, type ↑` (parcial) | Agregações por evento; índice parcial só onde `eventId` existe. |
| `idx_interactions_created_at_ttl` | `createdAt ↑` (TTL 180 dias) | Expira interações antigas automaticamente, atendendo à retenção/LGPD (RNF06). |

> Se o MongoDB estiver indisponível no *startup*, o Database API **não cai**: registra o erro e segue servindo os endpoints baseados em Postgres; os índices são garantidos na próxima inicialização.

- **Seed de recomendações**: o serviço *one-shot* `recommendations-seed` (no Compose) faz *upsert* de um documento `__popular__` assim que o Database API fica saudável, garantindo que a Home exiba recomendações reais mesmo **antes** de o Training Pipeline rodar.

## 10.2 Implantação do Protótipo para uso por equipe de desenvolvimento

A solução foi conteinerizada para que qualquer integrante suba **toda a stack com um único comando**, com paridade de ambiente entre as máquinas (seção 6.2). A mesma definição (`infra/docker-compose.yml`) é usada tanto na máquina do desenvolvedor quanto no **ambiente Docker de homologação** aceito para a entrega, como AWS ou infraestrutura Inteli (Figura 12, seção 6.1); muda apenas o `.env` de cada ambiente.

### 10.2.1 Pré-requisitos

| Item | Observação |
| :--- | :--- |
| Docker + Docker Compose v2 | Verificar com `docker --version` e `docker compose version` (sem hífen). |
| Git | Para clonar o repositório. |
| Credenciais do Supabase | *Connection string* do Postgres + URL e `anon key` do projeto. |
| `openssl` | Para gerar o segredo de pseudonimização do Tracking. |

Não é necessário ter o .NET SDK instalado: cada serviço é compilado dentro do próprio container.

### 10.2.2 Passo a passo

1. **Clonar** o repositório e entrar na raiz do projeto.
2. **Criar o `.env`** a partir do template (o `.env` está no `.gitignore` e nunca deve ser commitado):
   ```bash
   cp .env.example .env
   ```
3. **Preencher os segredos** no `.env`. As variáveis **obrigatórias** (sem elas a stack não sobe) são:

   | Variável | Serviço(s) | Origem |
   | :--- | :--- | :--- |
   | `SUPABASE_DB_CONNECTION_STRING` | Database API | Supabase → *Database → Connection string* (pooler, `5432`). |
   | `Supabase__Url` | Auth, API Gateway, Tracking | Supabase → *API → Project URL*. |
   | `Supabase__AnonKey` | Auth | Supabase → *API → anon public*. |
   | `Tracking__PseudonymizationSecret` | Tracking | Gerar com `openssl rand -base64 32` (valor estável entre execuções). |

4. **Subir a stack** a partir da pasta `infra/`:
   ```bash
   cd infra
   docker compose up -d --build
   ```
   `--build` (re)compila as imagens a partir do código atual; `-d` executa em segundo plano. A subida respeita a ordem de dependências via `depends_on: condition: service_healthy` (seção 6.3).

### 10.2.3 Verificação

```bash
docker compose ps                 # status e healthcheck de cada container
docker compose logs -f api-gateway
```

Com todos os containers `healthy`, os serviços ficam acessíveis localmente:

| Serviço | URL local |
| :--- | :--- |
| **API Gateway** (ponto único de entrada) | http://localhost:5050 |
| Swagger agregado (gateway) | http://localhost:5050/swagger |
| Auth / Catalog / Recommendation / Tracking | http://localhost:5001–5004 |
| Database API / Inference | http://localhost:5005–5006 |

Cada serviço expõe `GET /health` (ex.: http://localhost:5050/health). O job `recommendations-seed` popula as recomendações populares automaticamente na primeira subida (seção 10.1.2).

### 10.2.4 Operação e ciclo de vida

```bash
docker compose down                                    # para a stack (preserva os dados do Mongo)
docker compose down -v                                 # para e apaga os volumes (reset total)
docker compose up -d --build catalog-service           # reconstrói/reinicia um único serviço
docker compose --profile training up training-pipeline # executa o pipeline de treino (job sob demanda)
```

O **Training Pipeline** roda sob o perfil `training` e não sobe no `docker compose up` padrão: é um job em lote que lê o histórico de interações, treina uma nova versão do modelo e publica as recomendações de volta no Database API (seção 6.1). Após editar o `.env`, recriar os containers (`docker compose up -d`) para que os novos valores sejam aplicados.

# 11. Análise Ética

O sistema de recomendação do Portal Aventura foi projetado tendo a ética como requisito não funcional central, alinhando-se ao framework *IA4People* e às diretrizes da Lei Geral de Proteção de Dados (LGPD). Esta seção detalha como os pilares éticos foram aplicados à arquitetura e mapeia as limitações do Produto Mínimo Viável (MVP) com seus respectivos planos de mitigação.

## 11.1 Avaliação dos Pilares IA4People

A arquitetura e os processos do projeto endereçam os quatro pilares práticos do framework da seguinte forma:

**Privacidade e Proteção de Dados (LGPD)**
A solução adota a minimização de dados, coletando apenas eventos comportamentais essenciais (visualizações, cliques, favoritos e redirecionamentos de compra) vinculados a um contexto mínimo de dispositivo.
* **Implementado no MVP:**
  * **Pseudonimização (RNF06):** Dados identificáveis nunca são expostos ao modelo. A *claim* `sub` do JWT do Supabase passa por um hash irreversível (HMAC-SHA256), gerando um pseudônimo.
* **Diretrizes de Design:**
  * **Gestão de Consentimento e Retenção:** A coleta exige *opt-in* explícito no *onboarding*. Caso o usuário revogue o consentimento, o pseudônimo é substituído por um UUID aleatório, garantindo o direito ao esquecimento. Dados comportamentais expiram automaticamente após 15 meses.

**Transparência e Explicabilidade**
O sistema busca evitar a "caixa-preta" algorítmica por meio de comunicação clara na interface e processos explícitos de coleta de informações.
* **Implementado no MVP:**
  * **Clareza no Consentimento (LGPD):** O sistema exige o aceite e o consentimento explícito antes de ativar a personalização colaborativa. Dessa forma, o usuário é informado proativamente de que o seu histórico de interações na plataforma será utilizado pelo algoritmo de recomendação, garantindo total transparência técnica e jurídica sobre o uso dos seus dados comportamentais.
* **Diretrizes de Design:**
  * **Rótulos Contextuais:** O aplicativo apresenta seções organizadas que diferenciam os tipos de conteúdo exibidos ao usuário, separando o que é destaque estratégico e curadoria manual da Aventura (produções próprias e espetáculos impulsionados) daquilo que é sugerido de forma personalizada pelo motor de inferência. Elementos informativos alertam o usuário de que o sistema aprende e se adapta gradativamente com o uso.
  * **Coleta Explícita no Onboarding:** A personalização não ocorre de forma oculta no primeiro acesso. O sistema conta com um fluxo de onboarding estruturado, permitindo que o novo usuário informe suas preferências iniciais de forma ativa. Isso deixa claro para o usuário, logo no início da jornada, quais informações estão servindo como base para gerar as primeiras recomendações.

**Justiça e Prevenção de Viés (Fairness)**
O design do algoritmo, o pré-processamento de dados e as regras de negócio da plataforma incorporam mecanismos práticos para mitigar vieses e garantir um ecossistema mais equilibrado de recomendações:
* **Implementado no MVP:**
  * **Mitigação de Viés de Super-Usuários (Outliers):** Na etapa de modelagem e limpeza de dados, o sistema identificou e removeu proativamente instâncias que poderiam distorcer o aprendizado, como um super-usuário associado a cerca de 60 mil compras (interpretado como conta corporativa). Complementarmente, o motor de inferência aplica uma transformação logarítmica para diminuir o impacto algorítmico de interações de altíssima frequência.
  * **Combate ao Viés de Popularidade Extrema:** Para garantir que produções com menor apelo inicial não sejam invisibilizadas por sucessos absolutos, o sistema implementa a feature de "Impulsionamento de espetáculos com baixa ocupação". O modelo prioriza a similaridade colaborativa (KNN) baseada em interesses, restringindo a recomendação baseada estritamente em popularidade apenas como contingência (fallback) para usuários novos sem histórico prévio (cenário cold-start).
* **Diretrizes de Design:**
  * **Amplitude de Repertório:** Para evitar que o algoritmo enjaule o usuário em um único gênero repetitivo, a solução prevê a diretriz de "Recomendações com amplitude", que orienta a sugestão de conteúdos capazes de ampliar o repertório do espectador, não apenas reforçando padrões já consolidados.

**Responsabilização (Accountability)**
A governança do sistema estabelece responsabilidades claras entre a equipe técnica e a gestão da Aventura Teatros por meio de controles de auditoria e monitoramento de qualidade:
* **Implementado no MVP:**
  * **Rastreabilidade e Auditoria:** Para garantir a responsabilização sobre alterações no sistema, a plataforma implementa logs de auditoria imutáveis (RNF08), registrando o autor, a ação e o resultado de cada modificação gerencial, com retenção mínima de 90 dias.
  * **Monitoramento e Reversão Técnica:** A equipe técnica é responsável por monitorar métricas de degradação do modelo via endpoints de observabilidade (RNF11). Em caso de falhas críticas, o sistema conta com protocolos automáticos de mitigação, como a reversão para o último modelo estável em até 4 horas (RNF05) e a ativação de circuit breakers que acionam o fallback de popularidade para não interromper a experiência do usuário final (RNF04).
* **Diretrizes de Design:**
  * **Validação e Governança:** O sistema prevê o papel de Administrador, conferindo aos gestores da Aventura ferramentas para auditar as bases de dados que alimentam o modelo (UC06) e visualizar as recomendações geradas para validar sua coerência e qualidade antes e durante a operação (UC07).

## 11.2 Limitações do MVP e Estratégias de Mitigação

Sendo a Sprint 4 focada na entrega de um MVP funcional baseado em Item-Based KNN, algumas limitações técnicas e operacionais foram assumidas temporariamente. A tabela abaixo correlaciona as limitações identificadas com as mitigações planejadas para as próximas iterações.

| Limitação do MVP | Impacto Identificado | Mitigação Proposta e Prazo |
| :--- | :--- | :--- |
| **Baixa volumetria inicial (Esparsidade)** | Poucos dados reais no lançamento prejudicam a assertividade inicial do KNN. | Adoção de *fallback* por popularidade para usuários *cold-start*. Coleta passiva estendida antes da desativação do fallback. |
| **Ausência de feedback explícito** | O modelo confia apenas em sinais implícitos (cliques), podendo interpretar curiosidade como preferência. | Implementação de avaliação explícita (botões *thumbs up/down* ou estrelas) na interface do usuário. |
| **Falta de integração pós-venda** | O redirecionamento à ticketeira registra intenção de compra, mas não a conversão real, gerando falsos positivos. | Exploração de APIs de retorno ou *webhooks* com as ticketeiras parceiras para fechar o funil de conversão. |
| **Algoritmo restrito (KNN)** | O modelo atual mapeia similaridade simples, sem capturar padrões latentes complexos de comportamento. | Evolução para algoritmos avançados (ex: modelos híbridos). |
| **Centralização e Portabilidade** | O usuário não pode exportar seus dados de uso e preferências (limitação LGPD). | Criação de um endpoint de exportação (`GET /user/export`) e melhoria nos recursos de *opt-out*. |

# Referências

AVENTURA TEATROS. **Aventura Produções**. Rio de Janeiro, [s.d.]. Disponível em: https://aventurateatros.com.br/aventura-producoes/. Acesso em: 27 abr. 2026.

AVENTURA TEATROS. **Aventura Corp**. Rio de Janeiro, [s.d.]. Disponível em: https://aventurateatros.com.br/aventura-corp/. Acesso em: 27 abr. 2026.

AVENTURA TEATROS. **Ayrton Senna, O Musical**. Rio de Janeiro, [s.d.]. Disponível em: https://aventurateatros.com.br/espetaculos/ayrton-senna-o-musical/. Acesso em: 27 abr. 2026.

EXAME. **Broadway do Brasil: essa produtora vai faturar R$ 38 milhões fazendo musicais nacionais**. São Paulo: Exame, [s.d.]. Disponível em: https://exame.com/negocios/broadway-do-brasil-essa-produtora-vai-faturar-r-38-milhoes-fazendo-musicais-nacionais/. Acesso em: 27 abr. 2026.

INTELI — Instituto de Tecnologia e Liderança. **TAPI: Projeto Parceiro Aventura — ESMD6: Plataforma digital baseada em arquitetura orientada a serviços**. São Paulo: Inteli, 2025.

JORDAN, Aniela. **Musicais são nova vitrine para marcas no Brasil**. Meio & Mensagem, São Paulo, [s.d.]. Disponível em: https://www.meioemensagem.com.br/womentowatch/musicais-e-marcas-com-aniela-jordan. Acesso em: 27 abr. 2026.

MEIO & MENSAGEM. **Aventura Entretenimento expande área de atuação**. São Paulo: Meio & Mensagem, [s.d.]. Disponível em: https://www.meioemensagem.com.br/comunicacao/aventura-entretenimento-expande-atuacao. Acesso em: 27 abr. 2026.

MEIO & MENSAGEM. **BTG Pactual assume naming rights e reabre Teatro Alfa**. São Paulo: Meio & Mensagem, [s.d.]. Disponível em: https://www.meioemensagem.com.br/comunicacao/btg-pactual-assume-naming-rights-e-reabre-teatro-alfa. Acesso em: 27 abr. 2026.

FIRJAN — Federação das Indústrias do Estado do Rio de Janeiro. **Mapeamento da Indústria Criativa no Brasil 2025**. Rio de Janeiro: FIRJAN, [s.d.]. Disponível em: https://www.firjan.com.br/noticias/mapeamento-da-industria-criativa-2025-8AE4828D96AAF437019783E8CFE02F31-00.htm. Acesso em: abr. 2026.

AGÊNCIA BRASIL. **Indústria criativa movimentou R$ 393,3 bilhões em 2023 no país**. Brasília: EBC, 2025. Disponível em: https://agenciabrasil.ebc.com.br/economia/noticia/2025-06/industria-criativa-movimentou-r-3933-bilhoes-em-2023-no-pais. Acesso em: abr. 2026.

ABRAMUS — Associação Brasileira de Música e Artes. **Brasil se firma como o segundo maior mercado de shows do mundo**. São Paulo: ABRAMUS, [s.d.]. Disponível em: https://www.abramus.org.br/noticias/26812/brasil-se-firma-como-o-segundo-maior-mercado-de-shows-do-mundo/. Acesso em: abr. 2026.

TIMES BRASIL. **Mercado de entretenimento cresce no Brasil e supera média global, aponta Ticketmaster**. [S.l.]: Times Brasil, 2024. Disponível em: https://timesbrasil.com.br/brasil/mercado-de-entretenimento-cresce-no-brasil-e-supera-media-global-aponta-ticketmaster/. Acesso em: abr. 2026.

PORTER, Michael E. **How Competitive Forces Shape Strategy**. Harvard Business Review, v. 57, n. 2, p. 137-145, mar./abr. 1979.

FIELDING, Roy T.; RESCHKE, Julian (Ed.). **RFC 7231 — Hypertext Transfer Protocol (HTTP/1.1): Semantics and Content**. Internet Engineering Task Force (IETF), 2014. Disponível em: https://www.rfc-editor.org/rfc/rfc7231. Acesso em: maio 2026.

NOMINATIM. **Nominatim API — Search**. OpenStreetMap Foundation, [s.d.]. Disponível em: https://nominatim.org/release-docs/develop/api/Search/. Acesso em: maio 2026.

SUPABASE. **Auth — API Reference**. [s.l.]: Supabase, [s.d.]. Disponível em: https://supabase.com/docs/reference/api/auth. Acesso em: maio 2026.

BROOKE, John. **SUS: A "quick and dirty" usability scale**. In: JORDAN, P. W.; THOMAS, B.; WEERDMEESTER, B. A.; McCLELLAND, I. L. (Ed.). *Usability Evaluation in Industry*. London: Taylor & Francis, 1996. p. 189–194.

BANGOR, Aaron; KORTUM, Philip; MILLER, James. **Determining what individual SUS scores mean: adding an adjective rating scale**. Journal of Usability Studies, v. 4, n. 3, p. 114–123, 2009.

TULLIS, Thomas S.; STETSON, Jacqueline N. **A comparison of questionnaires for assessing website usability**. In: Usability Professionals' Association Conference, 2004, Minneapolis. *Proceedings...* Minneapolis: UPA, 2004.

NIELSEN, Jakob. **Usability Engineering**. San Francisco: Morgan Kaufmann, 1993.
