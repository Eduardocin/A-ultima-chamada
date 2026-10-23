# Praça explorável — evidências de PLAZA-EXP

Implementação autorizada pela aprovação do plano em 2026-10-22. Ambiente: Unity 6000.5.9f1, Pipeline 0.8.0-exp.1, checkout local `development`, com alterações ainda sem commit. Spec: [PLAZA-EXP](specs/plaza-exploration-prototype.md). Plano: [implementação](superpowers/plans/2026-10-22-plaza-exploration-prototype.md).

## Entrega

Cena `Assets/Scenes/PlazaExplorationPrototype.unity`, prefab `Assets/Prefabs/Player/PlazaPlayer.prefab` e componentes PlazaCameraFollow/WorldDepthOrder. O JSON [layout de autoria](plaza-exploration-layout.json) registra regiões, rotas e projeções físicas. Os auxiliares em AgentScripts executam pelo Editor; não integram o runtime nem são dependências da cena.

O mapa tem 3072 células de uma unidade, estado Before, 19 elementos de cenário, quatro faixas de perímetro e cinco regiões. Comércio, investigação e saída têm identificação provisória. Os caminhos usam tint no mesmo piso validado. A composição é deliberadamente simples: não representa densidade final, fachadas ou conteúdo narrativo. O player é uma silhueta geométrica provisória de uma unidade.

## Testes executados

- [EditMode: 17/17](evidence/plaza-exploration/tests-editmode.json), zero falhas ou ignorados.
- [PlayMode: 37/37](evidence/plaza-exploration/tests-playmode.json), zero falhas ou ignorados, incluindo 29 testes preexistentes de entrada/física, três de infraestrutura e cinco casos de integração da praça.
- [Reexecução segura](evidence/plaza-exploration/safe-reruns.json): bytes e GUIDs de cena/prefab preservados; cena temporária suja recusada antes de escrita.
- [Validador](evidence/plaza-exploration/validator.json): seis defeitos introduzidos temporariamente foram rejeitados (alvo da câmera, roteador, pés, perímetro, modo do HUD e sprite After); originais restaurados.

Comandos pelo Pipeline: `unity command run_tests --mode editor` e `--mode playmode --async_tests true`, com `--caller plugin --skill unity-cli`. Resultados async foram lidos somente após status concluído e contagem positiva. Autoria/verificação: `unity command run_script --file AgentScripts/PlazaExplorationSetup.cs --entry PlazaExplorationSetup.ValidatePrototype`.

Foi observado RED→GREEN em câmera/ordenação e integração. A primeira rota física detectou postes interferindo na faixa livre de duas unidades junto ao spawn: os postes inferiores foram deslocados de Y=-17 para Y=-15. A faixa exigida foi mantida. Uma revisão independente identificou limpeza incompleta após interrupção de teste e validação insuficiente de referências. A limpeza ganhou regressão que falhou com a implementação vazia e passou na suíte completa; o validador passou a conferir referências/estado/geometria e rejeitar as seis mutações.

## Critérios e limites

| Requisito | Evidência |
| --- | --- |
| PLAZA-EXP-01 | Editor confere 64×48, origem (-32,-24), célula de uma unidade, 3072 tiles e sprites Before. Reabertura e capturas registradas abaixo. |
| PLAZA-EXP-02 | Teste físico percorre os segmentos com consulta de faixa 2×2 a cada 0,5 unidade, sem sólidos. Dois percursos contínuos completos nas cinco regiões, em 16:9 e 4:3, com retorno ao spawn. |
| PLAZA-EXP-03 | Prefab real percorre 5±0,05 unidades em 1 s, axial/diagonal; soltura para; teclado virtual passa pelo roteador; perda de foco interrompe. Teclado físico pendente do usuário. |
| PLAZA-EXP-04 | Contato e afastamento de todos os objetos nas quatro faces e diagonal, tolerância de penetração 0,035; quatro limites impedem saída e permitem retorno. Somente física 2D. |
| PLAZA-EXP-05 | Testes de cantos em 16:9/4:3, Z fixo e viewport maior que mapa; integração move alvo e observa LateUpdate. Game View real em dois aspectos e percurso pelos quatro cantos, com player visível. |
| PLAZA-EXP-06 | Testes verificam inversão de ordem por Y e empate estável. Piso=-20000; cenário prioridade 2, player 1; faixas de Y=0,01 com quatro ordens por faixa. HUD overlay. Capturas norte/sul de banco e árvore inspecionadas nos dois aspectos; copa encobre o player atrás e deixa-o visível à frente. |
| PLAZA-EXP-07 | Revisão independente executada e achados corrigidos. 120 hashes protegidos intactos, stage vazio preservado, nenhum `.meta` ausente e Console final sem erros/avisos; não há alteração de escopo da sprint 1. |

