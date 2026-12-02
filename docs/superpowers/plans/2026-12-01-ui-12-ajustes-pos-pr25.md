# Plano — UI12, ajustes depois do PR 25

Spec: [ui-12-ajustes-pos-pr25.md](../../specs/ui-12-ajustes-pos-pr25.md). Branch `feature/ui-s7-pos-pr25`, a partir de `6e1d9ad`.

- [x] Testes primeiro, vistos falhando: `Ui12GateTests` (colunas) e `TowerEndingTests` (final pelo sino, porta para a praça).
- [x] UI12-GATE: `MemoryGate` mantém `OpenPosts` ativo e desliga só os renderers com o sprite After.
- [x] UI12-END: `Ui04Setup` sem saída da Torre para o Ending e religando o fader do sino; objetivo dos dados do HUD. Rodar o `ConfigureTower` numa cópia da Torre e conferir. Objetivo visível: decisão do Marcos.
- [x] UI12-REACH e UI12-DOC: alcance real no teste da pista; texto da `plaza-gate-after.md`.
- [x] EditMode e PlayMode sem janela; build de macOS; evidências.
