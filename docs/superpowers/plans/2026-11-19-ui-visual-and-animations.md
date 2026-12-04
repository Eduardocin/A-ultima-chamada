# UI04 — Identidade Visual 9-Slice, Tema Before/After, Micro-Animações e Quadro de Memórias — Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Implementar identidade visual 9-slice, bordas/acentos reativos Before (roxo/lavanda) → After (dourado), micro-animações em uGUI puro, `ObjectiveBannerView`, `MemoryJournalView` (`[M]`/`Esc`) e ferramenta de Editor idempotente para Unity `6000.5.9f1`.

**Architecture:** As views existentes (`DialogueView`, `InteractionPromptView`, `InvestigationHudView`, `NotificationView`) mantêm suas superfícies de `ObjectReference` intactas para preservar `TowerVisualRevisionSceneTests`, `InvestigationFlowTests`, `DialoguePresentationTests` e `InteractionPresentationTests`. Novos componentes companheiros em `Assets/Scripts/UI/` (`UiThemePaletteController`, `InteractionPromptAnimator`, `DialoguePanelAnimator`, `NotificationAnimator`, `ObjectiveBannerView`, `MemoryJournalView`) cuidam de tema, animação (`Time.unscaledDeltaTime`, testável via `Tick(float)`) e modal de memórias, enquanto `Assets/Editor/UI/UltimaChamadaUiBuilder.cs` gera sprites/prefab e aplica o estilo nas cenas via `Undo`.

**Tech Stack:** Unity `6000.5.9f1`, C# (`UltimaChamada.Runtime`), uGUI, TextMeshPro, Input System `1.20.0`, Unity Test Framework (EditMode & PlayMode com `InputTestFixture`). Sem bibliotecas externas.

**Spec:** `docs/superpowers/specs/2026-11-19-ui-visual-and-animations-design.md` (aprovada em 2026-11-19).

## Global Constraints

- Unity `6000.5.9f1`; não atualizar Editor, pacotes, render pipeline ou `FoundationControls.inputactions`.
- Namespace raiz `UltimaChamada` (`UltimaChamada.UI`, `UltimaChamada.Investigation`, `UltimaChamada.EditorTools`); identificadores C# em inglês, copy em português.
- Sempre usar nomes qualificados para tipos UI quando houver ambiguidade (`UnityEngine.UI.Image`, `UnityEngine.UI.Button`, `UnityEngine.UI.Graphic`).
- Zero novos campos serializados `ObjectReference` em `DialogueView`, `InteractionPromptView`, `InvestigationHudView` e `NotificationView` (`TowerVisualRevisionSceneTests`).
- Exatamente um filho `TMP_Text` direto sob `"InvestigationHud"` e sob `"Notification"` (`InvestigationFlowTests`).
- Nenhum texto de UI/slot pode usar os glifos ausentes em `LiberationSans SDF`: `◇`, `✦`, `▼`, `✓`.
- Zero APIs obsoletas do Unity 6 (`textWrappingMode` em vez de `enableWordWrapping`; `FindFirstObjectByType` em vez de `FindObjectOfType`).
- Não editar `.unity` nem `.prefab` em YAML manual; cenas e prefabs são criados/atualizados apenas via Unity Editor / `UltimaChamadaUiBuilder`.
- Não commitar arquivos staged/alterados previamente pelo usuário nem fazer push/merge.

## Review Focus

1. **Reativação com estado já recuperado:** habilitar `UiThemePaletteController` ou `MemoryJournalView` quando a memória já está recuperada deve renderizar imediatamente em After (dourado / contagem correta), sem animação atrasada ou flicker de Before.
2. **Ordem de callbacks de `Cancel` (`Esc`) entre `MemoryJournalView` e `PauseMenu`:** fechar o Quadro de Memórias por `Esc` nunca pode abrir o `PauseMenu` no mesmo update nem deixar um `E` enfileirado interagir com o mundo.
3. **Desabilitar ou destruir o componente durante estado aberto/animando:** desabilitar `MemoryJournalView` enquanto aberto deve restaurar exatamente o `enabled` anterior de cada item em `disabledWhileOpen`; referências opcionais nulas em qualquer animador nunca podem lançar `NullReferenceException`.
4. **Glifos proibidos e truncamento em títulos longos:** nenhum formatador (`MemoryJournalView`, `ObjectiveBannerView`, `InvestigationHudView`) pode emitir `◇`, `✦`, `▼` ou `✓`, e prompts/toasts adaptativos usam `ContentSizeFitter` + `HorizontalLayoutGroup` sem conflito de layout.
5. **Reexecução idempotente da ferramenta de Editor:** executar `Aplicar UI Estilizada na Cena Ativa` duas vezes seguidas na mesma cena não pode duplicar bordas, badges, animadores, `MemoryJournalView`, `ObjectiveBannerView` nem `EventSystem`, e um único `Undo` deve reverter a operação.

