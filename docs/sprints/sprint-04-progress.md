# Sprint 4 — Vertical slice da Praça: execução e evidências

Data: 2026-10-16. Unity 6000.5.9f1. Spec: [S04](../specs/sprint-04-plaza-vertical-slice.md); decisões: [ADR-004](../decisions/ADR-004-sprint-04-plaza-slice.md). Branch `codex/sprint-02`.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| S04-FRAG | Pista "Carta rasgada" (`ClueLetter`), memória Amizade exige 3 pistas | PlayMode: carta some ao coletar; HUD "Pistas 0/3" |
| S04-OBJ | `InvestigationObjective` + linha no HUD | EditMode (4 estágios) e PlayMode (texto em cada etapa) |
| S04-FEED | `NotificationQueue` + `NotificationView` | EditMode (ordem, expiração, vazias); PlayMode (carta); mensagem de memória só em EditMode — no PlayMode a fila ainda mostrava a pista anterior |
| S04-TRANS | `StateSpriteSwap`: fonte e 2 postes | PlayMode antes/depois; capturas de tela |
| S04-GATE | `MemoryGate` no arco sul | PlayMode: trancado bloqueia e dá dica; aberto deixa passar |
| S04-LOOP | `FullPlazaLoopRecoversTheMemoryAndOpensTheGate` | PlayMode, ponta a ponta |

## Resultados

- EditMode 42/42; PlayMode 103/103 (inclui regressão das sprints 1–3).
- Play Mode da `PracaTeste` sem erros no Console (checado após limpar o buffer).
- Capturas inspecionadas: antes (fonte seca, postes apagados, portão fechado, objetivo "explore a praça") e depois (fonte restaurada, postes acesos, portão aberto, objetivo "atravesse o portão"). A primeira captura mostrou a fonte desalinhada em 1,16 unidade do mapa; corrigido (fonte e colisor em x=1,16).

## Limitações e pendências

- Arte provisória: sprites recortados da folha de referência por remoção automática de fundo; o poste aceso mantém um halo escuro.
- Atravessar o portão não carrega a Cafeteria (sprint 5); o resultado verificável é o portão aberto e a passagem livre.
- Roteiro humano com teclado real não executado. Os testes dirigem o jogador por física e `PlayerInteraction`, não por teclas.
- `PracaTeste` continua fora das Build Settings.
- `.png` seguem o filtro LFS do `.gitattributes`; verificar o remoto antes do push.
