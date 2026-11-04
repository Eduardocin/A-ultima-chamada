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
- **PlayMode:** 116 testes executáveis, mais `MemoryCardCaptures`, que é `[Explicit]`. Entraram 13 testes da view e 1 de layout.
  - Com a janela do Unity em foco, tudo passa.
  - Em segundo plano, só os testes de teclado de `FoundationSceneTests` falham (ver Limitações).
- **Revisão final** por um revisor independente: 3 problemas importantes corrigidos (scripts de autoria, texto reconstruído preservado, contagem real dos pedaços).
  - Também foi corrigido o corte da frase de 100 caracteres: no modo expandido, o texto usa auto-size de 28 a 24.
  - Pendências menores registradas abaixo.
- **Capturas** em [evidence/ui-01](evidence/ui-01/), nos quatro momentos (compacto, expandido, reconstruída e entregue) e nas duas resoluções.
  - A primeira rodada mostrou o objetivo em cima da dica de controles. Ele foi movido para `(24, -104)` com largura 860.
  - A altura expandida do cartão caiu de 200 para 160.

## Limitações e pendências

- **Testes instáveis da `Foundation`.** Os testes de teclado de `FoundationSceneTests` dependem de a Game View do Unity estar em foco.
  - Com o Editor em segundo plano, até 6 desses testes falham.
  - O último commit antes desta mudança também falhou uma vez nas mesmas condições.
  - Não foram alterados aqui. A correção fica com o eixo Gameplay.
- **Arte e fonte provisórias:** retângulos com a paleta do deck e a fonte padrão do TMP. A fonte Hearth e a moldura em pixel art ficam para a Sprint 6.
- **Textos provisórios:** fragmentos e frase reconstruída para o Theo revisar.
- **Capturas:** usam canvas em `ScreenSpaceCamera`, por isso sprites do mundo, como o Caio, aparecem por cima do objetivo. No jogo o canvas é Overlay e fica na frente. A notificação também aparece fixa nas capturas porque o tempo não avança entre elas.
- **Pendências menores da revisão:**
  - o cartão pode ficar preso em "recolhendo" se o `DialogueController` for desativado sem `Close()`;
  - o fallback da frase não ignora pistas nulas;
  - as capturas mostram a notificação antiga;
  - na Scene view aparece um cartão vazio;
  - o layout usa uma linha para ícone e rótulo e outra para a frase.
- **Roteiro humano:** o Marcos jogou a `PracaTeste` com teclado real em 2026-10-17 e aprovou o cartão.

## Atualização 2026-11-02 — mesclagem com a `development` (PRs #3 e #4)

- **Modelo novo:** a ADR-006 trouxe a descoberta de memória pela carta. O cartão foi adaptado conforme o adendo da spec UI01:
  - fica oculto até a descoberta;
  - abre com o `openingFragment` "Uma praça" em destaque;
  - tem 2 pedaços (banco e fotografia).
- **Conflitos resolvidos:** o objetivo combina os textos sem contagem com o parâmetro `discovered`. O `InvestigationHudView` continua removido, e os testes da `development` que usavam o HUD passaram a conferir o objetivo. A `PracaTeste` veio da `development` e o cartão foi recolocado pelo `MemoryCardSetup`.
- **Resultados:**
  - EditMode: 70/70.
  - PlayMode: 149 de 150 testes executáveis, com o teste explícito de capturas pulado.
  - A única falha é `FoundationSceneTests.CameraFollowsScenePlayerAndKeepsDepth`. Ela aparece igual na `development` pura, testada numa cópia separada (câmera em -1,387 contra cerca de -3,26 esperado). Vem do PR #3 e fica com o eixo Gameplay.
- **Capturas:** regeneradas em `evidence/ui-01/`.