---

## File Structure

- Create: `Assets/Scripts/UI/UiMotion.cs` — funções puras de easing, fade, slide, pop, bobbing e crossfade.
- Create: `Assets/Scripts/UI/UiThemePalette.cs` — constantes da paleta Before/After e interpolação pura.
- Create: `Assets/Scripts/UI/UiThemePaletteController.cs` — aplica e transita cores de bordas/acentos ao recuperar memória.
- Create: `Assets/Scripts/UI/ObjectiveBannerView.cs` — banner superior esquerdo com overrides por área, subtítulo e crossfade/pulso.
- Create: `Assets/Scripts/UI/InteractionPromptAnimator.cs` — companheiro do `InteractionPromptView` (fade+slide, keycap `[E]`, pulsação e `PulseConfirm`).
- Create: `Assets/Scripts/UI/DialoguePanelAnimator.cs` — companheiro do `DialogueView` (slide só na abertura, seta `▼` condicional com bobbing, retrato opcional).
- Create: `Assets/Scripts/UI/NotificationAnimator.cs` — companheiro do `NotificationView` (slide+fade e destaque dourado na recuperação).
- Create: `Assets/Scripts/UI/MemoryJournalView.cs` — botão `Memórias X/Y` + modal central (`[M]`, `Esc`, clique fora, bloqueio de controles, 3 slots).
- Create: `Assets/Editor/UI/UltimaChamadaUiBuilder.cs` — gerador de 5 sprites procedurais, prefab `UltimaChamadaHudCanvas.prefab` e aplicador idempotente em cenas.
- Modify: `Assets/Scripts/Investigation/InvestigationHudView.cs` — adiciona `readyObjective` e `showObjectiveLine` (não-`ObjectReference`).
- Modify: `Assets/Scripts/UI/InteractionPromptView.cs` — adiciona `StripKeyPrefix` e eventos `Shown`/`Hidden` (não-`ObjectReference`).
- Modify: `Assets/Scripts/Investigation/NotificationView.cs` — adiciona `NotificationKind`, `CurrentKind`, `CurrentMessage`, `MessageChanged` (não-`ObjectReference`).
- Modify: `Assets/Scripts/UI/PauseMenu.cs` — adiciona `MemoryJournalView memoryJournal` opcional para não pausar quando o quadro está aberto.
- Test (EditMode): `Assets/Tests/EditMode/Ui04LogicTests.cs`
- Test (PlayMode): `Assets/Tests/PlayMode/Ui04PresentationTests.cs`
- Test (PlayMode): `Assets/Tests/PlayMode/MemoryJournalTests.cs`

---

### Task 1: Motion & Before/After Theme Palette (`UI04-THEME`)

**Files:**
- Create: `Assets/Scripts/UI/UiMotion.cs`
- Create: `Assets/Scripts/UI/UiThemePalette.cs`
- Create: `Assets/Scripts/UI/UiThemePaletteController.cs`
- Test: `Assets/Tests/EditMode/Ui04LogicTests.cs`
- Test: `Assets/Tests/PlayMode/Ui04PresentationTests.cs`

