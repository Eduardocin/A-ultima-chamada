# PR #22 (`codex/torre` → `development`) Conflict Resolution Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Merge `origin/development` (`3d5b398`) into `codex/torre`, resolving all 9 Git conflicts and unifying gameplay HUD/Journal panels onto `development`'s `UI09` pixel-art frames with smooth Before (lilac) → After (gold) border/accent transitions.

**Architecture:** Start from an isolated worktree of `codex/torre` (preserving dirty files in the user's checkout), merge `origin/development` taking `development`'s scene/asset base for the 3 conflicted scenes and `UI.meta`, reconcile `InvestigationHudView` and `PauseMenu` in C#, rename colliding `Ui04LogicTests.cs` (`codex/torre`) → `UiThemeAndJournalLogicTests.cs` and `ADR-012-tower-visual-revision.md` → `ADR-013-tower-visual-revision.md`, then run an idempotent Unity `6000.5.9f1` Editor batch pass that restores `CafeteriaAmbientPresentation` in `Cafeteria.unity`, regenerates the pixel-art `UC_PixelBorder.png` + `UltimaChamadaHudCanvas.prefab`, applies `UltimaChamadaUiBuilder` across all 4 gameplay scenes, and updates `EditorBuildSettings.asset`.

**Tech Stack:** Unity `6000.5.9f1`, C#, uGUI, Input System, TextMeshPro, NUnit (EditMode + PlayMode), Git / Git LFS.

**Spec:** `docs/superpowers/specs/2026-11-24-pr22-conflict-resolution-design.md`

## Global Constraints

- Unity `6000.5.9f1` (`C:\Program Files\Unity\Hub\Editor\6000.5.9f1\Editor\Unity.exe`); never hand-edit `.unity` or `.prefab` YAML.
- Preserve uncommitted changes in the user's main checkout without `git reset --hard`, `git clean`, or destructive `checkout`.
- All panels use `Assets/Art/UI/UI_Panel.png` (`Image.Type.Sliced`, `pixelsPerUnitMultiplier = 0.4f`, border `(5,5,5,5)`); all `UnityEngine.UI.Button` instances use `Assets/Art/UI/UI_Button.png` (`Image.Type.Sliced`, `pixelsPerUnitMultiplier = 0.4f`, border `(4,4,4,4)`).
- Reactive border child `UI04_Border` uses `Assets/Art/UI/Generated/UC_PixelBorder.png` (`16x16`, `PPU = 100`, `border = (5,5,5,5)`, `FilterMode.Point`, `Uncompressed`, `pixelsPerUnitMultiplier = 0.4f`) tinted by `UiThemePaletteController` (`Before` → `After` in `0.7s`).
- `PauseMenu` keeps `development`'s layout, `VolumeSlider`s (`Música`/`Sons`), `VideoInterlude`, `SceneFader`, and `Title` return untouched, only wiring `memoryJournal`.
- No new `ObjectReference` fields on `DialogueView`, `InteractionPromptView`, `InvestigationHudView`, or `NotificationView` that could remain null in `Tower.unity` (`TowerVisualRevisionSceneTests`).

## Review Focus

1. **Pressing `[M]` while `VideoInterlude.IsPlaying` or `SceneFader.IsLeaving` is true:** `MemoryJournalView` must refuse to open during an active video interlude or scene fade transition, just as it already refuses during dialogue or pause.
2. **Multi-memory `InvestigationHudView` in `Cafeteria` (`Entry[] memories` = `[Amizade, Música]`):** `InvestigationHudView.Refresh()` must omit the trailing objective line when `showObjectiveLine == false` even when `memories.Length > 0` (while static `Format(state, entries)` defaults `showObjectiveLine = true` so `Ui05HudTests` stays unchanged), and `UltimaChamadaUiBuilder.ResolveAreaMemory` must pick `Memory_music` in `Cafeteria` rather than `memories[0]` (`Amizade`).
3. **Clicking the dark modal backdrop (`UI04_MemoryOverlay`) without a `Button` lacking `UI_Button`:** `Ui09StyleTests` requires every `Button` in the scene to have `targetGraphic.sprite.name == "UI_Button"`; replacing the overlay's `Button` with `MemoryOverlayBackdrop : MonoBehaviour, IPointerClickHandler` (closing only when clicking outside `UI04_MemoryJournal`, while keeping optional `backdropButton` support in `MemoryJournalView`) satisfies `Ui09StyleTests` and prevents clicks inside the card from closing the modal.
4. **1:1 pixel alignment between `UI_Panel` and `UC_PixelBorder`:** `UC_PixelBorder.png` must be `16x16`, `spritePixelsPerUnit = 100f`, `spriteBorder = (5,5,5,5)`, `FilterMode.Point`, `Uncompressed`, and `Image.pixelsPerUnitMultiplier = 0.4f` so the reactive border aligns pixel-for-pixel over `UI_Panel` at any resolution.
5. **Scenes without `VideoInterlude`/`SceneFader`/`PauseMenu` (`Tower.unity`, `PracaTeste.unity`):** `UltimaChamadaUiBuilder` and `MemoryJournalView` must treat `PauseMenu`, `VideoInterlude`, and `SceneFader` as optional without leaving null required references on core views tested by `TowerVisualRevisionSceneTests`.

---

### Task 1: Isolated Worktree, Git Merge Base Resolution, ADR-013 Rename, and Runtime C# Conciliation

**Files:**
- Create: `Assets/Scripts/UI/MemoryOverlayBackdrop.cs` (with `.meta` via Unity)
- Create: `Assets/Tests/EditMode/UiThemeAndJournalLogicTests.cs` (renamed from `codex/torre`'s `Ui04LogicTests.cs`)
- Rename: `docs/decisions/ADR-012-tower-visual-revision.md` → `docs/decisions/ADR-013-tower-visual-revision.md`
- Modify: `docs/decisions/README.md`, `docs/sprints/sprint-06-commit-preparation.md`
- Modify: `Assets/Scripts/Investigation/InvestigationHudView.cs`
- Modify: `Assets/Scripts/UI/PauseMenu.cs`
- Modify: `Assets/Scripts/UI/MemoryJournalView.cs`
- Modify: `Assets/Tests/PlayMode/MemoryJournalTests.cs`

**Interfaces:**
- Produces:
  - `InvestigationHudView.Format(InvestigationState state, IReadOnlyList<Entry> entries, bool showObjectiveLine = true)` and `Format(InvestigationState state, ClueData[] clues, MemoryData memory, string recoveredObjective = null, string readyObjective = null, bool showObjectiveLine = true)`
  - `PauseMenu.SetMemoryJournal(MemoryJournalView journal)` alongside `PauseMenu.ConfigureFlow(VideoInterlude interlude, SceneFader fader, string titleScene)`
  - `MemoryJournalView.ConfigureFlow(VideoInterlude interlude, SceneFader fader)` and `MemoryOverlayBackdrop.Configure(MemoryJournalView journal)`

- [ ] **Step 1: Create clean worktree from `codex/torre`, fetch LFS objects for `origin/development`, and start `git merge --no-commit origin/development`**

Run in a sibling worktree (leaving the user's main checkout untouched):
- Resolve `Assets/Art/UI.meta`, `Assets/Tests/EditMode/Ui04LogicTests.cs`, `Assets/Tests/EditMode/Ui04LogicTests.cs.meta`, `Assets/Scenes/Cafeteria.unity`, `Assets/Scenes/PlazaTerrainV2Prototype.unity`, `Assets/Scenes/PracaTeste.unity`, and `ProjectSettings/EditorBuildSettings.asset` to `origin/development` (`--theirs`) as the clean starting base before Editor re-application.
- Save `codex/torre`'s `Cafeteria.unity` (`HEAD:Assets/Scenes/Cafeteria.unity`) to a temporary scratch path outside `Assets/` (or read via `git show HEAD:Assets/Scenes/Cafeteria.unity` into a temp scene path during Task 2) so Unity Editor can clone its `CafeteriaAmbientPresentation` setup cleanly.
- Rename `docs/decisions/ADR-012-tower-visual-revision.md` → `docs/decisions/ADR-013-tower-visual-revision.md` and reconcile `docs/decisions/README.md` with both `ADR-012` (Cafeteria) and `ADR-013` (Tower).

- [ ] **Step 2: Write failing tests in `UiThemeAndJournalLogicTests.cs` and `MemoryJournalTests.cs` for reconciled `InvestigationHudView`, `PauseMenu`, and `MemoryJournalView`**

Add tests asserting:
- `InvestigationHudView` with `Entry[] memories` omits the trailing objective when `showObjectiveLine == false` during `Refresh()`, and keeps it when `Format(state, entries)` is called with default `showObjectiveLine = true`.
- `PauseMenu.OnCancel` does not pause when `memoryJournal.IsOpen`, `interlude.IsPlaying`, or `fader.IsLeaving` is true.
- `MemoryJournalView` refuses `M` / `Open()` when `VideoInterlude.IsPlaying` or `SceneFader.IsLeaving` is true, and `MemoryOverlayBackdrop.OnPointerClick` closes `MemoryJournalView` when `pointerCurrentRaycast.gameObject == backdrop.gameObject`.

- [ ] **Step 3: Reconcile `InvestigationHudView.cs`, `PauseMenu.cs`, `MemoryJournalView.cs`, and create `MemoryOverlayBackdrop.cs`**

Implement the exact signatures from **Interfaces** so both `development` tests (`Ui04LogicTests`, `Ui05HudTests`, `Ui04FlowTests`) and `codex/torre` tests compile and pass.

- [ ] **Step 4: Run EditMode tests in Unity `6000.5.9f1` batchmode to verify C# compilation and logic**

Run: `Unity.exe -batchmode -projectPath <worktree> -runTests -testPlatform EditMode -testResults <scratch>/task1-editmode.xml`
Expected: Compilation succeeds; `Ui04LogicTests`, `Ui05HudTests`, and logic tests in `UiThemeAndJournalLogicTests` pass (scene/prefab assertions in `UiThemeAndJournalLogicTests` turn green in Task 2).

---

### Task 2: Pixel-Art Before/After UI Builder (`UI09` + `UC_PixelBorder`), Scene Re-application (`CafeteriaAmbientPresentation` + 4 Gameplay Scenes), and Build Settings

**Files:**
- Modify: `Assets/Editor/UI/UltimaChamadaUiBuilder.cs`
- Modify: `Assets/Art/UI/Generated/UC_PixelBorder.png` (generated via `UltimaChamadaUiBuilder`, `16x16`, border `5,5,5,5`, `PPU = 100`)
- Modify: `Assets/Prefabs/UI/UltimaChamadaHudCanvas.prefab` (regenerated via Unity Editor)
- Modify: `Assets/Scenes/PlazaTerrainV2Prototype.unity`, `Assets/Scenes/Cafeteria.unity`, `Assets/Scenes/Tower.unity`, `Assets/Scenes/PracaTeste.unity` (saved via Unity Editor)
- Modify: `ProjectSettings/EditorBuildSettings.asset` (via `EditorBuildSettings.scenes` in Unity Editor: `Title`, `PlazaTerrainV2Prototype`, `Cafeteria`, `Tower`, `Ending`, `CafeteriaEmBreve`)
- Modify: `Assets/Tests/EditMode/UiThemeAndJournalLogicTests.cs`
- Modify: `Assets/Tests/PlayMode/CafeteriaAmbientSceneTests.cs`

**Interfaces:**
- Consumes: `MemoryOverlayBackdrop.Configure(MemoryJournalView)`, `MemoryJournalView.ConfigureFlow(VideoInterlude, SceneFader)`, `PauseMenu.SetMemoryJournal(MemoryJournalView)`, `Assets/Art/UI/UI_Panel.png`, `Assets/Art/UI/UI_Button.png`.
- Produces: Updated `UltimaChamadaUiBuilder.ApplyToAllGameplayScenesBatch()` and Editor batch entry point that restores `CafeteriaAmbientPresentation` in `Cafeteria.unity`, applies `UI09` + `UC_PixelBorder` reactive styling to the 4 gameplay scenes, regenerates `UltimaChamadaHudCanvas.prefab`, and adds `Tower.unity` to `EditorBuildSettings`.

- [ ] **Step 1: Update `UiThemeAndJournalLogicTests.cs` and `CafeteriaAmbientSceneTests.cs` to pin the approved spec requirements (RED)**

- In `UiThemeAndJournalLogicTests.cs`: assert `Assets/Art/UI/Generated/UC_PixelBorder.png` exists with `spriteBorder == (5,5,5,5)`, `spritePixelsPerUnit == 100f`, `FilterMode.Point`; assert `UltimaChamadaHudCanvas.prefab` panels use `UI_Panel` (`Sliced`, `pixelsPerUnitMultiplier == 0.4f`) + `UI04_Border` with `UC_PixelBorder`, buttons use `UI_Button`, and `UI04_MemoryOverlay` uses `MemoryOverlayBackdrop` without a `Button` component.
- In `CafeteriaAmbientSceneTests.cs`: update the obsolete `MemoryGate` assertion on `Cafeteria.unity` to assert `PlazaReturnDoor` (`SceneExit` targeting `"PlazaTerrainV2Prototype"`) per `ADR-012`.

- [ ] **Step 2: Run EditMode/PlayMode target tests to confirm RED before scene/builder updates**

Run: `Unity.exe -batchmode -projectPath <worktree> -runTests -testPlatform EditMode -testFilter "UiThemeAndJournalLogicTests|CafeteriaAmbientSceneTests" -testResults <scratch>/task2-red.xml`
Expected: FAIL (`UC_PixelBorder.png` missing and `Cafeteria.unity` not yet carrying `CafeteriaAmbientPresentation`).

- [ ] **Step 3: Update `UltimaChamadaUiBuilder.cs` and run Unity Editor batch migration on `Cafeteria.unity`, `PlazaTerrainV2Prototype.unity`, `Tower.unity`, `PracaTeste.unity`, `UltimaChamadaHudCanvas.prefab`, and `EditorBuildSettings.asset`**

Key implementation details in `UltimaChamadaUiBuilder`:
- Load `UI_Panel` (`Assets/Art/UI/UI_Panel.png`) and `UI_Button` (`Assets/Art/UI/UI_Button.png`); generate `UC_PixelBorder.png` (`16x16`, `PPU = 100`, `border = (5,5,5,5)`, `Point`, `Uncompressed`) matching `UI_Panel`'s 2px frame + 4 corner 5-pixel diamonds in white with 1px `#0B0910` outer outline and transparent `10x10` center.
- `ApplyPanelVisual`: sets base `Image` to `UI_Panel` (`Sliced`, `pixelsPerUnitMultiplier = 0.4f`, `Color.white`) and child `UI04_Border` to `UC_PixelBorder` (`Sliced`, `pixelsPerUnitMultiplier = 0.4f`, `borderColor`, `raycastTarget = false`).
- `ApplyButtonVisual` (`UI04_MemoryButton`, `UI04_CloseButton`): sets `Button.targetGraphic` `Image` to `UI_Button` (`Sliced`, `pixelsPerUnitMultiplier = 0.4f`, lilac normal `#6D5F8A` / gold highlighted & selected `#E0B45A`) plus optional `UI04_Border` highlight.
- `UI04_MemoryOverlay`: removes any `Button` component and attaches `MemoryOverlayBackdrop` wired to `MemoryJournalView`.
- `PauseMenu`: preserves `development`'s `PauseCanvas` (buttons + `VolumeSlider`s) completely untouched; only assigns `pauseMenu.SetMemoryJournal(journal)`. Also wires `journal.ConfigureFlow(interlude, fader)` when `VideoInterlude` / `SceneFader` exist in the scene.
- `ResolveAreaMemory`: on `Cafeteria` and `Tower`, selects the area's memory (`Memory_music` / `Memory_tower`) by scene name before falling back to `hudView.memory`; preserves `hudView.memories` array intact while setting `showObjectiveLine = false` on `PlazaTerrainV2Prototype` and `Tower` (`true` on `PracaTeste` and `Cafeteria` for `InvestigationFlowTests` / `CafeteriaJourneyTests`).
- Restore `CafeteriaAmbientPresentation` + animated child `TowerSpriteSequence` GameObjects into `Cafeteria.unity` from `codex/torre` (`f96f318`) using Unity Editor scene APIs (`EditorSceneManager.OpenScene` additive / object cloning + rebinding `InvestigationState`, `Memory_music`, and matching `SpriteRenderer` `staticSources` + `WorldDepthOrder.feetAnchor`), then run `UltimaChamadaUiBuilder.ApplyToAllGameplayScenesBatch()` and register `Tower.unity` in `EditorBuildSettings.scenes`.

- [ ] **Step 4: Run full EditMode and PlayMode verification suites in Unity `6000.5.9f1` and capture visual evidence**

Run:
- EditMode full suite (`-testPlatform EditMode`)
- PlayMode suite covering `Ui09StyleTests`, `Ui04SceneTests`, `Ui05SceneTests`, `Ui06TowerTests`, `Ui07EndingTests`, `Ui08VolumeTests`, `S4FeCafeteriaFlowTests`, `CafeteriaAmbientSceneTests`, `TowerVisualRevisionSceneTests`, `Ui04PresentationTests`, `MemoryJournalTests`, and `InvestigationFlowTests`
Expected: 100% green across EditMode and all batch-compatible PlayMode tests (documenting `InteractionPresentationTests.PromptTracksAvailability` if skipped/affected by batch `WaitForEndOfFrame`), zero missing `MonoBehaviour` scripts, and Before/After captures confirming the pixel-art reactive frame.

- [ ] **Step 5: Finalize merge commit on `codex/torre`, verify clean `git diff origin/development...HEAD`, sync back safely without losing user's local untracked/unstaged files, and prepare PR #22**

Commit the resolved merge on `codex/torre`, verify `git merge-tree --write-tree origin/development codex/torre` exits `0` (zero conflicts with `development`), and ask user confirmation before `git push` / marking PR #22 ready for review (per `AGENTS.md`: "Não publique, faça push, merge ou envie mensagens externas sem autorização correspondente").
