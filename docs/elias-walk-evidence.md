# Elias na PlazaTerrainV2Prototype — evidências

2026-10-27. Spec `docs/superpowers/specs/2026-10-27-elias-walk-design.md`; plano `docs/superpowers/plans/2026-10-27-elias-walk.md`. Aprovação artística frontal «Esta boa», depois aceite do conjunto e integração «Pode por no mapa».

## Entrega

- **ELIAS-01/02:** quatro direções independentes, quatro fases por direção, sem espelhamento; SpriteWalkAnimator lê deslocamento do Rigidbody2D existente. 1,6 quadros por unidade = 8 quadros/s a 5 unidades/s. Para contra obstáculos e conserva a última direção no idle; empate diagonal mantém eixo anterior.
- **ELIAS-03:** 20 PNGs nativos derivados (4 idle + 16 caminhada) em `Assets/Art/Characters/Elias/GeneratedWalk`, com metas do Editor. Nenhum pixel modificado; Point/256 PPU/sem compressão com perda. Pivôs por centro da cabeça e apoio dos pés, com EditPivot confirmado em todos. Manifesto/proveniência em `docs/evidence/elias-walk-integration/import-manifest.json` e `import-result.json`.
- **ELIAS-04:** testes executados e capturas reais em Play Mode na V2. `elias-in-map.gif` monta os quadros capturados, com os tempos observados e rótulos de direção/estado; não é simulação das poses fora do Editor. `gameplay-before.png` e `gameplay-after.png` usam a câmera original. O detalhe usa câmera temporária não salva.
- **ELIAS-05:** integração sem geração adicional. Personagem 16/20 usadas contando rejeitadas, 4 disponíveis; objetos 3/20 usadas, 17 disponíveis; saldo total 21 confirmado pelo MCP.
- **ELIAS-06:** mesmo player/ID/material, câmera, controles, velocidade 5, collider, transforms e cenário. Alteração de apresentação somente na instância da V2, prefab compartilhado preservado. Cena salva em Before, fora de Play, sem alterações não salvas. Nenhum mapa antigo aberto para regressão.

## Validação

Evidências em `docs/evidence/elias-walk-integration`:

| Verificação | Resultado | Registro |
|---|---|---|
| RED antes de implementar | 3 falhas por componente ausente | tests-red.json |
| Quatro direções, quatro fases, velocidade e idle | passou | tests-green.json |
| Empate diagonal e reativação | passou | tests-green.json |
| Parede física bloqueia movimento/animação e permite afastamento | passou | tests-green.json |
| PlayMode filtrado EliasWalkTests | **3/3 passaram em 5,18 s** | tests-green.json |
| Captura em movimento | 24 imagens; frameCount 9164→9546; todas playing=true | play-capture.json |
| Cenário e referências protegidas | **1.656 componentes e 536 transforms idênticos** | baseline.json / final.json / final-validation.json |
| Arquivos protegidos | 9 hashes idênticos, incluindo prefab, movimento, entrada, câmera, pacotes e ProjectSettings | protected-hashes.json / hash-validation.json |
| Sprites e metas | 20 PNGs idênticos à fonte, 20 metas presentes; 20 referências válidas | hash-validation.json / final-validation.json |
| Referências quebradas | 0 scripts ausentes | final-validation.json |
| Console após retomar Play/capturar | 0 erros novos desde cursor 75 | console-after-play.json |

## Revisão e limites

Revisor independente não encontrou achados críticos/importantes; conferiu código, diff da cena contra backup desta tarefa, hashes e os três testes verdes. Nota menor: teste de reativação observa após dois ticks, podendo ocultar um flash transitório; OnEnable reinicia estado corretamente por inspeção. Registrar como melhoria opcional de cobertura, sem defeito observado.

O revisor deixou a inspeção visual final para o executor por as imagens ainda não existirem. Executor conferiu capturas: personagem completo, pés no piso e quatro vistas/idle; pequenas diferenças entre o idle original e a arte gerada permanecem, conforme a amostra aceita. Câmera final idêntica no snapshot. Regressões em mapas antigos foram deliberadamente excluídas pelo usuário.

Durante a automação: um diálogo de salvamento bloqueou o Test Runner e foi resolvido salvando a V2; a primeira fixture simulava física local a cada dois ticks e foi corrigida para simular a cada FixedUpdate, sem alterar critérios. Primeira tentativa de captura recusada por Play pausado; nenhuma imagem dessa tentativa foi usada. Após retirar pausa, wait_for confirmou avanço real e a captura foi repetida. Não confundir essas ocorrências com defeito do personagem.

O Console conserva um erro da ferramenta de recompilação (`script recompile_status` incompatível com o catálogo instalado), anterior à captura válida; não se afirma Console histórico vazio. Nenhum erro novo de gameplay foi capturado. Nenhuma mudança de versão/pacote foi feita. `git diff --check` global encontrou falha de filtro/remote LFS em alterações anteriores; conteúdo desta tarefa foi conferido diretamente contra seus snapshots e hashes. Sem commit, push ou merge.