**Interfaces:**
- Consumes: `UltimaChamada.Investigation.InvestigationState` (`IsRecovered`, `MemoryRecovered`, `Changed`), `UltimaChamada.Investigation.MemoryData`.
- Produces:
  - `UltimaChamada.UI.UiMotion` (`EaseOutCubic(float t)`, `Advance(float current, float target, float delta, float duration)`, `PopScale(float progress, float peak)`, `BobOffset(float time, float amplitude, float speed)`, `Pulse01(float time, float period)`).
  - `UltimaChamada.UI.UiThemePalette` (`PanelFill`, `PromptFill`, `TextPrimary`, `TextSecondary`, `BeforePanelBorder`, `AfterPanelBorder`, `BeforeHighlightBorder`, `AfterHighlightBorder`, `BeforeAccent`, `AfterAccent`, `PanelBorder(float afterT)`, `HighlightBorder(float afterT)`, `Accent(float afterT)`).
  - `UltimaChamada.UI.UiThemePaletteController` (`float AfterWeight`, `void Configure(InvestigationState, MemoryData, Graphic[], Graphic[], Graphic[], float)`, `void Tick(float unscaledDelta)`).

- [ ] **Step 1: Write failing EditMode tests for `UiMotion` and `UiThemePalette` in `Assets/Tests/EditMode/Ui04LogicTests.cs`**

Add tests asserting:
- `UiMotion.EaseOutCubic(0f) == 0f`, `EaseOutCubic(1f) == 1f`, `EaseOutCubic(0.5f) == 0.875f`, clamping outside `[0,1]`.
- `UiMotion.Advance(0f, 1f, 0.35f, 0.7f) == 0.5f`, `Advance(0f, 1f, 0f, 0f) == 1f` (instant when duration <= 0).
- `UiMotion.PopScale(0f, 1.1f) == 1f`, `PopScale(0.5f, 1.1f) > 1.05f`, `PopScale(1f, 1.1f) == 1f`.
- `UiThemePalette.PanelBorder(0f)` equals `#735B86`, `PanelBorder(1f)` equals `#A6844E`; `HighlightBorder(0f)` equals `#A37EB1`, `HighlightBorder(1f)` equals `#E0B45A`; `Accent(0f)` equals `#C7A0DC`, `Accent(1f)` equals `#E0B45A`; `t = 0.5f` matches `Color.Lerp`.

- [ ] **Step 2: Write failing PlayMode tests for `UiThemePaletteController` in `Assets/Tests/PlayMode/Ui04PresentationTests.cs`**

Add tests asserting:
- Starts in Before (`AfterWeight == 0f`) with exact `#735B86` / `#A37EB1` / `#C7A0DC` on configured graphics.
- On `TryReconstruct`, `Tick(0.35f)` with `transitionSeconds = 0.7f` moves `AfterWeight` to `0.5f` and blends colors; `Tick(0.35f)` reaches `1f` (`#A6844E` / `#E0B45A`).
- Review Focus #1: enabling controller when memory is **already recovered** sets `AfterWeight == 1f` and gold colors immediately on `OnEnable`.
- Null entries in arrays or null state/memory never throw.

- [ ] **Step 3: Implement `UiMotion.cs`, `UiThemePalette.cs`, and `UiThemePaletteController.cs`**

- `UiMotion.cs`: pure static math helpers in `namespace UltimaChamada.UI`.
- `UiThemePalette.cs`: `static readonly Color32` constants matching `UI04-SKIN` hex codes and `Color.Lerp` accessors.
- `UiThemePaletteController.cs`: subscribes to `InvestigationState.MemoryRecovered` and `Changed` in `OnEnable` (unsubscribes in `OnDisable`), syncs immediately on `OnEnable`, advances `AfterWeight` via `UiMotion.Advance` in `Update()` → `Tick(Time.unscaledDeltaTime)`.

- [ ] **Step 4: Run EditMode & PlayMode tests for Task 1**

Run Unity batchmode Test Runner filtered to `Ui04LogicTests` and `Ui04PresentationTests` (or verify compilation + tests if Unity batchmode is available). Expected: PASS.

---

### Task 2: Per-Area Objectives & `ObjectiveBannerView` (`UI04-HUD`)

**Files:**
- Modify: `Assets/Scripts/Investigation/InvestigationHudView.cs:6-64`
- Create: `Assets/Scripts/UI/ObjectiveBannerView.cs`
- Test: `Assets/Tests/EditMode/Ui04LogicTests.cs`
- Test: `Assets/Tests/PlayMode/Ui04PresentationTests.cs`

