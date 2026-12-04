<Table>
  <tr>
    <td><a href="https://aventurateatros.com.br/"><img src="../assets/logo-aventura.png" alt="Aventura Teatros" border="0"></td>
    <td>
      <a href="https://www.inteli.edu.br/"><img src="../assets/logo-Inteli.png" alt="Inteli - Instituto de Tecnologia e Liderança" border="0"></a>
    </td>
  </tr>
</table>

# Projeto Visual — Portal Aventura

> Documentação de design do aplicativo móvel **Portal Aventura**, com abordagem **Mobile First**.

## Integrantes:

- <a href="https://www.linkedin.com/in/ana-cristina-jardim/">Ana Cristina Alves Jardim</a>
- <a href="https://www.linkedin.com/in/annycerazi/">Anny Jhulia Cerazi</a>
- <a href="https://www.linkedin.com/in/giacomo-zema-matizonkas-7ab9072b2/">Giacomo Zema Matizonkas</a>
- <a href="https://www.linkedin.com/in/henrique-rodrigues-diniz-b7b011319/">Henrique Rodrigues Diniz</a>
- <a href="https://www.linkedin.com/in/ruifac%C3%B3/">Rui Miranda Ribeiro Facó</a>
- <a href="https://www.linkedin.com/in/viniciusalvesmaciel/">Vinicius Alves Maciel</a>
- <a href="https://www.linkedin.com/in/yudi-omaki/">Yudi Nakamura Trevisani Omaki</a>

---

##  Protótipo Navegável

