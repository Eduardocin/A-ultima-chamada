# Sprints 2 e 3 — execução e evidências

Data: 2026-10-16. Unity 6000.5.9f1. Specs: [S02](../specs/sprint-02-memories-clues.md), [S03](../specs/sprint-03-investigation.md); decisões em [ADR-003](../decisions/ADR-003-sprint-02-03-investigation.md).
Branch: `codex/sprint-02`. Autorização: pedido do usuário "planejar e executar as próximas duas sprints"; detalhes escolhidos pelo agente e sujeitos a revisão.

## Entregas

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| S02-STATE | `InvestigationState`, `ClueData` | `InvestigationStateTests` (EditMode): descoberta, repetição, entrada inválida, evento |
| S02-CLUE | `ClueInteractable`, prefabs `ClueBench` (sprite examinado) e `CluePhoto` (coletada) | `InvestigationFlowTests` (PlayMode, pela `PlayerInteraction` real) |
| S02-HUD | `InvestigationHudView` | EditMode (`Format`) e PlayMode (texto na cena); captura de tela |
| S02-DIA / S03-NPC | `InvestigationNpc.SelectStage` e estágios | `InvestigationNpcTests` (EditMode); fluxo no PlayMode |
| S03-REQ / S03-REC | `MemoryData`, `TryReconstruct` | EditMode: pronto, sem requisitos, NPC errado, repetição, evento |
| S03-INTG | Cena `PracaTeste`: banco, fotografia, Caio, HUD | `FullInvestigationRecoversTheMemory` e `ClueIsNotRegisteredWhileAnotherDialogueIsOpen` |

Conteúdo: pistas "Bilhete no banco" e "Fotografia da fonte", memória "Amizade" associada ao Caio, seis diálogos em `Assets/ScriptableObjects/Investigation`. Autoria de Editor em `AgentScripts/InvestigationSetup.cs`.

## Resultados

- EditMode: 35/35.
- PlayMode: 103/103 (inclui as 2 novas e a regressão da sprint 1).
- Captura da PracaTeste: HUD "Pistas 0/2 / Memória: Amizade — bloqueada", Elias, Caio, Helena e Dona Marta renderizados.

## Limitações e pendências

- Roteiro humano com teclado real não executado; os testes usam a `PlayerInteraction` e chamadas diretas, não teclas.
- Sprites de itens recortados da folha de referência com remoção de fundo automática: bordas ruins, arte provisória (sprint 7).
- Helena e Dona Marta são decoração sem diálogo; apenas Caio é interativo.
- Banco e fotografia da folha de itens são os únicos itens usados; os demais continuam em `ItensInterativosReferencia.png`.
- A `PracaTeste` não está nas Build Settings. Transformação da praça, desbloqueio da Cafeteria e persistência ficam para a sprint 4 em diante.
- `.png` seguem o filtro LFS do `.gitattributes`; verificar cota e suporte do remoto antes do push.