**Interfaces:**
- Consumes: `InvestigationState`, `MemoryData`, `InvestigationNpc.SelectStage`, `InvestigationObjective.Text`, `UiMotion`.
- Produces:
  - `InvestigationHudView.Format(InvestigationState, ClueData[], MemoryData, string recoveredObjective = null, string readyObjective = null, bool showObjectiveLine = true)` (preserving backward-compatible 4-arg default calls).
  - `UltimaChamada.UI.ObjectiveBannerView` (`void Configure(InvestigationState, MemoryData, TMPro.TMP_Text objectiveLabel, TMPro.TMP_Text subtitleLabel, RectTransform iconRect, string areaSubtitle, string undiscoveredObjective, string readyObjective, string recoveredObjective)`, `static string FormatObjective(int found, int required, bool recovered, bool discovered, string undiscoveredOverride, string readyOverride, string recoveredOverride)`, `void Tick(float unscaledDelta)`).

- [ ] **Step 1: Add EditMode tests for `InvestigationHudView.Format` and `ObjectiveBannerView.FormatObjective`**

Assert:
- Existing 4-arg `InvestigationHudView.Format(...)` preserves `"Objetivo: mostre as pistas ao Caio."` and partial count `(1/3)`.
- `readyObjective = "Objetivo: mostre as pistas à Dona Marta."` replaces Caio when `Ready`; `showObjectiveLine = false` omits the objective block while keeping clues and memory status.
- `ObjectiveBannerView.FormatObjective` uses `undiscoveredOverride` when `!discovered`, includes `(found/required)` in `Partial`, uses `readyOverride` in `Ready`, and `recoveredOverride` in `Recovered`; never emits forbidden glyphs `◇`, `✦`, `▼`, `✓`.

- [ ] **Step 2: Add PlayMode tests for `ObjectiveBannerView` crossfade and icon pulse**

Assert:
- Initial `OnEnable` displays initial objective without flickering alpha to 0.
- Discovering memory/clue changes text, triggers crossfade (`Tick` transitions alpha and pulses `iconRect.localScale > 1f` then returns to `Vector3.one`).
- Null optional references (`subtitleLabel`, `iconRect`) do not throw.

- [ ] **Step 3: Update `InvestigationHudView.cs` and implement `ObjectiveBannerView.cs`**

- In `InvestigationHudView.cs`: add `[SerializeField] private string readyObjective;` and `[SerializeField] private bool showObjectiveLine = true;` (zero new `ObjectReference` fields). Update `Format` and `HudObjective`.
- In `ObjectiveBannerView.cs`: subscribe to `InvestigationState.Changed`, update subtitle once on `OnEnable`, animate crossfade (`0.15f`) + icon scale pulse (`UiMotion.PopScale`, peak `1.25f`, `0.42f`) only when formatted text actually changes.

- [ ] **Step 4: Run tests for Task 2**

Run `Ui04LogicTests`, `Ui04PresentationTests`, and regression check on `Sprint4LogicTests` / `MemoryCardViewTests`. Expected: PASS.

---

### Task 3: Prompt & Dialogue Companion Animators (`UI04-PROMPT`, `UI04-DIALOGUE`)

**Files:**
- Modify: `Assets/Scripts/UI/InteractionPromptView.cs:5-30`
- Create: `Assets/Scripts/UI/InteractionPromptAnimator.cs`
- Create: `Assets/Scripts/UI/DialoguePanelAnimator.cs`
- Test: `Assets/Tests/PlayMode/Ui04PresentationTests.cs`

**Interfaces:**
- Consumes: `InteractionPromptView`, `DialogueView`, `DialogueController`, `UiMotion`.
- Produces:
  - `InteractionPromptView`: `public bool StripKeyPrefix { get; set; }`, `public event Action<string> Shown`, `public event Action Hidden` (zero new `ObjectReference` fields).
  - `InteractionPromptAnimator`: `void Configure(InteractionPromptView, CanvasGroup, RectTransform animatedRoot, GameObject keyBadgeRoot, RectTransform keyBadgeRect)`, `void PulseConfirm()`, `void Tick(float unscaledDelta)`.
  - `DialoguePanelAnimator`: `void Configure(DialogueController, DialogueView, CanvasGroup, RectTransform animatedRoot, GameObject continueIndicator, RectTransform continueRect, UnityEngine.UI.Image portraitImage, GameObject portraitContainer)`, `void SetPortrait(Sprite sprite)`, `void Tick(float unscaledDelta)`.

