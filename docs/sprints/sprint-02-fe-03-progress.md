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
- Suítes completas no Unity Editor após a revisão: **58/58 EditMode** e **161/161 PlayMode**, sem falhas, skips ou inconclusivos. A suíte PlayMode inclui `FoundationSceneTests` e `InvestigationFlowTests` contra cenas reais.
- `PracaTeste` aberta, limpa: roteador encontrado com quatro referências (`inputReader`, `movement`, `interaction`, `dialogueController`) válidas; **0 scripts ausentes** na cena. Em Play Mode, NPC Caio abriu uma sessão válida e a velocidade do Player passou de `(0, 3)` para `(0, 0)` com `ControlState=InDialogue` e trava externa ativa. A cena avançou frames; o Editor retornou ao modo de edição sem persistir essa sessão.
- Console após a repetição final: **0 erros** e **1 aviso** de `Unity.AI.Toolkit.Accounts` sobre indisponibilidade da Account API após 30 segundos. O aviso vem do pacote de Editor e não do código FE-03; o buffer histórico do CLI também contém as falhas RED esperadas.

## Limites

A GameView foi capturada em 760×576 com o diálogo aberto, porém a captura do CLI exibiu o mundo sem o Canvas, apesar de `DialogueView` e `DialogueContent` estarem ativos e conectados ao mesmo controlador. Por isso, a captura não foi usada como evidência de apresentação visual; o painel de diálogo continua coberto pelos testes de UI da suíte. A inspeção visual humana em Play Mode, build standalone e integração por Marcos permanecem pendentes. Nenhuma cena, prefab, pacote ou configuração global foi alterado nesta task.

## Revisão independente

A revisão do commit inicial `8b7c943` identificou dois cenários: liberar a trava enquanto o roteador estava desabilitado podia deixar uma intenção de movimento antiga ativa; o evento de estado era emitido antes de aplicar os bloqueios. Ambos foram reproduzidos por testes PlayMode em RED (2/26 falharam), corrigidos separadamente e passaram em GREEN (1/1 cada). A inspeção visual humana permanece pendente; não houve re-revisão após as correções, conforme o fluxo de execução aprovado.

Na primeira suíte completa após as correções, três testes de movimento da Foundation falharam (158/161). O teste `SceneKeyboardOpensAdvancesCancelsAndRestoresMovement` falhou também isolado naquela sessão do Editor; após reiniciar o Editor, passou isolado sem mudança de código. Uma nova execução completa no Editor reiniciado passou **161/161**. A causa da falha transitória não foi provada; o estado da sessão do Editor mudou entre as execuções. O teste recebeu instrumentação temporária para diagnóstico, removida antes da repetição final e ausente do commit.
