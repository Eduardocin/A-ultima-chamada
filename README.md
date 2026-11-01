# Última Chamada

Jogo 2D top-down de exploração narrativa em Aurora. O jogador investiga pistas, recupera memórias e percebe a transformação da cidade.

## Estado atual

Projeto Unity com URP 2D e `SampleScene`. A spec da sprint 1 foi aprovada e o usuário autorizou a tarefa 1 do plano: leitura de teclado, movimento e colisão do player. As tarefas 2 a 6 permanecem pendentes. A cena integrada Foundation ainda não existe; será entregue na tarefa 5. Não há fluxo de build ou CI configurado.

A Praça possui dois protótipos separados: `PlazaArtPrototype` compara os sprites Before/After; `PlazaExplorationPrototype` permite explorar um mapa de 64×48 tiles com cinco regiões, câmera limitada ao mapa, colisões 2D e player provisório a 5 unidades/s. A composição artística acrescenta 11 sprites e 71 objetos: fachadas, canteiros, recipientes, muros, cercas e portão fechado. Comércio e portão são cenário estático. O protótipo não conclui os requisitos de interação, diálogo ou memória. Testes registrados: 17/17 EditMode e 40/40 PlayMode. O aceite com teclado físico permanece pendente; veja as [evidências da composição](docs/plaza-dressing-evidence.md) e a [base explorável](docs/plaza-exploration-evidence.md).

## Praça V2 — narrativa (2026-10-30)

`Assets/Scenes/PlazaTerrainV2Prototype.unity` agora integra Caio estático provisório, carta rasgada, bilhete no banco, fotografia e memória Amizade. E interage/avança e Escape fecha o diálogo; o HUD indica pistas e objetivo. A partida começa Before e a memória aciona After e a abertura do portão norte. A animação atual do Elias e o layout foram preservados.

Verificação técnica final: 7/7 testes curtos, referências válidas e observação Before/After em Play. O percurso completo e o aceite humano ainda estão pendentes; use o [roteiro e as evidências](docs/aurora-narrative-integration-evidence.md). Alterações locais sem commit; Cafeteria, Torre e novas animações não entram nesta integração.

## Começar

A expansão seletiva Aurora Terrain v2 está na cena separada `Assets/Scenes/PlazaTerrainV2Prototype.unity`: terreno modular nos 64×48 tiles, sete canteiros e somente o par de arbustos aprovado (`Shrub_00`). Os demais arbustos e hedges ficam para revisão futura. A cópia está salva em Before. Após a fase 3a, a comparação After inclui terreno, fonte, 59 árvores restantes e onze prédios com pares existentes. Confira as [capturas, validações e limitações](docs/aurora-terrain-v2-world-evidence.md) e o [desenho de colocação](docs/aurora-terrain-v2-placement.md). A cena original da praça foi preservada. A [amostra inicial](docs/aurora-terrain-v2-evidence.md) permanece documentada como histórico.

A fase 3a acrescenta cinco lojas no nordeste e seis prédios no norte (base y≈16,8), incluindo a fachada da Cafeteria. Os 42 recortes e sete variantes de prefab usam a prancha existente; o usuário aprovou as seis capturas Before/After em 2026-10-26. Veja as [evidências e limitações](docs/aurora-buildings-3a-evidence.md) e a [ADR-006](docs/decisions/ADR-006-predios-bordas.md). A cena original da praça foi preservada.

1. Abra a pasta do repositório pelo Unity Hub com Unity `6000.5.9f1`.
2. Aguarde a resolução dos pacotes descritos em `Packages/manifest.json`.
3. Abra `Assets/Scenes/SampleScene.unity` para inspecionar a base existente.
4. Leia a spec aprovada e revise o plano de implementação antes de iniciar a execução.

Para experimentar a praça, abra `Assets/Scenes/PlazaExplorationPrototype.unity`, pressione Play e mova com WASD ou setas. A cena está salva e não depende dos auxiliares em AgentScripts. `SampleScene`, os controles e os scripts compartilhados de movimento foram preservados.

## Documentação

- [Instruções para agentes](AGENTS.md).
- [Visão do produto e limites do MVP](docs/product/vision.md).
- [Spec da sprint 1](docs/specs/sprint-01-foundation.md).
- [Plano de implementação da sprint 1](docs/superpowers/plans/2026-10-15-sprint-01-foundation.md).
- [Backlog e checklist da sprint 1](docs/sprints/sprint-01.md).
- [Execução e evidências da tarefa 1](docs/sprints/sprint-01-task-01-progress.md).
- [Registro de decisões](docs/decisions/README.md).
- [Spec da praça explorável](docs/specs/plaza-exploration-prototype.md).
- [Evidências, testes e limitações da praça](docs/plaza-exploration-evidence.md).
- [Spec da composição artística](docs/specs/plaza-visual-dressing.md).
- [Composição aplicada, capturas e verificações](docs/plaza-dressing-evidence.md).

## Fluxo de desenvolvimento

Requisito → spec revisada e aprovada → plano de implementação revisado → código e testes → evidências de aceite → integração.

Alterações de escopo começam na spec. Use IDs de requisitos em tarefas, testes e revisões para manter rastreabilidade. A estrutura de pastas de gameplay será criada durante a implementação aprovada, conforme a necessidade de cada tarefa.

O arquivo canônico de instruções é `AGENTS.md`, na raiz, para descoberta pelos agentes.

## Testar movimento e entrada

No Unity, abra `Window > General > Test Runner` e execute EditMode e PlayMode. Os testes de física criam cenas temporárias isoladas; os testes de entrada usam teclado virtual e restauram os dispositivos ao terminar. Resultado registrado da tarefa 1: 3/3 EditMode e 29/29 PlayMode em Unity 6000.5.9f1.

Componentes em `Assets/Scripts/Player`: PlayerInputReader recebe as ações Move, Interact e Cancel de `Assets/Settings/FoundationControls.inputactions`; FoundationInputRouter encaminha Move ao PlayerMovement, que requer Rigidbody2D. Um objeto jogável também precisa de Collider2D. As referências são configuradas no Inspector; montagem do prefab/cena faz parte da tarefa 5.

`AgentScripts/FoundationSetup.cs` é um auxiliar para execução pelo Unity Pipeline que gera os controles pelo Editor; não é um componente para anexar a GameObjects. O asset de controles já está versionado.
