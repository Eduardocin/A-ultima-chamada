# S2-FE-03 — Execução e evidências

Data: 2026-10-27. Branch: `codex/s2-fe-03-player-control-states`, criada sobre o commit FE-02 `5368cd5` (PR #5 aberto). Unity Editor `6000.5.9f1`. [Spec aprovada](../superpowers/specs/2026-10-27-s2-fe-03-player-control-states-design.md) e [plano aprovado](../superpowers/plans/2026-10-27-s2-fe-03-player-control-states.md).

## Resultado por requisito

| Requisito | Evidência |
| --- | --- |
| S2-FE-03-A | `PlayerControlState` e `FoundationInputRouter.ControlState`/`ControlStateChanged`/`SetExternalLock`. Testes de ordem de transição e ausência de evento duplicado em `DialogueInputRoutingTests`. |
| S2-FE-03-B | PlayMode: a trava zera imediatamente a velocidade, bloqueia prompt e alvo do mundo, congela direção e retoma a intenção mantida após liberar. `InteractionDirectionTests.ExternalLockFreezesDirectionUntilReleased` passou. |
| S2-FE-03-C | PlayMode: E avança e Escape fecha diálogo sob trava; ao fechar, o estado é `Locked`. Desabilitar controlador e roteador não libera a trava externa. |

## Testes e integração

- TDD: novos testes de estado primeiro falharam na compilação por enum/API ausentes; após a implementação, `DialogueInputRoutingTests` passou 21/21. Os testes de bloqueio falharam 3/24 por velocidade/controle ainda livres e o teste de direção falhou 1/1; após aplicar o estado ao mundo, passaram 24/24 e 1/1.
- Suítes completas no Unity Editor: **58/58 EditMode** e **159/159 PlayMode**, sem falhas, skips ou inconclusivos. A suíte PlayMode inclui `FoundationSceneTests` e `InvestigationFlowTests` contra cenas reais.
- `PracaTeste` aberta, limpa: roteador encontrado com quatro referências (`inputReader`, `movement`, `interaction`, `dialogueController`) válidas; **0 scripts ausentes** na cena. Em Play Mode, NPC Caio abriu uma sessão válida e a velocidade do Player passou de `(0, 3)` para `(0, 0)` com `ControlState=InDialogue` e trava externa ativa. A cena avançou frames; o Editor retornou ao modo de edição sem persistir essa sessão.
- Console ao final: **0 erros e 0 avisos** no estado atual do Editor. O buffer histórico do CLI inclui as falhas RED esperadas dos testes, mas o Console após a validação ficou limpo.

## Limites

A GameView foi capturada em 760×576 com o diálogo aberto, porém a captura do CLI exibiu o mundo sem o Canvas, apesar de `DialogueView` e `DialogueContent` estarem ativos e conectados ao mesmo controlador. Por isso, a captura não foi usada como evidência de apresentação visual; o painel de diálogo continua coberto pelos testes de UI da suíte. A inspeção visual humana em Play Mode, build standalone, revisão da branch e integração por Marcos permanecem pendentes. Nenhuma cena, prefab, pacote ou configuração global foi alterado nesta task.
