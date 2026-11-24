# UI08 — Opção de volume e música da tela de início: execução e evidências

Data: 2026-11-16. Unity 6000.5.9f1. Spec: [UI08](../specs/ui-08-volume-musica-menu.md). Branch `feature/ui-s6-adiantamento`, a partir da `development` em `59401f2`. A mesma branch tem o ajuste das portas depois do PR #16 e a seção "Como jogar" do README (commit `bcce4f2`).

**Status: implementada e testada.** O aceite de playtest (ajustar os volumes com o teclado) é do Marcos.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI08-VOLUME | `AudioPreferences`: "Música" e "Sons" de 0 a 1, guardados em `PlayerPrefs`. O `AudioManager.Tick` aplica volume da cena × volume do jogador × abaixamento: a música usa "Música", e o ambiente e os efeitos usam "Sons". `VolumeSlider` liga um `Slider` a um canal, com passos de 10% pelas setas. Os sliders ficam na pausa, abaixo de Continuar e Sair, e no painel "Opções" da tela de início (`OptionsPanel`, que trava os botões de trás e devolve a seleção ao fechar) | EditMode `AudioPreferencesTests` (4); PlayMode `Ui08VolumeTests`: o slider da pausa baixa a música na hora e a escolha aparece na cena seguinte; o de sons baixa o ambiente e os efeitos; o painel abre com o primeiro slider selecionado |
| UI08-MENU | A `Title` ganhou `AudioManager` e `SceneMusic`, tocando o `MUS_plaza_base` com fade de 2 s. O vídeo de introdução abaixa a música (`MusicDuck`) e o fade a leva embora | PlayMode `Ui08VolumeTests`: a `Title` abre com o `MUS_plaza_base`; ao clicar em Jogar, a música vai a 0 sob a introdução |

As cenas foram regeradas pelo `Ui04Setup`: a `Title`, e a pausa da V2, da `Cafeteria` e da `PracaTeste`. Nas cenas de jogo, entraram só os objetos dos sliders; as portas da Fernanda continuaram as mesmas (conferido pela lista de nomes).

## Resultados

- **EditMode:** 139/139.
- **PlayMode completo:** 287/293, com 2 ignorados (`[Explicit]` do cartão).
  - 2 falhas eram dos testes novos: eles liam os sliders com o painel da pausa fechado. Corrigidos para abrir a pausa antes, e depois disso o PlayMode de UI e áudio deu 38/38.
  - As outras 2 falhas são as de teclado da V2 (`TerrainV2InputProbe` e `TerrainV2LiveWalksRegionsAndCaptures`), instáveis neste Mac. Elas passaram na rodada do PR #16 (284/284).
- **Build de macOS:** `Succeeded`, 0 erros. O app abriu sem erros no `Player.log`.

## Pendente

- **Playtest do Marcos:** ouvir a música da tela de início e ajustar os dois volumes com o teclado, na tela de início e na pausa.
- **Mixagem fina (resto da S6-MA-04):** quando chegarem os sons definitivos.
