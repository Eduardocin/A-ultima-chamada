# UI10 — Vídeos finais: execução e evidências

Data: 2026-12-01. Unity 6000.5.9f1. Spec: [UI10](../specs/ui-10-videos-finais.md). Branch `feature/ui-s7-videos`, a partir da `development` em `c5fc279`.

**Status: implementada; testes sem e com janela e builds conferidos.** Playtest feito pelo Marcos, que informou em 2026-12-01 que jogou, testou e que a imagem é final. Falta a verificação no Windows.

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI10-CLIPS | Os dois `.webm` finais (1280x720, VP8, Vorbis), gerados por `convert_videos.sh` e `generate_video_soundtracks.py`. Nenhuma cena e nenhum `.meta` dos vídeos mudou | EditMode `Ui10VideoAssetTests` (2). Áudio com correlação de 0,999 com a v1 aprovada. Os bytes dos dois vídeos estão nos builds de macOS e Windows |
| UI10-VOLUME | `VideoInterlude` aplica `AudioPreferences.Music` às faixas do clipe | PlayMode `Ui10VideoVolumeTests` (6). Sem a correção, com Música em 0,3 o vídeo tocava em 1,0. Retirar a linha faz 3 testes falharem |
| UI10-TEST | `Assets/Tests/Fixtures/VID_test.webm` (o provisório de 4 s) nos testes que só precisam de um vídeo. O gerador de provisórios só escreve a fixture | Suítes abaixo |

A suposição da spec foi confirmada por teste: durante a introdução, um clique sobre Opções não chega ao botão e nada fica selecionado para o teclado.

## Resultados

- **EditMode:** 187/187.
- **PlayMode sem janela:** 337/349, 2 pulados de propósito e 10 falhas: 8 de `WaitForEndOfFrame`, que não roda em batchmode (7 `CameraFollowTests` e `InteractionPresentationTests.PromptTracksAvailability`), e 2 de teclado da V2 (`TerrainV2InputProbe` e `TerrainV2LiveWalksRegionsAndCaptures`), que precisam da janela em foco. As 10 passaram na rodada com janela.
- **PlayMode com janela (Editor, macOS):** 347/349, 0 falhas e 2 pulados de propósito (`MemoryCardCaptures.CaptureStages` e `MemoryCardLayoutTests.LongestAllowedReconstructedTextFitsExpandedCard`). Inclui os 6 de `Ui10VideoVolumeTests`.
- **Builds:** macOS e Windows `Success`, 6 cenas cada; assinatura do macOS válida, também depois de extrair o zip. O build de Windows não foi executado.

## Pendente

- Windows: abrir o build e assistir aos dois vídeos.
- Se as legendas mudarem, basta rodar `convert_videos.sh` de novo.
