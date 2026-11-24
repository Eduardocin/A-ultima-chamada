# S4-FE Cafeteria Interactions and Passages Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking. No subagent execution is planned.

**Goal:** Complete S4-FE-01 through S4-FE-04: examine two old objects, change the gramophone text after the photo, travel between the Plaza and Cafeteria with correct spawn and session progress, and use a reusable `Door` prefab.

**Architecture:** Keep `IInteractable`, `ClueInteractable`, `InspectableObject`, `SceneExit` and `SceneFader` as the existing entry points. A small runtime travel context holds IDs and the requested arrival point across a single scene load; `InvestigationState` imports its snapshot before dependent presentation runs. Scene assets and the prefab are authored through a repeatable Unity Editor script, never by hand editing YAML.

**Tech Stack:** Unity 6000.5.9f1, C#, URP 2D, Input System, Unity Test Framework, existing `com.unity.pipeline` 0.8.0-exp.1.

**Spec:** [S4-FE Cafeteria interactions](../../specs/sprint-04-fe-cafeteria-interactions.md); decision [ADR-012](../../decisions/ADR-012-cafeteria-interacoes-passagens.md).

## Global Constraints

- Do not update Unity, packages, render pipeline or global project settings. Preserve the user's current changes and stage.
- C# names in English and narrative text in Portuguese; root namespace `UltimaChamada`; physics and triggers are 2D.
- Version assets with `.meta`; edit scene, prefab and `DialogueData` via Unity Editor or a supported authoring script.
- No disk save; the title's new-game action clears the runtime session. Keep explicit scene references and no repeated global searches.
- Scope ends at the Plaza and Cafeteria; keep `EntranceDoor`'s Music gate and the existing UI, audio and Marta dialogues.

Revision approved after visual feedback on 2026-11-16: use the existing visible `EntranceDoor` for the return to the Plaza. Remove its Music gate and blocker; align the return trigger with its base. The original placement by the bookshelf is a defect. This revision supersedes the gate-preservation line above for `EntranceDoor` only.

## Review Focus

- Entering from either scene cannot immediately trigger the reverse passage; covered by the round-trip PlayMode test in Task 4.
- A new game after a round trip starts with zero discovered clues and memories; covered by the session reset test in Task 3.
- Returning after recovering Música restores both areas' progress and visuals; covered by the round-trip PlayMode test in Task 4.
- Reexamining the gramophone cannot duplicate its clue, regardless of clue order; covered in Task 1.
- Directly opening either gameplay scene in Play Mode uses its authored spawn and no stale arrival; covered in Task 3.

---

### Task 1: S4-FE-03 — Conditional gramophone text

**Files:**
- Modify: `Assets/Scripts/Investigation/ClueInteractable.cs`
- Create: `Assets/Tests/PlayMode/CafeteriaConditionalExamineTests.cs` and `.meta` via Editor
- Author later in Task 4: conditional dialogue asset and gramophone scene references

**Interfaces:** `ClueInteractable` gains optional serialized `ClueData conditionClue` and `DialogueData dialogueAfterCondition`; it selects the latter only when `InvestigationState.HasClue(conditionClue)` is true. Existing serialized objects keep their original dialogue.

- [ ] Write PlayMode tests that configure a gramophone and photograph clue with real `InvestigationState` and `DialogueController`: before photo, the original line opens; after photo, the alternate line opens; collecting gramophone first still selects the alternate line on reexamination; clue count does not increase twice. The tests must fail on the current fixed dialogue behavior.
- [ ] Run `unity command run_tests --mode playmode --filter CafeteriaConditionalExamineTests --async_tests true` and wait for `unity command test_status`; record the expected assertion failures.
- [ ] Add the optional condition fields and dialogue selection to `ClueInteractable.Interact()`, without changing collection or clue registration behavior.
- [ ] Rerun the filtered PlayMode tests and record the green result.

### Task 2: S4-FE-01 — Examine old objects without clues

**Files:**
- Modify: `Assets/Scripts/Interaction/InspectableObject.cs`
- Create: `Assets/Tests/PlayMode/CafeteriaExamineTests.cs` and `.meta` via Editor
- Author later in Task 4: two `DialogueData` assets and scene components

**Interfaces:** `InspectableObject` retains its current optional clue and color behavior. With `examineDialogue` assigned but no clue, it opens the dialogue before applying its examined presentation; an object without dialogue keeps its previous color toggle behavior.

- [ ] Write a PlayMode test with real dialogue and state that examines a clue-free object twice, observes the exact dialogue each time and unchanged clue count. Add a case where a missing/invalid dialogue cannot strand controls. Confirm RED on current `InspectableObject`.
- [ ] Run the filtered test with `unity command run_tests --mode playmode --filter CafeteriaExamineTests --async_tests true`; wait for `test_status` and record assertions.
- [ ] Extend `CanInteract` and `Interact()` only as needed for valid optional dialogue and controlled failure.
- [ ] Rerun the filtered test and the existing `InspectableObjectClueTests`; record results.

### Task 3: S4-FE-02 — Runtime progress and arrival

