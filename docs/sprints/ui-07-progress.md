# UI07 — Tela de encerramento: execução e evidências

Data: 2026-11-16. Unity 6000.5.9f1. Spec: [UI07](../specs/ui-07-ending.md). Branch `feature/ui-s5-ending`, a partir da `development` em `5b64ca4`.

**Status: implementada e testada.** Ainda não há como chegar à `Ending` jogando: o gatilho de fim de jogo é da Fernanda (S5-FE-03) e da Iasmin (S5-IA-02).

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI07-SCENE | `Ui04Setup.CreateEnding` cria `Assets/Scenes/Ending.unity`: câmera, `EventSystem`, `AudioManager`, `SceneFader`, `VideoCanvas` e o canvas com fundo escuro e brilho dourado embaixo. A `Ending` entrou no Build Settings depois da `Cafeteria` | PlayMode `Ui07EndingTests.TheEndingPlaysTheThemeAndRunsToTheBackButton` |
| UI07-SEQUENCE | `EndingScreen` mais `EndingTimeline`, a lógica pura: texto de fechamento por 6 s, com fade de 1 s na entrada e na saída; créditos subindo por 14 s; e o botão "Voltar ao início" um quadro depois do fim, para o Enter que pulou não apertar o botão. E, Enter e Esc pulam para o fim, ligando só as ações que estavam desligadas | EditMode `EndingTimelineTests` (3); PlayMode `EJumpsToTheEnd` com tecla real e `TheBackButtonReturnsToTheTitle` |
| UI07-AUDIO | O `MUS_final` entra com fade de 2 s. O vídeo `VID_ending.webm` é opcional e toca antes do texto pelo `VideoInterlude`; hoje não existe | PlayMode: a cena começa com o `MUS_final` |

Também mudou: `Ui04Setup.CreateAudioManager` passou a ser compartilhado entre a praça e a `Ending`, e o `ConfigureAll` agora inclui o `CreateEnding`.

## Resultados

- **EditMode:** 128/128.
- **PlayMode de UI e áudio** (UI03 a UI07, vídeo, fader, música, SFX e fluxo de investigação): 58 testes passaram na primeira rodada, e as 3 falhas eram só os testes novos da UI07. Depois da correção abaixo, os 3 passaram.
- **Build de macOS:** `Succeeded`, 0 erros. O app abriu e o `Player.log` não tem erro. A `Ending` não foi vista no build, porque ainda nada leva até ela.

## Corrigido no caminho

- **Testes de cena com `InputTestFixture`:** o fixture reinicia o Input System enquanto o módulo de UI da cena está ativo, o que gerava exceções (`statePtr` nulo). Os testes passaram a usar um teclado temporário no Input System real, como os testes da V2.
- **Tecla no Editor:** o Play Mode no Editor só recebe teclado com a Game View em foco. O teste do E ajusta e restaura as configurações do Input System para isso. Esta é provavelmente a mesma causa da instabilidade dos testes de teclado da V2 (`TerrainV2InputProbe`) aqui no macOS.

## Pendente

- **Fernanda e Iasmin:** o gatilho de fim de jogo deve chamar `SceneFader.FadeTo("Ending")`.
- **Eduardo:** a visão panorâmica (S5-ED-04) entra dentro da cena `Ending`, por baixo do `EndingCanvas`. Até lá, só uma pessoa edita a cena por vez.
- **Theo:** o texto de fechamento e os créditos (S5-TH-04), que são campos do `EndingScreen` na cena, e o vídeo opcional `VID_ending.webm`.
- **Playtest do Marcos:** só quando houver como chegar à `Ending`.
