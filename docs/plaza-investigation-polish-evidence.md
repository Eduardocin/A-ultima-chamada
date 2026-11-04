# Praça — pistas, Caio e borboletas

Entrega local de 2026-11-01. Escopo e correção do personagem aprovados no chat; requisitos POL-01 a POL-05 na spec correspondente.

- POL-01: carta na aproximação da entrada (-5; -16,4), bilhete no banco inferior `InvestigationBench` (-18; -12) e fotografia no acesso oeste à fonte (-3,2; 0,1), fora dos obstáculos consultados. O banco perto de Caio deixa de ser alvo de pista.
- POL-02: três halos pulsantes, removidos conforme o estado registra cada pista. O banco tem um bilhete visível sobre o assento. Não foram alterados os seus colliders.
- POL-03: `Caio_Wave.png`, gerado pelo imagegen integrado, importado pelo Editor com quatro recortes, PPU 360 e pivot de descanso (0,5; 0,1); os demais pivôs foram alinhados pelos pés conforme a correção abaixo. O prefab narrativo usa a sequência 0/1/2/1/2/3 a 5 quadros/s e 2,6 s de descanso entre ciclos. Elias conserva sua movimentação. A geração exploratória de Elias não foi importada após o usuário esclarecer o personagem.
- POL-04/05: 32 borboletas em oito grupos. Sete partes duplicadas existentes em Garden3 não estavam na lista de visibilidade e permaneciam no Before; todas as partes agora são controladas, e o runtime consulta a recuperação de Amizade. A prévia de Editor continua seguindo Before/After.

Também foi concluída a correção anterior aprovada: fala V2 aponta ao norte e borda sul volta a ser fechada. A posição escolhida pelo usuário para o portão foi preservada. Telhados foram comparados antes/depois da autoria e mantidos.

## Evidências dirigidas

Pasta `docs/evidence/plaza-investigation-polish/`:

- `editor-preview.json`: zero partes de borboleta no Before e 103 no After. São 96 partes dos 32 indivíduos mais as sete partes duplicadas preservadas.
- `runtime-transition.json`: Before = 0 partes; mesmo forçando o sprite de prévia After sem recuperar Amizade, continuam 0. Descobrir as três pistas reduz as auras de 3 para 2/1/0. Com duas pistas não é possível reconstruir; com três a recuperação ocorre e o portão abre. A câmera foi temporariamente enquadrada sobre a praça para inspecionar todos os grupos, depois restaurada.
- `runtime-motion.json` e `wave-Caio_Wave_*.png`: quatro sprites reais de Caio nos frames 19133, 19548, 19584 e 19714, com posição fixa (-20,69; 4,14). Posição e escala das asas da borboleta observada também variaram.
- `fresh-before.json`: nova entrada em Play Mode, zero pistas, zero borboletas e três halos visíveis.
- `final-audit.json`: referências salvas das pistas, grupos e aceno; fala e limites do mapa.
- Capturas Before/After do banco, carta, foto, Caio e visão geral, inspecionadas visualmente. O halo foi suavizado após a primeira revisão, e a foto foi afastada do canteiro.

A compilação dos componentes alterados terminou sem erros. Um caminho incorreto no helper de auditoria produziu uma exceção durante sua primeira execução; o caminho foi corrigido e a auditoria repetida. Essa falha ocorreu na ferramenta de inspeção, sem alterar regras de gameplay.

## Correção do deslizamento no aceno

O usuário apontou deslocamento visual, embora a raiz estivesse fixa. A causa era a posição dos desenhos dentro das quatro células: os centros dos pés estavam em x = 310 / 297 / 264,5 / 219 px. O pivô idêntico em todas as células deixava até 91 px de diferença entre os quadros.

A correção usa pivôs individuais no importador pelo Sprite Editor, com checagem de capacidade `EditPivot` e preservação dos IDs. O quadro de descanso conserva sua posição; os demais compensam apenas o deslocamento interno do desenho. O helper de importação agora reaplica esse alinhamento em futuras execuções. Nenhum ajuste na raiz, no colisor ou na velocidade de Caio foi usado para compensar a falha.

`wave-pivot-alignment.json` contém os valores antes/depois. `wave-aligned-motion.json` e `aligned-wave-Caio_Wave_*.png` registram os quatro sprites após a correção: em todos, os pés ficam em (-20,5830555; 4,125; 0), nos frames reais 646/672/727/879. `caio-wave.gif` é a prévia atualizada. A prévia anterior foi preservada como `caio-wave-before-alignment.gif`. Prompt e referência da geração original em `generation-prompt.md` na mesma pasta; o arquivo PNG não precisou ser regenerado para corrigir os pivôs.

Na etapa de apresentação não houve Test Runner, regressão ampla, build ou percurso físico. A transição foi observada usando as APIs existentes do estado de investigação, sem mover o jogador; o aceite do percurso com teclado continua com o usuário. Publicação destas mudanças no PR #8 autorizada pelo usuário em 2026-11-02; sem merge.


## Fechamento do PR — 2026-11-02

Revisadas as expectativas dos testes existentes para a regra aprovada de três pistas. Executado somente `SavedV2CountsLetterNoteAndPhotoAsThreeFriendshipClues`: **1/1 passou**, zero falhas. Registro em `pr-content-check.json`. As expectativas do arquivo `InvestigationFlowTests.cs` foram atualizadas para 3/3, mas os testes de percurso em Play Mode não foram executados. Auditoria de referências salvas e Console repetida antes da publicação: sem erro atual de compilação ou Console.
