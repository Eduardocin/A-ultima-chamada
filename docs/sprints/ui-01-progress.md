# UI01 — Cartão de memória: execução e evidências

Data: 2026-10-17. Unity 6000.5.9f1. Spec: [UI01](../specs/ui-01-memory-card.md). Decisões: [ADR-005](../decisions/ADR-005-ui-01-memory-card.md). Plano: [2026-10-17-ui-01-memory-card](../superpowers/plans/2026-10-17-ui-01-memory-card.md). Branch `feature/ui-memory-panel`, só local.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI01-DATA | `ClueData.memoryFragment`, `MemoryData.reconstructedText` e textos provisórios nos assets da Amizade | EditMode: fallbacks e trim (`MemoryCardTextTests`) |
| UI01-TEXT | `MemoryCardText` (função pura) | EditMode: estágios, ordem, destaque, sem dígitos nem "???" |
| UI01-PIECES | Pedaços do ícone em `MemoryCardView` | PlayMode: `FilledPieces` em cada etapa (`MemoryCardViewTests`, `InvestigationFlowTests`) |
| UI01-COMPACT | Cartão de 480 de largura (25% de 1920) no canto superior direito; frase em 1 linha com reticências | Capturas 1280×720 e 1920×1080 em `evidence/ui-01/` |
| UI01-EXPAND | Expande 4 s ao descobrir pista, com destaque dourado; reinicia o tempo na pista seguinte | PlayMode: expandir, recolher, reiniciar, pista de outra memória e diálogo aberto |
| UI01-READY | Borda e pedaços dourados, só a frase reconstruída | PlayMode e captura `3-reconstruida` |
| UI01-RECOVER | Fica dourado, espera o diálogo fechar, recolhe em 3 s; nasce oculto se a memória já foi recuperada | PlayMode: com e sem `DialogueController`, e memória já recuperada |
| UI01-OBJ | Objetivo sem contagem e sem o nome do Caio, em `ObjectiveView` próprio | EditMode (`Sprint4LogicTests`) e PlayMode |
| UI01-REPLACE | `InvestigationHudView` removido; `MemoryCardSetup` monta a cena; `PlazaSetup` e `InvestigationSetup` não recriam o HUD | PlayMode: `FullPlazaLoopRecoversTheMemoryAndOpensTheGate` sem checklist na tela |

## Resultados

- **EditMode:** 51/51. O teste de HUD antigo foi removido e entraram 9 testes de texto.
- **PlayMode:** 114/114 na regressão da tarefa 4.
  - Entraram 11 testes da view.
  - `MemoryCardCaptures` é `[Explicit]` e só roda por filtro.
- **Capturas** em [evidence/ui-01](evidence/ui-01/), nos quatro momentos (compacto, expandido, reconstruída e entregue) e nas duas resoluções.
  - A primeira rodada mostrou o objetivo em cima da dica de controles. Ele foi movido para `(24, -104)` com largura 860.
  - A altura expandida do cartão caiu de 200 para 160.

## Limitações e pendências

- **Testes instáveis da `Foundation`.** Os testes de teclado de `FoundationSceneTests` dependem de a Game View do Unity estar em foco.
  - Com o Editor em segundo plano, de 1 a 5 desses testes falham.
  - O último commit antes desta mudança também falhou uma vez nas mesmas condições.
  - Não foram alterados aqui. A correção fica com o eixo Gameplay.
- **Arte e fonte provisórias:** retângulos com a paleta do deck e a fonte padrão do TMP. A fonte Hearth e a moldura em pixel art ficam para a Sprint 6.
- **Textos provisórios:** fragmentos e frase reconstruída para o Theo revisar.
- **Capturas:** usam canvas em `ScreenSpaceCamera`, por isso sprites do mundo, como o Caio, aparecem por cima do objetivo. No jogo o canvas é Overlay e fica na frente. A notificação também aparece fixa nas capturas porque o tempo não avança entre elas.
- **Roteiro humano:** o Marcos ainda não jogou a `PracaTeste` com teclado real.
