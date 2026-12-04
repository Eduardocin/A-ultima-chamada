# Torre — recomposição modular e animações

Data: 2026-11-16.
Status: desenho, plano e execução nativa aprovados pelo usuário em 2026-11-16. Implementação local com evidências dirigidas; cena salva atual e caminho de captura têm bloqueadores registrados na [preparação do commit](../../sprints/sprint-06-commit-preparation.md). Aceite final pendente.
Base: [S06](../../specs/sprint-06-tower.md), [visão do produto](../../product/vision.md), inspeção do código e consulta ao Unity aberto nesta sessão.

## Intenção

Aproximar a Torre das referências Before/After fornecidas pelo usuário, preservando os assets atuais. O resultado deve parecer um salão construído e habitável: arquitetura fechada, proporções coerentes, objetos apoiados no ambiente e transformação perceptível após recuperar a memória. Recriar as animações relevantes no PixelLab, começando pelo sino.

Referências de composição: [Before](../../evidence/tower-assets-pairs-2026-11-15/reference-before.jpg) e [After](../../evidence/tower-assets-pairs-2026-11-15/reference-after.jpg). Elas orientam arquitetura, distribuição e atmosfera; o acabamento dos assets existentes continua sendo a base visual.

## Fatos verificados

- Branch `codex/torre`, com entregáveis da Torre ainda locais e diversos arquivos de outras tarefas modificados ou não rastreados. Nenhum deles constitui uma entrega nova desta revisão.
- Cena `Assets/Scenes/Tower.unity`, Unity `6000.5.9f1`, Pipeline local na porta `7801`.
- Na consulta desta sessão, o Editor estava em Play Mode pausado e a cena marcada como alterada. A consulta não retomou o jogo nem salvou a cena.
- A câmera `TowerCamera` usa projeção ortográfica, tamanho `5`, aspecto `16:9` e acompanhamento do jogador. Sua imagem não mostra o salão inteiro de uma vez.
- O builder monta uma base de 32 × 24 células, parede norte e parapeito sul; as laterais têm colisores, mas não o fechamento visual visto nas referências.
- `TowerBellEffect` desloca o corpo do sino lateralmente; `TowerAfterGlowEffect` varia o alfa de halos. Uma captura estática não demonstra a qualidade desses movimentos.
- `TowerSceneSetup.BuildAll()` recria a cena. Não é seguro usá-lo indiscriminadamente sobre ajustes manuais ou sobre a sessão atual em Play.
- A spec S06 e seu plano anterior exigiam oscilação horizontal. A revisão aprovada substitui esse comportamento; a S06 foi sincronizada e o plano de 2026-11-15 permanece como histórico, não como instrução de execução desta revisão.
- A documentação do PixelLab consultada nesta sessão permite animar um sprite existente por `animate_image` ou `animate_image_pixminimax`. Ambos limitam os quadros a 256 × 256 pixels; o primeiro limita também o orçamento total de pixels e o segundo aceita de 4 a 40 quadros em múltiplos de quatro. A resolução final e a continuidade precisam de avaliação visual; ainda não houve geração.
- O relatório anterior apresenta três IDs de pistas diferentes dos descritos na seção narrativa da S06. Esta revisão visual não decide qual contrato narrativo prevalece e não pode reescrever IDs para conciliar a divergência.

## Decisões já aprovadas na conversa

1. Preservar os assets atuais e focar os ajustes em arquitetura, proporções, atmosfera e animações.
2. Adotar a recomposição modular no Unity, com piso e objetos separados.
3. O sino deve balançar para frente e para trás como um sino normal: movimento pendular preso no eixo superior, com mudança de inclinação e perspectiva; a estrutura do altar permanece imóvel.
4. Usar o PixelLab para recriar as animações, aproveitando a aparência dos objetos existentes.

Complemento aprovado durante a execução: o usuário autorizou variação de acabamento nos quadros animados do sino, desde que a alteração se restrinja ao acabamento. A identidade do sino, o balanço em profundidade e o eixo fixo continuam obrigatórios; os arquivos estáticos originais permanecem preservados.

