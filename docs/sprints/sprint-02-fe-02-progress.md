# S2-FE-02 — Execução e evidências

Data: 2026-10-27. Branch: `codex/s2-fe-02-clue-objects`, criada sobre o commit FE-01 `d356fdc` (PR #4 ainda aberto durante esta execução). Unity Editor `6000.5.9f1`. Abordagem e plano aprovados pelo usuário; implementação integral solicitada após a pausa na etapa 3.

## Resultado por requisito

| Requisito | Evidência |
| --- | --- |
| S2-FE-02-A | `ClueManager` encaminha ao `InvestigationState`; `ClueManagerTests` 2/2 em EditMode, incluindo eventos únicos, repetição, dados inválidos e estado ausente/desativado. |
| S2-FE-02-B | `ClueObjectTests` 9/9 em PlayMode: interação real, texto, sprite, coleta, repetição, duplicata e bloqueios. |
| S2-FE-02-C | `InspectableObjectClueTests` 8/8 em PlayMode; regressão Foundation `InspectableObjectAlternatesColor` 1/1. O prefab Foundation não recebeu pista. |
| S2-FE-02-D | Banco/fotografia migrados pelo Editor, com os mesmos dados, dois IDs e GUIDs de prefab; `InvestigationFlowTests` 4/4 após RED 0/4 sem o gerente. Fluxo completo, Caio, HUD, fonte e portão passaram. |
| S2-FE-02-E | `IInteractable`, IDs, eventos, `ClueData` e `InvestigationState` sem mudança. `ClueInteractable` legado preservado para cenas ainda não migradas; ADR-007 registra a transição para revisão de Sistemas. |

## Verificações

- TDD: Task 1 RED por ausência de `ClueManager`, GREEN 2/2; Task 2 RED por ausência de `ClueObject`, GREEN 9/9; Task 3 RED 0/8 por campos não implementados, GREEN 8/8; Task 4 RED 0/4 por `ClueManager` ausente na cena, GREEN 4/4 após migração.
- Suítes completas: EditMode **58/58** e PlayMode **153/153**, sem falhas, skips ou inconclusivos. Resultados estruturados em [JSON](sprint-02-fe-02-evidence.json).
- Migração idempotente: segunda execução de `ClueObjectMigration.Migrate` manteve SHA-256 idêntico nos dois prefabs e na cena. `.meta` dos prefabs/cena não mudou. O Editor relatou zero scripts ausentes e todas as referências obrigatórias dos dois `ClueObject` válidas.
- Inspeção GameView do banco: [antes](evidence/s2-fe-02/s2-fe-02-before.png) havia prompt “E — Examinar” e HUD 0/2; [depois](evidence/s2-fe-02/s2-fe-02-after.png) o diálogo abriu, a notificação de pista apareceu, HUD passou a 1/2 e o sprite mudou de `Banco_Normal` para `Banco_Examinado`. A fotografia estava visível [antes](evidence/s2-fe-02/s2-fe-02-photo-before.png) e oculta [depois](evidence/s2-fe-02/s2-fe-02-photo-after.png) da coleta, com diálogo/notificação e HUD 1/2. Console após testes e inspeção: **0 erros, 0 avisos**.

## Decisão durante a execução e limites

O plano previa transformar `ClueInteractable` em adaptador de `ClueObject`. Isso deixou a Praça sem interação antes de receber `ClueManager`; o teste do loop falhou 0/1 e passou 1/1 após restaurar o componente legado. Ele foi mantido para compatibilidade, e somente banco/fotografia migrados usam o gerente. A decisão está na [ADR-007](../decisions/ADR-007-clue-manager-objects.md) e no ledger da skill de execução.

A inspeção visual foi feita em GameView de 760×576 com conteúdo provisório; não representa aceite de layout final em todas as resoluções. Não houve build standalone nem aceite manual específico da FE-02 informado pelo usuário. Revisão independente da branch: nenhum problema crítico ou importante; lacuna menor de testes explícitos para controlador desativado/gerente sem estado/ID inválido nos consumidores foi adiada, pois os guardas existem e os testes gerais passaram. Commit local `6fdee1d` contém a implementação; o fechamento documental e as capturas da fotografia entram no commit seguinte. Push, PR e merge não fazem parte desta etapa. A revisão do contrato com Sistemas e a integração por Marcos continuam pendentes.

O PDF de referência já descreve `ClueObject`, `InspectableObject` e `ClueManager`; não precisa de correção conceitual. Um adendo técnico pode registrar que, neste MVP, `ClueManager` encaminha ao `InvestigationState` e que banco/fotografia são as duas pistas da Praça.
