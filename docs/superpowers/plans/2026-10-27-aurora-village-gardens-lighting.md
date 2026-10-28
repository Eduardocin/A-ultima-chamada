# Aurora Village Gardens and Lighting Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:executing-plans inline, task-by-task. User explicitly authorized implementation now; no additional plan approval pause. TDD for behavior; one final independent review.

**Goal:** Ornamentar a fonte e jardins com vegetação em camadas e luz quente real nos postes de PlazaTerrainV2Prototype, preservando o layout editado pelo usuário.

**Architecture:** Component `UltimaChamada.World.VillageDecorPresentation` follows the explicitly bound fountain After sprite and applies sprite pairs/local Light2D bindings. Self-contained Editor helper records the current scene, creates reviewed art derivatives and scene-local lights/decor, then validates preservation. No global gameplay state.

**Tech Stack:** Unity6000.5.9f1, URP2D17.6.0, SpriteRenderer, existing WorldDepthOrder, Light2D and Unity Test Framework.

**Spec:** `docs/superpowers/specs/2026-10-27-aurora-village-gardens-lighting-design.md` approved in this conversation, plus `docs/pixellab-generation-budget.md`.

## Global Constraints

- Only PlazaTerrainV2Prototype; preserve current unsaved positions through Editor backup before mutating. Never restore the old water baseline.
- No old-map regression, no full suite. Only Village functionality and selected tests loading V2/water.
- Four floral sectors around fountain, circulation2×2 free, existing transforms/colliders/materials unchanged. At most4 new poles; no extra trees or terrain edits.
- Before dry/unlit; After flowers/warmLight2D. Keep current daylight, ambient white only if necessary locally; no renderer/settings/packages/postprocessing changes.
- PixelLab maximum20 object generations only when existing art inadequate; reserve20 character/animations; verify cost before jobs. No paid/excess generation.
- Scene/prefab/material editing through Editor, new metas retained, no commit/push/PR/merge.

## Review Focus

1. Dirty Editor/player repositioned by user: Backup and serialized snapshot must precede mutation; preservation test uses the new baseline, never historical coordinates.
2. Broken binding or disabled source/owner: emitter remains off and state reversal restores Before without exceptions; Task1 fixture tests.
3. First Light2D can darken unrelated areas: Task2 two-pole render comparison proves off-influence equivalence before expanding.
4. Dense decorative groups can mask water/crossings: Task2 route/collider checks plus contextual source visibility captures and human visual check.
5. State helper can count new vegetation as original trees/fountain or rewrite lamps: Task3 source-only filtering plus immediate Refresh; no original counts increased to fit a defect.

### Task 1: Local presentation controller

**Files:** create `Assets/Scripts/World/VillageDecorPresentation.cs`, `Assets/Tests/PlayMode/VillageDecorPresentationTests.cs`; modify runtime/test asmdefs to reference existing URP runtime assembly.

**Interfaces:** serialized `SpriteRenderer sourceRenderer`, `Sprite afterSprite`, `Binding[] bindings`; serializable Binding fields `SpriteRenderer renderer`, `Sprite before`, `Sprite after`, `Light2D light` (optional for vegetation). Public `void RefreshPresentation()`; ExecuteAlways/OnEnable/LateUpdate and fail-closed OnDisable. No Find or asset creation in runtime.

- [ ] Write4 tests using reflection to discover initially absent type: Before restores paired sprites/lightsOff; After gives Light2D/spriteAfter and reverses; missing source/binding/disabled component off; transforms/material/colliders/depth retained across transitions. Real Unity lights, no mocked behavior.
- [ ] Run PlayMode filter VillageDecorPresentationTests after compile; expect4 failures missing controller, not compile errors.
- [ ] Implement minimal binding loop, source-after matching, owner enabled/active check, per-binding invalid refs fail closed, OnDisable applies Before/off. Only referenced sprites/lights mutate.
- [ ] Run same4 tests; expect4/4.

