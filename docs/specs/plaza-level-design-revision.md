# PLAZA-LD — Correção de composição e level design

Status: aprovada pelo usuário pela resposta «aprovo»; plano aprovado pela resposta «pode implementar». Execução em andamento no checkout existente. A composição anterior foi rejeitada visualmente.

## Intenção fornecida pelo usuário

Corrigir o piso repetido, os grandes vazios e o aproveitamento insuficiente dos assets. Usar o esquema enviado para a organização espacial e o «Guia de Preenchimento — Praça de Aurora» para densidade, transições e hierarquia visual. O objetivo é uma praça reconhecível e composta, avaliada na Game View; quantidade de objetos ou testes verdes não demonstram qualidade artística.

O texto «Refatoração Visual e Level Design da Praça» é referência de requisitos. Não concede permissões de publicação, comandos externos ou implementação de sistemas narrativos ausentes.

## Diagnóstico verificado

- Cena: Assets/Scenes/PlazaExplorationPrototype.unity, limpa em Edit Mode após encerrar a inspeção anterior.
- Um único Tilemap Ground, limites (-32,-24) / 64×48, usando apenas um Tile. O desenho tem manchas de folhas que se repetem por todo o mapa; os caminhos anteriores mudam principalmente a cor do mesmo piso.
- Noventa objetos de cenário, incluindo 71 adições da etapa anterior. A contagem não impediu grandes vazios: segmentos isolados, duas fachadas pequenas e vegetação espaçada não formam os ambientes da referência.
- A prancha de terreno contém bases de pedra mais discretas, caminhos, peças de pavimentação circular, bordas e degraus ainda não aproveitados. Nem toda peça pode ser repetida; contornos e emendas precisam ser inspecionados.
- Célula (1,1,1), câmera ortográfica 7,5, player a 5 unidades/s; física 2D, sem colliders 3D. Sprites usam ordenação por Y e pivô na base. A escala relativa e o agrupamento ainda precisam de revisão visual.
- Não existem StateSpriteSwap, MemoryGate, Caio, investigação, recuperação de memória ou desbloqueio da Cafeteria neste checkout. Preservar sistemas existentes não significa alegar que essas funcionalidades estão implementadas.
- Resultado anterior: 17/17 EditMode e 40/40 PlayMode, percurso 16:9 completo; a verificação 4:3 foi interrompida por inconsistência de input virtual. Isso não constitui aceite visual da praça, rejeitado pelo usuário.

## Escopo da correção

Revisão delimitada da cena e de seus assets de ambiente; manter os componentes existentes de Player, câmera, ordenação e física. Não criar subsistema de gameplay. Executar blockout e arte em sequência; transformação narrativa depende dos componentes ausentes e não será simulada como memória recuperada.

### PLAZA-LD-01 — Composição espacial

Manter a área de referência 64×48. Organizar espaços conectados, deixando áreas de circulação deliberadas e ocupando áreas periféricas com jardins, construções e limites naturais, em vez de estender o mesmo piso até todas as bordas.

- Centro: fonte como marco, anel de pavimentação circular, bancos e pelo menos dois postes em agrupamento; volta livre.
- Noroeste: jardim de contorno definido, cerejeira principal, banco próximo, canteiros, vegetação e pequenos muros. Caminho secundário retorna à circulação principal e aproxima o ponto reservado de investigação.
- Nordeste: fachadas/barracas agrupadas com apoios coerentes, toldos, caixas e vasos. Entrada reservada da Cafeteria deve ser legível, sem inventar desbloqueio.
- Sudoeste: recanto do banco/fotografia, conectado por caminho secundário; objetos de ambientação emolduram o ponto futuro de pista, sem obstruí-lo.
- Sudeste: área de estar e apoio comercial conforme o guia de preenchimento; usar vegetação, mobiliário e delimitações para integrar esse setor ao anel central.
- Sul: entrada e spawn (0,-18), caminho principal contínuo até a fonte. Preservar aproximação da saída atual (0,21) e portão norte; o portão sul da imagem detalhada não muda automaticamente a saída funcional do esquema.

O esquema funcional tem prioridade sobre detalhes incompatíveis da ilustração de acabamento. O guia florido representa direção de acabamento/estado restaurado; Before mantém abandono e vegetação reduzida, com a mesma composição espacial.

### PLAZA-LD-02 — Piso, caminhos e bordas

Separar Ground, Paths e GroundDetails no Grid existente. Usar pedra discreta como base dos espaços pavimentados e materiais próprios nos canteiros. Não cobrir o mapa inteiro com textura decorada de folhas.

Caminho principal de entrada, anel central e ramificações precisam ser legíveis sem depender de rótulos. Bordas devem conectar caminhos, canteiros e muros de forma contínua; evitar retângulos soltos e fileiras sem função espacial. Variações de pedra serão poucas e discretas. Folhas, rachaduras e flores ficam em locais de significado ambiental, com distribuição deliberada.

