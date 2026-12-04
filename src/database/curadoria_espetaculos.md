# Curadoria de espetaculos para o MVP mobile

Data da revisao: Sprint 4, revisao de escopo da issue "Curar dados dos espetaculos exibidos no mobile".

## Objetivo da curadoria

Selecionar os espetaculos que serao exibidos no MVP mobile e organizar as informacoes publicas necessarias para preencher Home, Busca e Detalhes em uma proxima task. Este arquivo e somente documentacao de curadoria: nao altera banco, seed, SQL, API, DTOs, contratos, backend, frontend ou mobile.

## Criterio de selecao dos espetaculos

A selecao usa o dataset local como criterio de relevancia:

- Fonte local de selecao: `src/dataset/dataset_recomendacao.csv`.
- Agrupamento: volume de interacoes por `item_id`.
- Cruzamento de nomes: `src/dataset/item_id_mapping.csv`.
- Ordenacao: maiores volumes de interacao.
- Recorte: 50 espetaculos para o MVP mobile.

O dataset local define selecao, relevancia, genero predominante, teatro predominante e periodo observado. Ele nao foi usado como fonte publica para duracao, classificacao indicativa, link de compra, imagem ou sinopse oficial.

## Quantidade selecionada

Foram selecionados 50 espetaculos.

## Campos obrigatorios

Campos organizados para cada espetaculo:

- titulo;
- descricao;
- genero;
- duracao;
- classificacao indicativa;
- teatro/local;
- periodo/data;
- link de compra;
- imagem;
- fonte principal;
- observacoes.

Quando um dado nao foi encontrado com fonte confiavel, o valor foi registrado como `Nao informado` e a pendencia ficou descrita nas observacoes.

## Fontes publicas permitidas

Fontes consideradas permitidas para complementar os dados:

- sites oficiais dos espetaculos, produtores, teatros ou companhias;
- ticketeiras e paginas de compra publicas;
- agendas culturais publicas;
- veiculos culturais e releases publicos;
- assets locais ja existentes no projeto, quando houver confianca de associacao ao espetaculo.

## Espetaculos selecionados