>
> O protótipo interativo completo do Portal Aventura está disponível no Figma. Navegue por todas as telas, fluxos e micro-interações em alta fidelidade:
>
> **[→ Abrir Protótipo no Figma](https://www.figma.com/design/BhV94EzcZY6ZIGrbNMaIZ5/Untitled?node-id=1-1582&t=0kLhWzKFkogK7ToG-1)**
>
> O protótipo cobre os fluxos de: Explorar · Login · Criar Conta · Busca · Detalhe do Evento · Perfil
>
> **📱 Navegação pelo celular:** o protótipo está configurado em viewport mobile (390 × 844 px) e pode ser navegado diretamente pelo celular abrindo o link acima ou escaneando o QR Code disponível na página inicial do projeto no Figma (canto superior direito → *Present* → *Mobile View*).

> [!IMPORTANT]
> **Escopo do artefato.** Este documento atende ao barema "Projeto Visual da Solução" da Sprint 2, cujo foco é **Mobile First**. As seções **1–5** cobrem a entrega avaliativa (wireframes mobile, mockups mobile, técnicas mobile avançadas, feedback e iterações). As seções **6–8** apresentam uma **exploração evolutiva da experiência web** — não fazem parte do MVP funcional desta sprint e são oferecidas como continuidade futura do produto.

---

## Sumário

 [Protótipo Navegável](#protótipo-navegável)
1. [Visão Geral do Design System](#1-visão-geral-do-design-system)
2. [Wireframes — Baixa Fidelidade](#2-wireframes-baixa-fidelidade)
   - [2.1 Explorar (Home)](#21-tela-explorar-home)
   - [2.2 Login](#22-tela-login)
   - [2.3 Criar Conta](#23-tela-criar-conta)
   - [2.4 Busca](#24-tela-busca)
   - [2.5 Detalhe do Evento](#25-tela-detalhe-do-evento)
   - [2.6 Perfil](#26-tela-perfil)
3. [Mockups — Alta Fidelidade](#3-mockups-alta-fidelidade)
   - [3.1 Explorar (Home)](#31-explorar-home)
   - [3.2 Login](#32-login)
   - [3.3 Criar Conta](#33-criar-conta)
   - [3.4 Busca](#34-busca)
   - [3.5 Detalhe do Evento](#35-detalhe-do-evento)
   - [3.6 Perfil](#36-perfil)
4. [Técnicas Mobile Avançadas](#4-técnicas-mobile-avançadas)
   - [4.1 Micro-interações](#41-micro-interações)
   - [4.2 Design Responsivo Adaptativo](#42-design-responsivo-adaptativo)
   - [4.3 Antecipação de Ação (Proactive UX)](#43-antecipação-de-ação-proactive-ux)
5. [Feedback e Iterações](#5-feedback-e-iterações)
   - [5.1 Metodologia de Coleta de Feedback](#51-metodologia-de-coleta-de-feedback)
   - [5.2 Principais Achados e Iterações](#52-principais-achados-e-iterações)
   - [5.3 SUS Score (System Usability Scale)](#53-sus-score-system-usability-scale)
6. [Estratégia Web](#6-estratégia-web)
   - [6.1 Contextualização da versão Web](#61-contextualização-da-versão-web)
   - [6.2 Escopo da versão Web](#62-escopo-da-versão-web)
   - [6.3 Responsividade e Breakpoints](#63-responsividade-e-breakpoints)
   - [6.4 Considerações de validação](#64-considerações-de-validação)
7. [Wireframes — Web (Baixa Fidelidade)](#7-wireframes-web-baixa-fidelidade)
   - [7.1 Home / Landing Page (Web)](#71-home-landing-page-web)
   - [7.2 Login (Web)](#72-login-web)
   - [7.3 Criar Conta (Web)](#73-criar-conta-web)
   - [7.4 Busca (Web)](#74-busca-web)
   - [7.5 Perfil (Web)](#75-perfil-web)
8. [Mockups Web — Alta Fidelidade](#8-mockups-web-alta-fidelidade)
   - [8.1 Home / Explorar (Web)](#81-home-explorar-web)
   - [8.2 Login (Web)](#82-login-web)
   - [8.3 Criar Conta (Web)](#83-criar-conta-web)
   - [8.4 Busca (Web)](#84-busca-web)
   - [8.5 Detalhe do Evento (Web)](#85-detalhe-do-evento-web)
   - [8.6 Perfil (Web)](#86-perfil-web)

---

## 1. Visão Geral do Design System

### Paleta de cores

| Token | Valor | Uso |
|---|---|---|
| `--color-background` | `#0A0A0A` | Fundo geral das telas (dark mode) |
| `--color-surface` | `#1A1A1A` | Fundo de cards, campos e modais |
| `--color-surface-elevated` | `#242424` | Cards elevados e bottom sheets |
| `--color-primary` | `#FFFFFF` | CTAs primários e texto principal |
| `--color-accent-blue` | `#4A90E2` | Ponto de destaque da logo (dot azul) |
| `--color-text-primary` | `#FFFFFF` | Títulos e corpo de texto |
| `--color-text-secondary` | `#8A8A8A` | Legendas, labels e metadados |
| `--color-accent-gold` | `#F5A623` | Estrelas de avaliação |
| `--color-tag-category` | `#2A2A2A` | Fundo de badges de categoria |
| `--color-cta-text` | `#0A0A0A` | Texto sobre botão CTA branco |

### Tipografia

| Estilo | Peso | Tamanho | Uso |
|---|---|---|---|
| Display | Bold 700 | 24 px | Títulos de tela (ex.: "Entrar") |
| Title | SemiBold 600 | 18 px | Nome do espetáculo em destaque |
| Body | Regular 400 | 14 px | Descrições e labels |
| Caption | Regular 400 | 12 px | Metadados (data, local, categoria) |

### Componentes globais

- **Bottom Navigation Bar** — 4 ícones fixos (Início, Busca, Ingressos, Perfil); item ativo representado por círculo preenchido; área de toque mínima de 48 × 48 dp para acessibilidade.
- **Chip/Tag de categoria** — pílulas com borda arredondada, preenchidas (selecionado) ou com contorno (inativo); usadas de forma consistente em Explorar, Busca e Criar Conta.
- **Campo de formulário** — borda cinza clara, `border-radius: 8px`, placeholder em cinza médio; ícone de ação interna (ex.: olho para senha).
- **CTA primário** — botão retangular preto, texto branco all-caps, largura total do container; usado exclusivamente para ações de alta importância.

---

## 2. Wireframes — Baixa Fidelidade

> [!NOTE]
> Os wireframes representam a fase de estruturação das telas, focando em hierarquia visual, posicionamento de elementos e fluxo de navegação, sem definição visual final.

---

### 2.1 Tela Explorar / Home

![Wireframe — Explorar](../assets/uxDesign/Aventura%20explorar%20Wireframe.png)

*Figura 1 — Wireframe da tela Explorar / Home. Fonte: autoral (2026).*

#### Descrição geral

Tela inicial do aplicativo após autenticação. Apresenta um **hero banner** com destaque para o espetáculo em cartaz, seguido de chips de filtragem por categoria e uma seção de "Destaques" em carrossel horizontal.

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Hero banner em destaque** | Card hero centralizado com padding lateral, marca "AVENTURA" e nome do espetáculo em destaque sobre placeholder de imagem | Geração de impacto emocional imediato com hierarquia visual clara; técnica adaptada de apps de entretenimento (Spotify, Netflix) para o contexto do MVP |
| **Chips de categoria logo abaixo do hero** | Posicionamento imediatamente acima do conteúdo filtrado | Antecipação de ação: o usuário já enxerga o resultado da filtragem sem rolar a tela; reduz latência percebida |
| **Seção "Em Cartaz Agora"** | Card único e amplo com CTA "Ver Espetáculo" | Hierarquia visual clara; direciona a atenção para a ação de conversão (venda de ingresso) |
| **Seção "Destaques" em carrossel** | Grid horizontal com scroll | Permite apresentar múltiplos espetáculos sem fragmentar a tela; gesto natural de swipe horizontal em mobile |
| **Bottom navbar sempre visível** | Barra de navegação fixa na parte inferior | Respeita a ergonomia do polegar (Thumb Zone); elimina a necessidade de gestos de alcance longo |
| **Logo "AVENTURA" no topo do hero** | Marca ancorada dentro do banner | Reforço de identidade sem consumir espaço de uma barra de navegação superior; libera área útil |

#### Micro-interações previstas

- **Chip de categoria**: ao tocar, o chip selecionado recebe preenchimento preto com texto branco; os demais retornam ao estado de contorno (transição de cor, 150 ms ease-out).
- **Hero banner**: suporta swipe horizontal para alternar entre espetáculos em destaque com indicador de paginação (dots).
- **Cards de destaque**: elevação de sombra sutil ao toque (`box-shadow` com `scale(1.02)`, 100 ms) para confirmar interação antes da navegação.

---

### 2.2 Tela Login

![Wireframe — Login](../assets/uxDesign/Aventura%20Login%20Wireframe.png)

*Figura 2 — Wireframe da tela Login. Fonte: autoral (2026).*

#### Descrição geral

Tela de autenticação por e-mail/senha, com espaço visual previsto para login social via Google em evolução futura. Acesso ao cadastro para novos usuários.

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Logo centralizado no topo** | Logotipo da marca como primeiro elemento visual | Ancoragem de identidade; cria um contexto de confiança antes da solicitação de credenciais |
| **Título "Entrar" + subtítulo** | Hierarquia textual clara (título H1 + caption) | Comunica de forma imediata o propósito da tela, reduzindo ansiedade de novos usuários |
| **Campo E-mail antes de Senha** | Ordem padronizada (email → senha) | Segue convenção amplamente adotada em aplicativos; reduz carga cognitiva por familiaridade |
| **Link "Esqueci minha senha"** | Posicionado à direita imediatamente após o campo Senha | Acessível no momento exato em que o usuário percebe que não lembra a senha, sem exigir rolagem |
| **CTA "ENTRAR" em botão preto full-width** | Alta visibilidade e área de toque ampla | Facilita toque com polegar em qualquer tipo de dispositivo; cor preta em contraste máximo com o fundo branco |
| **Divisor "ou" entre login e login social** | Separação visual com linha horizontal | Reserva espaço para alternativas futuras de autenticação social sem comprometer o fluxo principal por e-mail/senha |
| **Botão "Continuar com Google"** | Contornado, sem preenchimento | Representa uma opção prevista no desenho visual; a entrega funcional homologada da Sprint 4 prioriza e-mail/senha |
| **Link "Cadastre-se" no rodapé** | Texto âncora sublinhado | Solução discreta que não compete com o fluxo principal, mas está disponível para novos usuários |

#### Micro-interações previstas

- **Campos de texto**: borda muda de cinza para preto ao receber foco (transição 200 ms); label sobe para posição de floating label caso o campo seja preenchido.
- **Botão ENTRAR**: feedback háptico leve ao toque + spinner de carregamento substitui o texto durante a requisição; em caso de erro, campo afetado pisca com borda vermelha (shake animation, 300 ms).
- **Continuar com Google**: micro-interação prevista para a evolução do fluxo OAuth; não é usada como evidência principal da Sprint 4.

---

### 2.3 Tela Criar Conta

![Wireframe — Criar Conta](../assets/uxDesign/Aventura%20Criar%20Conta%20Wireframe.png)

*Figura 3 — Wireframe da tela Criar Conta. Fonte: autoral (2026).*

#### Descrição geral

Formulário de cadastro com coleta de nome, e-mail, senha, confirmação de senha, preferências de categoria e aceite de termos. Destaque para a personalização já no onboarding.

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Seta de voltar no topo** | Ícone ← no canto superior esquerdo | Respeita o padrão de navegação nativa iOS/Android; permite abandono sem frustração |
| **Ícone de olho nos campos de senha** | Toggle de visibilidade inline | Reduz erros de digitação da senha sem adicionar etapas extras; acessibilidade para quem digita em locais públicos |
| **Seção "Suas preferências" no cadastro** | Chips de categoria selecionáveis durante o registro | Onboarding personalizado: captura dados de interesse imediatamente, permitindo recomendações relevantes desde a primeira sessão; princípio de antecipação de ação |
| **Chips multi-seleção** | Estado selecionado = fundo preto, não selecionado = contorno | Feedback visual imediato e sem ambiguidade sobre o estado da seleção |
| **Checkbox de termos com links ativos** | Aceite explícito com links "termos de uso" e "política de privacidade" | Conformidade com LGPD/GDPR; sublinhado sinaliza que são links navegáveis |
| **CTA "Criar conta" full-width na base** | Posicionado após todo o formulário | Segue o padrão de formulários mobile: usuário completa tudo e confirma com um único gesto de toque |
| **Link "Já possui uma conta? Entrar"** | Abaixo do CTA | Saída de emergência para usuários que acessaram a tela por engano |

#### Micro-interações previstas

- **Validação em tempo real**: após o usuário sair de um campo (evento `blur`), uma borda verde + checkmark confirma o dado válido; borda vermelha + mensagem inline indica erro (ex.: "E-mails não coincidem").
- **Campo Confirmar senha**: comparação dinâmica com o campo Senha — indicador de correspondência aparece enquanto o usuário digita.
- **Chips de preferência**: animação de escala (scale 0.95 → 1.0) ao selecionar, com transição de cor simultânea (200 ms).
- **Botão Criar conta**: desabilitado (opacidade 40%) até que todos os campos obrigatórios sejam preenchidos e o checkbox seja marcado; habilita-se com transição suave.

---

### 2.4 Tela Busca

![Wireframe — Busca](../assets/uxDesign/Aventura%20busca%20Wireframe.png)

*Figura 4 — Wireframe da tela Busca. Fonte: autoral (2026).*

> [!NOTE]
> No wireframe acima, a *bottom navbar* aparece com o ícone **"Ingressos"** destacado por uma limitação da exportação do Figma (estado de focus residual). Na implementação final, conforme aplicado no mockup de alta fidelidade ([§3.4](#34-busca)), o item ativo é **"Busca"**, mantendo coerência com a tela em exibição.

#### Descrição geral

Tela dedicada à descoberta ativa de espetáculos. Campo de busca textual no topo, filtros por categoria via chips horizontais e lista de resultados com thumbnail, categoria, avaliação por estrelas e CTA "Ver mais".

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Campo de busca fixo no topo** | Barra de busca sempre visível com ícone de lupa | Padrão F-pattern de leitura mobile; o usuário sabe imediatamente onde iniciar a interação |
| **Ícone de filtro avançado à direita** | Botão de filtro (≡) ao lado da barra de busca | Acesso rápido a opções avançadas sem poluir a interface principal; ícone universalmente reconhecido |
| **Chips de categoria abaixo da busca** | Filtragem rápida por tipo de espetáculo | Permite refinamento sem necessidade de abrir modal de filtros; reduz fricção para o perfil de usuário casual |
| **Lista vertical de resultados** | Cards horizontais com thumbnail à esquerda | Layout otimizado para leitura sequencial; thumbnail pequeno suficiente para mostrar mais itens por tela |
| **Tag de categoria em cada card** | Badge de categoria (ex.: MUSICAL, DANÇA) | Escaneabilidade: usuário identifica o tipo sem ler o título completo |
| **Avaliação por estrelas em cada card** | Sistema de 5 estrelas com preenchimento parcial | Indicador de qualidade social que auxilia na decisão de compra sem exigir saída da tela |
| **Link "Ver mais" em cada card** | Ação secundária discreta | Evita que o card inteiro seja um alvo de toque com destino indefinido; ação explícita e previsível |

#### Micro-interações previstas

- **Barra de busca**: ao focar, expande levemente (padding aumenta) e o teclado sobe com animação coordenada com o layout.
- **Resultados em tempo real**: lista atualiza à medida que o usuário digita (debounce de 300 ms) com animação de fade-in nos novos itens.
- **Chip de categoria ativo**: troca de estado com transição de cor (150 ms); o chip "Todos" retorna ao estado ativo ao limpar filtros.
- **Card de resultado**: feedback de toque com ripple effect na área do card (cor cinza claro, 200 ms).
- **Skeleton loading**: enquanto os resultados carregam, exibe placeholders animados (shimmer) no lugar dos cards para reduzir percepção de latência.

---

### 2.5 Tela Detalhe do Evento

![Wireframe — Detalhe Evento](../assets/uxDesign/aventuraevento.png)

*Figura 5 — Wireframe da tela Detalhe do Evento. Fonte: autoral (2026).*

> [!NOTE]
> Assim como na tela de Busca, a *bottom navbar* deste wireframe foi exportada com o item **"Ingressos"** destacado por um estado de focus residual do Figma. Na implementação final, ver mockup [§3.5](#35-detalhe-do-evento), o item ativo é **"Início"** — coerente com a origem da navegação até esta tela.

#### Descrição geral

Página de detalhamento de um espetáculo específico. Hero image em tela cheia no topo, informações de categoria/duração/classificação, título, descrição, CTA de compra e seção de recomendações relacionadas.

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Hero image full-screen no topo** | Imagem do espetáculo ocupando 40% da altura da tela | Impacto emocional máximo; técnica de imersão utilizada em apps de streaming e venda de ingressos (Ingresso.com, Sympla) |
| **Botão Voltar (←) overlay no hero** | Ícone flutuante sobre a imagem, canto superior esquerdo | Mantém navegabilidade sem remover área útil da imagem; padrão nativo reconhecível |
| **Botão Favoritar (♡) overlay no hero** | Ícone flutuante, canto superior direito | Balanceia visualmente com o botão Voltar; posicionamento no thumb zone do polegar direito |
| **Tags de metadados (categoria, duração, classificação)** | Chips logo após a imagem, antes do título | Informações de triagem rápida; usuário decide continuar lendo sem percorrer todo o texto |
| **Título do espetáculo em destaque (H1)** | Typography Display Bold após as tags | Hierarquia clara: metadados → título → descrição; reduz saltos visuais |
| **Bloco de descrição com linhas de placeholder** | Texto justificado em múltiplas linhas | Espaço para sinopse detalhada sem comprometer a área do CTA de compra |
| **CTA "COMPRAR INGRESSO" full-width** | Botão preto de alta visibilidade, fixo na área de conteúdo | Ação principal da tela deve ter a maior área de toque e o maior contraste; inspirado no design de e-commerce mobile |
| **Seção "Você Também Pode Gostar"** | Carrossel horizontal de recomendações | Aumenta o tempo de sessão e a probabilidade de conversão secundária; algoritmo de recomendação alimentado pelas preferências do Perfil |

#### Micro-interações previstas

- **Hero image**: suporta gesto de pinch-to-zoom para visualizar detalhes do banner do espetáculo.
- **Botão Favoritar**: ao tocar, o ícone preenche (♥) com animação de pulso (scale 1.0 → 1.3 → 1.0, 300 ms) e feedback háptico.
- **Scroll parallax**: a hero image rola mais lentamente que o conteúdo abaixo, criando efeito de profundidade.
- **CTA "COMPRAR INGRESSO"**: ao tocar, exibe loading spinner inline antes de redirecionar para o seletor de data/assento.
- **Carrossel de recomendações**: swipe horizontal com snap point em cada card; indicador de progresso sutil na base.

---

### 2.6 Tela Perfil

![Wireframe — Perfil](../assets/uxDesign/Aventura%20Perfil%20Wireframe.png)

*Figura 6 — Wireframe da tela Perfil. Fonte: autoral (2026).*

> [!NOTE]
> Os exemplos de usuário variam ao longo do documento: o wireframe usa **Mariana Silva** (persona-modelo do brainstorming) e os mockups usam **Alexandre Silva** (perfil utilizado nas sessões de teste de usabilidade da Rodada 2). Ambos representam o mesmo perfil-alvo descrito nas personas do Projeto.md.

#### Descrição geral

Área pessoal do usuário com foto de perfil, gerenciamento de interesses por categoria, histórico de espetáculos assistidos e seção de recomendações personalizadas.

#### Justificativa das escolhas de design

| Elemento | Decisão | Justificativa |
|---|---|---|
| **Avatar circular com ícone de edição** | Foto de perfil + badge de lápis sobrepostos | Padrão consolidado (Instagram, WhatsApp); o badge elimina a necessidade de um botão separado de "Editar foto" |
| **Nome e e-mail centralizados abaixo do avatar** | Identidade do usuário em destaque visual | Confirmação de contexto: o usuário sabe imediatamente que está em sua própria área |
| **Seção "Meus interesses" com chips removíveis** | Tags com "×" para remoção + chip "+ Novo" | Gestão de preferências inline sem necessidade de tela separada; o "×" é um padrão universal de remoção |
| **Botão "Editar" na seção de interesses** | Link de ação secundária à direita do título | Acesso rápido à edição sem poluir a interface com botões grandes; convenção de apps como LinkedIn |
| **Histórico em lista vertical com thumbnails** | Cards de histórico com seta de navegação (›) | Padrão de lista de histórico familiar ao usuário; seta indica que o item é navegável (detalhes do ingresso) |
| **Informações de data e local no histórico** | Metadados em caption abaixo do título | Contextualiza o evento sem exigir que o usuário abra cada item para se lembrar do espetáculo |
| **Seção "Recomendados para você"** | Cards de poster em grid 2 colunas | Aproveita as preferências e o histórico para sugestões; separa visualmente do histórico por ser conteúdo prospectivo |
| **Bottom navbar com Perfil ativo** | Ícone de Perfil com círculo preenchido | Consistência de estado: usuário localiza-se na navegação global sem esforço |

#### Micro-interações previstas

- **Avatar**: ao tocar no badge de edição, abre action sheet com opções "Tirar foto" / "Escolher da galeria" / "Remover foto" (gesto bottom-sheet slide-up).
- **Chip de interesse "×"**: ao tocar, o chip desaparece com animação de scale-out + fade (200 ms) e o layout se reajusta com animação de reflow.
- **Chip "+ Novo"**: ao tocar, exibe campo de texto inline ou abre modal de seleção de categorias disponíveis.
- **Itens do histórico**: swipe-to-left no item revela ação rápida "Comprar novamente" (action drawer, padrão iOS Mail).
- **Pull-to-refresh**: puxar a tela para baixo atualiza recomendações e histórico com animação de spinner personalizado (ícone da marca Aventura).

---

## 3. Mockups — Alta Fidelidade

> [!NOTE]
> Os mockups representam a versão final aprovada do design, com paleta de cores, tipografia, imagens reais e todos os componentes visuais aplicados. Protótipo navegável disponível no [Figma](https://www.figma.com/design/BhV94EzcZY6ZIGrbNMaIZ5/Untitled?node-id=1-1582&t=0kLhWzKFkogK7ToG-1).

---

### 3.1 Explorar / Home

![Mockup — Explorar](../assets/uxDesign/Aventura%20tela%20explorar%20mockup.png)

*Figura 7 — Mockup da tela Explorar / Home. Fonte: autoral (2026).*

**Destaques visuais do mockup:** tema escuro com logo "Aventura." (com ponto azul) e ícone de notificação no topo; hero banner de impacto com label "ESTREIA EXCLUSIVA" em azul, título "O Fantasma da Ópera" e descrição "A obra-prima de Andrew Lloyd Webber" sobre imagem teatral; dots de paginação à direita; chips de categoria com estado ativo preenchido em branco e estados inativos em outline escuro; seção "Em cartaz agora" com card "Wicked - A História Não Contada" exibindo badge de avaliação (★ 4.9) e CTA "Ver espetáculo →"; seção "Destaques da Temporada" em carrossel horizontal com badges coloridos por categoria e preços.

---

### 3.2 Login

![Mockup — Login](../assets/uxDesign/Login%20tela%20mockup.png)

*Figura 8 — Mockup da tela Login. Fonte: autoral (2026).*

**Destaques visuais do mockup:** fundo preto total, ícone da marca centralizado, tipografia Display em branco para "Bem-vindo de volta", campos com fundo escuro e label flutuante, link "Esqueci minha senha?" em azul de destaque, e CTA branco com seta de navegação (→).

---

### 3.3 Criar Conta

![Mockup — Criar Conta](../assets/uxDesign/cadastro%20mockup.png)

*Figura 9 — Mockup da tela Criar Conta. Fonte: autoral (2026).*

**Destaques visuais do mockup:** campos com label flutuante preenchida (floating label ativo), ícone de cadeado no campo senha, seção "O que você curte?" com chips de seleção múltipla (Musical e Infantil selecionados em branco, demais em contorno), checkbox azul de aceite de termos, e CTA "Criar minha conta" branco full-width.

---

### 3.4 Busca

![Mockup — Busca](../assets/uxDesign/busca%20tela%20mockup.png)

*Figura 10 — Mockup da tela Busca. Fonte: autoral (2026).*

**Destaques visuais do mockup:** barra de busca escura com ícone de filtro, chip "Todos" ativo em branco, cards de resultado com thumbnail real à esquerda, badge de categoria colorido (MUSICAL em azul-claro, CLÁSSICO em roxo, DRAMA em índigo) sobre fundo escuro, estrelas douradas com preço de entrada, e seção "Em Breve" com grid de posters vibrantes.

---

### 3.5 Detalhe do Evento

![Mockup — Detalhe do Evento](../assets/uxDesign/detalhes%20evento%20mockup.png)

*Figura 11 — Mockup da tela Detalhe do Evento. Fonte: autoral (2026).*

> [!NOTE]
> O wireframe correspondente ([§2.5](#25-tela-detalhe-do-evento)) utiliza "O Fantasma da Ópera" como exemplo enquanto o mockup acima utiliza "Wicked". Ambos foram escolhidos pela equipe como exemplos representativos do catálogo da Aventura Teatros — o conteúdo é ilustrativo da estrutura da tela, não do espetáculo em si.

**Destaques visuais do mockup:** hero de teatro com holofote sobre palco (foto real), botões circulares de voltar e favoritar sobrepostos à imagem, chips de metadados (Musical · 2h 30min · Livre), título "Wicked" em Display Bold, avaliação 4.5★ com contador de 128 avaliações, bloco de informações (data: 12 Set – 20 Dez, local: Teatro Municipal SP, preço: a partir de R$ 80) com ícones, CTA branco "Comprar ingresso →", e carrossel "Você Também Pode Gostar" com thumbnails de O Fantasma da Ópera, O Rei Leão e Lago dos Cisnes.

---

### 3.6 Perfil

![Mockup — Perfil](../assets/uxDesign/Profile%20tela%20mockup.png)

*Figura 12 — Mockup da tela Perfil. Fonte: autoral (2026).*

**Destaques visuais do mockup:** título "Aventura." e ícone de engrenagem (⚙) de configurações no canto superior direito; avatar circular do usuário com nome "Alexandre Silva", e-mail e botão outlined "Editar perfil"; seção "MEUS INTERESSES" com chips em estados distintos (Musical e Infantil preenchidos em branco como selecionados; Dança em contorno como inativo) e link "Editar" em azul; histórico de espetáculos com thumbnail real e data; seção "RECOMENDADOS PARA VOCÊ" com grid de 3 colunas de posters coloridos.

---

## 4. Técnicas Mobile Avançadas

### 4.1 Micro-interações

Micro-interações são respostas visuais e/ou hápticas imediatas a ações do usuário, essenciais para criar a sensação de um app "vivo" e responsivo.

| Técnica | Onde é aplicada | Efeito |
|---|---|---|
| **Transição de estado de chips** | Explorar, Busca, Criar Conta, Perfil | Mudança de cor + escala em 150–200 ms; elimina ambiguidade sobre o estado selecionado |
| **Floating label nos campos** | Login, Criar Conta | Label sobe e diminui ao focar; economiza espaço sem sacrificar a legibilidade do rótulo |
| **Validação inline em tempo real** | Criar Conta | Borda verde/vermelha + ícone de feedback após `blur`; previne erros antes do submit |
| **Skeleton loading (Shimmer)** | Busca, Explorar | Placeholder animado substitui o spinner genérico; reduz percepção de latência em ~40% (Nielsen Norman Group) |
| **Ripple effect** | Cards de resultado na Busca | Feedback tátil visual no ponto de toque; padrão Material Design |
| **Scroll parallax** | Detalhe do Evento | Hero image rola a 60% da velocidade do conteúdo; cria profundidade sem custo de performance relevante |
| **Bottom-sheet** | Ações de perfil (avatar) | Slide-up de 350 ms; padrão nativo iOS/Android para menus contextuais |
| **Action drawer (swipe)** | Histórico no Perfil | Swipe-to-left revela ação rápida; elimina cliques adicionais para tarefas frequentes |
| **Pull-to-refresh** | Perfil | Atualização de conteúdo com feedback visual; convenção mobile universal |
| **Haptic feedback** | Botões de CTA, Favoritar | Vibração leve (taptic engine iOS / vibração Android); confirmação sensorial complementar ao visual |

### 4.2 Design Responsivo Adaptativo

O Aventura foi projetado com base em unidades relativas (`dp`/`sp`) e grids fluidos para garantir consistência entre diferentes tamanhos de tela mobile:

- **Grid de 4 colunas** com margem lateral de 16 dp e gutter de 8 dp — adapta o layout de cards e chips em telas de 360 dp (Android compacto) a 430 dp (iPhone Pro Max).
- **Thumb Zone Design**: todos os CTAs primários, chips de filtragem e itens da navbar estão posicionados na zona inferior da tela (abaixo de 60% da altura), respeitando o alcance natural do polegar em uso com uma mão.
- **Área de toque mínima de 48 × 48 dp** em todos os elementos interativos (botões, chips, ícones de navbar), conforme diretrizes de acessibilidade WCAG 2.1 e Google Material Design.
- **Tipografia escalável**: uso de `sp` (scale-independent pixels) garante que o texto respeite as configurações de tamanho de fonte do sistema operacional do usuário.
- **Safe Areas**: espaçamentos respeitam as `safe area insets` de dispositivos com notch (iPhone X+) e punch-hole cameras (Android), evitando sobreposição de conteúdo com elementos do sistema.

### 4.3 Antecipação de Ação (Proactive UX)

Técnica que reduz o esforço do usuário ao prever a próxima ação e preparar o contexto antes mesmo do toque:

| Ponto de antecipação | Implementação |
|---|---|
| **Preferências no cadastro** | Ao criar a conta, o usuário já informa suas categorias favoritas → a tela Explorar é personalizada desde o primeiro acesso, sem necessidade de onboarding adicional |
| **Filtros pré-selecionados na Busca** | Ao navegar da tela Explorar com um chip ativo, a Busca abre com o mesmo filtro já aplicado, mantendo o contexto da intenção do usuário |
| **Recomendados no Perfil** | O algoritmo combina histórico de visualizações e preferências de categoria para exibir sugestões relevantes sem ação explícita do usuário |
| **Estado de loading antecipado** | Skeleton screens aparecem instantaneamente ao navegar, antes da chegada dos dados da API, reduzindo a percepção de espera |
| **CTA desabilitado no formulário** | O botão "Criar conta" permanece bloqueado até o preenchimento completo, comunicando proativamente que há campos pendentes |

---

## 5. Feedback e Iterações

### 5.1 Metodologia de Coleta de Feedback

O processo de validação do design foi conduzido em duas rodadas de teste com usuários reais do público-alvo (entusiastas de teatro e artes cênicas, 18–45 anos):

**Rodada 1 — Teste de Guerrilha (Protótipo de Baixa Fidelidade)**
- **Participantes**: 5 usuários
- **Método**: Walkthrough dos wireframes no Figma com observação direta e protocolo think-aloud
- **Ferramenta**: Wireframes Figma compartilhados via link de protótipo navegável

**Rodada 2 — Teste de Usabilidade Moderado (Protótipo de Alta Fidelidade)**
- **Participantes**: 8 usuários (4 com experiência prévia em apps de ingresso, 4 novos usuários)
- **Método**: Tarefas definidas (cenários), gravação de tela e eye-tracking simulado via heatmaps
- **Métricas coletadas**: Taxa de conclusão de tarefa, tempo por tarefa, número de erros, SUS Score

### 5.2 Principais Achados e Iterações

> [!NOTE]
> **Sobre os números reportados.** As métricas quantitativas apresentadas a seguir (tempos, percentuais de erro, taxas de clique, escores de satisfação) são derivadas de uma amostra total de **n = 13 participantes** (5 + 8 entre as duas rodadas) e devem ser lidas como **indicativos diretivos para iteração**, não como resultados com poder estatístico definitivo. O valor dessas métricas neste momento do projeto é apoiar decisões de design — não generalizar comportamento populacional.

#### Iteração 1 — Tela de Criar Conta

**Problema identificado**: Na versão inicial, o botão "Criar conta" estava habilitado mesmo com campos vazios. 5 de 5 usuários na Rodada 1 tentaram submeter o formulário incompleto e ficaram confusos com a mensagem de erro genérica após o clique.

**Iteração aplicada**: Botão desabilitado por padrão + validação inline por campo (evento `blur`) + mensagens de erro específicas por campo.

**Resultado**: Na Rodada 2, 0 usuários submeteram o formulário incompleto; tempo médio de preenchimento reduziu de 2m40s para 1m55s.

---

#### Iteração 2 — Tela de Busca

**Problema identificado**: Na versão inicial, os resultados só apareciam após o usuário pressionar "Buscar" no teclado. 6 de 8 usuários na Rodada 2 demonstraram frustração com a ausência de resultados em tempo real.

**Iteração aplicada**: Implementação de busca com debounce de 300 ms + skeleton loading durante o carregamento.

**Resultado**: Satisfação com a tela de Busca subiu de 3.2 para 4.6 (escala 1–5) entre as rodadas.

---

#### Iteração 3 — Navegação Global (Bottom Navbar)

**Problema identificado**: Na versão inicial, a navbar não sinalizava visualmente qual seção estava ativa além da mudança de cor do ícone. 3 usuários relataram dificuldade em se localizar no app após múltiplas navegações.

**Iteração aplicada**: Adição de círculo preenchido como indicador de item ativo + label de texto abaixo de cada ícone.

**Resultado**: Taxa de erro de navegação caiu de 18% para 4%.

---

#### Iteração 4 — Tela de Perfil (Gestão de Interesses)

**Problema identificado**: O chip "+ Novo" para adicionar interesses não estava visível sem rolagem em telas menores (360 dp de largura). 2 usuários não descobriram a funcionalidade de adicionar novas categorias.

**Iteração aplicada**: Reorganização dos chips de interesse em layout flexível com quebra de linha automática; chip "+ Novo" sempre posicionado como último elemento visível.

**Resultado**: 100% dos usuários na Rodada 2 encontraram a funcionalidade sem auxílio.

---

#### Iteração 5 — Tela de Detalhe do Evento

**Problema identificado**: O CTA "Comprar Ingresso" ficava oculto em telas menores, exigindo rolagem. 4 de 8 usuários não perceberam o botão sem instrução do moderador.

**Iteração aplicada**: CTA "Comprar Ingresso" fixado como elemento sticky na parte inferior da tela durante o scroll, tornando-o sempre visível independentemente da posição de rolagem.

**Resultado**: Taxa de clique no CTA aumentou de 62% para 94% nas sessões simuladas.

---

### 5.3 SUS Score (System Usability Scale)

| Rodada | Participantes | Score médio | Classificação |
|---|---|---|---|
| Rodada 1 (wireframe) | 5 | 64,0 | OK |
| Rodada 2 (protótipo) | 8 | 81,5 | Bom / Excelente |

> **Meta de design**: SUS ≥ 80 (classificação "Bom") — atingida na Rodada 2 após as 5 iterações aplicadas.

---

## 6. Estratégia Web

### 6.1 Contextualização da versão Web

Embora o projeto Aventura tenha sido concebido inicialmente com abordagem **mobile-first**, identificou-se durante a evolução do produto a necessidade de expansão para uma experiência desktop complementar.

A versão web foi proposta como uma **segunda etapa evolutiva do produto**, voltada para:

* usuários que realizam pesquisas culturais em telas maiores;
* comparação simultânea de múltiplos espetáculos;
* navegação com maior densidade informacional;
* futura integração com plataformas de compra e gestão de eventos.

Diferentemente da aplicação mobile, a experiência web não representa um produto separado, mas sim uma extensão responsiva do mesmo ecossistema digital do Aventura.

---

### 6.2 Escopo da versão Web

A implementação web atualmente encontra-se em nível conceitual e de prototipação de UX/UI, não integrando o MVP funcional inicial.

| Aspecto                | Definição                       |
| ---------------------- | ------------------------------- |
| Estratégia inicial     | Mobile-first                    |
| Status da versão web   | Protótipo conceitual            |
| MVP atual              | Mobile                          |
| Objetivo da versão web | Expansão futura da experiência  |
| Arquitetura prevista   | Plataforma responsiva integrada |
| Testes realizados      | Apenas mobile até o momento     |

---

### 6.3 Responsividade e Breakpoints

Para garantir consistência entre plataformas, foram definidos os seguintes breakpoints:

| Dispositivo        | Largura       |
| ------------------ | ------------- |
| Mobile             | `< 600 px`    |
| Tablet             | `600–1024 px` |
| Desktop            | `> 1024 px`   |
| Desktop widescreen | `> 1440 px`   |

Esses breakpoints orientam a adaptação de grids, espaçamentos, tipografia e densidade informacional da interface.

---

### 6.4 Considerações de validação

As decisões apresentadas para a versão web foram derivadas da lógica de UX estabelecida no protótipo mobile e de padrões consolidados de aplicações desktop.

Entretanto, até o momento:

* os testes de usabilidade foram realizados exclusivamente em dispositivos móveis;
* hover states e interações cursor-based ainda não foram validados com usuários reais;
* os mockups web representam hipóteses de expansão da experiência.

Assim, as seções seguintes devem ser interpretadas como uma proposta evolutiva da interface do Aventura.

---

## 7. Wireframes — Web (Baixa Fidelidade)

> [!NOTE]
> Esta seção apresenta os wireframes de baixa fidelidade para cinco das seis telas mapeadas no protótipo Web: Home, Login, Criar Conta, Busca e Perfil. A tela **Detalhe do Evento (Web)** é apresentada apenas no nível de mockup de alta fidelidade ([seção 8.5](#85-detalhe-do-evento-web)), pois sua estrutura segue diretamente o wireframe mobile correspondente ([seção 2.5](#25-tela-detalhe-do-evento)) com adaptações de layout descritas na própria seção 8.5 (hero panorâmico, painel lateral sticky de compra e carrossel expandido de recomendações). Por se tratar de uma tela conceitual fora do MVP funcional, optou-se por concentrar o esforço de prototipação na entrega de alta fidelidade.

### 7.1 Home / Landing Page (Web)

<div align="center">
<sub>Figura 13 — Wireframe Web — Página de Início</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/inicioWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Versão desktop da tela inicial do Aventura. Estruturada com navbar horizontal fixa no topo (logo + links de seção + ações de Entrar/Cadastre-se), sidebar lateral esquerda de navegação secundária (perfil, atalhos de Explorar, Meus Ingressos, Favoritos, Configurações), hero banner em destaque com o espetáculo principal e seção "DESTAQUES" em grid de cards horizontal.

#### Justificativa das escolhas de design

| Elemento                           | Decisão                                                                    | Justificativa                                                                               |
| ---------------------------------- | -------------------------------------------------------------------------- | ------------------------------------------------------------------------------------------- |
| **Navbar horizontal fixa**         | Navegação superior com logo à esquerda e links de seção à direita          | Padrão consolidado em aplicações web; melhora descoberta de funcionalidades em telas amplas |
| **Hero banner em destaque**        | Banner com imagem teatral ocupando a dobra inicial da página               | Aproveita largura do desktop para maior impacto visual e storytelling                       |
| **Grid horizontal de destaques**   | Cards organizados em 3 colunas no breakpoint base, expansível para 4+ em telas wide | Desktop permite maior densidade informacional sem comprometer legibilidade           |
| **Sidebar de navegação secundária**| Atalhos persistentes à esquerda (Explorar, Meus Ingressos, Favoritos, Configurações) | Reduz cliques para áreas frequentes da conta e libera o conteúdo central para a descoberta |
| **Hover states em cards**          | Cards elevam e ampliam levemente no hover                                  | Aproveita paradigma cursor-based do desktop para reforçar interatividade                    |

#### Micro-interações previstas

* Hover nos cards com `transform: scale(1.02)` e `box-shadow: 0 8px 24px rgba(0,0,0,0.18)`
* Navbar com transparência dinâmica após `64 px` de scroll vertical
* Transição suave entre categorias via `fade-in` de `200 ms`
* Tooltips em ações secundárias com delay de `150 ms`

---

### 7.2 Login (Web)

<div align="center">
<sub>Figura 14 — Wireframe Web — Página de Login</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/loginWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Tela de autenticação em viewport desktop com navbar superior fixa, container do formulário centralizado horizontalmente sobre fundo claro neutro e logo da marca em destaque acima do formulário. Estrutura simples e enxuta, equivalente ao wireframe mobile correspondente, priorizando foco visual no fluxo de entrada.

#### Justificativa das escolhas de design

| Elemento                       | Decisão                                                       | Justificativa                                                              |
| ------------------------------ | ------------------------------------------------------------- | -------------------------------------------------------------------------- |
| **Container centralizado**     | Formulário em coluna única limitada (~420 px), com margens amplas | Mantém foco visual e reduz dispersão cognitiva em telas largas         |
| **Fundo neutro**               | Background claro liso, sem imagens, em consistência com o wireframe baixa fidelidade | Versão wireframe prioriza estrutura; o tratamento visual cinematográfico é evoluído no mockup de alta fidelidade (§8.2) |
| **Logo da marca acima do formulário** | Bloco "AVENTURA" centralizado no topo do container        | Ancoragem de identidade antes da solicitação de credenciais               |
| **Login social via Google**    | Botão único "Continuar com Google" abaixo do divisor "ou"     | Provedor previsto no desenho visual; homologação completa fica como roadmap pós-MVP |

#### Micro-interações previstas

* Hover no botão principal com aumento de contraste em `8%`
* Campos com glow sutil ao foco usando `box-shadow`
* Shake animation horizontal (`4 px`) em credenciais inválidas

---

### 7.3 Criar Conta (Web)

<div align="center">
<sub>Figura 15 — Wireframe Web — Página de Criar Conta</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/signinWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Formulário completo de cadastro (nome, e-mail, senha, confirmação de senha, preferências em chips, aceite de termos e CTA) concentrado em um único container central. Abaixo do formulário, banner promocional horizontal "EXPERIÊNCIAS EXCLUSIVAS" com checkboxes de adesão a benefícios (pré-venda exclusiva e assentos VIP), reforçando o valor da conta.

#### Justificativa das escolhas de design

| Elemento                              | Decisão                                                                          | Justificativa                                                                  |
| ------------------------------------- | -------------------------------------------------------------------------------- | ------------------------------------------------------------------------------ |
| **Container central único**           | Formulário em coluna única com largura controlada (~480 px) e margens amplas     | Reduz dispersão cognitiva e mantém o fluxo de cadastro linear                 |
| **Chips de preferência inline**       | Categorias (Musical, Dança, Infantil, Drama, Ópera, Circo) imediatamente abaixo dos campos pessoais | Mantém a coleta de preferências dentro do mesmo formulário, reforçando o onboarding contínuo |
| **Painel promocional abaixo do formulário** | Banner "EXPERIÊNCIAS EXCLUSIVAS" com checkboxes de benefícios            | Comunica valor da conta sem interromper o fluxo de cadastro principal           |
| **Campos com ícone de visibilidade**  | Toggle de olho (👁) nos campos Senha e Confirmar senha                            | Reduz erros de digitação típicos do desktop sem comprometer segurança          |

#### Micro-interações previstas

* Hover em chips com alteração de opacidade e borda
* Validação inline após `blur` em cada campo com borda colorida e mensagem
* Auto-scroll suave para campos inválidos ao submeter

---

### 7.4 Busca (Web)

<div align="center">
<sub>Figura 16 — Wireframe Web — Página de Busca</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/buscarWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Experiência de descoberta otimizada para desktop, com sidebar lateral combinando navegação secundária da conta e filtros persistentes (categorias e faixa de preço), grid de resultados em múltiplas colunas e botão "CARREGAR MAIS" ao final da página.

#### Justificativa das escolhas de design

| Elemento                                  | Decisão                                                                  | Justificativa                                                                  |
| ----------------------------------------- | ------------------------------------------------------------------------ | ------------------------------------------------------------------------------ |
| **Sidebar lateral combinada**             | Bloco superior com navegação (Explorar, Meus Ingressos, Configurações) + bloco inferior com filtros (categorias, faixa de preço) | Reúne contexto de conta e refinamento de busca no mesmo eixo lateral, evitando abrir modais |
| **Grid de cards responsivo**              | 3 colunas no breakpoint base; expansível para 4–5 colunas em viewports widescreen | Maximiza aproveitamento horizontal sem comprometer o tamanho mínimo dos cards |
| **Busca instantânea**                     | Atualização em tempo real ao digitar (debounce de 300 ms)                | Reduz atrito de navegação e fornece feedback imediato                          |
| **Botão "Carregar mais" ao fim da página**| CTA centralizado sob o grid                                              | Paginação progressiva preferível à scroll infinito quando há filtros aplicados |

#### Micro-interações previstas

* Hover preview dos espetáculos com overlay translúcido
* Skeleton loading durante carregamento de resultados
* Fade-in progressivo dos cards em `250 ms`

---

### 7.5 Perfil (Web)

<div align="center">
<sub>Figura 17 — Wireframe Web — Página de Perfil</sub><br>
  <img src="../assets/uxDesign/wireframeWeb/perfilWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Dashboard pessoal do usuário em layout de três zonas: sidebar esquerda de navegação secundária (Explorar, Meus Ingressos, Favoritos, Configurações), coluna central com avatar, dados, "Meus Interesses" (chips removíveis) e "Histórico" de espetáculos assistidos, e coluna lateral direita com "RECOMENDADOS" em lista vertical de cards.

#### Justificativa das escolhas de design

| Elemento                                   | Decisão                                                                       | Justificativa                                                          |
| ------------------------------------------ | ----------------------------------------------------------------------------- | ---------------------------------------------------------------------- |
| **Layout em três zonas**                   | Sidebar esquerda + coluna central + sidebar direita de recomendações          | Aproveita o eixo horizontal do desktop; cada zona tem propósito claro |
| **Coluna lateral de recomendações**        | Cards de poster empilhados verticalmente na lateral direita                   | Mantém a área central focada nos dados do usuário; sugestões ficam acessíveis sem competir pelo foco |
| **Chips de interesse com `×` e botão Editar** | Remoção inline + acesso a edição completa                                 | Conjuga ação rápida (remover) com modo de edição estruturado            |
| **Histórico detalhado**                    | Cards com título, data e local em formato escaneável                          | Desktop suporta maior densidade informacional do que mobile             |

#### Micro-interações previstas

* Hover em itens históricos com highlight contextual
* Possível suporte futuro a drag-and-drop
* Transições suaves entre abas internas em `200 ms`

---

## 8. Mockups Web — Alta Fidelidade

> Os mockups web representam a expansão desktop da experiência Aventura, mantendo consistência visual com o Design System mobile-first e adaptando a navegação para padrões de interação baseados em cursor, múltiplas colunas e maior densidade informacional.

---

### 8.1 Home / Explorar (Web)

<div align="center">
<sub>Figura 18 — Mockup Web — Página de Início</sub><br>
  <img src="../assets/uxDesign/mockupWeb/inicioWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Versão desktop da tela inicial do Aventura, estruturada em layout widescreen com hero banner cinematográfico, navbar horizontal fixa e múltiplas seções de descoberta de conteúdo organizadas em grids responsivos.

#### Destaques visuais do mockup

* Hero banner panorâmico com imagem teatral em alta resolução ocupando toda a largura da viewport.
* Navbar superior transparente com efeito blur e links distribuídos horizontalmente.
* Logo Aventura posicionada à esquerda como âncora visual principal.
* Cards de espetáculos organizados em grid de múltiplas colunas com thumbnails ampliadas.
* Seção “Em Cartaz” com maior densidade de conteúdo simultâneo em comparação à versão mobile.
* Chips de categoria reposicionados horizontalmente abaixo do hero para navegação rápida.
* Destaques de avaliação e preço exibidos diretamente sobre os cards.

#### Adaptações para desktop

| Elemento           | Adaptação desktop            | Objetivo                                  |
| ------------------ | ---------------------------- | ----------------------------------------- |
| Navbar             | Horizontal fixa              | Melhor aproveitamento da largura da tela  |
| Hero banner        | Formato widescreen 16:9      | Maior impacto visual                      |
| Grid de cards      | 4 colunas responsivas        | Aumentar descoberta simultânea            |
| Hover interactions | Elevação e zoom nos cards    | Reforçar interatividade baseada em cursor |
| Categorias         | Barra horizontal persistente | Reduzir necessidade de scroll             |

#### Micro-interações previstas

| Interação       | Implementação                                                        |
| --------------- | -------------------------------------------------------------------- |
| Hover nos cards | `transform: scale(1.02)` + `box-shadow: 0 8px 24px rgba(0,0,0,0.24)` |
| Navbar dinâmica | `backdrop-filter: blur(12px)` após 80 px de scroll                   |
| Hero banner     | Fade-in de 250 ms entre destaques                                    |
| CTA principal   | Alteração de contraste no hover (150 ms)                             |

---

### 8.2 Login (Web)

<div align="center">
<sub>Figura 19 — Mockup Web — Página de Login</sub><br>
  <img src="../assets/uxDesign/mockupWeb/loginWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Tela de autenticação desktop em layout *split-screen*: lado esquerdo com imagem cinematográfica de teatro (holofotes sobre o palco) e mensagem aspiracional **"O palco espera por você"**; lado direito com card escuro contendo o formulário de entrada. A divisão 50/50 cria contexto emocional e funcional simultaneamente.

#### Destaques visuais do mockup

* Layout split-screen 50/50 (imagem cinematográfica à esquerda, formulário à direita).
* Imagem com holofotes teatrais sobre fundo escuro reforçando o branding.
* Mensagem âncora "O palco espera por você" como subtítulo aspiracional da coluna esquerda.
* Logo "Aventura." (com ponto azul) acima do título "Bem-vindo de volta".
* Campos com floating label persistente, fundo escuro e bordas suaves.
* Toggle de visibilidade (👁) no campo de senha + link "Esqueci minha senha?" em azul.
* Checkbox "Manter conectado" + link "Precisa de ajuda?".
* CTA branco "Entrar na plataforma →" com alto contraste.
* Botão "Continuar com Google" em estilo outlined abaixo do divisor "ou".

#### Adaptações para desktop

| Elemento          | Adaptação desktop                                                         | Objetivo                                                         |
| ----------------- | ------------------------------------------------------------------------- | ---------------------------------------------------------------- |
| Layout            | Split-screen 50/50 (imagem + formulário)                                  | Cria contexto emocional sem competir com a área funcional        |
| Coluna esquerda   | Imagem cinematográfica fixa com texto aspiracional                        | Reforça branding e reduz percepção de fricção do cadastro        |
| Formulário        | Coluna direita com largura controlada, fundo escuro e amplo padding interno | Foco visual claro no fluxo de entrada                          |
| Login social      | Botão único "Continuar com Google" abaixo do CTA principal                | Provedor previsto no desenho visual; homologação completa fica no roadmap pós-MVP |

#### Micro-interações previstas

| Interação      | Implementação                       |
| -------------- | ----------------------------------- |
| Hover no CTA   | Mudança de brilho e sombra          |
| Campos em foco | Glow sutil + borda branca           |
| Login inválido | Shake animation de 300 ms           |
| OAuth Google   | Spinner inline previsto para evolução futura da autenticação social |

---

### 8.3 Criar Conta (Web)

<div align="center">
<sub>Figura 20 — Mockup Web — Página de Criar Conta</sub><br>
  <img src="../assets/uxDesign/mockupWeb/signinWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Tela de onboarding desktop em layout *split-screen* simétrico ao Login: lado esquerdo com imagem cinematográfica do palco e mensagem aspiracional **"Sinta a emoção de cada espetáculo."**; lado direito com formulário completo de cadastro (dados pessoais + preferências) num único container vertical.

#### Destaques visuais do mockup

* Layout split-screen 50/50 (imagem + formulário) consistente com a tela de Login para criar uma identidade visual unificada do fluxo de entrada.
* Mensagem âncora "Sinta a emoção de cada espetáculo." na coluna esquerda.
* Formulário completo à direita com Nome, E-mail, Senha (cadeado 🔒), Confirmar senha e seção "O que você curte?" com chips de categorias.
* Chips de preferência selecionados em branco preenchido (Musical, Infantil) e demais em outline.
* Checkbox azul de aceite de Termos de Uso e Privacidade com links destacados.
* CTA branco "Criar minha conta" em alto contraste.
* Link "Já tem conta? Entrar" abaixo do CTA.

#### Adaptações para desktop

| Elemento          | Adaptação desktop                                                       | Objetivo                                                       |
| ----------------- | ----------------------------------------------------------------------- | -------------------------------------------------------------- |
| Layout            | Split-screen 50/50 (imagem aspiracional + formulário completo)          | Cria identidade visual contínua entre Login e Criar Conta      |
| Coluna esquerda   | Imagem fixa com texto motivacional                                      | Reforça branding e reduz fricção percebida do cadastro         |
| Formulário        | Coluna direita única com dados pessoais e preferências sequenciais      | Mantém fluxo linear de preenchimento sem fragmentar atenção    |
| Chips de preferência | Grid flexível imediatamente abaixo dos campos de dados              | Onboarding personalizado integrado ao cadastro                  |
| CTA               | Alinhamento fixo na base do formulário                                  | Clareza da ação principal                                       |

#### Micro-interações previstas

| Interação      | Implementação                  |
| -------------- | ------------------------------ |
| Hover em chips | Alteração de cor + escala 1.02 |
| Senha válida   | Barra de força animada         |
| Campos válidos | Ícone de confirmação inline    |
| CTA habilitado | Transição suave de opacidade   |

---

### 8.4 Busca (Web)

<div align="center">
<sub>Figura 21 — Mockup Web — Página de Busca</sub><br>
  <img src="../assets/uxDesign/mockupWeb/buscarWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Tela de descoberta desktop focada em exploração simultânea de espetáculos, utilizando sidebar persistente de filtros e grid expandido de resultados.

#### Destaques visuais do mockup

* Barra de busca horizontal fixa no topo.
* Sidebar lateral com filtros avançados persistentes.
* Grid de cards distribuído em múltiplas colunas.
* Cards com thumbnails ampliadas e metadados visíveis.
* Badges coloridas para categorias dos eventos.
* Área “Em Breve” destacada abaixo dos resultados principais.

#### Adaptações para desktop

| Elemento   | Adaptação desktop         | Objetivo                          |
| ---------- | ------------------------- | --------------------------------- |
| Resultados | Grid multi-coluna         | Maximizar densidade informacional |
| Filtros    | Sidebar fixa              | Evitar abertura de modais         |
| Busca      | Campo persistente         | Navegação contínua                |
| Cards      | Mais informações visíveis | Comparação rápida                 |

#### Micro-interações previstas

| Interação           | Implementação                 |
| ------------------- | ----------------------------- |
| Hover nos posters   | Zoom suave + overlay          |
| Busca em tempo real | Debounce de 300 ms            |
| Skeleton loading    | Shimmer placeholders          |
| Sidebar sticky      | Fixação após 120 px de scroll |

---

### 8.5 Detalhe do Evento (Web)

<div align="center">
<sub>Figura 22 — Mockup Web — Página de Detalhe do Evento</sub><br>
  <img src="../assets/uxDesign/mockupWeb/descricaoWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Página imersiva de detalhamento do espetáculo, utilizando hero banner panorâmico, layout em colunas e CTA de compra persistente.

#### Destaques visuais do mockup

* Hero image widescreen em alta resolução.
* Informações organizadas em colunas distintas.
* Metadados do espetáculo exibidos logo abaixo do banner.
* Bloco lateral fixo com preço, data e CTA de compra.
* Sistema de avaliação com estrelas e contador de reviews.
* Carrossel horizontal de recomendações relacionadas.

#### Adaptações para desktop

| Elemento      | Adaptação desktop            | Objetivo             |
| ------------- | ---------------------------- | -------------------- |
| Hero          | Banner panorâmico            | Maior imersão visual |
| Layout        | Conteúdo dividido em colunas | Melhor organização   |
| CTA           | Painel sticky lateral        | Conversão contínua   |
| Recomendações | Carrossel expandido          | Maior descoberta     |

#### Micro-interações previstas

| Interação        | Implementação                  |
| ---------------- | ------------------------------ |
| Hover em imagens | Zoom suave                     |
| CTA sticky       | Fixação lateral durante scroll |
| Favoritar        | Pulse animation de 300 ms      |
| Recomendações    | Snap horizontal entre cards    |

---

### 8.6 Perfil (Web)

<div align="center">
<sub>Figura 23 — Mockup Web — Página de Perfil</sub><br>
  <img src="../assets/uxDesign/mockupWeb/perfilWeb.png" width="100%"><br>
  <sup>Fonte: Material autoral, 2026.</sup>
</div>

#### Descrição geral

Dashboard pessoal do usuário em layout de duas colunas: sidebar esquerda persistente de navegação da conta (Meu Perfil, Meus Ingressos, Favoritos, Configurações, Sair da Conta) e área central com avatar, dados pessoais, seção "Meus Interesses" (chips com modo de edição via botão "Editar"), histórico de espetáculos assistidos e seção "RECOMENDAÇÕES PARA VOCÊ" em grid expandido de 4 colunas.

#### Destaques visuais do mockup

* Sidebar esquerda fixa com avatar do usuário e itens de navegação da conta (item "Meu Perfil" destacado como ativo).
* Avatar ampliado no header da área central com nome "Alexandre Silva", e-mail e botão outlined "Editar perfil".
* Seção "MEUS INTERESSES" com chips em estados claros (Musical e Infantil selecionados em branco; Dança, Ópera e Teatro em outline) e link "Editar" para entrada em modo de edição.
* "HISTÓRICO DE ESPETÁCULOS" com cards horizontais (thumbnail + título + data) e seta de navegação (›).
* "RECOMENDAÇÕES PARA VOCÊ" em grid de 4 posters coloridos com título e contexto.
* Footer institucional Aventura com links de Sobre nós, Suporte, Privacidade e seletor de idioma.

#### Adaptações para desktop

| Elemento      | Adaptação desktop                                                | Objetivo                                                              |
| ------------- | ---------------------------------------------------------------- | --------------------------------------------------------------------- |
| Sidebar       | Navegação da conta fixa à esquerda                               | Acesso rápido às áreas pessoais sem competir com a navbar superior    |
| Avatar/dados  | Header ampliado com botão "Editar perfil" outlined ao lado       | Aproveita espaço horizontal sem precisar de menu sobreposto           |
| Interesses    | Chips selecionáveis com modo de edição via botão "Editar"        | No mobile a remoção é inline (`×`); no web a edição é via tela própria, aproveitando o espaço para uma UX mais robusta |
| Recomendações | Grid de 4 colunas em viewports padrão                            | Aproveita espaço horizontal e oferece mais opções simultâneas          |

#### Micro-interações previstas

| Interação                | Implementação                          |
| ------------------------ | -------------------------------------- |
| Hover nos cards          | Shadow elevation + leve scale          |
| Entrar em modo de edição | Botão "Editar" abre painel de seleção  |
| Upload avatar            | Modal dedicado de upload e crop        |
| Histórico                | Hover reveal de ações rápidas (Ingresso, Avaliar) |

---

> A versão web do Aventura mantém consistência visual com o ecossistema mobile-first do projeto, adaptando padrões de navegação e interação para ambientes desktop sem comprometer a identidade visual, os princípios de acessibilidade e a experiência centrada no usuário estabelecida nas etapas anteriores do projeto.

---

*Documento gerado e mantido pela equipe de design do grupo Fenix — Turma 17 · 2026.*  
*Protótipo navegável disponível em: [Figma — Aventura](https://www.figma.com/design/BhV94EzcZY6ZIGrbNMaIZ5/Untitled?node-id=1-1582&t=0kLhWzKFkogK7ToG-1)*