Os detalhes abaixo foram propostos pelo agente e aprovados junto com este desenho. Continuam distintos das quatro decisões inicialmente expressas pelo usuário.

## Abordagens consideradas

### A. Recomposição modular — escolhida pelo usuário

Reorganizar a arquitetura e os objetos separados na cena existente; usar camadas locais de sombra/luz e animação independente do sino. Aproveita as referências de gameplay e permite corrigir composição, colisores e oclusão por objeto. Exige cuidar das emendas e dos encontros entre módulos.

### B. Arquitetura composta em camadas

Compor paredes, pilares e janelas em imagens maiores derivadas dos assets atuais, mantendo elementos interativos separados. Facilita controlar emendas e perspectiva, mas torna a arquitetura menos flexível para alterações futuras. Não foi escolhida.

## Escopo aprovado

### TOW-R01 — Arquitetura fechada

- Preservar a base Grid/Tilemap de 32 × 24 células e seus pares Before/After. O contorno visível e caminhável pode ter cantos cortados dentro dessa base retangular.
- Fechar as laterais oeste e leste e formar encontros inclinados nos cantos, criando a leitura de salão poligonal das referências.
- Manter o eixo entrada sul → rosa-dos-ventos → altar norte.
- Integrar as quatro janelas e suas floreiras à parede norte; estantes próximas às paredes; escadaria no nordeste; relíquias à esquerda; cartografia no sudoeste; astronomia à direita; mural no sudeste.
- Ocultar o piso além do fechamento visual usando enquadramento e camadas locais de acabamento. Não deixar o padrão de chão continuar visivelmente através das paredes ou dos cantos.
- Preferir escala, repetição, espelhamento e recorte dos módulos existentes. Derivações de geometria/recorte podem ajustar encontros arquitetônicos, sem redesenhar os objetos ou deformar janelas, móveis e personagens.
- Atualizar colisões 2D junto com o contorno visível, mantendo acesso aos alvos atuais.

Aceite: capturas gerais Before/After mostram o perímetro completo com entrada sul, laterais e cantos reconhecíveis, sem vãos acidentais ou piso vazando. Em Play Mode, o jogador percorre os dois lados da plataforma e alcança todos os alvos existentes sem atravessar o perímetro.

### TOW-R02 — Proporções e composição

- Usar o personagem atual como referência de escala, preservando sua apresentação e seus controles.
- Reduzir a predominância do padrão miúdo do piso por ajuste de sua escala visual a partir da textura existente. A grade física e suas 768 células continuam iguais; eventual recorte em múltiplos tiles é derivado da mesma arte.
- Calibrar plataforma, mesas, estantes, lanternas e entrada como um conjunto. Mesas devem sustentar seus objetos, lanternas devem ocupar seus pontos de apoio e o altar deve ter destaque no norte.
- Manter corredores contínuos dos dois lados da plataforma. Colisores devem corresponder às bases dos móveis e permitir aproximação dentro do alcance real de interação.
- Preservar a câmera de exploração que acompanha o jogador. As capturas gerais são uma ferramenta de revisão; não pressupõem uma câmera fixa mostrando todo o salão durante o jogo.

Aceite: comparar capturas no mesmo tamanho/aspecto e com câmera equivalente, incluindo visão geral e enquadramentos de exploração. Percorrer entrada, mesa de cartografia, alvos de pistas, Helena e altar. Nenhum alvo pode exigir atravessar móveis ou ficar escondido pelo acabamento arquitetônico.

### TOW-R03 — Atmosfera e integração

