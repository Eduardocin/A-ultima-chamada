using System;
using System.Text;
using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI04-JOURNAL: memory counter button + central modal overlay with [M]/Esc support and gameplay lock.
    public sealed class MemoryJournalView : MonoBehaviour
    {
        [Serializable]
        public struct SlotEntry
        {
            public MemoryData memory;
            public string fallbackTitle;
            public string areaLabel;
            public TMPro.TMP_Text titleLabel;
            public TMPro.TMP_Text statusLabel;
            public TMPro.TMP_Text detailLabel;
        }

        [SerializeField] private InvestigationState state;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private PauseMenu pauseMenu;
        [SerializeField] private VideoInterlude interlude;
        [SerializeField] private SceneFader fader;
        [SerializeField] private InputActionReference cancelAction;
        [SerializeField, Tooltip("Opcional: sem referência usa a tecla M localmente.")]
        private InputActionReference toggleAction;
        [SerializeField, Tooltip("Desabilitados enquanto o quadro está aberto (router e interação).")]
        private Behaviour[] disabledWhileOpen = Array.Empty<Behaviour>();

        [Header("UI")]
        [SerializeField] private GameObject overlayRoot;
        [SerializeField] private CanvasGroup overlayCanvasGroup;
        [SerializeField] private RectTransform journalCardRect;
        [SerializeField] private UnityEngine.UI.Button counterButton;
        [SerializeField] private UnityEngine.UI.Button closeButton;
        [SerializeField] private UnityEngine.UI.Button backdropButton;
        [SerializeField] private TMPro.TMP_Text counterLabel;
        [SerializeField] private RectTransform counterRect;
        [SerializeField] private SlotEntry[] slots = Array.Empty<SlotEntry>();

        [Header("Animação")]
        [SerializeField, Min(0f)] private float fadeSeconds = 0.16f;
        [SerializeField, Min(0f)] private float cardSeconds = 0.18f;
        [SerializeField] private float cardSlideOffsetY = -10f;
        [SerializeField, Range(0.8f, 1f)] private float cardStartScale = 0.95f;
        [SerializeField, Min(0f)] private float popSeconds = 0.32f;
        [SerializeField, Min(1f)] private float popPeakScale = 1.1f;

        private InvestigationState subscribedState;
        private InputAction subscribedCancel;
        private InputAction subscribedToggle;
        private InputAction fallbackToggleAction;
        private bool[] wasEnabled = Array.Empty<bool>();
        private Vector2 restCardPosition;
        private bool hasRestCardPosition;
        private float openElapsed;
        private float popElapsed;
        private bool animatingOpen;
        private bool animatingPop;

        public bool IsOpen { get; private set; }

        public static string FormatCounter(int recovered, int total)
        {
            var safeTotal = Mathf.Max(total, 1);
            var safeRecovered = Mathf.Clamp(recovered, 0, safeTotal);
            return $"Memórias {safeRecovered}/{safeTotal}";
        }

        public static (string title, string status, string detail) FormatSlot(
            InvestigationState state,
            MemoryData memory,
            string fallbackTitle,
            string areaLabel)
        {
            var title = !string.IsNullOrWhiteSpace(fallbackTitle)
                ? fallbackTitle
                : (memory != null && !string.IsNullOrWhiteSpace(memory.Title) ? memory.Title : "Memória");
            var area = !string.IsNullOrWhiteSpace(areaLabel) ? areaLabel : "Aurora";

            if (state == null || memory == null || !memory.IsValid)
                return (title, "Não descoberta", $"{area} · Ainda não encontrada");

            if (state.IsRecovered(memory))
            {
                var phrase = !string.IsNullOrWhiteSpace(memory.ReconstructedText)
                    ? memory.ReconstructedText
                    : $"{area} · Memória restaurada";
                return (title, "Recuperada", phrase);
            }

            if (!state.IsDiscovered(memory))
                return (title, "Não descoberta", $"{area} · Explore para encontrar fragmentos");

            var required = memory.RequiredClues;
            var found = state.CountFound(memory);
            var status = found >= required.Count && required.Count > 0
                ? "Pronta para entregar"
                : "Em investigação";

            if (required.Count == 0)
                return (title, status, area);

            var sb = new StringBuilder();
            for (var i = 0; i < required.Count; i++)
            {
                if (i > 0) sb.Append(" · ");
                var clue = required[i];
                sb.Append(clue != null && state.HasClue(clue) ? "[x] " + clue.Title : "[ ] ???");
            }
            return (title, status, sb.ToString());
        }

        public void Configure(
            InvestigationState state,
            DialogueController dialogueController,
            PauseMenu pauseMenu,
            InputActionReference cancelAction,
            InputActionReference toggleAction,
            Behaviour[] disabledWhileOpen,
            GameObject overlayRoot,
            CanvasGroup overlayCanvasGroup,
            RectTransform journalCardRect,
            UnityEngine.UI.Button counterButton,
            UnityEngine.UI.Button closeButton,
            UnityEngine.UI.Button backdropButton,
            TMPro.TMP_Text counterLabel,
            RectTransform counterRect,
            SlotEntry[] slots)
        {
            this.state = state;
            this.dialogueController = dialogueController;
            this.pauseMenu = pauseMenu;
            this.cancelAction = cancelAction;
            this.toggleAction = toggleAction;
            this.disabledWhileOpen = disabledWhileOpen ?? Array.Empty<Behaviour>();
            this.overlayRoot = overlayRoot;
            this.overlayCanvasGroup = overlayCanvasGroup;
            this.journalCardRect = journalCardRect;
            this.counterButton = counterButton;
            this.closeButton = closeButton;
            this.backdropButton = backdropButton;
            this.counterLabel = counterLabel;
            this.counterRect = counterRect;
            this.slots = slots ?? Array.Empty<SlotEntry>();
            CaptureRestCardPosition();
            if (isActiveAndEnabled) Resubscribe();
        }

        public void ConfigureFlow(VideoInterlude interlude, SceneFader fader)
        {
            this.interlude = interlude;
            this.fader = fader;
        }

        private void Awake() => CaptureRestCardPosition();

        private void CaptureRestCardPosition()
        {
            if (journalCardRect != null)
            {
                restCardPosition = journalCardRect.anchoredPosition;
                hasRestCardPosition = true;
            }
        }

        private void OnEnable()
        {
            if (!hasRestCardPosition) CaptureRestCardPosition();
            if (overlayRoot != null) overlayRoot.SetActive(false);
            IsOpen = false;
            Resubscribe();
        }

        private void OnDisable()
        {
            InputSystem.onAfterUpdate -= CloseAfterFlush;
            Close();
            animatingPop = false;
            if (counterRect != null) counterRect.localScale = Vector3.one;
            Unsubscribe();
        }

        private void Resubscribe()
        {
            Unsubscribe();

            if (counterButton != null) counterButton.onClick.AddListener(Toggle);
            if (closeButton != null) closeButton.onClick.AddListener(Close);
            if (backdropButton != null) backdropButton.onClick.AddListener(Close);

            subscribedState = state;
            if (subscribedState != null)
            {
                subscribedState.Changed += RefreshContent;
                subscribedState.MemoryRecovered += OnMemoryRecovered;
            }

            subscribedCancel = cancelAction != null ? cancelAction.action : null;
            if (subscribedCancel != null)
            {
                subscribedCancel.performed += OnCancel;
                subscribedCancel.Enable();
            }

            if (toggleAction != null && toggleAction.action != null)
            {
                subscribedToggle = toggleAction.action;
                subscribedToggle.performed += OnToggleKey;
                subscribedToggle.Enable();
            }
            else
            {
                fallbackToggleAction = new InputAction("ToggleMemories", InputActionType.Button, "<Keyboard>/m");
                fallbackToggleAction.performed += OnToggleKey;
                fallbackToggleAction.Enable();
            }

            RefreshContent();
        }

        // Never disable shared cancelAction or external toggleAction: PlayerInputReader/PauseMenu share them.
        private void Unsubscribe()
        {
            if (counterButton != null) counterButton.onClick.RemoveListener(Toggle);
            if (closeButton != null) closeButton.onClick.RemoveListener(Close);
            if (backdropButton != null) backdropButton.onClick.RemoveListener(Close);

            if (subscribedState != null)
            {
                subscribedState.Changed -= RefreshContent;
                subscribedState.MemoryRecovered -= OnMemoryRecovered;
            }
            subscribedState = null;

            if (subscribedCancel != null) subscribedCancel.performed -= OnCancel;
            subscribedCancel = null;

            if (subscribedToggle != null) subscribedToggle.performed -= OnToggleKey;
            subscribedToggle = null;

            if (fallbackToggleAction != null)
            {
                fallbackToggleAction.performed -= OnToggleKey;
                fallbackToggleAction.Disable();
                fallbackToggleAction.Dispose();
                fallbackToggleAction = null;
            }
        }

        private void OnCancel(InputAction.CallbackContext _)
        {
            if (!IsOpen) return;
            // Close after the current InputSystem update so PauseMenu still sees IsOpen == true
            // and any queued E is dropped before gameplay controls re-enable.
            InputSystem.onAfterUpdate -= CloseAfterFlush;
            InputSystem.onAfterUpdate += CloseAfterFlush;
        }

        private void OnToggleKey(InputAction.CallbackContext _)
        {
            if (IsOpen)
            {
                InputSystem.onAfterUpdate -= CloseAfterFlush;
                InputSystem.onAfterUpdate += CloseAfterFlush;
            }
            else
            {
                Open();
            }
        }

        private void CloseAfterFlush()
        {
            InputSystem.onAfterUpdate -= CloseAfterFlush;
            Close();
        }

        public void Toggle()
        {
            if (IsOpen) Close();
            else Open();
        }

        public void Open()
        {
            if (IsOpen || !isActiveAndEnabled) return;
            if (dialogueController != null && dialogueController.IsOpen) return;
            if (pauseMenu != null && pauseMenu.IsPaused) return;
            if (interlude != null && interlude.IsPlaying) return;
            if (fader != null && fader.IsLeaving) return;

            IsOpen = true;
            wasEnabled = new bool[disabledWhileOpen.Length];
            for (var i = 0; i < disabledWhileOpen.Length; i++)
            {
                if (disabledWhileOpen[i] == null) continue;
                wasEnabled[i] = disabledWhileOpen[i].enabled;
                disabledWhileOpen[i].enabled = false;
            }

            RefreshContent();
            if (overlayRoot != null) overlayRoot.SetActive(true);
            openElapsed = 0f;
            animatingOpen = fadeSeconds > 0f || cardSeconds > 0f;
            ApplyOpenAnimation(animatingOpen ? 0f : 1f);
        }

        public void Close()
        {
            if (!IsOpen) return;
            IsOpen = false;
            animatingOpen = false;
            if (overlayRoot != null) overlayRoot.SetActive(false);
            for (var i = 0; i < disabledWhileOpen.Length && i < wasEnabled.Length; i++)
                if (disabledWhileOpen[i] != null) disabledWhileOpen[i].enabled = wasEnabled[i];
        }

        private void OnMemoryRecovered(MemoryData _)
        {
            RefreshContent();
            if (counterRect != null && popSeconds > 0f)
            {
                popElapsed = 0f;
                animatingPop = true;
            }
        }

        public void RefreshContent()
        {
            var total = slots != null && slots.Length > 0 ? slots.Length : 3;
            var recovered = 0;

            if (slots != null)
            {
                for (var i = 0; i < slots.Length; i++)
                {
                    var slot = slots[i];
                    if (state != null && slot.memory != null && state.IsRecovered(slot.memory))
                        recovered++;
                    var formatted = FormatSlot(state, slot.memory, slot.fallbackTitle, slot.areaLabel);
                    if (slot.titleLabel != null) slot.titleLabel.text = formatted.title;
                    if (slot.statusLabel != null) slot.statusLabel.text = formatted.status;
                    if (slot.detailLabel != null) slot.detailLabel.text = formatted.detail;
                }
            }

            if (counterLabel != null)
                counterLabel.text = FormatCounter(recovered, total);
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            var dt = Mathf.Max(0f, unscaledDelta);

            if (animatingOpen)
            {
                openElapsed += dt;
                var maxDuration = Mathf.Max(fadeSeconds, cardSeconds);
                ApplyOpenAnimation(maxDuration > 0f ? Mathf.Clamp01(openElapsed / maxDuration) : 1f);
                if (openElapsed >= maxDuration) animatingOpen = false;
            }

            if (animatingPop && counterRect != null)
            {
                popElapsed += dt;
                var progress = popSeconds > 0f ? Mathf.Clamp01(popElapsed / popSeconds) : 1f;
                var scale = UiMotion.PopScale(progress, popPeakScale);
                counterRect.localScale = new Vector3(scale, scale, 1f);
                if (progress >= 1f)
                {
                    counterRect.localScale = Vector3.one;
                    animatingPop = false;
                }
            }
        }

        private void ApplyOpenAnimation(float normalizedTime)
        {
            var fadeT = fadeSeconds > 0f ? Mathf.Clamp01(openElapsed / fadeSeconds) : normalizedTime;
            var cardT = cardSeconds > 0f ? Mathf.Clamp01(openElapsed / cardSeconds) : normalizedTime;
            if (overlayCanvasGroup != null)
                overlayCanvasGroup.alpha = UiMotion.EaseOutCubic(fadeT);
            if (journalCardRect != null && hasRestCardPosition)
            {
                var eased = UiMotion.EaseOutCubic(cardT);
                journalCardRect.anchoredPosition = restCardPosition + new Vector2(0f, Mathf.Lerp(cardSlideOffsetY, 0f, eased));
                var scale = Mathf.Lerp(cardStartScale, 1f, eased);
                journalCardRect.localScale = new Vector3(scale, scale, 1f);
            }
        }
    }
}
