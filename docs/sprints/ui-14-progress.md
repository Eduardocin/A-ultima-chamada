# UI14 — Vídeos da Música e da memória final: execução e evidências

Data: 2026-12-02. Unity 6000.5.9f1. Spec: [UI14](../specs/ui-14-videos-musica-final.md). Branch `feature/ui-s7-videos-2`, a partir da `development` em `9876618`.

**Status: implementada; testes sem janela e build de macOS conferidos.** Playtest aprovado (Marcos, 2026-12-02: "Joguei, pode commitar").

| Requisito | Entrega | Verificação |
| --- | --- | --- |
| UI14-CLIPS | `VID_memory_music.webm` (20,30 s) e `VID_memory_final.webm` (28,59 s), 1280x720, VP8 + Vorbis estéreo, -21,0 e -21,2 LUFS. Trilhas `musica` e `final` no `generate_video_soundtracks.py`; o clarão da introdução virou `flash`. O `convert_videos.sh` recebe `faixa=arquivo` e converte só o que for passado | `Ui14VideoTests.TheDeliveredVideoHasSoundAndItsFullLength`. Trilhas da introdução e da Amizade iguais amostra por amostra (diferença máxima 0,0); os dois `.webm` delas não mudaram |
| UI14-WIRE | `Ui04Setup.UpdateMemoryVideos` preenche só o `video` do `MemoryPresentation` da Cafeteria e da Torre. Diff da Torre: 1 linha. Na Cafeteria, além dela, 3 campos com valores padrão gravados pelo Unity | `Ui14VideoTests.TheSceneShowsItsMemoryWithItsVideo` e `Ui14MemoryVideoTests` (vídeo toca na recuperação; a vitrola e o `MUS_final` só entram depois; `AMB_tower_recovered` na Torre) |

Os 6 testes novos falharam antes (sem arquivo, sem referência, sem vídeo) e passam depois. `CafeteriaJourneyTests.RecoveringMusicaAfterTheJourneyBringsTheGramophone` e `Ui05SceneTests.RecoveringTheMusicPlaysTheGramophoneAfterTheDialogue` passaram a pular o vídeo antes de conferir a vitrola (decisão 3).

## Resultados

- **EditMode:** 197/197.
- **PlayMode sem janela:** 344/361, 2 pulados de propósito e 15 falhas, as mesmas da `development` em `9876618`: 10 que só passam com janela, 3 que dependem do Eduardo e da Fernanda (lojas, árvores, direção do Elias) e 2 do PR 30 (`VillageDressingTests`). A rodada que encontrou a 16ª falha (o teste da UI05 acima) foi seguida de uma rodada dos 18 testes de Cafeteria e Torre, todos passando.
- **Build de macOS:** `Success`, em pasta limpa, assinatura válida, também depois de extrair o zip. Os dois vídeos estão nos recursos do build (`sharedassets2` e `sharedassets3`).

## Pendente

- Windows (BUG-017) e a rodada com janela, no final.