## Percurso visual

Game View real em 16:9 e 4:3, incluindo HUD Screen Space Overlay, teclado virtual pelo Input System, sem teleporte. Ambos os percursos visitaram os 45 pontos e retornaram ao spawn. Após reabrir a cena, o segundo percurso repetiu as cinco regiões. O roteiro adicional pelas bordas chegou aos quatro cantos e retornou, 7/7 pontos. As imagens foram inspecionadas para HUD, árvore/banco, marcos e player inteiro na borda norte.

| Roteiro | Frames inicial → final | Aspecto real | Tempo | Resultado |
| --- | --- | --- | --- | --- |
| [16:9](evidence/plaza-exploration/tour-16x9.json) | 5150 → 30675 | 1,778291 | 65,55 s | 45/45 |
| [4:3 após reabrir](evidence/plaza-exploration/tour-4x3.json) | 6730 → 32215 | 1,332724 | 65,57 s | 45/45 |
| [Quatro cantos em 4:3](evidence/plaza-exploration/tour-4x3-edges.json) | 424 → 20101 | 1,332724 | 53,45 s | 7/7 |

Capturas: [visão geral](evidence/plaza-exploration/overview.png), [fonte 16:9](evidence/plaza-exploration/16x9-fountain.png), [jardim 4:3](evidence/plaza-exploration/4x3-garden.png), [atrás da árvore](evidence/plaza-exploration/16x9-tree-behind.png), [à frente da árvore](evidence/plaza-exploration/16x9-tree-front.png), [saída](evidence/plaza-exploration/4x3-exit.png) e [canto nordeste](evidence/plaza-exploration/4x3-edges-northeast.png). A visão geral usa câmera temporária offscreen, removida em seguida; as outras capturas são da Game View real com HUD.

A restauração inicial do preset temporário registrou um erro de índice no auxiliar de verificação. A API desta versão requer índice absoluto do grupo. O auxiliar foi corrigido, o ciclo selecionar/restaurar foi reexecutado, o preset temporário removido e o Console final ficou sem erros ou avisos. O [registro do erro corrigido](evidence/plaza-exploration/aspect-cleanup-error.json) foi preservado.

[Console final](evidence/plaza-exploration/console-final.json): zero erros/avisos, compilação válida. [Estado final do Editor](evidence/plaza-exploration/editor-final.json): uma única cena, limpa, em Edit Mode, sem teclado virtual remanescente, runInBackground=false restaurado e preset original da Game View restaurado. [Preservação](evidence/plaza-exploration/preservation.json): 120 arquivos protegidos com SHA-256 intacto, nenhum `.meta` ausente e index vazio preservado. Inclui SampleScene, PlazaArtPrototype, arte aceita, Player, controles, pacotes, ProjectSettings e build settings anteriores à tarefa.

## Pendências de aceite

Teste com teclado físico (WASD/setas, soltura, perda/retorno de foco) depende de execução humana. O usuário respondeu «Vou testar depois» quando recebeu o roteiro com a cena pronta. Essa pendência não é substituída pelo teclado virtual. Versionamento e integração pela equipe continuam pendentes; esta execução não faz commit, push ou merge. Interação, pistas, NPCs, diálogo e memória continuam fora desta entrega.