- [ ] **Step 1: Add PlayMode tests in `Assets/Tests/PlayMode/Ui04PresentationTests.cs`**

Assert:
- `InteractionPromptAnimator` with `keyBadgeRoot`: sets `StripKeyPrefix = true`, `Show("Examinar carta")` writes `"Examinar carta"` (no `"E — "` prefix), keeps `contentRoot.activeSelf == true` immediately, animates `CanvasGroup.alpha` from `0` to `1` and `animatedRoot` offset `-8 → 0` and scale `0.95 → 1` across `Tick(0.14f)`; `PulseConfirm()` dips `keyBadgeRect.localScale` to `~0.85f` and returns to `1f`; disabling `InteractionPromptAnimator` resets `StripKeyPrefix = false`.
- `DialoguePanelAnimator`: on `DialogueController.TryOpen`, starts slide/fade (`alpha < 1`, offset below rest) and reaches `alpha == 1`, rest position after `Tick(0.18f)`; advancing to line 2 does **not** restart the panel slide (`alpha` stays `1`).
- `DialoguePanelAnimator`: while `DialogueView.IsRevealing == true`, `continueIndicator.activeSelf == false`; once `CompleteReveal()` runs and `Tick` executes, `continueIndicator.activeSelf == true` and `continueRect.anchoredPosition.y` bobs smoothly.
- `DialoguePanelAnimator`: `portraitContainer.activeSelf == false` when `portraitImage.sprite == null`, and `true` when `SetPortrait(sprite)` assigns a non-null sprite.
- Review Focus #3: null optional references on both animators never throw.

- [ ] **Step 2: Update `InteractionPromptView.cs` and implement `InteractionPromptAnimator.cs` and `DialoguePanelAnimator.cs`**

- `InteractionPromptView.cs`: if `StripKeyPrefix`, set `label.text = text;` else `label.text = $"E — {text}";`. Invoke `Shown?.Invoke(text)` after `contentRoot.SetActive(true)` and `Hidden?.Invoke()` in `Hide()`.
- `InteractionPromptAnimator.cs`: captures rest `anchoredPosition` on `Awake`/`Configure`, subscribes to `Shown`/`Hidden`, drives entrance (`0.14f`), breathing pulse on keycap, and confirm press (`0.10f`) via `Tick(Time.unscaledDeltaTime)`.
- `DialoguePanelAnimator.cs`: subscribes to `DialogueController.OpenChanged` (starts entrance slide only when transitioning closed → open), observes `DialogueView.IsRevealing` in `Tick` to toggle/bob `continueIndicator`, syncs `portraitContainer` visibility to `portraitImage.sprite != null`.

- [ ] **Step 3: Run tests for Task 3 + regressions**

Run `Ui04PresentationTests`, `InteractionPresentationTests`, `DialoguePresentationTests`, `DialogueRevealPresentationTests`. Expected: PASS.

---

### Task 4: Notification Kind & Golden Recovery Animator (`UI04-TOAST`)

**Files:**
- Modify: `Assets/Scripts/Investigation/NotificationView.cs:5-52`
- Create: `Assets/Scripts/UI/NotificationAnimator.cs`
- Test: `Assets/Tests/PlayMode/Ui04PresentationTests.cs`

**Interfaces:**
- Consumes: `NotificationView`, `NotificationQueue`, `UiMotion`, `UiThemePalette`.
- Produces:
  - `UltimaChamada.Investigation.NotificationKind` (`None`, `Clue`, `Fragment`, `MemoryRecovered`).
  - `NotificationView`: `public NotificationKind CurrentKind { get; private set; }`, `public string CurrentMessage { get; private set; }`, `public event Action<NotificationKind, string> MessageChanged` (zero new `ObjectReference` fields).
  - `UltimaChamada.UI.NotificationAnimator`: `void Configure(NotificationView, CanvasGroup, RectTransform animatedRoot, UnityEngine.UI.Graphic borderGraphic, TMPro.TMP_Text label)`, `void Tick(float unscaledDelta)`.

