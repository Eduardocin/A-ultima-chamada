# S2-FE-04 Interaction Highlight Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Show a subtle luminous layer on the interactable currently selected as nearest by `PlayerInteraction`.

**Architecture:** Keep target selection unchanged. A player-side `InteractionHighlightPresenter` subscribes to `PlayerInteraction.TargetChanged` and toggles a `TargetHighlight` component on the selected interactable. `TargetHighlight` controls a separate child `SpriteRenderer` and mirrors the source sprite's presentation without writing to the source.

**Tech Stack:** Unity 6000.5.9f1, C#, Unity Test Framework PlayMode, Unity CLI/Editor for serialized prefabs and scenes.

**Spec:** `docs/superpowers/specs/2026-10-27-s2-fe-04-interaction-highlight-design.md`

## Global Constraints

- Preserve `IInteractable`, IDs, events, existing sprite color and examined state; no package or global project setting changes.
- Use explicit references and Unity Editor tooling for prefab/scene serialization; retain GUIDs and `.meta` files.
- Preserve the user's local modifications, staged files and scene backups.
- Do not push, open a PR or integrate into `development` without separate authorization.

## Review Focus

- A highlighted target destroyed between frames clears safely; cover in Task 2 PlayMode test.
- A target without highlight component remains interactable; cover in Task 2 PlayMode test.
- Re-enabling the presenter while a target is already selected shows the effect; cover in Task 2 PlayMode test.
- A source sprite changes or becomes hidden while highlighted: the overlay follows it or hides without resetting the source; cover in Task 1 PlayMode test.
- Two nearby targets, including a stable tie, never show two overlays; cover in Task 2 PlayMode test.

---

### Task 1: Target visual component (FE04-03)

**Files:**
- Create: `Assets/Scripts/Interaction/TargetHighlight.cs` and `.meta`
- Create: `Assets/Tests/PlayMode/TargetHighlightTests.cs` and `.meta`

**Interfaces:**
- Consumes: serialized source and overlay `SpriteRenderer` references.
- Produces: `TargetHighlight.SetHighlighted(bool highlighted)`; `TargetHighlight.IsHighlighted` for observation.

- [ ] **Step 1: Write failing PlayMode tests.** `SetHighlighted_ControlsOverlayWithoutChangingSource` asserts overlay on/off, unchanged source color/sprite/material; `ChangingSourceSpriteWhileHighlighted_MirrorsOverlay` asserts sprite and flip/sorting sync after a frame; `HiddenSource_HidesOverlay` covers collection; `MissingReferences_AreSafe` asserts no exception and no visible effect.
- [ ] **Step 2: Run only `TargetHighlightTests` through the connected Editor.** Expect failing tests caused by the absent component or behavior.
- [ ] **Step 3: Implement `TargetHighlight` in its own file.** Keep the overlay disabled by default; use a warm translucent color (default RGB 1, 0.84, 0.25 and alpha 0.28) and synchronize sprite, flip, draw mode, size and sorting in `LateUpdate`. Hide when the source renderer is disabled or has no sprite. `OnDisable` clears the overlay. Never mutate the source renderer.
- [ ] **Step 4: Re-run `TargetHighlightTests`.** Expect all passing and no Console errors.
- [ ] **Step 5: Review the Task 1 diff and commit only its files.**

### Task 2: Follow the selected target (FE04-01, FE04-02)

**Files:**
- Create: `Assets/Scripts/Interaction/InteractionHighlightPresenter.cs` and `.meta`
- Create: `Assets/Tests/PlayMode/InteractionHighlightPresenterTests.cs` and `.meta`
- Read: `Assets/Scripts/Interaction/PlayerInteraction.cs`, `Assets/Scripts/Player/FoundationInputRouter.cs`

**Interfaces:**
- Consumes: `PlayerInteraction.CurrentTarget`, `TargetChanged`, `TargetHighlight.SetHighlighted(bool)`.
- Produces: serialized `PlayerInteraction interaction` reference; `OnEnable` subscribes and synchronizes the current target, `OnDisable` unsubscribes and clears.

- [ ] **Step 1: Write failing PlayMode tests.** Cover nearest-target acquisition, switch, stable tie, loss of range/availability, destruction, `SetInteractionEnabled(false)` and re-enable, missing highlight component, and presenter disable/re-enable. Assert exactly one overlay is visible and `TryInteract` still uses the same target.
- [ ] **Step 2: Run only `InteractionHighlightPresenterTests`.** Expect RED from missing presenter behavior.
- [ ] **Step 3: Implement the presenter.** Subscribe once to the explicit `PlayerInteraction`; resolve `TargetHighlight` from the selected `MonoBehaviour` only when target identity changes; clear the previous reference before showing the new one. Handle Unity destroyed-object references and initial state on enable.
- [ ] **Step 4: Re-run its fixture plus existing `PlayerInteractionTests`, `InteractionDirectionTests` and `DialogueInputRoutingTests`.** Expect GREEN without changing target-selection logic or control-state API.
- [ ] **Step 5: Review the Task 2 diff and commit only its files.**

### Task 3: Prefab/scene integration and acceptance (FE04-04, FE04-05)

**Files:**
- Modify in Unity Editor: `Assets/Prefabs/Player/Player.prefab`, visible interactable prefabs under `Assets/Prefabs/Interactables/`, `Assets/Prefabs/NPC/Caio.prefab`, and relevant scene-only objects in `Assets/Scenes/Foundation.unity` and `Assets/Scenes/PracaTeste.unity`.
- Modify: `docs/sprints/sprint-02-fe-04-progress.md` (new) and, if needed, `README.md`.
- Test: relevant scene integration tests under `Assets/Tests/PlayMode/`.

**Interfaces:**
- Consumes: `InteractionHighlightPresenter.interaction` and each `TargetHighlight` source/overlay renderer reference.
- Produces: scene and prefab references that show exactly the selected visible interactable in both test scenes.

- [ ] **Step 1: Add a failing scene integration test.** Assert the Player presenter is wired, visible interactables have a configured target highlight, and target change to dialogue/locked state clears the overlay.
- [ ] **Step 2: Run the scene fixture.** Expect RED for missing serialized references.
- [ ] **Step 3: Use the Unity Editor to add the player presenter and target components/overlay children.** Configure a child renderer beside each source renderer, keep it disabled by default, and assign source/overlay references explicitly; do not edit serialized YAML by hand. Cover scene-only gate/NPC where visible and eligible.
- [ ] **Step 4: Run the focused scene fixture, then one full EditMode and PlayMode suite.** Record counts, Console errors and any failures; investigate failures before claiming acceptance.
- [ ] **Step 5: Inspect Foundation and PracaTeste visually in Play Mode.** Verify the warm glow is subtle and tracks only the prompt/E target near two objects; capture evidence, then record limits in the progress document.
- [ ] **Step 6: Review the complete branch diff, then commit only FE-04 files and documentation.** Leave unrelated user changes unstaged. Stop before push/PR.

## Verification commands

Use the connected Editor with `unity command ... --caller plugin --skill unity-cli --project-path /home/fmn/cc/2026_1/jogos_digitais/A-ultima-chamada --format json`. Discover the current test command via `unity command --query run_tests` and use `test_status` for asynchronous runs. If the Editor is unavailable, report that limitation rather than claim visual or PlayMode acceptance.