- Aplicar sombras de contato estáticas sob bases do altar, estantes, mesas, vasos e demais objetos apoiados. Ajustar a ordenação para que as sombras assentem no piso e não passem sobre personagens ou superfícies superiores.
- Before: luz fria e discreta, mantendo legibilidade dos caminhos e das pistas.
- After: luz quente localizada em janelas, altar e lanternas, com pontos mágicos violeta/dourados na rosa-dos-ventos e na flor.
- Preferir camadas locais de sombra e luz compatíveis com os materiais atuais. Qualquer material específico deve pertencer apenas à Torre; não modificar `FoundationSprite.mat`, render pipeline ou configurações globais para iluminar a cena.
- Luz de apoio pode permanecer estática. Os efeitos animados descritos em TOW-R05 devem usar sequências próprias, sem depender somente de pulsação uniforme de alfa.

Aceite: Before/After conservam os mesmos apoios e geometria; o After revela iluminação quente nos pontos definidos, sem halos retangulares, fundos opacos, objetos lavados ou perda de leitura dos personagens/pistas.

### TOW-R04 — Sino pendular no PixelLab

- Animar o corpo do sino a partir de sua arte existente, em camada transparente separada da estrutura do altar.
- O eixo superior permanece preso ao suporte. O corpo vai para frente e para trás, com mudança de perspectiva e abertura inferior coerente com a inclinação. Não basta transladar o sprite ou girar a imagem inteira no plano da tela.
- Colunas, arco, degraus e base ficam imóveis. Não pode aparecer um segundo sino estático atrás do corpo animado nem um buraco no fundo do arco.
- After: repetir um ciclo suave, com desaceleração nas extremidades e maior velocidade ao passar pelo meio. Before: preservar o sino estático atual.
- Alinhar eixo, pivô, escala e transparência entre quadros. Fazer a passagem entre último e primeiro quadro sem salto perceptível; não duplicar uma pose de modo a introduzir pausa involuntária.
- Preservar os arquivos estáticos originais. O PixelLab produz derivados específicos para animação, com prompts, parâmetros e resultado registrados.
- A redução necessária para o serviço não pode ser aplicada destrutivamente ao PNG original. Conferir o resultado no tamanho real em jogo; rejeitar tremulação, perda de identidade, recorte de bordas ou pixelização destoante.

Aceite: vídeo/GIF de pelo menos três ciclos e observação no Play Mode mostram o balanço em profundidade, eixo fixo e estrutura imóvel. Before estático, entrada em After e recarga da cena são verificados. O critério antigo de deslocamento horizontal foi substituído por esta revisão aprovada.

### TOW-R05 — Efeitos secundários no PixelLab

Detalhamento proposto pelo agente e aprovado com o desenho, sem acrescentar novas famílias de movimento:

| Elemento | Movimento proposto no After | Partes imóveis |
| --- | --- | --- |
| Ressonância do sino | Fluxo suave de faíscas/arcos luminosos em ciclo | Altar e suporte |
| Rosa-dos-ventos | Pequenos pontos de luz percorrendo o desenho em ciclo | Plataforma, degraus e desenho-base |
| Velas e lanternas | Tremulação localizada das chamas | Suportes e recipientes |
| Flor encantada | Pequenos brilhos junto à flor | Flor-base, cúpula, mesa e recipiente |

- Reutilizar sequências compatíveis entre instâncias, com fases distintas quando necessário.
- O ambiente Before permanece estático, exceto pelo indicador de pista já existente. Idle da Helena e movimento do player continuam conforme o comportamento atual; esta revisão não os recria.
- Flores decorativas, glicínias, estandartes e engrenagem continuam com troca estática Before/After.
- Não adicionar animação de móveis, plataformas, estantes ou arquitetura.

Aceite: observar os efeitos isoladamente e em conjunto no tamanho de jogo. Animações não movem suas bases, não encobrem as pistas e não introduzem sincronização artificial de todas as luzes. Verificar restauração e recarga sem iniciar efeitos After no Before.

### TOW-R06 — Integração e preservação do trabalho