### Task 2: Protected current scene and reviewed art/composition

**Files:** create `AgentScripts/VillageDressing.cs`, `docs/village-dressing-assets.json`, `docs/village-dressing-layout.json`, own assets `Assets/Art/Environment/Plaza/VillageDressing/{Before,After}`, `Assets/Prefabs/Environment/VillageDressing`; create `Assets/Tests/PlayMode/VillageDressingTests.cs`.

**Interfaces:** Editor helper self-contained methods `Inspect()`, `Backup()`, `BuildAssets()`, `Integrate()`, `Present(string state)`, `Validate(string state)`, `Capture(string label,float size)`; evidence `docs/evidence/village-dressing`. Before-copy Editor backup, protected content snapshot in Logs, digest/report in evidence. Snapshot identifies originals by hierarchy path and includes prefab-root transforms/overrides; new props excluded by ownership path only.

- [ ] Inspect actual Editor scene/play/dirty state. Backup the current V2 through SaveScene(saveAsCopy:true), record existing transforms/materials/colliders/ground hashes, source/settings/package hashes; preserve other loaded scenes. Expect complete recoverable backup before edits.
- [ ] Review existing sheets/candidates over floor; catalog accepted pairs. Use PixelLab representative sample only if a family cannot be obtained cleanly, record/reserve cost; no parallel batches. Expect≥2 viable families with complete alpha and matching support. Do not spend character reserve.
- [ ] Write saved-scene tests: bindings+Before+noExperimentalDeps; realAfter/Before lighting transitions+source water; original snapshot preserved/no added terrain; every new solid base collision/route boxes remain clear. Run before integration: expect missing dressing root/bindings.
- [ ] Build own derivatives/import settings/prefabs in Editor, without changing existing PNGs/metas. Add local presentation and two-pole lighting sample, preserve existing base materials. Render same After view with local lights off/on; add white ambientLight2D only if needed for exterior equivalence. Expect visible nearby illumination, off-influence equivalence and no new Console error.
- [ ] Place fountain floral sectors and garden border groups against current layout. Integrate existing poles' sprite/light bindings and add up to4 poles only if needed. No relocation of originals. Validate routes and protected snapshot. Capture source/gardens/overview; visual review after concrete images while continuing independent validation.
- [ ] Save Before, re-load own saved scene only after preserving potential new user edits. Run Village filters; expect all pass.

### Task 3: V2 integration and delivery

**Files:** modify `AgentScripts/AuroraTerrainV2World.cs`/V2 helper where necessary to Refresh village presentation; evidence doc `docs/aurora-village-dressing-evidence.md`, handoff and decisions.

**Interfaces:** Village.RefreshPresentation follows fountain sprite; world authoring calls it after state swaps. V2-only proof with original source/water references; capture/render helper may create temporary cameras in Play only.

- [ ] Test Before→After→Before and front/behind in the current V2, actual advancing frames, references/errors and post light local effect. Camera7.5/16:9, detail view and source with/without local lights.
- [ ] Run category/new Village fixture+integration and selected FountainWater/AuroraGround tests, each explicit filter, no zero-test evidence. Do not invoke old scenes or whole-project suites. If baseline geometry differs from old position test, report conflict rather than reset user layout.
- [ ] Capture warmed same-camera local-lights-off/on frame-time sample and light counts, no fabricated FPS; record original snapshot/hashes, savedBefore and PixelLab ledger.
- [ ] Fresh independent final review scoped to Village/V2 changes, one important-fix pass with meaningful RED/GREEN if needed. Preserve ledger if work uncommitted. No external integration.

## Self-review

VILA01 backup/preservation Task2; VILA02/03 art/composition Task2; VILA04 lighting sample Task2+3; VILA05 controller Task1 and state helper Task3; VILA06 routes/depth Task2+3; VILA07 actual V2-only Editor evidence Task3. All field signatures match consumers. The user override explicitly replaces generic skill advice to run unrelated full suites.
