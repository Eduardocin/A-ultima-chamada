# UI13 — Créditos no estilo do jogo: execução e evidências

Data: 2026-12-01. Unity 6000.5.9f1. Spec: [UI13](../specs/ui-13-creditos.md). Branch `feature/ui-s7-creditos`, a partir da `development` em `f39c6cf`.

**Status: implementada; testes sem janela, capturas e build de macOS conferidos.** Playtest aprovado (Marcos, 2026-12-01: "joguei e está bom"), a partir do roteiro com legibilidade, subida dos créditos e pular com E; ele não relatou cada item em separado. Pendentes: o texto final dos créditos (grupo e Theo) e a rodada com janela.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI13-BG | Fundo `TitlePauseBackground` com cor 0,6, `AspectRatioFitter` em `EnvelopeParent`; faixa `UI_EndingShade` (degradê gerado por `generate_ui_sprites.py`, mais escuro no meio). As 8 faixas da UI07 saíram | `Ui13CreditsTests.TheLitCityIsTheBackground` |
| UI13-CREDITS | Cada pessoa em duas linhas: eixo em lilás (`#B9A8DA`), maiúsculo e espaçado; nome em branco. Três `UC_IconDiamond` filhos do bloco de créditos, subindo com o título. Material `UI_EndingText` (o da fonte com sombra) nos créditos e no fechamento. Os créditos sobem de fora da tela (y = -940) até a margem de cima (y = 90) | `TheCreditsListEachPersonUnderTheirAxis` e `TheTextsHaveAShadow` |
| UI13-SETUP | `Ui04Setup.CreateEnding` recria a cena (GUID preservado) e `Ui09Setup.ApplyToScene` aplica o estilo ao botão | Os 3 testes novos falharam antes e passam depois; `Ui07EndingTests` e `Ui09StyleTests` passam |

Os outros 4 sprites da UI09 saem iguais byte a byte do gerador.

## Capturas

Feitas sem janela: um teste temporário (já removido) passa o canvas para a câmera, renderiza em 1920x1080 e salva o PNG.

| | Créditos subindo | Fim |
| --- | --- | --- |
| Antes | ![](evidence/ui-13/antes-meio.png) | ![](evidence/ui-13/antes-fim.png) |
| Depois | ![](evidence/ui-13/depois-meio.png) | ![](evidence/ui-13/depois-fim.png) |

## Resultados

- **EditMode:** 193/193.
- **PlayMode sem janela:** 342/359, 2 pulados de propósito e 15 falhas, as mesmas da `development` em `f39c6cf`: 10 que só passam com janela, 3 que dependem do Eduardo e da Fernanda (lojas, árvores, direção do Elias) e 2 do PR 30 (`VillageDressingTests`).
- **Build de macOS:** `Success`, em pasta limpa, assinatura válida, também depois de extrair o zip. Executado pelo Marcos no playtest.

## Pendente

- Texto final dos créditos, com o grupo e o Theo: muda só o campo `creditsText` (ou a lista `Credits` do `Ui04Setup`).
- Rodada com janela, no final.