| Titulo | Descricao | Genero | Duracao | Classificacao indicativa | Teatro/local | Periodo/data | Link de compra | Imagem | Fonte principal | Observacoes |
|---|---|---|---|---|---|---|---|---|---|---|
| A Novica Rebelde | Musical estrelado por Larissa Manoela e Malu Rodrigues em versao brasileira inedita no Teatro Riachuelo Rio. | Espetaculo Musical | 3 horas | Livre | TEATRO RIACHUELO RJ | 2024-01-06 a 2024-12-05 | https://poltronavip.com/a-novica-rebelde-estreia-versao-inedita-no-teatro-riachuelo-rio-em-abril | assets/images/events/novica-rebelde.jpg | https://poltronavip.com/a-novica-rebelde-estreia-versao-inedita-no-teatro-riachuelo-rio-em-abril | Fonte publica traz servico, temporada, duracao, classificacao e venda; link de compra original estava atras de ancora externa. |
| Musical Hairspray | Musical da Broadway com trilha energetica, coreografias e narrativa sobre aceitacao, inclusao e respeito. | Espetaculo Musical | 180 minutos | 12 anos | TEATRO RIACHUELO RJ | 2021-01-12 a 2024-12-07 | https://agendaculturalriodejaneiro.com/events/musical-hairspray-no-teatro-riachuelo-rj/ | assets/images/events/hairspray.jpg | https://agendaculturalriodejaneiro.com/events/musical-hairspray-no-teatro-riachuelo-rj/ | Fonte publica informa duracao, classificacao, periodo e compra, mas nao e pagina oficial da Aventura. |
| Nossa Historia com Chico Buarque | Musical criado para celebrar a obra de Chico Buarque e sua relacao com mais de 50 anos da historia afetiva e politica do Brasil. | Show Musical | 150 minutos | 12 anos | TEATRO RIACHUELO RJ | 2024-01-09 a 2024-12-09 | https://www.sympla.com.br/produtor/armazemciadeteatro | https://sopacultural.com/wp-content/uploads/2024/08/Historia-de-Chico.jpg | https://sopacultural.com/nossa-historia-com-chico-buarque-no-teatro-riachuelo-no-rio/ | Fonte publica informa sinopse, duracao, classificacao e valores; compra indicada via Sympla no texto. |
| Clube da Esquina - Os Sonhos Nao Envelhecem | Musical em homenagem ao Clube da Esquina, movimento mineiro ligado a Milton Nascimento, Lo Borges e parceiros. | Show Musical | 120 minutos | 12 anos | TEATRO RIACHUELO RJ | 2022-01-10 a 2022-11-09 | https://sescmg.com.br/programacao/clube-da-esquina-os-sonhos-nao-envelhecem/ | Nao informado | https://sescmg.com.br/programacao/clube-da-esquina-os-sonhos-nao-envelhecem/ | Fonte publica de programacao informa duracao e classificacao; local difere do teatro predominante do dataset. |
| Prima Facie com Debora Falabella | Drama estrelado por Debora Falabella sobre Tessa, advogada criminalista confrontada pelo sistema de justica apos uma violencia sexual. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2024-01-06 a 2024-12-05 | Nao informado | Nao informado | https://pt.wikipedia.org/wiki/D%C3%A9bora_Falabella | Nao foi encontrada fonte publica de servico suficientemente completa no recorte; duracao, classificacao e compra pendentes. |
| Elis, A Musical | Musical biografico sobre Elis Regina, com direcao de Dennis Carvalho e recriacao de fases marcantes da carreira da cantora. | Espetaculo Musical | 2h15 | 12 anos | TEATRO RIACHUELO RJ | 2023-01-12 a 2024-12-10 | https://viventeandante.com/teatro-riachuelo-elis-a-musical/ | assets/images/events/elis-musical.jpg | https://viventeandante.com/teatro-riachuelo-elis-a-musical/ | Fonte publica informa producao da Aventura, Teatro Riachuelo, duracao e ingressos via Sympla; classificacao complementada por release publico. |
| Macacos | Espetaculo de Clayton Nascimento que parte de experiencias negras brasileiras para discutir racismo estrutural e violencia. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2024-03-15 a 2024-11-17 | Nao informado | Nao informado | Nao informado | Fonte publica completa nao encontrada nesta revisao; campos sensiveis permanecem pendentes para validacao manual. |
| Portatil | Espetaculo de improviso do grupo Porta dos Fundos/Portatil, com jogos cenicos e criacao ao vivo a partir da plateia. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-03-17 a 2024-11-08 | Nao informado | Nao informado | Nao informado | Fonte publica completa nao encontrada nesta revisao; dados de servico seguem pendentes. |
| A Cor Purpura, O Musical | Musical baseado na saga de Celie, abordando racismo, machismo, abuso de poder e violencia contra a mulher. | Espetaculo Musical | 165 minutos | 12 anos | TEATRO RIACHUELO RJ | 2022-01-14 a 2022-12-02 | https://bsbart.com.br/teatro/a-cor-purpura/ | assets/images/events/cor-purpura.jpg | https://bsbart.com.br/teatro/a-cor-purpura/ | Fonte publica informa sinopse, ficha tecnica, duracao, classificacao e compra; temporada consultada nao e a mesma do dataset RJ. |
| King Kong Fran | Espetaculo teatral selecionado pelo dataset por alto volume de interacoes. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-07-10 a 2024-10-01 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| Museu Nacional [Todas as Vozes do Fogo] | Evento selecionado pelo dataset local por relevancia, ligado ao titulo Museu Nacional [Todas as Vozes do Fogo]. | Outros | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-01-04 a 2023-09-04 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| A Ultima Sessao de Freud com Odilon Wagner e Marcello Airoldi | Peca de Mark St. Germain imagina um encontro entre Sigmund Freud e C.S. Lewis para debater fe, razao e sentido da vida. | Espetaculo Teatral | 90 minutos | 14 anos | TEATRO ADOLPHO BLOCH | 2024-04-10 a 2024-12-10 | https://www.freud.art.br | Nao informado | https://jprevistas.com/2024/09/a-ultima-sessao-de-freud-estreia-no-teatro-adolpho-bloch/ | Fonte publica informa Teatro Adolpho Bloch, temporada, venda online, duracao e classificacao. |
| Bibi - Uma Vida em Musical | Musical biografico que percorre fases da vida e carreira de Bibi Ferreira, da infancia aos grandes palcos. | Espetaculo Musical | 165 minutos | 10 anos | TEATRO RIACHUELO RJ | 2022-01-07 a 2023-12-06 | Nao informado | assets/images/events/bibi-musical.jpg | https://vejasp.abril.com.br/atracao/bibi-uma-vida-em-musical/ | Fonte publica informa duracao e recomendacao; fonte de compra especifica da temporada do dataset nao localizada. |
| Antes do Ano que Vem | Espetaculo teatral selecionado pelo dataset por relevancia entre eventos do MVP mobile. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2024-01-02 a 2024-12-01 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| Thiago Ventura - Modo Efetivo | Quarto show solo de Thiago Ventura, com humor de quebrada e abordagem irreverente de temas cotidianos. | Show Stand-Up | 70 a 80 minutos | Nao informado | TEATRO RIACHUELO RJ | 2021-07-05 a 2022-06-05 | https://theatrocentral.com.br/2022/07/18/thiago-ventura-se-apresenta-no-central-com-seu-show-solo-modo-efetivo/ | Nao informado | https://theatrocentral.com.br/2022/07/18/thiago-ventura-se-apresenta-no-central-com-seu-show-solo-modo-efetivo/ | Fonte publica informa descricao e duracao; classificacao nao foi localizada. |
| Vozes Negras - A Forca do Canto Feminino | Projeto musical que celebra cantoras e compositoras negras na historia da musica brasileira em formato de espetaculos tematicos. | Show Musical | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2022-02-06 a 2022-12-06 | https://www.ingresso.com/evento/vozes-negras | Nao informado | https://sopacultural.com/vozes-negras-canto-feminino/ | Fonte publica descreve formato e repertorio; compra localizada em pagina de ticketeira, sem duracao/classificacao publica confiavel. |
| Um Filme Argentino - com Leticia Colin e Michel Melamed | Espetaculo teatral com Leticia Colin e Michel Melamed selecionado pelo dataset por alto volume de interacoes. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2024-03-15 a 2024-12-04 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| Viva o Povo Brasileiro | Show musical selecionado pelo dataset local por relevancia para o MVP mobile. | Show Musical | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-01-09 a 2023-10-09 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| A Lista | Espetaculo teatral selecionado pelo dataset por relevancia para telas Home, Busca e Detalhes. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2021-11-27 a 2024-12-07 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| Moliere | Espetaculo teatral selecionado pelo dataset local entre os 20 titulos de maior interacao. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2022-01-10 a 2023-01-21 | Nao informado | Nao informado | Nao informado | Nao houve fonte publica confiavel localizada para complementar servico e sinopse. |
| Renato Albani em Novo Show | Show de stand-up selecionado pelo dataset local por volume de interacoes. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2024-05-06 a 2024-07-31 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Intimidade Indecente | Comedia romantica sobre cumplicidade e desafios de um casal maduro ao longo dos anos. | Espetaculo Teatral | 90 minutos | 14 anos | TEATRO RIACHUELO RJ | 2024-01-20 a 2024-11-02 | https://jprevistas.com/2023/12/eliane-giardini-e-marcos-caruso-voltam-ao-rio-com-a-comedia-intimidade-indecente/ | Nao informado | https://jprevistas.com/2023/12/eliane-giardini-e-marcos-caruso-voltam-ao-rio-com-a-comedia-intimidade-indecente/ | Fonte publica informa duracao, classificacao, Teatro Riachuelo e venda online. |
| Sra. Klein | Espetaculo teatral selecionado pelo dataset local por relevancia. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2023-03-08 a 2023-12-08 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Homem com H | Musical inspirado na vida e obra de Ney Matogrosso, selecionado por relevancia no dataset. | Espetaculo Musical | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-10-13 a 2023-12-10 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Dominguinhos - Isso Aqui Ta Bom Demais | Show musical em homenagem a Dominguinhos, selecionado pelo dataset local por interacoes. | Show Musical | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2021-01-09 a 2024-12-06 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Bruna Louise - Ela Ta Correndo Atras | Show de stand-up em que Bruna Louise combina experiencias pessoais, improviso e interacao com a plateia. | Show Stand-Up | 60 minutos | 16 anos | TEATRO RIACHUELO RJ | 2024-10-16 a 2024-12-06 | https://bileto.sympla.com.br/event/96874/d/270892/s/1850552 | https://agendaculturalriodejaneiro.com/wp-content/uploads/2024/09/BRUNA-LOUISE-ELA-TA-CORRENDO-ATRAS-NO-TEATRO-RIACHUELO-RJ.jpg | https://agendaculturalriodejaneiro.com/events/bruna-louise-ela-ta-correndo-atras-no-teatro-riachuelo-rj-2/ | Fonte publica informa Teatro Riachuelo, duracao, classificacao e link de compra via Sympla. |
| Sisifo | Espetaculo teatral selecionado pelo dataset local por relevancia. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-03-03 a 2023-12-03 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Afonso Padilha - Ninguem se Importa | Show solo de Afonso Padilha no formato stand-up comedy. | Show Stand-Up | Nao informado | 18 anos | TEATRO RIACHUELO RJ | 2024-07-08 a 2024-08-14 | https://www.ingresso.com/evento/afonso-padilha-stand-up-comedy | Nao informado | https://theatrocentral.com.br/2024/10/07/afonso-padilha-volta-ao-central-com-o-espetaculo-solo-ninguem-se-importa-no-central/ | Fonte publica informa classificacao e venda; duracao nao localizada. |
| Conto de Natal - Um Ballet de Dalal Achcar | Ballet natalino com musica, movimento e narrativa voltada a afeto, empatia, amizade e respeito. | Espetaculo de Danca | 75 minutos | Livre | TEATRO RIACHUELO RJ | 2021-09-12 a 2022-12-11 | https://bileto.sympla.com.br | Nao informado | https://infoteatro.com.br/peca/conto-de-natal-um-ballet-de-dalal-achcar/ | Fonte publica informa descricao, duracao, classificacao e link de compra via Sympla; local difere do dataset. |
| 4 Amigos | Espetaculo de humor selecionado pelo dataset local por relevancia. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2021-08-01 a 2021-10-01 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Stand Up Bruna Louise - Novo Show | Show de stand-up de Bruna Louise selecionado por relevancia no dataset. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2022-07-07 a 2022-07-21 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Rodrigo Marques - Estamos Vivos | Show de stand-up de Rodrigo Marques selecionado por relevancia no dataset. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2024-01-13 a 2024-12-01 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Rodrigo Marques em Paz de Darwin | Show de stand-up de Rodrigo Marques selecionado por relevancia no dataset. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-01-13 a 2023-12-01 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Loloucas - com Heloisa Perisse e Maria Clara Gueiros | Comedia com Heloisa Perisse e Maria Clara Gueiros selecionada pelo dataset local. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-04-08 a 2023-12-08 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Bee Gees Alive | Tributo musical que revive sucessos dos Bee Gees com caracterizacoes e performance cenica. | Show Musical | 90 minutos | 12 anos | TEATRO RIACHUELO RJ | 2024-02-22 a 2024-09-18 | https://www.ingresso.com/evento/bee-gees-alive | Nao informado | https://www.ingresso.com/evento/bee-gees-alive | Fonte de ticketeira informa Teatro Riachuelo, data, classificacao e compra; duracao complementada por fonte publica cultural. |
| Stand Up Bruna Louise - Burn Out | Show de stand-up de Bruna Louise selecionado pelo dataset local. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-06-14 a 2023-07-06 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Um Filme Argentino - com Leticia Colin e Michel Melamed [1] | Registro alternativo do espetaculo Um Filme Argentino no dataset local. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2024-01-03 a 2024-12-04 | Nao informado | Nao informado | Nao informado | Possivel duplicidade logica mantida para preservar legacy_item_id. |
| Zaquim | Musical brasileiro familiar com cancoes originais, danca, teatro e criacao coletiva. | Show Musical | 60 minutos | Livre | TEATRO PRUDENTIAL | 2021-02-11 a 2023-12-06 | https://bileto.sympla.com.br/event/68932/d/108634 | Nao informado | https://acapivaradeucria.com.br/2021/10/12/zaquim-teatro-prudential/ | Fonte publica informa realizacao da Aventura, Teatro Prudential, duracao, classificacao e compra via Sympla. |
| Renato Russo - O Musical | Monologo musical em que Bruce Gomlevsky interpreta Renato Russo e cancoes marcantes da Legiao Urbana. | Espetaculo Musical | 90 minutos | 12 anos | TEATRO PRUDENTIAL | 2021-05-20 a 2023-09-04 | Nao informado | assets/images/events/renato-russo.jpg | https://vejario.abril.com.br/atracao/renato-russo-o-musical/ | Fonte publica informa descricao, duracao e recomendacao; fonte de compra especifica nao localizada. |
| Afonso Padilha em E Agora? | Show solo de Afonso Padilha selecionado pelo dataset local. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-09-13 a 2023-09-20 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Noel Rosa: Coisa Nossa | Show musical sobre Noel Rosa selecionado por relevancia no dataset. | Show Musical | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2023-01-09 a 2023-10-09 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Quando Eu For Mae Quero Amar Desse Jeito - com Vera Fischer | Espetaculo teatral com Vera Fischer selecionado por relevancia no dataset. | Espetaculo Teatral | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2023-01-13 a 2023-12-02 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Eu de Voce | Show musical selecionado pelo dataset local por relevancia. | Show Musical | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2022-08-13 a 2022-12-08 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Detonautas 20 Anos - Acustico | Show acustico comemorativo da banda Detonautas selecionado pelo dataset local. | Show Musical | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-10-02 a 2024-04-30 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Cartas para Gonzaguinha, O Musical | Musical inspirado em Gonzaguinha selecionado pelo dataset local. | Espetaculo Musical | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2023-07-15 a 2023-09-07 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Quebra Cabeca - Em Busca da Peca que Falta | Espetaculo infantil selecionado pelo dataset local por relevancia. | Espetaculo Infantil | Nao informado | Nao informado | TEATRO ADOLPHO BLOCH | 2024-01-09 a 2024-11-08 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| O Inimigo do Nivel - Rodrigo Marques | Show de stand-up de Rodrigo Marques selecionado pelo dataset local. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2021-06-18 a 2021-06-20 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| O Admiravel Sertao de Ze Ramalho | Show musical em homenagem a obra de Ze Ramalho selecionado pelo dataset local. | Show Musical | Nao informado | Nao informado | TEATRO PRUDENTIAL | 2023-01-10 a 2023-12-10 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Afonso Padilha - Show Solo | Show solo de Afonso Padilha selecionado pelo dataset local. | Show Stand-Up | Nao informado | Nao informado | TEATRO RIACHUELO RJ | 2021-02-07 a 2021-03-07 | Nao informado | Nao informado | Nao informado | Pendente de fonte publica especifica. |
| Rio Uphill - O Musical | Musical original sobre dois jovens de realidades opostas no Rio de Janeiro, estreado no Teatro Adolpho Bloch. | Espetaculo Musical | 110 minutos | Nao informado | TEATRO ADOLPHO BLOCH | 2024-01-11 a 2024-11-17 | https://www.riouphill.com/story | Nao informado | https://www.riouphill.com/story | Fonte oficial informa estreia, teatro e sinopse; duracao complementada por veiculo publico; classificacao nao localizada. |

## Observacoes sobre dados ausentes

- Diversos links de compra de temporadas antigas nao foram localizados em fonte publica confiavel ou podem ter expirado.
- Imagens foram registradas somente quando havia asset local ja existente ou URL publica direta levantada na curadoria anterior; quando a associacao nao estava confiavel, o campo ficou `Nao informado`.
- Duracao e classificacao indicativa ficaram como `Nao informado` quando a fonte publica consultada nao apresentava esses dados.
- Ha possivel duplicidade logica de `Um Filme Argentino`, preservada na curadoria porque os registros vieram de `item_id` distintos no dataset local.
- O conteudo esta organizado para futura insercao no seed do banco, mas a insercao nao faz parte desta task.

## Uso previsto na proxima task

Os dados desta curadoria serao utilizados na task "Integrar telas mobile ao catalogo real".

Essa proxima task sera responsavel por:

- inserir ou disponibilizar os dados no seed/backend;
- remover mocks do mobile;
- implementar cliente HTTP;
- consumir endpoint do catalogo;
- ajustar Home, Busca e Detalhes para dados reais;
- tratar carregamento, erro e estado vazio;
- usar link de compra vindo do backend.