- [ ] **Step 1: Add PlayMode tests in `Assets/Tests/PlayMode/Ui04PresentationTests.cs`**

Assert:
- Discovering a clue fires `MessageChanged` with `NotificationKind.Clue` and sets `borderGraphic.color` to `UiThemePalette.BeforeHighlightBorder`.
- Discovering a memory fragment fires `NotificationKind.Fragment`.
- Recovering a memory fires `NotificationKind.MemoryRecovered`, sets `borderGraphic.color` to `UiThemePalette.AfterHighlightBorder` (`#E0B45A`) and animates entrance slide `-14 → 0` + fade-in `0 → 1` over `0.2f`.
- Returning to a clue message restores standard highlight color; null optional references never throw.

- [ ] **Step 2: Update `NotificationView.cs` and implement `NotificationAnimator.cs`**

- In `NotificationView.cs`: track queued kinds alongside `NotificationQueue` (keeping `NotificationQueue` untouched and adding zero `ObjectReference` fields to `NotificationView`), expose `CurrentKind`, `CurrentMessage`, and invoke `MessageChanged` only when the displayed `(kind, message)` changes.
- In `NotificationAnimator.cs`: subscribe to `MessageChanged`, animate slide-down (`+14 px → 0` relative to top rest anchor) + fade-in (`0.2f`), and tint `borderGraphic` gold on `MemoryRecovered`.

- [ ] **Step 3: Run tests for Task 4**

Run `Ui04PresentationTests` and `InvestigationFlowTests`. Expected: PASS.

---

### Task 5: `MemoryJournalView` & `PauseMenu` Integration (`UI04-JOURNAL`)

**Files:**
- Create: `Assets/Scripts/UI/MemoryJournalView.cs`
- Modify: `Assets/Scripts/UI/PauseMenu.cs:12-105`
- Test: `Assets/Tests/EditMode/Ui04LogicTests.cs`
- Test: `Assets/Tests/PlayMode/MemoryJournalTests.cs`

**Interfaces:**
- Consumes: `InvestigationState`, `MemoryData`, `DialogueController`, `PauseMenu`, `UiMotion`, `UnityEngine.InputSystem`.
- Produces:
  - `UltimaChamada.UI.MemoryJournalView`:
    - `[Serializable] public struct SlotEntry { public MemoryData memory; public string fallbackTitle; public string areaLabel; public TMPro.TMP_Text titleLabel; public TMPro.TMP_Text statusLabel; public TMPro.TMP_Text detailLabel; }`
    - `public bool IsOpen { get; private set; }`
    - `public static string FormatCounter(int recovered, int total)`
    - `public static (string title, string status, string detail) FormatSlot(InvestigationState state, MemoryData memory, string fallbackTitle, string areaLabel)`
    - `public void Configure(InvestigationState, DialogueController, PauseMenu, InputActionReference cancelAction, InputActionReference toggleAction, Behaviour[] disabledWhileOpen, GameObject overlayRoot, CanvasGroup overlayCanvasGroup, RectTransform journalCardRect, UnityEngine.UI.Button counterButton, UnityEngine.UI.Button closeButton, UnityEngine.UI.Button backdropButton, TMPro.TMP_Text counterLabel, RectTransform counterRect, SlotEntry[] slots)`
    - `public void Open()`, `public void Close()`, `public void Toggle()`, `public void Tick(float unscaledDelta)`
  - `PauseMenu`: optional `[SerializeField] private MemoryJournalView memoryJournal;` + `public void SetMemoryJournal(MemoryJournalView journal)`.

- [ ] **Step 1: Add EditMode tests for `MemoryJournalView.FormatCounter` and `FormatSlot` in `Assets/Tests/EditMode/Ui04LogicTests.cs`**

