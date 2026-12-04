# Conciliação do PR #22 (`codex/torre` → `development`) — Evidências de Verificação

Data: 2026-11-24  
Engine: Unity `6000.5.9f1` (batchmode em worktree limpa mesclando `origin/development` `3d5b398` sobre `codex/torre` `0c3fe61`)

## O que foi conciliado

1. **9 conflitos do Git resolvidos sem edição manual de YAML de cenas/prefabs:**
   - `Assets/Art/UI.meta`: preservado o GUID de `development` (`538dc9922afa44dce8772f532f4e9ec9`).
   - `Assets/Tests/EditMode/Ui04LogicTests.cs` (+ `.meta`): preservada a suíte homônima de `development` (`SceneExit`/`GameFreeze`); suíte de tema/quadro da `codex/torre` renomeada para `Assets/Tests/EditMode/UiThemeAndJournalLogicTests.cs`.
   - `docs/decisions/README.md`: preservada `ADR-012-cafeteria-interacoes-passagens.md` e renumerada a decisão da Torre para `ADR-013-tower-visual-revision.md`.
   - `Assets/Scripts/Investigation/InvestigationHudView.cs`: conciliado suporte multi-memória (`Entry[] memories`) com `readyObjective` e `showObjectiveLine`.
   - `Assets/Scripts/UI/PauseMenu.cs` e `Assets/Scripts/UI/MemoryJournalView.cs`: somadas guardas mútuas para `Esc` e `[M]` com `DialogueController`, `PauseMenu`, `VideoInterlude` e `SceneFader`.
   - `Assets/Scenes/Cafeteria.unity`, `Assets/Scenes/PlazaTerrainV2Prototype.unity`, `Assets/Scenes/PracaTeste.unity` e `Assets/Scenes/Tower.unity`: unificados no estilo pixel-art `UI09` (`UI_Panel` + `UI_Button`, `pixelsPerUnitMultiplier = 0.4f`) com camada reativa `UC_PixelBorder.png` (`16x16`, `PPU = 100`, `border = (5,5,5,5)`, `Point`, `Uncompressed`) que interpola de lilás (`Before`) para dourado (`After`) em `0.7s`, mantendo `CafeteriaAmbientPresentation`, portas `Door`, `DoorSfx`, `SceneArrival`, `SceneTravelSession` e sliders de volume na pausa.
   - `ProjectSettings/EditorBuildSettings.asset`: adicionada `Assets/Scenes/Tower.unity` junto às 5 cenas de `development` (`Title`, `PlazaTerrainV2Prototype`, `Cafeteria`, `Ending`, `CafeteriaEmBreve`).

## Resultados dos testes automatizados (Unity `6000.5.9f1`)

- **EditMode (suíte completa do projeto):** **182/182 aprovados** (`0` falhas, `0` ignorados).
  - Inclui `Ui09SpriteTests`, `S4FeSceneAuthoringTests`, `Ui04LogicTests`, `Ui05HudTests`, `UiThemeAndJournalLogicTests`, `TowerAnimationPresentationTests`, `TowerSpriteSequenceTests`, `CafeteriaAmbientPresentationTests`, `ReusablePrefabTests`, `AudioPreferencesTests` e `EndingTimelineTests`.
- **PlayMode (bateria integrada das frentes mescladas):** **91/91 aprovados** (`0` falhas, `0` ignorados).
  - Inclui `Ui09StyleTests` (6/6 cenas), `Ui04PresentationTests`, `MemoryJournalTests`, `Ui04FlowTests`, `Ui04SceneTests`, `Ui05CafeTests`, `Ui05SceneTests`, `Ui06TowerTests`, `Ui07EndingTests`, `Ui08VolumeTests`, `S4FeCafeteriaFlowTests`, `SceneArrivalTests`, `CafeteriaConditionalExamineTests`, `CafeteriaExamineTests`, `CafeteriaJourneyTests`, `CafeteriaAmbientSceneTests`, `TowerVisualRevisionSceneTests`, `InvestigationFlowTests`, `DialoguePresentationTests` e `DialogueRevealPresentationTests`.

## Limitações conhecidas

- Testes que dependem de `WaitForEndOfFrame` (`InteractionPresentationTests.PromptTracksAvailability`, `CameraFollowTests` e capturas de `AuroraTerrainV2VisualTests`) continuam exigindo execução no Unity Editor com janela aberta (não cobertos por `-batchmode`).
- Playtest manual humano pós-merge no Editor com janela e build standalone permanecem recomendados antes do fechamento final da sprint.
