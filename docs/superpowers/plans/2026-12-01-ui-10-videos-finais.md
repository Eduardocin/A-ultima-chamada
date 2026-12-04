# Plano — UI10, vídeos finais

Spec: [ui-10-videos-finais.md](../../specs/ui-10-videos-finais.md). Branch `feature/ui-s7-videos`, a partir de `c5fc279`.

- [x] Testes primeiro, vistos falhando: `Ui10VideoAssetTests` (EditMode) e `Ui10VideoVolumeTests` (PlayMode).
- [x] UI10-TEST: `Assets/Tests/Fixtures/VID_test.webm`; apontar `Ui04FlowTests` e `MemoryJournalTests` para ele; o gerador de provisórios só escreve a fixture.
- [x] UI10-CLIPS: `AgentScripts/generate_video_soundtracks.py` e `convert_videos.sh`; trocar os dois `.webm` sem tocar nos `.meta`.
- [x] UI10-VOLUME: `VideoInterlude` aplica `AudioPreferences.Music` às faixas do clipe, depois de definir o clipe e antes do `Play()`.
- [x] EditMode e PlayMode completos; confirmar que cenas e `.meta` dos vídeos não mudaram.
- [x] Builds macOS e Windows; conferir assinatura e vídeos dentro do pacote. Playtest do Marcos.
