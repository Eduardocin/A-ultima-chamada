# Praça Narrative Assets Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Align the Plaza friendship flow to the approved Sprint 2 narrative and give Caio a readable idle animation.

**Architecture:** Reuse the existing clue and memory systems. Configure the letter pickup to optionally register `fragment`, require all three clues, update serialized dialogue content through Unity, and animate only Caio's visual with a short generated sprite loop.

**Tech Stack:** Unity 6000.5.9f1, C#, ScriptableObjects, Unity Editor APIs, generated transparent pixel art.

**Spec:** `docs/superpowers/specs/2026-11-01-plaza-narrative-assets-design.md`

## Global Constraints

- Preserve current local and staged changes; do not use destructive Git operations.
- Work on `codex/aurora-large-map` targeting `development`; preserve the team's PR integration order and do not merge.
- Edit scenes and serialized Unity assets through the Editor APIs; do not hand-edit YAML.
- Do not change Unity, packages, render pipeline, roof work, or unrelated scene dressing.
- Do not run a broad automated suite; the user asked for a narrow visual/content check. At PR closure, align existing expectations and run only the saved V2 content check.

## Review Focus

- The letter must register both memory discovery and `fragment`, only once; verify its `MemoryPickup` references and the HUD count.
- The required clue array must include the three stable IDs; verify the bank/photo remain `note`/`photo`.
- Caio's Ready dialogue, the gate location, the closed south boundary, and blocker must agree; inspect the scene and saved references.
- The idle sprite frames must share a baseline and scale; inspect the imported strip and preview the loop without moving the NPC root.
- Domain reload must complete without compiler/Console errors; no unrelated objects or local changes should be saved over.

---

### Task 1: Record the approved Plaza narrative contract

**Files:**
- Modify: `docs/specs/sprint-02-memories-clues.md`
- Modify: `docs/specs/sprint-04-plaza-vertical-slice.md`
- Modify: `docs/decisions/ADR-006-memory-pickup-discovery.md`
- Create: `docs/superpowers/specs/2026-11-01-plaza-narrative-assets-design.md`

- [x] Record the 2026-11-01 approved exception: the letter also counts as `fragment`; all three clues are required; the V2 exit remains north, per the user correction.
- [x] Keep previous FE-01 verification and history unchanged.

### Task 2: Bind letter collection to the third clue

**Files:**
- Modify: `Assets/Scripts/Interaction/MemoryPickup.cs`
- Modify: `Assets/Scripts/Investigation/ClueData.cs`, `Assets/Scripts/Investigation/MemoryData.cs`
- Modify via Editor: `Assets/ScriptableObjects/Investigation/Memory_friendship.asset`
- Modify via Editor: `Assets/Scenes/PlazaTerrainV2Prototype.unity` and `Assets/Scenes/PracaTeste.unity`

- [x] Add optional `ClueData`/`ClueManager` references to `MemoryPickup`; when configured, successful collection discovers the memory and registers that clue after the dialogue opens.
- [x] Set required clues to `fragment`, `note`, and `photo` in stable authored order; store each clue snippet and the reconstructed text.
- [x] Configure each Plaza letter pickup with `Clue_fragment` and the scene's existing `ClueManager`; leave other `MemoryPickup` instances unchanged.

### Task 3: Align story data and gate direction

**Files:**
- Modify via Editor: `Assets/ScriptableObjects/Investigation/Clue_photo.asset`
- Modify via Editor: `Assets/ScriptableObjects/Investigation/BenchExamine.asset`, `PhotoExamine.asset`, `CaioNoClues.asset`, `CaioPartial.asset`, `CaioReady.asset`, `CaioReadyNorth.asset`, `CaioRecovered.asset`
- Modify via Editor: `Assets/Scenes/PlazaTerrainV2Prototype.unity`
- Modify: `docs/decisions/ADR-006-memory-pickup-discovery.md`, `docs/specs/sprint-04-plaza-vertical-slice.md`

- [x] Match the Sprint 2 lines for Caio, bench, and photo; retain the existing letter and locked-gate copy where it already matches.
- [x] Preserve the V2 gate at the north exit, keep its blocker until `Amizade` is recovered, and preserve the authored map dressing. The south boundary remains closed.

### Task 4: Generate and connect Caio's idle

**Files:**
- Create: `Assets/Art/Characters/Caio_Idle.png` and Unity `.meta`
- Create: `Assets/Scripts/NPC/CaioIdleAnimation.cs` and Unity `.meta`
- Modify via Editor: `Assets/Scenes/PlazaTerrainV2Prototype.unity`

- [x] Import the four-frame transparent idle sheet with stable baselines and pixel filtering.
- [x] Add the small loop component to Caio's visual, keep his interaction/collider root unchanged, and enlarge only the visible sprite enough to read beside Elias.
- [x] Inspect the four frames and saved references in the Editor; runtime playback timing was not previewed.

### Task 5: Focused review and evidence

**Files:**
- Create: `docs/plaza-narrative-assets-evidence.md`
- Create: `AgentScripts/PlazaNarrativeAssetsSetup.cs`

- [x] In the Editor, inspect the three-clue asset references, Caio idle frames, north gate placement, and touched scene references.
- [x] Record the targeted compiler log scan and visual evidence; no full Play Mode flow or automated test run is claimed.
