using UnityEngine;

namespace UltimaChamada.UI
{
    // UI04-PROMPT: companion animator for InteractionPromptView (fade+slide entrance, keycap badge pulse & confirm).
    public sealed class InteractionPromptAnimator : MonoBehaviour
    {
        [SerializeField] private InteractionPromptView promptView;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform animatedRoot;
        [SerializeField] private GameObject keyBadgeRoot;
        [SerializeField] private RectTransform keyBadgeRect;
        [SerializeField, Min(0f)] private float entranceSeconds = 0.14f;
        [SerializeField] private float slideOffsetY = -8f;
        [SerializeField, Range(0.5f, 1f)] private float startScale = 0.95f;
        [SerializeField, Min(0.1f)] private float idlePulsePeriod = 2.1f;
        [SerializeField, Min(0f)] private float confirmSeconds = 0.1f;
        [SerializeField, Range(0.5f, 1f)] private float confirmScale = 0.85f;

        private InteractionPromptView subscribedView;
        private Vector2 restPosition;
        private bool hasRestPosition;
        private bool isVisible;
        private float entranceElapsed;
        private float idleTime;
        private float confirmElapsed;
        private bool animatingConfirm;

        public void Configure(
            InteractionPromptView promptView,
            CanvasGroup canvasGroup,
            RectTransform animatedRoot,
            GameObject keyBadgeRoot,
            RectTransform keyBadgeRect)
        {
            this.promptView = promptView;
            this.canvasGroup = canvasGroup;
            this.animatedRoot = animatedRoot;
            this.keyBadgeRoot = keyBadgeRoot;
            this.keyBadgeRect = keyBadgeRect;
            CaptureRestPosition();
            if (isActiveAndEnabled) Resubscribe();
        }

        private void Awake() => CaptureRestPosition();

        private void CaptureRestPosition()
        {
            if (animatedRoot != null)
            {
                restPosition = animatedRoot.anchoredPosition;
                hasRestPosition = true;
            }
        }

        private void OnEnable()
        {
            if (!hasRestPosition) CaptureRestPosition();
            Resubscribe();
        }

        private void OnDisable()
        {
            if (subscribedView != null)
            {
                subscribedView.Shown -= HandleShown;
                subscribedView.Hidden -= HandleHidden;
                subscribedView.StripKeyPrefix = false;
            }
            subscribedView = null;
            isVisible = false;
            animatingConfirm = false;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
            if (animatedRoot != null && hasRestPosition)
            {
                animatedRoot.anchoredPosition = restPosition;
                animatedRoot.localScale = Vector3.one;
            }
            if (keyBadgeRect != null) keyBadgeRect.localScale = Vector3.one;
            if (keyBadgeRoot != null) keyBadgeRoot.SetActive(false);
        }

        private void Resubscribe()
        {
            if (subscribedView != null)
            {
                subscribedView.Shown -= HandleShown;
                subscribedView.Hidden -= HandleHidden;
                subscribedView.StripKeyPrefix = false;
            }
            subscribedView = promptView;
            if (subscribedView != null)
            {
                subscribedView.StripKeyPrefix = keyBadgeRoot != null;
                subscribedView.Shown += HandleShown;
                subscribedView.Hidden += HandleHidden;
            }
            if (keyBadgeRoot != null) keyBadgeRoot.SetActive(true);
        }

        private void HandleShown(string _)
        {
            if (isVisible) return;
            isVisible = true;
            entranceElapsed = 0f;
            idleTime = 0f;
            ApplyEntrance(entranceSeconds <= 0f ? 1f : 0f);
        }

        private void HandleHidden()
        {
            isVisible = false;
            animatingConfirm = false;
            if (animatedRoot != null && hasRestPosition)
            {
                animatedRoot.anchoredPosition = restPosition;
                animatedRoot.localScale = Vector3.one;
            }
            if (keyBadgeRect != null) keyBadgeRect.localScale = Vector3.one;
        }

        public void PulseConfirm()
        {
            if (keyBadgeRect == null) return;
            animatingConfirm = true;
            confirmElapsed = 0f;
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            var dt = Mathf.Max(0f, unscaledDelta);
            if (isVisible)
            {
                if (entranceSeconds > 0f && entranceElapsed < entranceSeconds)
                {
                    entranceElapsed += dt;
                    ApplyEntrance(Mathf.Clamp01(entranceElapsed / entranceSeconds));
                }

                idleTime += dt;
                if (keyBadgeRect != null && !animatingConfirm)
                {
                    var pulse = 1f + 0.04f * UiMotion.Pulse01(idleTime, idlePulsePeriod);
                    keyBadgeRect.localScale = new Vector3(pulse, pulse, 1f);
                }
            }

            if (animatingConfirm && keyBadgeRect != null)
            {
                confirmElapsed += dt;
                var progress = confirmSeconds > 0f ? Mathf.Clamp01(confirmElapsed / confirmSeconds) : 1f;
                var scale = UiMotion.PopScale(progress, confirmScale);
                keyBadgeRect.localScale = new Vector3(scale, scale, 1f);
                if (progress >= 1f)
                {
                    keyBadgeRect.localScale = Vector3.one;
                    animatingConfirm = false;
                }
            }
        }

        private void ApplyEntrance(float progress)
        {
            var eased = UiMotion.EaseOutCubic(progress);
            if (canvasGroup != null) canvasGroup.alpha = eased;
            if (animatedRoot != null && hasRestPosition)
            {
                animatedRoot.anchoredPosition = restPosition + new Vector2(0f, Mathf.Lerp(slideOffsetY, 0f, eased));
                var s = Mathf.Lerp(startScale, 1f, eased);
                animatedRoot.localScale = new Vector3(s, s, 1f);
            }
        }
    }
}
