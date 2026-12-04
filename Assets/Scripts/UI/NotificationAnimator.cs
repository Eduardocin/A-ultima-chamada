using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI04-TOAST: companion animator for NotificationView (slide-down fade-in, fade-out, golden highlight on recovery).
    public sealed class NotificationAnimator : MonoBehaviour
    {
        [SerializeField] private NotificationView notificationView;
        [SerializeField] private CanvasGroup canvasGroup;
        [SerializeField] private RectTransform animatedRoot;
        [SerializeField] private Graphic borderGraphic;
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField, Min(0f)] private float fadeInSeconds = 0.2f;
        [SerializeField, Min(0f)] private float fadeOutSeconds = 0.25f;
        [SerializeField] private float slideOffsetY = 14f;

        private NotificationView subscribedView;
        private Vector2 restPosition;
        private bool hasRestPosition;
        private bool showing;
        private float elapsed;

        public void Configure(
            NotificationView notificationView,
            CanvasGroup canvasGroup,
            RectTransform animatedRoot,
            Graphic borderGraphic,
            TMPro.TMP_Text label)
        {
            this.notificationView = notificationView;
            this.canvasGroup = canvasGroup;
            this.animatedRoot = animatedRoot;
            this.borderGraphic = borderGraphic;
            this.label = label;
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
            if (subscribedView != null) subscribedView.MessageChanged -= HandleMessageChanged;
            subscribedView = null;
            showing = false;
            if (animatedRoot != null && hasRestPosition) animatedRoot.anchoredPosition = restPosition;
            if (canvasGroup != null) canvasGroup.alpha = 1f;
        }

        private void Resubscribe()
        {
            if (subscribedView != null) subscribedView.MessageChanged -= HandleMessageChanged;
            subscribedView = notificationView;
            if (subscribedView != null)
            {
                subscribedView.MessageChanged += HandleMessageChanged;
                HandleMessageChanged(subscribedView.CurrentKind, subscribedView.CurrentMessage);
            }
        }

        private void HandleMessageChanged(NotificationKind kind, string message)
        {
            if (kind == NotificationKind.None || string.IsNullOrEmpty(message))
            {
                showing = false;
                if (animatedRoot != null && hasRestPosition) animatedRoot.anchoredPosition = restPosition;
                if (canvasGroup != null) canvasGroup.alpha = 1f;
                return;
            }

            showing = true;
            elapsed = 0f;
            var isRecovery = kind == NotificationKind.MemoryRecovered;
            if (borderGraphic != null)
                borderGraphic.color = isRecovery ? UiThemePalette.AfterHighlightBorder : UiThemePalette.BeforeHighlightBorder;
            if (label != null)
                label.color = isRecovery ? UiThemePalette.AfterAccent : UiThemePalette.TextPrimary;
            ApplyFrame(fadeInSeconds <= 0f ? 1f : 0f, fadeIn: true);
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            if (!showing) return;
            elapsed += Mathf.Max(0f, unscaledDelta);

            var duration = notificationView != null ? notificationView.SecondsPerMessage : 3f;
            if (fadeInSeconds > 0f && elapsed < fadeInSeconds)
            {
                ApplyFrame(Mathf.Clamp01(elapsed / fadeInSeconds), fadeIn: true);
                return;
            }

            if (fadeOutSeconds > 0f && duration > fadeOutSeconds && elapsed > duration - fadeOutSeconds)
            {
                var remaining = Mathf.Clamp01((duration - elapsed) / fadeOutSeconds);
                if (canvasGroup != null) canvasGroup.alpha = remaining;
                if (animatedRoot != null && hasRestPosition) animatedRoot.anchoredPosition = restPosition;
                return;
            }

            ApplyFrame(1f, fadeIn: true);
        }

        private void ApplyFrame(float progress, bool fadeIn)
        {
            var eased = UiMotion.EaseOutCubic(progress);
            if (canvasGroup != null) canvasGroup.alpha = fadeIn ? eased : 1f - eased;
            if (animatedRoot != null && hasRestPosition)
                animatedRoot.anchoredPosition = restPosition + new Vector2(0f, Mathf.Lerp(slideOffsetY, 0f, eased));
        }
    }
}
