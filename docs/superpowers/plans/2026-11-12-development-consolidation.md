# Development Consolidation Implementation Plan

> **For agentic workers:** Implement inline from this plan. The requested execution method is native execution in the current development workspace. Tasks use checkbox syntax to track progress.

**Goal:** Retire the obsolete Foundation and NarrativaTeste scenes, remove tests and authoring paths tied only to them, preserve reusable gameplay contracts and update active documentation.

**Architecture:** Keep current build/navigation scenes (`Title`, `PlazaTerrainV2Prototype`, `CafeteriaEmBreve`) and `SampleScene`. Use Unity Editor APIs for scene deletion and dependency checks. Remove scene-only tests while preserving the reusable input, prefab, dialogue and layout contracts; leave unresolved expectations unchanged and record their decision gates.

**Tech Stack:** Unity 6000.5.9f1, C#, Unity Test Framework, Unity Editor APIs, Markdown documentation.

**Spec:** `docs/superpowers/specs/2026-11-12-development-consolidation-design.md`; project requirements in `AGENTS.md` and `docs/specs/ui-04-fluxo-v2.md`.

## Global Constraints

- Preserve all user working-tree and staged changes; do not reset, clean, checkout or commit.
- Keep C# identifiers in English and documentation/narrative text in Portuguese.
- Edit Unity scenes/assets through Unity Editor APIs, never by authoring serialized YAML manually.
- Preserve reusable prefabs, scripts, Input Actions, dialogue assets and their `.meta` GUIDs.
- Keep `SampleScene` and `Title`, `EditorBuildSettings` and `templateDefaultScene` unchanged.
- Do not change layout criteria without approved normative evidence; keep unresolved BUG-003, BUG-006, BUG-008 and BUG-010 open.
- No package, Editor, pipeline or global project setting updates.
- Do not run Test Runner in this task; report that limitation. Check Editor compilation/Console and serialized dependencies where available.
- Do not commit, push, merge, publish or integrate into `main`.

## Review Focus

- An asset or test still depends on a scene before deletion: verify reverse dependencies through Unity `AssetDatabase`.
- A Foundation test name hides reusable behavior: retain prefab/input/dialogue tests and remove only scene contracts.
- An authoring helper recreates a retired scene: remove only that scene creation route while retaining shared narrative asset operations.
- A scene identity changes due to deleting `.meta`: delete the retired scene and its own `.meta` together; preserve metas of all retained assets.
- A historical document is mistaken for current instructions: update active README/backlog status and preserve dated evidence as historical records.

---

### Task 1: Retire scene-bound Foundation tests

**Files:**
- Delete: `Assets/Tests/PlayMode/FoundationSceneTests.cs` and `.meta`
- Delete: `Assets/Tests/PlayMode/FoundationRoomTests.cs` and `.meta`
- Modify/rename: `Assets/Tests/EditMode/FoundationPrefabTests.cs` and `.meta` to `ReusablePrefabTests.cs` and `.meta`, preserving the `.meta` GUID and all reusable prefab/input/dialogue test cases; remove only `FoundationSceneRetainsPrefabSources`.
- Retain: `Assets/Tests/PlayMode/FoundationInputTests.cs`, `Assets/Tests/PlayMode/CameraFollowTests.cs`, `Assets/Tests/PlayMode/PlayerMovementPhysicsTests.cs`, dialogue and interaction tests.
- Modify: `docs/qa/bugs.md` to retire BUG-014 and BUG-015 as scene-only checks made obsolete by Foundation retirement, with date and rationale.

**Interfaces:** Existing production code and prefab contracts remain unchanged.

- [x] Inspect each deleted test for behavior already covered by retained tests or behavior made irrelevant by Foundation retirement.
- [x] Preserve reusable contracts in the renamed EditMode test; delete only the scene-instance assertion.
- [x] Record the removed test cases and retained coverage in the QA backlog.
- [x] Run `rg` for references to removed class names and confirm only historical records remain.
- [x] Do not run Unity Test Runner; record this limitation in the evidence document.

### Task 2: Retire the two obsolete scenes through Unity Editor