Assert:
- `FormatCounter(0, 3) == "Memórias 0/3"`, `FormatCounter(1, 3) == "Memórias 1/3"`, clamps negative/overflow safely.
- `FormatSlot` for undiscovered memory returns `("Memória da Amizade", "Não descoberta", "Praça · Explore para encontrar fragmentos")` (or areaLabel).
- `FormatSlot` for discovered partial memory lists clues in ASCII `[x] Carta rasgada · [ ] ??? · [ ] ???` (asserting zero occurrences of `✓`, `◇`, `✦`, `▼`).
- `FormatSlot` for ready memory returns status `"Pronta para entregar"`.
- `FormatSlot` for recovered memory returns status `"Recuperada"` and `ReconstructedText` (or fallback).

- [ ] **Step 2: Write PlayMode `InputTestFixture` tests in `Assets/Tests/PlayMode/MemoryJournalTests.cs`**

Extend `Ui03KeyboardFixture` and assert:
- Pressing `M` opens journal (`IsOpen == true`, `overlayRoot.activeSelf == true`, `router.enabled == false`, `interaction.enabled == false`); pressing `M` again closes and restores controls.
- Review Focus #2: with journal open, pressing `Esc` closes journal, does **not** open `PauseMenu` (`menu.IsPaused == false`, `Time.timeScale == 1f`), and next `Esc` pauses normally.
- Review Focus #2: pressing `E` + `Esc` in the same `InputSystem.Update()` closes journal without triggering world interaction (`Controller.IsOpen == false`).
- While `DialogueController.IsOpen == true` or `PauseMenu.IsPaused == true`, pressing `M` or clicking `counterButton` does **not** open the journal.
- Clicking `backdropButton` or `closeButton` closes the journal and restores controls.
- Review Focus #3: disabling `MemoryJournalView` while open closes it and restores exact previous `enabled` state of `disabledWhileOpen`.
- Discovering clues and recovering memory updates `counterLabel` (`0/3` → `1/3`), triggers `counterRect` pop animation (`Tick`), and updates slot status/detail.

- [ ] **Step 3: Implement `MemoryJournalView.cs` and update `PauseMenu.cs`**

- `MemoryJournalView.cs`:
  - Uses optional `toggleAction` or creates local `new InputAction("ToggleMemories", InputActionType.Button, "<Keyboard>/m")` enabled in `OnEnable` / disabled+disposed in `OnDisable`/`OnDestroy`.
  - Subscribes to `cancelAction.action.performed` (never disables shared `cancelAction` on `OnDisable`, matching `PauseMenu`).
  - Uses `InputSystem.onAfterUpdate` when closing via `Esc`/`M` so `PauseMenu.OnCancel` still sees `IsOpen == true` during the current update and queued `E` is dropped while router is still disabled.
  - Animates `overlayCanvasGroup.alpha` (`0 → 1`, `0.16f`) and `journalCardRect` offset (`-10 → 0`) + scale (`0.95 → 1`, `0.18f`) in `Tick(Time.unscaledDeltaTime)`.
- `PauseMenu.cs`: add optional `[SerializeField] private MemoryJournalView memoryJournal;`, `SetMemoryJournal(...)`, and guard `else if ((dialogueController == null || !dialogueController.IsOpen) && (memoryJournal == null || !memoryJournal.IsOpen)) Pause();`.

- [ ] **Step 4: Run tests for Task 5**

Run `Ui04LogicTests`, `MemoryJournalTests`, and `Ui03InputTests` (`PauseMenuTests`). Expected: PASS.

---

### Task 6: Unity 6 Procedural Sprites, Prefab & Idempotent Scene Styler (`UI04-SKIN`, `UI04-EDITOR`)

**Files:**
- Create: `Assets/Editor/UI/UltimaChamadaUiBuilder.cs`
- Test: `Assets/Tests/EditMode/Ui04LogicTests.cs` (pure sprite pixel/border checks if extracted, plus Editor verification)

