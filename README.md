# Última Chamada

Jogo 2D top-down de exploração narrativa em Aurora. O jogador investiga pistas, recupera memórias e percebe a transformação da cidade.

## Estado atual

Projeto Unity com URP 2D e `SampleScene`. As tarefas 1 e 2 da sprint 1 foram autorizadas e implementadas: entrada/movimento/colisão do player e acompanhamento da câmera. A câmera tem testes aprovados; o aceite visual será realizado na tarefa 5. As tarefas 3 a 6 permanecem pendentes. A cena integrada Foundation ainda não existe; será entregue na tarefa 5. Não há fluxo de build ou CI configurado.

## Começar

1. Abra a pasta do repositório pelo Unity Hub com Unity `6000.5.9f1`.
2. Aguarde a resolução dos pacotes descritos em `Packages/manifest.json`.
3. Abra `Assets/Scenes/SampleScene.unity` para inspecionar a base existente.
4. Leia a spec aprovada e revise o plano de implementação antes de iniciar a execução.

## Documentação

- [Instruções para agentes](AGENTS.md).
- [Visão do produto e limites do MVP](docs/product/vision.md).
- [Spec da sprint 1](docs/specs/sprint-01-foundation.md).
- [Plano de implementação da sprint 1](docs/superpowers/plans/2026-10-15-sprint-01-foundation.md).
- [Backlog e checklist da sprint 1](docs/sprints/sprint-01.md).
- [Execução e evidências da tarefa 1](docs/sprints/sprint-01-task-01-progress.md).
- [Execução e evidências da tarefa 2 — câmera](docs/sprints/sprint-01-task-02-progress.md).
- [Registro de decisões](docs/decisions/README.md).

## Fluxo de desenvolvimento

Requisito → spec revisada e aprovada → plano de implementação revisado → código e testes → evidências de aceite → integração.

Alterações de escopo começam na spec. Use IDs de requisitos em tarefas, testes e revisões para manter rastreabilidade. A estrutura de pastas de gameplay será criada durante a implementação aprovada, conforme a necessidade de cada tarefa.

O arquivo canônico de instruções é `AGENTS.md`, na raiz, para descoberta pelos agentes.

## Testar movimento e entrada

No Unity, abra `Window > General > Test Runner` e execute EditMode e PlayMode. Os testes de física criam cenas temporárias isoladas; os testes de entrada usam teclado virtual e restauram os dispositivos ao terminar. Resultado registrado após a tarefa 2: 3/3 EditMode e 35/35 PlayMode em Unity 6000.5.9f1, incluindo seis testes de câmera.

Componentes em `Assets/Scripts/Player`: PlayerInputReader recebe as ações Move, Interact e Cancel de `Assets/Settings/FoundationControls.inputactions`; FoundationInputRouter encaminha Move ao PlayerMovement, que requer Rigidbody2D. Um objeto jogável também precisa de Collider2D. As referências são configuradas no Inspector; montagem do prefab/cena faz parte da tarefa 5.

`AgentScripts/FoundationSetup.cs` é um auxiliar para execução pelo Unity Pipeline que gera os controles pelo Editor; não é um componente para anexar a GameObjects. O asset de controles já está versionado.

`Assets/Scripts/Camera/CameraFollow.cs` acompanha o Transform atribuído em `target` no Inspector ou por `SetTarget`, com offset XY configurável e Z inicial preservado. Configuração ortográfica, enquadramento e ligação ao player na Foundation pertencem à tarefa 5.