**Files:**
- Create: `Assets/Scripts/Interaction/SceneTravelSession.cs` and `.meta`
- Create: `Assets/Scripts/Interaction/SceneArrival.cs` and `.meta`
- Modify: `Assets/Scripts/Investigation/InvestigationState.cs`
- Modify: `Assets/Scripts/Interaction/SceneExit.cs`
- Modify: `Assets/Scripts/Interaction/MemoryPickup.cs`, `Assets/Scripts/Investigation/ClueInteractable.cs` for restored collected visuals
- Modify: `Assets/Scripts/UI/TitleMenu.cs`
- Create: `Assets/Tests/EditMode/SceneTravelSessionTests.cs` and `.meta`
- Create: `Assets/Tests/PlayMode/SceneArrivalTests.cs` and `.meta`

**Interfaces:** `SceneTravelSession` stores copies of clue, discovered-memory and recovered-memory IDs plus target scene and arrival ID until replaced or reset. `InvestigationState` imports IDs during its early `Awake` so `MemoryGate`, HUD, world visuals and audio observe restored state on enable/start. `SceneExit` captures the local state and desired arrival before requesting a valid fade. `SceneArrival` moves the explicit player/Rigidbody2D to a scene marker matching the pending arrival ID; direct scene loads retain the scene's default placement. `TitleMenu.Play()` clears the session before starting a new game.

- [ ] Write EditMode tests for snapshot copy isolation, ID restoration, repeated travel and new-game reset. Write PlayMode tests for arrival marker selection, direct load default spawn, and restored collected clue/fragment visuals. Run RED and record assertion failures.
- [ ] Implement `SceneTravelSession` and `InvestigationState` snapshot import/export. Give state initialization earlier script execution order using a class attribute, not global Project Settings. Use IDs, not mutable ScriptableObject state.
- [ ] Extend `SceneExit` with explicit `InvestigationState` and arrival ID; do not queue travel for a blocked gate or invalid destination. Add `SceneArrival` with serialized player and arrival markers. Clear the session in `TitleMenu.Play()`.
- [ ] Make collectible clue and fragment sprites reflect imported state on scene entry, without registering clues again or replaying feedback.
- [ ] Run the Task 3 EditMode and PlayMode fixtures and the existing `InvestigationStateTests`; record green results.

### Task 4: S4-FE-01/02/03/04 — Author assets, prefab and both scenes

**Files:**
- Create: `AgentScripts/S4FeCafeteriaSetup.cs` (repeatable Unity Editor entry point)
- Create through Editor: `Assets/Prefabs/Interactables/Door.prefab` and `.meta`
- Create through Editor: `Assets/ScriptableObjects/Investigation/Cafeteria/AntiqueGlobeExamine.asset`, `StorageChestExamine.asset`, `GramophoneAfterPhoto.asset`, with `.meta`
- Modify through Editor: `Assets/Scenes/Cafeteria.unity`, `Assets/Scenes/PlazaTerrainV2Prototype.unity`
- Create: `Assets/Tests/PlayMode/S4FeCafeteriaFlowTests.cs` and `.meta`
- Create: `Assets/Tests/EditMode/S4FeSceneAuthoringTests.cs` and `.meta`
- Document: `docs/sprints/sprint-04-fe-cafeteria-progress.md`

**Interfaces:** `Door` is one prefab containing a 2D trigger, `SceneExit` and optional visual. Its Plaza instance keeps the existing gate and `Cafeteria`/fallback targets; its Cafeteria return instance targets the Plaza. Both reference the local `SceneFader`, `InvestigationState` and distinct arrival IDs. `SceneArrival` in each scene has explicit player and arrival marker references. `EntranceDoor` remains a separate Music `MemoryGate`.

- [ ] Write an EditMode authoring test for the `Door` prefab and both prefab instances, dialogue assets, exact object references and absence of missing scripts. Write a PlayMode test for Plaza → Cafeteria → Plaza → Cafeteria, correct spawn, no immediate bounce, preserved Amizade/Música and unchanged `EntranceDoor` gate. Run RED before authoring.
- [ ] Implement and run the idempotent Editor setup script with `unity command run_script --file AgentScripts/S4FeCafeteriaSetup.cs --entry S4FeCafeteriaSetup.Apply`. It creates assets using `AssetDatabase`, creates/instantiates the prefab using `PrefabUtility`, sets serialized references with `SerializedObject`, and saves both scenes through `EditorSceneManager`.
- [ ] Re-run the setup to prove it makes no duplicate objects or GUID changes. If `Ui04Setup.ConfigureV2` or `ConfigureCafeteria` is run again, rerun the S4-FE setup afterward because UI04 recreates its owned exit/fader objects. Record this authoring order in the progress document. Run the Task 4 tests, then the relevant existing `Ui05SceneTests`, `Ui04SceneTests`, interaction and investigation fixtures.
- [ ] Execute the complete EditMode and PlayMode suites in the connected Editor; record counts, failures, revision, Unity version, Console errors, missing references and any existing failures in the progress document. Manually traverse the two directions in Play Mode and inspect the door placement and text.
- [ ] Review the diff for unrelated scene, package or settings changes; keep user edits and stage untouched. Record remaining limitations, including that session progress is not a disk save and must be reconciled with S4-IA-02.

## Self-review

- S4-FE-01: Tasks 2 and 4. S4-FE-02: Tasks 3 and 4. S4-FE-03: Tasks 1 and 4. S4-FE-04: Task 4.
- The exact content text, `cafe_photo` condition, scene names, title reset, existing Music gate and runtime-only state come from the approved spec. Placement coordinates are selected in the Editor against the scene geometry and verified by physical traversal.
- The four fixtures contain independent assertions; the scene flow test exercises the combined user path. No existing acceptance criterion is weakened to make an implementation pass.
