# S2-FE-03 Player Control States Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Expose `Free`, `InDialogue`, and `Locked` Player control states without allowing dialogue closure to clear an external lock.

**Architecture:** `FoundationInputRouter` owns two independent runtime facts: whether its `DialogueController` is open and whether an external lock is active. It derives `PlayerControlState` from them, gates `PlayerMovement` and `PlayerInteraction`, and leaves dialogue advancement available while a session is open.

**Tech Stack:** Unity 6000.5.9f1, C#, Input System, Rigidbody2D, NUnit/Unity Test Framework.

**Spec:** `docs/superpowers/specs/2026-10-27-s2-fe-03-player-control-states-design.md` (approved 2026-10-27).

## Global Constraints

- Preserve the existing `IInteractable`, IDs, narrative events, `DialogueController` session contract, scene references, InputAction asset, and user-local modifications.
- Do not edit Unity scene/prefab YAML manually or update packages/Editor settings.
- New C# files and tests require their Unity `.meta`; obtain through Editor import and version together.
- Keep the external lock and dialogue lock independent, including router disable/re-enable.

## Review Focus

- A lock activated during dialogue must not stop E/Escape from completing the session: PlayMode test in Task 2.
- Closing a dialogue while externally locked must leave movement, interaction, and prompt blocked: PlayMode test in Task 2.
- A locked player must not turn the InteractionPoint when movement input changes: PlayMode test in Task 2.
- Disable/re-enable of router or controller must not accidentally clear an external lock: PlayMode test in Task 2.
- Repeated `SetExternalLock` with the same value must not emit duplicate state changes: PlayMode test in Task 1.

---

### Task 1: State contract and transitions (S2-FE-03-A)

**Files:**
- Create: `Assets/Scripts/Player/PlayerControlState.cs` and `.meta`
- Modify: `Assets/Scripts/Player/FoundationInputRouter.cs`
- Test: `Assets/Tests/PlayMode/DialogueInputRoutingTests.cs`

**Interfaces:**
- Produces: `public enum PlayerControlState { Free, InDialogue, Locked }` in `UltimaChamada.Player`.
- Produces on `FoundationInputRouter`: `public PlayerControlState ControlState { get; }`, `public event Action<PlayerControlState> ControlStateChanged`, `public void SetExternalLock(bool locked)`.
- Consumes: `DialogueController.IsOpen`, `DialogueController.OpenChanged`.

- [x] **Step 1: Write failing PlayMode tests** for initial `Free`, valid dialogue open/close, `Locked` before/after dialogue, both activation orders, and event sequence with repeated lock values.
- [x] **Step 2: Run only these tests in the Unity Editor and confirm RED** because the enum/API does not exist; distinguish missing feature from fixture errors.
- [x] **Step 3: Add the enum and minimal router state derivation.** `InDialogue` has precedence while open; otherwise external lock yields `Locked`, else `Free`. Notify only when the derived value changes. Preserve existing routing until Task 2.
- [x] **Step 4: Re-run the targeted PlayMode tests and confirm GREEN.**

### Task 2: Apply states to input and world control (S2-FE-03-B/C)

**Files:**
- Modify: `Assets/Scripts/Player/FoundationInputRouter.cs`
- Test: `Assets/Tests/PlayMode/DialogueInputRoutingTests.cs`
- Test if scene-specific assertion needed: `Assets/Tests/PlayMode/FoundationSceneTests.cs`, `Assets/Tests/PlayMode/InvestigationFlowTests.cs`

**Interfaces:**
- Consumes Task 1 `ControlState` and `SetExternalLock(bool)`.
- Existing `PlayerMovement.SetControlEnabled(bool)`, `PlayerInteraction.SetInteractionEnabled(bool)` remain unchanged.

- [x] **Step 1: Write failing PlayMode tests** that press movement/E while `Locked`, verify velocity immediately zero and world target/prompt unchanged, confirm facing frozen, then unlock and verify held movement resumes. Cover E/Escape while dialogue is open under external lock, forced controller close, router disable/re-enable, and lock preservation.
- [x] **Step 2: Run targeted tests in Unity and confirm RED for missing gating.**
- [x] **Step 3: Replace the router's dialogue-only gate with derived-state gating.** World control is enabled only in `Free`; a dialogue already open still receives E/Escape. On dialogue close, reapply the remaining lock. On router disable, close its dialogue and preserve the external lock; clear velocity without allowing a locked frame of movement.
- [x] **Step 4: Re-run targeted tests and full PlayMode suite; confirm GREEN.** Resolve regressions against S01-DIA and S01-INT without changing their criteria.

### Task 3: Integration evidence and documentation (S2-FE-03-A/B/C)

**Files:**
- Modify: `docs/specs/sprint-02-memories-clues.md`
- Create: `docs/sprints/sprint-02-fe-03-progress.md`
- Modify: `README.md` only for a brief FE-03 status/reference after verification.
- Modify: this plan checklist.

- [x] **Step 1: Run full EditMode and PlayMode suites in Unity 6000.5.9f1; record totals, failures, and Editor Console state.**
- [x] **Step 2: Inspect Foundation and PracaTeste scene references and exercise a dialogue with movement held in Play Mode; record exactly what was visually verified.**
- [x] **Step 3: Update the sprint 2 spec with the approved FE-03 contract and create the progress record mapping S2-FE-03-A/B/C to test evidence and limitations.**
- [x] **Step 4: Review the diff, ensure only FE-03 files are staged, and commit on a dedicated `codex/s2-fe-03-player-control-states` branch.** Do not push or create a PR without user authorization.

## Self-review

The three requirements map to Tasks 1–3. All named APIs are defined in Task 1 and used consistently in Task 2. Tests cover every Review Focus item. Scene or prefab edits are not expected; if integration reveals a serialized reference change, use the Unity Editor and record its GUID/reference verification.