Inspecionar emendas em mosaicos de teste antes de repetir qualquer recorte. Pavimentação circular deve usar peças compatíveis ou placeholder geométrico proporcional durante o blockout, nunca esticar um sprite retangular para fingir um anel.

### PLAZA-LD-03 — Aproveitamento e escala

Preservar fontes e derivados anteriores; criar novos recortes e metadados pelo Editor. PPU corresponde às dimensões físicas medidas; escala uniforme. Fonte, árvore, banco, portas e player devem ser vistos juntos na Game View antes de aprovar escala. Uma porta deve parecer utilizável por esse personagem e uma árvore deve dominar seu canteiro, sem cobrir toda a região.

Durante a fase de arte, substituir placeholders por peças aproveitáveis das pranchas: pavimentação circular, bordas/cantos, degraus, canteiros, vegetação, fachadas/barracas e mobiliário. Peça inviável permanece como placeholder identificado na evidência, sem franjas ou fragmentos escondidos. Não gerar novas imagens nem alterar RGB/alpha sem registrar tratamento e necessidade.

### PLAZA-LD-04 — Circulação, hierarquia e preservação

Manter câmera 7,5, célula de uma unidade, velocidade 5, controles, Rigidbody2D e scripts compartilhados. Preservar stage, pacotes, ProjectSettings e cenas SampleScene/PlazaArtPrototype. Não instalar dependências, atualizar ferramentas, fazer commit, push ou merge.

Esta revisão permite reposicionar/reagrupar elementos de ambiente existentes para corrigir composição; registrar posições anteriores/novas e atualizar somente os contratos de layout afetados. A aprovação substitui a restrição artística anterior de imutabilidade de todas as posições. Não reduzir qualidade física para acomodar erros.

Manter spawn, saída e destinos funcionais acessíveis, corredor livre de pelo menos duas unidades nos percursos principais e retorno de cada região. Consultas e testes devem representar os trajetos novos aprovados, com a mesma largura/tolerância física. Colisão fica no apoio dos sólidos, separada da decoração; verificar oclusão atrás/à frente de construções e vegetação.

Adaptar a hierarquia existente por responsabilidade, sem duplicar Player, câmera, Ground ou sistemas. Grupos de ambiente podem ser reorganizados conservando referências e GUIDs; antes de salvar, comparar explicitamente componentes compartilhados e referências protegidas.

### PLAZA-LD-05 — Estados e dependências narrativas

Primeiro corrigir a composição espacial Before. Pares After já existentes continuam preservados. A etapa de transformação do prompt exige recuperação de memória e progressão que ainda não existem neste checkout; não criar atalhos por tecla, fake de memória, novo manager ou desbloqueio implícito.

Uma comparação artística Before/After pode aproveitar o laboratório PlazaArtPrototype já existente, preservando sua finalidade. Conectar mudanças ao gameplay é trabalho posterior com spec própria ou acesso aos componentes implementados, sem alegar integração nesta revisão visual.

### PLAZA-LD-06 — Etapas e aceite visual

1. **Blockout:** montar volumes, superfícies e caminhos com elementos básicos; registrar visão geral e player junto à fonte, jardim e comércio em 16:9. Verificar escala, leitura espacial, circulação e pontos reservados. Não iniciar a arte se ainda houver repetição dominante, vazios sem função ou regiões irreconhecíveis.
2. **Arte:** aplicar sprites revisados, transições, canteiros e agrupamentos sobre o blockout validado. Inspecionar recortes sobre claro/escuro/piso e no tamanho real de exibição. Comparar a mesma visão geral com o resultado rejeitado e as referências do usuário.
3. **Integração e evidências:** executar suites existentes e testes físicos do novo layout; salvar/reabrir e percorrer as regiões com frames avançando. Conferir Game View real, Console, referências e restauração de dispositivos/opções temporários. Transformação narrativa permanece explicitamente dependente, conforme LD-05.

## Critérios de aceite desta revisão visual

- Vista geral apresenta anel central, eixo de entrada e ligações claras; jardim, comércio e recantos formam espaços delimitados e reconhecíveis.
- O chão não é dominado por uma única textura decorada; folhas/flores são localizadas, materiais e bordas distinguem superfícies.
- Fachadas, vegetação e mobiliário têm escala coerente perto do player e compõem as regiões; não são aprovados somente pela contagem.
- Percursos permitem entrada, acesso aos destinos, volta da fonte, caminhos secundários e retorno, sem colisões apertadas ou obstáculos visualmente enganosos.
- Sprites preservam proporção e contornos, sem clipping/franjas; ordenação é correta atrás/à frente dos objetos altos.
- Cena salva e reaberta, testes com resultados concluídos, controles/câmera e arquivos protegidos preservados. Nenhuma alegação de memória, diálogo ou desbloqueio ausente.
- Comparação visual e limitações registradas. Teclado físico continua pendente conforme decisão anterior do usuário.

## Próxima ação

Concluir a integração e as evidências do [plano aprovado](../superpowers/plans/2026-10-22-plaza-level-design-revision.md). O blockout foi percorrido antes da arte; a revisão da composição e as verificações finais estão registradas no relatório de evidências.
