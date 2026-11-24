# UI09 — Arte da interface em pixel art: execução e evidências

Data: 2026-11-16. Unity 6000.5.9f1. Spec: [UI09](../specs/ui-09-arte-interface.md), estilo **B, Noite de Aurora**. Branch `feature/ui-s6-arte`, a partir da `development` em `0eb1ce4`.

**Status: implementada e testada.** Falta o Marcos aprovar o visual no build.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI09-SPRITES | `AgentScripts/generate_ui_sprites.py` (determinístico, sem assets externos) gera 4 sprites em `Assets/Art/UI/`: painel (16x16, borda 5), botão (16x12, borda 4, em tons neutros para o tint lilás e dourado do `Button`), trilho (8x6, borda 2) e alça do slider (6x10). O `Ui09Setup.ImportSprites` importa com 9-slice, filtro Point, sem compressão e sem mipmaps | EditMode `Ui09SpriteTests` (4) |
| UI09-APPLY | `Ui09Setup.ApplyAll` muda só a aparência em 6 cenas: `Title`, V2, `Cafeteria`, `Ending`, `CafeteriaEmBreve` e `PracaTeste`. Botões e sliders são achados pelo componente; os painéis, como qualquer `Image` escura, opaca e não esticada; o nome de quem fala fica dourado. O `Ui04Setup` passa a criar a pausa, as Opções, os botões e os sliders já no estilo | PlayMode `Ui09StyleTests`: nas 6 cenas, nenhum painel liso sobrou e todos os botões e sliders usam as molduras. Teste de autoria: o `ConfigureCafeteria`, rodado de novo numa cópia, recria a pausa já no estilo |

Por cena: `Title` com 4 botões, 2 sliders e 1 painel; V2 com 2 botões, 2 sliders, 6 painéis e o nome; `Cafeteria` com 2 botões, 2 sliders, 5 painéis e o nome; `PracaTeste` com 2 botões, 2 sliders, 5 painéis e o nome; `Ending` e `CafeteriaEmBreve` com 1 botão cada. Nenhum objeto foi acrescentado, removido ou movido nas cenas dos outros eixos. Nas nossas, o painel de Opções da tela de início desceu para não cobrir o título.

## Antes e depois

Capturas da Game View em [evidence/ui-09](evidence/ui-09/), nos prefixos `before-` e `after-`: tela de início, Opções, diálogo na praça, pausa na praça, Cafeteria e Ending.

- **Primeira aplicação:** a moldura de 4 unidades por pixel fazia o texto do HUD e da dica "PRAÇA DE AURORA" encostar na borda. O painel de Opções cobria o título, e os botões apareciam através dele.
- **Ajuste:** pixel de 2,5 unidades, fundo opaco, painel de Opções mais baixo e corpo do botão mais claro, para o selecionado ficar dourado.

## Resultados

- **EditMode:** 143/143.
- **PlayMode completo:** 298/302, com 2 ignorados (`[Explicit]` do cartão). As 2 falhas são os testes de teclado da V2, instáveis neste Mac. Eles passaram na rodada do PR #16.
- **Build de macOS:** `Succeeded`, 0 erros. O app abriu sem erros no `Player.log`.

## Pendente

- **Aprovação visual do Marcos no build.**
- **Fonte em pixel (decisão 3):** fica para depois, porque baixar uma fonte de terceiros pede autorização.
- **Arte feita à mão:** pode substituir os PNGs mantendo nomes, tamanhos e bordas de 9-slice.