**Files:**
- Delete through Unity Editor: `Assets/Scenes/Foundation.unity` and `.meta`
- Delete through Unity Editor: `Assets/Scenes/NarrativaTeste.unity` and `.meta`
- Delete through Unity Editor if no reverse serialized dependencies exist: scene-only `Assets/Art/Placeholders/FoundationWall.asset` and `.meta`.
- Modify: `AgentScripts/NarrativeContentSetup.cs` and `.meta` only as needed to remove its NarrativaTeste scene creation route, retaining shared dialogue and sprite operations.
- Modify: `AgentScripts/PracaTesteSetup.cs` to remove its Foundation-copy scene generator while retaining sprite import; modify `AgentScripts/Ui02Setup.cs` to remove Foundation-specific configuration while retaining the PracaTeste setup and build list.
- Delete: Foundation-only scene authoring helpers if Editor dependency audit confirms no current use (`AgentScripts/FoundationSceneSetup.cs`, `.meta`; `AgentScripts/FoundationRoomUpgrade.cs`, `.meta`). Preserve `FoundationAssetSetup` and `FoundationSetup`.
- Retain unchanged: `Assets/Scenes/SampleScene.unity`, `Title.unity`, current build scenes and `ProjectSettings/SceneTemplateSettings.json`.

**Interfaces:** Unity Editor `AssetDatabase` and `EditorSceneManager` own asset deletion and scene inspection.

- [x] In the Editor, inspect reverse serialized dependencies for each target scene, including build settings, scenes, prefabs and scriptable assets; stop on an unexpected active reference.
- [x] Confirm current active scene and dirty state before modifying assets; preserve the user's open scene and unsaved work.
- [x] Delete both retired scene assets and their metas through `AssetDatabase.DeleteAsset` after the dependency audit.
- [x] Remove only the NarrativaTeste scene-generation menu/function; preserve shared dialogue/sprite tooling.
- [x] Remove Foundation-only scene generators only if the Editor audit confirms they have no references and they do not create shared assets.
- [x] Verify retained scenes still resolve in Build Settings and `templateDefaultScene` remains `SampleScene`.
- [x] Check Console for compile errors and verify removed assets are absent from AssetDatabase.

### Task 3: Update current guidance and record remaining layout decisions

**Files:**
- Modify: `README.md` to remove active instructions that Foundation is a playable/reference scene; identify the current gameplay scene and retain SampleScene.
- Modify: `docs/sprints/sprint-01.md` and `docs/sprints/ui-04-progress.md` with dated retirement status; preserve historical acceptance/evidence records.
- Modify: `docs/qa/bugs.md` for resolved obsolescence classification, preserving unresolved BUG-003, BUG-006, BUG-008 and BUG-010 and gameplay defects still governed by approved specs.
- Create: `docs/sprints/development-consolidation-progress.md` with exact scene/test/helper removals, static reference audit, Console result and validation limits.

**Interfaces:** Documentation points to the unchanged UI04 flow and current scene names.

- [x] Replace active README guidance to open Foundation with the current V2 flow, leaving SampleScene preservation explicit.
- [x] Mark sprint 1 scene acceptance and Foundation-specific UI04 failures as historical, without rewriting dated test results.
- [x] Update the QA backlog only for obsolescence proven by this retirement; do not mark gameplay bugs fixed without Editor evidence.
- [x] Record pending normative decisions and the initial validation limit; append later user reported Test Runner results when provided.
- [x] Run static path/GUID reference searches and `git diff --check` on files changed in this plan.

## Handoff note

The user authorized inline execution with “vamos executar”. User workspace has existing local modifications and an untracked scene-template setting/design document. Git's LFS clean filter currently prevents a complete `git status`; avoid any broad Git operation and verify each target path individually before editing. No Test Runner execution is authorized by this plan's constraints.

Subsequently, the user authorized the PR from `development` to `main`, and the scoped consolidation was committed as `e867e46`. The user later reported checking the normal flow and supplied Test Runner counts: EditMode 122/122; PlayMode 247/274 passed with 27 failures. The PlayMode XML report and these results are recorded in `docs/sprints/development-consolidation-progress.md`.