**Interfaces:**
- Consumes: all Task 1–5 runtime components, `DialogueView`, `InteractionPromptView`, `InvestigationHudView`, `NotificationView`, `PauseMenu`, `PlayerInteraction`, `FoundationInputRouter`, `InvestigationState`, `DialogueController`, `MemoryData`, `ClueData`.
- Produces:
  - Menu `Ferramentas/Ultima Chamada/Gerar Sprites e Prefab UI` → writes `Assets/Art/UI/Generated/{UC_PanelFill,UC_PanelBorder,UC_IconDiamond,UC_IconStar,UC_IconArrowDown}.png` and `Assets/Prefabs/UI/UltimaChamadaHudCanvas.prefab`.
  - Menu `Ferramentas/Ultima Chamada/Aplicar UI Estilizada na Cena Ativa` → idempotently styles the active scene (`PlazaTerrainV2Prototype`, `Cafeteria`, `Tower`, `PracaTeste`) in a single Undo group without creating duplicate objects, preserving 1 direct `TMP_Text` child under `"InvestigationHud"` and `"Notification"`, wiring `UiThemePaletteController`, animators, `ObjectiveBannerView`, `MemoryJournalView`, `PauseMenu` (if present), and `EventSystem` (`InputSystemUIInputModule`).

- [ ] **Step 1: Implement `Assets/Editor/UI/UltimaChamadaUiBuilder.cs`**

Ensure:
- Uses `TextWrappingModes.Normal` (never `enableWordWrapping`) and `Object.FindFirstObjectByType<EventSystem>()` (never `FindObjectOfType`).
- Procedural 9-slice generation:
  - `UC_PanelFill.png`: 64×64 rounded rect (radius 12) pure white, `spriteBorder = (15, 15, 15, 15)`, `FilterMode.Point`, `Uncompressed`.
  - `UC_PanelBorder.png`: 64×64 3px rounded border ring pure white (transparent inside & outside), `spriteBorder = (15, 15, 15, 15)`, `FilterMode.Point`, `Uncompressed`.
  - `UC_IconDiamond.png`, `UC_IconStar.png`, `UC_IconArrowDown.png`: crisp 32×32 white icons on transparent background.
- Scene presets (detected by active scene name/path):
  - `PlazaTerrainV2Prototype`: `"Praça de Aurora · WASD mover · Esc pausa"`, `undiscovered = "Explore a praça e procure fragmentos."`, `ready = "Mostre as pistas ao Caio."`, `recovered = "Atravesse o portão ao norte, rumo à Cafeteria."`, `showObjectiveLine = false`.
  - `Cafeteria`: `"Cafeteria · WASD mover · Esc pausa"`, `undiscovered = "Explore a cafeteria e procure fragmentos."`, `ready = "Mostre as pistas à Dona Marta."`, `recovered = "Saia pela porta restaurada."`, `showObjectiveLine = false`.
  - `Tower`: `"Torre de Aurora · WASD mover · Esc pausa"`, `undiscovered = "Explore a torre e procure fragmentos."`, `ready = "Mostre as pistas à Helena."`, `recovered = "A memória final foi restaurada."`, `showObjectiveLine = false`.
  - `PracaTeste`: `"Praça de Aurora · WASD mover · Esc pausa"`, `ready = "Objetivo: mostre as pistas ao Caio."`, `showObjectiveLine = true` (keeps `InvestigationFlowTests` green).
- Idempotency (Review Focus #5): finds existing generated children by stable names (`UI04_Border`, `UI04_ObjectiveBanner`, `UI04_MemoryButton`, `UI04_MemoryOverlay`, `UI04_KeyBadge`, `UI04_ContinueArrow`, `UI04_Portrait`) and updates in place instead of duplicating.
- All UI layout groups follow `ui-ugui` rules (no `ContentSizeFitter` fighting a parent `LayoutGroup` with `Control Child Size` enabled; `raycastTarget = false` on decorative fills/borders/icons/text).

- [ ] **Step 2: Run full EditMode & PlayMode test suite (including regressions)**

Run Unity `6000.5.9f1` batchmode Test Runner for EditMode and PlayMode (including `Ui04LogicTests`, `Ui04PresentationTests`, `MemoryJournalTests`, `TowerVisualRevisionSceneTests`, `InvestigationFlowTests`, `DialoguePresentationTests`, `InteractionPresentationTests`, `Ui03InputTests`, `MemoryCardViewTests`) and verify zero compile errors, zero obsolete warnings in UI04 scripts, and 100% pass rate. Record exact test counts and any environment limitations.