- Ajustar `Tower.unity` pelo Editor/ferramentas suportadas, sem substituir indiscriminadamente a cena pelo builder antigo. Sincronizar o caminho de autoria da Torre com a composição final, sem fazer o builder apagar alterações manuais silenciosamente.
- Preservar gameplay, IDs, conteúdo de diálogos, número de pistas, desbloqueio atual e referências explícitas. Registrar separadamente a divergência narrativa identificada nos fatos; não corrigir narrativa como efeito colateral.
- Preservar alterações locais, stage e assets não relacionados. Não publicar, enviar, integrar ou incluir arquivos anteriores do usuário em um commit desta revisão.
- Antes de sair do Play ou modificar a cena, verificar novamente o estado do Editor. Preservar uma cópia de segurança da cena salva e registrar ajustes manuais em runtime relevantes; se não for possível distinguir ou preservar trabalho não salvo do usuário, esclarecer isso antes de descartar qualquer estado.
- Assets derivados entram com seus `.meta`; originais e GUIDs existentes são preservados.

Aceite: zero scripts/referências ausentes introduzidos, Console sem novos erros da revisão e fluxo de investigação existente exercitado no Play Mode. Evidências anteriores não substituem execução após as mudanças.

## Limites

Esta revisão abrange a apresentação da Torre. Não recria o estilo gráfico do jogo, personagens, Cafeteria ou Praça; não implementa transições entre cenas, final, novos diálogos ou áudio de sino. Não altera a versão do Unity, pacotes ou configurações globais.

Uma animação que passa testes de estado mas parece deslizar, deformar ou saltar continua reprovada visualmente. Ter todos os objetos das referências sem uma composição coerente também não atende ao objetivo.

## Escolhas deixadas ao implementador

Coordenadas finais, escala por objeto, técnica local de recorte arquitetônico, cores/intensidades de apoio, ordem das camadas, organização mínima dos componentes, parâmetros do PixelLab e FPS/quantidade de quadros dentro dos limites reais do serviço. Essas escolhas devem obedecer aos critérios visuais e manter o eixo fixo do sino.

Preferência do agente: validar primeiro o ciclo do sino no tamanho de jogo antes de produzir o lote de efeitos secundários, e revisar a composição geral antes de polir luzes. Isso reduz o risco de repetir o problema em vários assets.

Se os limites do PixelLab impedirem preservar a identidade visual no tamanho necessário, registrar a tentativa e trazer a limitação para decisão. Não substituir o balanço aprovado por translação procedural nem mudar o estilo gráfico silenciosamente.

## Validação e evidências previstas

- Capturas gerais e de exploração Before/After em 1920 × 1080 e 1280 × 720, com enquadramentos equivalentes para comparação.
- Percurso em Play Mode pelo contorno, cantos, dois lados da plataforma e alvos narrativos existentes; verificar colisões, oclusão e alcance de interação.
- Sequências temporais reais, com avanço do jogo confirmado, para o sino e efeitos. Registrar pelo menos três ciclos do sino e comparar os extremos e a emenda.
- Testes automatizados de ativação Before/After, reinicialização e transições relevantes; integração de física, investigação e referências na cena real. Rever os testes que exigiam o antigo movimento horizontal com base no novo requisito aprovado.
- Registrar versão do Editor, revisão/estado do workspace, resultados, prompts/limites do serviço e verificações não executadas. Aceite visual do usuário permanece distinto de aprovação deste desenho.

## Situação e próximos gates

Revisão independente de planejamento realizada em 2026-11-16: o revisor não identificou perguntas importantes pendentes para elaborar o plano. Os quatro links locais de referência deste documento foram verificados. Isso valida a preparação documental, não a implementação ou o aceite visual.

Este desenho define o comportamento aprovado, não comprova sua entrega. Aprovação integral e execução nativa autorizadas em 2026-11-16; decisões na [ADR-012](../../decisions/ADR-012-tower-visual-revision.md). O [plano desta revisão](../plans/2026-11-16-tower-visual-revision.md) cobre TOW-R01 a TOW-R06; o plano de 2026-11-15 permanece histórico. A execução local produziu as evidências registradas, mas os bloqueadores encontrados na preparação do commit impedem considerar a cena atual concluída.
