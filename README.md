# Última Chamada

Jogo 2D top-down de exploração narrativa em Aurora. O jogador investiga pistas, recupera memórias e percebe a transformação da cidade.

## Estado atual

Projeto Unity com URP 2D. As tarefas 1 a 5 da sprint 1 estão implementadas: player, câmera, interação, diálogo e cena Foundation com prefabs. Regressão: 17/17 EditMode + 100/100 PlayMode. Apresentação inspecionada em 1920×1080/1280×720; roteiro humano e aceite da equipe permanecem na tarefa 6. Não há build standalone ou CI verificados.

Complementos FE-03/04/05 implementados na branch `codex/fe-03-04-05`: paredes da Foundation em Tilemap/Composite, limites opcionais de câmera e InteractionPoint direcional. Verificação em 2026-10-21: 51/51 EditMode e 123/124 PlayMode; permanece uma falha preexistente de sprite nulo da fonte na Praça. [Entrega e limites da validação](docs/sprints/sprint-01-fe-03-04-05-progress.md).

A Praça possui dois protótipos separados: `PlazaArtPrototype` compara os sprites Before/After; `PlazaExplorationPrototype` permite explorar um mapa de 64×48 tiles com cinco regiões, câmera limitada ao mapa, colisões 2D e player provisório a 5 unidades/s. A composição artística acrescenta 11 sprites e 71 objetos: fachadas, canteiros, recipientes, muros, cercas e portão fechado. Comércio e portão são cenário estático. O protótipo não conclui os requisitos de interação, diálogo ou memória. Testes registrados: 17/17 EditMode e 40/40 PlayMode. O aceite com teclado físico permanece pendente; veja as [evidências da composição](docs/plaza-dressing-evidence.md) e a [base explorável](docs/plaza-exploration-evidence.md).

## Praça V2 — narrativa e vida no mapa (2026-11-01)

`Assets/Scenes/PlazaTerrainV2Prototype.unity` integra a narrativa da Praça: carta (`fragment`), bilhete no banco (`note`) e fotografia (`photo`) são três pistas obrigatórias para Amizade; a carta também descobre a memória. Caio acena parado, com descanso entre ciclos, e usa o diálogo da Sprint 2. Ao recuperar Amizade, a Praça muda para After e abre o portão norte. E interage/avança e Escape fecha o diálogo. O Elias conserva a caminhada, com apresentação ampliada em 1,35× e animador próprio `EliasWalkAnimator`; o animador legado da equipe permanece disponível.

As 62 árvores têm vento na copa, fases diferentes e pétalas leves no After perto da câmera. 32 borboletas azuis voam em oito grupos somente após recuperar Amizade; nove vasos receberam pares restaurados. Dois jardins e a construção do terraço também acompanham a transformação. Os telhados ajustados pelo usuário foram preservados nesta última alteração.

A [revisão visual dos pares](docs/plaza-pair-audit-evidence.md) completou as ligações de 36 objetos duplicados e cinco luzes de postes. Before e After foram comparados por capturas, sem nova execução de testes ou percurso no jogo. Árvores e borboletas só animam no Play; a prévia do Editor é estática. As [variantes restauradas de barris, caixas e cercas](docs/plaza-restored-props-evidence.md) agora completam os oito objetos dessas famílias, mantendo os originais no Before.

