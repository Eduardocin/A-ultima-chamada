# ADR-003 — Sprints 2 e 3: pistas, memória e investigação

Data: 2026-10-16. Status: aceita pelo pedido do usuário ("Execute") para planejar e executar as sprints 2 e 3; os detalhes abaixo foram escolhidos pelo agente e podem ser revistos.

## Contexto

A visão do produto descreve apenas o foco das sprints 2 e 3. Não havia spec, e o AGENTS.md exige spec antes de implementar. O usuário autorizou planejar e executar; as lacunas foram preenchidas com os padrões abaixo.

## Escolhas

- Estado de partida em `InvestigationState` (MonoBehaviour de cena, sem singleton); conteúdo em ScriptableObjects (`ClueData`, `MemoryData`) nunca alterados em runtime.
- HUD fixo no lugar de diário navegável: evita nova ação de entrada e alteração do asset de controles.
- Reconstrução ocorre conversando com o NPC associado quando as pistas estão completas, em vez de uma tela de associação: o MVP não tem inventário complexo.
- Novos componentes (`ClueInteractable`, `InvestigationNpc`) implementam `IInteractable` e reaproveitam `DialogueController`; `NpcInteractable` e `InspectableObject` ficam intactos.

Nota de 2026-10-27: a [ADR-007](ADR-007-clue-manager-objects.md) substitui apenas a escolha de manter `InspectableObject` sempre sem pista e introduz `ClueObject` para banco/fotografia. `ClueInteractable` permanece como componente legado; as demais escolhas desta ADR continuam válidas.
- Primeiro conteúdo: memória "Amizade" com as pistas Bilhete no banco e Fotografia da fonte, NPC Caio, na cena de teste `PracaTeste`.

## Alternativas

Diário com ação de entrada própria; árvore de diálogo ramificada; singleton de estado. Rejeitadas por ampliarem escopo ou acoplamento.

## Consequências

Persistência, diário e múltiplas memórias ficam para sprints futuras. Requisitos afetados: S02-*, S03-*.
