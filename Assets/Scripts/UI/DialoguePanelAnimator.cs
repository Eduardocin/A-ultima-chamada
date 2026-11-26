using UltimaChamada.Dialogue;
using UnityEngine;

namespace UltimaChamada.UI
{
    // UI04-DIALOGUE: companion animator for DialogueView (open slide+fade, conditional bobbing arrow, optional portrait).
    public sealed class DialoguePanelAnimator : MonoBehaviour
    {
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private DialogueView dialogueView;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform animatedRoot;
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private RectTransform continueRect;
        [SerializeField] private UnityEngine.UI.Image portraitImage;
        [SerializeField] private GameObject portraitContainer;
        [SerializeField, Min(0f)] private float entranceSeconds = 0.18f;
        [SerializeField] private float slideOffsetY = -18f;
        [SerializeField, Min(0f)] private float bobAmplitude = 3f;
        [SerializeField, Min(0.1f)] private float bobCyclesPerSecond = 1.1f;

        private DialogueController subscribedController;
        private Vector2 restPanelPosition;
        private bool hasRestPanelPosition;
        private Vector2 restArrowPosition;
        private bool hasRestArrowPosition;
        private bool isOpen;
        private float entranceElapsed;
        private float bobTime;

        public void Configure(
            DialogueController dialogueController,
            DialogueView dialogueView,
            CanvasGroup canvasGroup,
            RectTransform animatedRoot,
            GameObject continueIndicator,
            RectTransform continueRect,
            UnityEngine.UI.Image portraitImage,
            GameObject portraitContainer)
        {
            this.dialogueController = dialogueController;
            this.dialogueView = dialogueView;
            this.canvasGroup = canvasGroup;
            this.animatedRoot = animatedRoot;
            this.continueIndicator = continueIndicator;
            this.continueRect = continueRect;
            this.portraitImage = portraitImage;
            this.portraitContainer = portraitContainer;
            CaptureRestPositions();
            SyncPortraitVisibility();
            if (isActiveAndEnabled) Resubscribe();
        }

        private void Awake() => CaptureRestPositions();

        private void CaptureRestPositions()
        {
            if (animatedRoot != null)
            {
                restPanelPosition = animatedRoot.anchoredPosition;
                hasRestPanelPosition = true;
            }
            if (continueRect != null)
            {
                restArrowPosition = continueRect.anchoredPosition;
                hasRestArrowPosition = true;
            }
        }

        private void OnEnable()
        {
            if (!hasRestPanelPosition || !hasRestArrowPosition) CaptureRestPositions();
            SyncPortraitVisibility();
            Resubscribe();
        }

        private void OnDisable()
        {
            if (subscribedController != null) subscribedController.OpenChanged -= HandleOpenChanged;
            subscribedController = null;
            isOpen = false;
            if (continueIndicator != null) continueIndicator.SetActive(false);
            if (continueRect != null && hasRestArrowPosition) continueRect.anchoredPosition = restArrowPosition;
            if (animatedRoot != null && hasRestPanelPosition) animatedRoot.anchoredPosition = restPanelPosition;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }

        private void Resubscribe()
        {
            if (subscribedController != null) subscribedController.OpenChanged -= HandleOpenChanged;
            subscribedController = dialogueController;
            if (subscribedController != null)
            {
                subscribedController.OpenChanged += HandleOpenChanged;
                HandleOpenChanged(subscribedController.IsOpen);
            }
            else
            {
                HandleOpenChanged(false);
            }
        }

        private void HandleOpenChanged(bool open)
        {
            if (open && !isOpen)
            {
                isOpen = true;
                entranceElapsed = 0f;
                bobTime = 0f;
                ApplyEntrance(entranceSeconds <= 0f ? 1f : 0f);
                UpdateContinueArrow(0f);
            }
            else if (!open)
            {
                isOpen = false;
                if (continueIndicator != null) continueIndicator.SetActive(false);
                if (animatedRoot != null && hasRestPanelPosition) animatedRoot.anchoredPosition = restPanelPosition;
                if (canvasGroup != null) canvasGroup.alpha = 1f;
            }
        }

        public void SetPortrait(Sprite sprite)
        {
            if (portraitImage != null) portraitImage.sprite = sprite;
            SyncPortraitVisibility();
        }

        private void SyncPortraitVisibility()
        {
            if (portraitContainer != null)
                portraitContainer.SetActive(portraitImage != null && portraitImage.sprite != null);
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            if (!isOpen) return;
            var dt = Mathf.Max(0f, unscaledDelta);
            if (entranceSeconds > 0f && entranceElapsed < entranceSeconds)
            {
                entranceElapsed += dt;
                ApplyEntrance(Mathf.Clamp01(entranceElapsed / entranceSeconds));
            }
            UpdateContinueArrow(dt);
        }

        private void UpdateContinueArrow(float dt)
        {
            var showArrow = isOpen && (dialogueView == null || !dialogueView.IsRevealing);
            if (continueIndicator != null && continueIndicator.activeSelf != showArrow)
                continueIndicator.SetActive(showArrow);
            if (!showArrow)
            {
                bobTime = 0f;
                if (continueRect != null && hasRestArrowPosition) continueRect.anchoredPosition = restArrowPosition;
                return;
            }

            bobTime += dt;
            if (continueRect != null && hasRestArrowPosition)
                continueRect.anchoredPosition = restArrowPosition + new Vector2(0f, UiMotion.BobOffset(bobTime, bobAmplitude, bobCyclesPerSecond));
        }

        private void ApplyEntrance(float progress)
        {
            var eased = UiMotion.EaseOutCubic(progress);
            if (canvasGroup != null) canvasGroup.alpha = eased;
            if (animatedRoot != null && hasRestPanelPosition)
                animatedRoot.anchoredPosition = restPanelPosition + new Vector2(0f, Mathf.Lerp(slideOffsetY, 0f, eased));
        }
    }
}