Verificação dirigida: 1/1 teste do conteúdo V2, 3/3 testes da caminhada e fluxo de interação real com reposicionamento entre alvos, além de frames reais das árvores/borboletas e Before/After dos vasos. Percurso físico completo, aceite humano e build standalone permanecem pendentes. [Evidências atuais](docs/plaza-tree-rollout-evidence.md), [borboletas e vasos](docs/plaza-restored-fauna-evidence.md) e [revisão do PR narrativo #6](docs/pr-06-narrative-review.md). Cafeteria e Torre continuam fora desta entrega.

As pistas agora estão distribuídas entre entrada, banco inferior e fonte; halos indicam o que ainda falta descobrir. [Mudanças e checagem dirigida](docs/plaza-investigation-polish-evidence.md).

## Começar

A expansão seletiva Aurora Terrain v2 está na cena separada `Assets/Scenes/PlazaTerrainV2Prototype.unity`, com terreno modular de 64×48 tiles. A prévia salva está em After; o Play inicia uma partida Before independentemente da prévia. O painel Aurora permite comparar os estados no Editor; as animações avançam em Play Mode. As [capturas da expansão inicial](docs/aurora-terrain-v2-world-evidence.md), o [desenho de colocação](docs/aurora-terrain-v2-placement.md) e a [amostra inicial](docs/aurora-terrain-v2-evidence.md) permanecem históricos. As cenas anteriores foram preservadas nesta integração.

A fase 3a acrescenta cinco lojas no nordeste e seis prédios no norte (base y≈16,8), incluindo a fachada da Cafeteria. Os 42 recortes e sete variantes de prefab usam a prancha existente; o usuário aprovou as seis capturas Before/After em 2026-10-26. Veja as [evidências e limitações](docs/aurora-buildings-3a-evidence.md) e a [ADR-006](docs/decisions/ADR-006-predios-bordas.md). A cena original da praça foi preservada.

1. Abra a pasta do repositório pelo Unity Hub com Unity `6000.5.9f1`.
2. Aguarde a resolução dos pacotes descritos em `Packages/manifest.json`.
3. Abra `Assets/Scenes/Foundation.unity` para jogar a fundação. SampleScene permanece preservada.
4. Leia a spec aprovada e revise o plano de implementação antes de iniciar a execução.

Para experimentar a praça, abra `Assets/Scenes/PlazaExplorationPrototype.unity`, pressione Play e mova com WASD ou setas. A cena está salva e não depende dos auxiliares em AgentScripts. `SampleScene`, os controles e os scripts compartilhados de movimento foram preservados.

## Documentação

- [Instruções para agentes](AGENTS.md).
- [Visão do produto e limites do MVP](docs/product/vision.md).
- [Spec da sprint 1](docs/specs/sprint-01-foundation.md).
- [Plano de implementação da sprint 1](docs/superpowers/plans/2026-10-15-sprint-01-foundation.md).
- [Backlog e checklist da sprint 1](docs/sprints/sprint-01.md).
- [Execução e evidências da tarefa 1](docs/sprints/sprint-01-task-01-progress.md).
- [Execução e evidências da tarefa 2 — câmera](docs/sprints/sprint-01-task-02-progress.md).
- [Execução e evidências da tarefa 3 — interação](docs/sprints/sprint-01-task-03-progress.md).
- [Execução e evidências da tarefa 4 — diálogo](docs/sprints/sprint-01-task-04-progress.md).
- [Execução e evidências da tarefa 5 — cena integrada](docs/sprints/sprint-01-task-05-progress.md).
- [Spec da sprint 2 — memórias e pistas](docs/specs/sprint-02-memories-clues.md) e [sprint 3 — investigação](docs/specs/sprint-03-investigation.md).
- [Spec da sprint 4 — vertical slice da Praça](docs/specs/sprint-04-plaza-vertical-slice.md) e [execução e evidências](docs/sprints/sprint-04-progress.md).
- [Execução e evidências das sprints 2 e 3](docs/sprints/sprint-02-03-progress.md).
- [Registro de decisões](docs/decisions/README.md).
- [Spec da praça explorável](docs/specs/plaza-exploration-prototype.md).
- [Evidências, testes e limitações da praça](docs/plaza-exploration-evidence.md).
- [Spec da composição artística](docs/specs/plaza-visual-dressing.md).
- [Composição aplicada, capturas e verificações](docs/plaza-dressing-evidence.md).

## Cena de teste PracaTeste

`Assets/Scenes/PracaTeste.unity` usa a arte importada (mapa da praça, folhas dos personagens, banco e fotografia) e demonstra o fluxo atualizado: colete a carta (`fragment`), examine o banco (`note`) e a fotografia (`photo`), converse com o Caio para recuperar Amizade e atravesse o portão sul. A carta descobre a memória e conta uma vez como pista. Foundation continua sendo a cena de referência da sprint 1. Detalhes em [docs/sprints/sprint-02-03-progress.md](docs/sprints/sprint-02-03-progress.md) e [docs/plaza-narrative-assets-evidence.md](docs/plaza-narrative-assets-evidence.md).

## Fluxo de desenvolvimento

Requisito → spec revisada e aprovada → plano de implementação revisado → código e testes → evidências de aceite → integração.

Alterações de escopo começam na spec. Use IDs de requisitos em tarefas, testes e revisões para manter rastreabilidade. A estrutura de pastas de gameplay será criada durante a implementação aprovada, conforme a necessidade de cada tarefa.

O arquivo canônico de instruções é `AGENTS.md`, na raiz, para descoberta pelos agentes.

## Testar movimento e entrada

No Unity, abra `Window > General > Test Runner` e execute EditMode e PlayMode. Os testes de física criam cenas temporárias isoladas; os testes de entrada usam teclado virtual e restauram os dispositivos ao terminar. Resultado registrado após a tarefa 5: 17/17 EditMode e 100/100 PlayMode em Unity 6000.5.9f1. Salve cenas sem caminho definido antes de testar para evitar diálogo modal.

Componentes em `Assets/Scripts/Player`: PlayerInputReader recebe as ações Move, Interact e Cancel de `Assets/Settings/FoundationControls.inputactions`; FoundationInputRouter encaminha Move ao PlayerMovement, E à sessão aberta ou à interação de mundo e Escape ao fechamento do diálogo. PlayerMovement requer Rigidbody2D; um objeto jogável também precisa de Collider2D. Configure as referências no Inspector antes de habilitar os objetos; a Foundation já contém essas ligações nos overrides das instâncias.

`AgentScripts/FoundationSetup.cs` é um auxiliar para execução pelo Unity Pipeline que gera os controles pelo Editor; não é um componente para anexar a GameObjects. O asset de controles já está versionado.

`Assets/Scripts/Camera/CameraFollow.cs` acompanha o Transform atribuído em `target` no Inspector ou por `SetTarget`, com offset XY configurável e Z inicial preservado. A Foundation usa câmera ortográfica ligada ao player.

`PlayerInteraction` fica na raiz do player, com ponto de interação, alcance (padrão 1,25), máscara de layers e view explícitos. Alvos usam `IInteractable` no mesmo objeto do collider ou em um pai; os colliders do próprio player são ignorados. `InspectableObject` alterna a cor do SpriteRenderer configurado. A view usa TMP_Text e um contentRoot filho separado; exibe `E — Examinar objeto`. Os recursos TMP Essentials já foram importados pelo Editor; `AgentScripts/InteractionUiSetup.cs` permite preparar esses recursos se ausentes.

Triggers seguem a configuração global `Physics2D.queriesHitTriggers`, preservada pela implementação ([ADR-002](docs/decisions/ADR-002-interaction-trigger-query-policy.md)); colliders sólidos na máscara continuam elegíveis. O bloqueio, a seleção e a ligação ao diálogo têm testes automatizados.

`DialogueData` separa nome/falas do estado runtime. `NpcInteractable` referencia os dados e um `DialogueController`; a view e o roteador devem apontar para esse mesmo controlador antes de habilitar os objetos. `DialogueView` usa contentRoot filho separado e dois TMP_Text (speakerLabel/lineLabel). O E inicial mantém a primeira fala, novos E avançam/encerram e Escape fecha. Durante conversa, movimento/interação/prompt ficam bloqueados; ao fechar, W mantido pode retomar. Desativar controlador/roteador fecha e libera controles; desativar apenas a view esconde o painel e reabilitá-la mostra a fala corrente. A Foundation já inclui os prefabs e referências; o roteiro humano completo continua na tarefa 6.

Os prefabs Player/Caio/InspectableObject guardam referências internas; os slots de sessão/prompt são atribuídos explicitamente nas instâncias da cena. Não aplicar referências de cena de volta ao prefab. Auxiliares FoundationAssetSetup/FoundationSceneSetup em AgentScripts são autoria de Editor, sem dependência runtime. Testes FoundationSceneTests exercitam a cena real com teclado virtual; física/recarga/câmera também foram verificadas em Play Mode.

## S2-FE-01 — Coleta do fragmento

Implementação de `MemoryPickup`: descoberta da memória separada de pistas e recuperação, feedback provisório e migração da carta. Verificação em 2026-10-27 no Unity 6000.5.9f1: 56/56 EditMode e 136/136 PlayMode após restaurar os assets do cache LFS; a falha histórica de sprite nulo não se reproduziu. [Evidências, contrato e limites](docs/sprints/sprint-02-fe-01-progress.md). Aceite manual informado pelo usuário em 2026-10-27; publicação autorizada pelo usuário; revisão do PR e integração da equipe pendentes.

## S2-FE-02 — Objetos de pista

`ClueObject` registra banco e fotografia por `ClueManager`, que encaminha ao estado da investigação. `InspectableObject` aceita uma pista opcional; sem ela preserva o comportamento da Foundation. Validação em Unity 6000.5.9f1: 58/58 EditMode e 153/153 PlayMode, além de inspeção visual na Praça e Console sem erros/avisos. [Evidências e limites](docs/sprints/sprint-02-fe-02-progress.md). A integração na `development` permanece com a equipe.

## Resolução local do PR 8

A decisão de 2026-11-03 mantém o HUD do PR 8 e três pistas nas duas Praças, conciliando os contratos e mudanças compatíveis de development. [ADR-011](docs/decisions/ADR-011-pr8-conflict-resolution.md). O usuário informou sucesso no playtest anterior à integração; a resolução ainda exige sua validação no Unity. Sem testes ou build executados pelo agente.
