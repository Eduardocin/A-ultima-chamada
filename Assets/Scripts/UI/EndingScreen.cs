using System.Collections;
using UltimaChamada.Audio;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using UnityEngine.Video;

namespace UltimaChamada.UI
{
    public enum EndingStage { Waiting, Closing, Credits, Done }

    // UI07-SEQUENCE: pure timing of the ending, so EditMode can check it without a scene.
    public static class EndingTimeline
    {
        public const float TextFadeSeconds = 1f;

        public static EndingStage StageAt(float elapsed, float closingSeconds, float creditsSeconds)
        {
            if (elapsed < 0f) return EndingStage.Waiting;
            if (elapsed < closingSeconds) return EndingStage.Closing;
            return elapsed < closingSeconds + creditsSeconds ? EndingStage.Credits : EndingStage.Done;
        }

        // The closing text fades in, holds, and fades out before the credits.
        public static float ClosingAlpha(float elapsed, float closingSeconds)
        {
            if (elapsed < 0f || elapsed >= closingSeconds) return 0f;
            var fade = Mathf.Min(TextFadeSeconds, closingSeconds * 0.5f);
            return Mathf.Clamp01(Mathf.Min(elapsed / fade, (closingSeconds - elapsed) / fade));
        }

        // 0 when the credits start below the screen, 1 when they have finished rising.
        public static float CreditsProgress(float elapsed, float closingSeconds, float creditsSeconds)
            => creditsSeconds <= 0f ? 1f : Mathf.Clamp01((elapsed - closingSeconds) / creditsSeconds);
    }

    // UI07 (S5-MA-01): plays the final theme, an optional ending video, the closing text and the rising credits,
    // then shows "Voltar ao início". E, Enter or Esc jump to the end. Runs on unscaled time.
    public sealed class EndingScreen : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip music;
        [SerializeField, Min(0f)] private float musicFadeSeconds = 2f;
        [SerializeField] private VideoInterlude interlude;
        [SerializeField, Tooltip("Opcional (Theo): Assets/Video/VID_ending.webm.")] private VideoClip video;
        [SerializeField] private CanvasGroup closing;
        [SerializeField] private TMPro.TMP_Text closingLabel;
        [SerializeField, TextArea(2, 4)] private string closingText = "O sino tocou na hora certa. Aurora lembrou.";
        [SerializeField] private RectTransform credits;
        [SerializeField] private TMPro.TMP_Text creditsLabel;
        [SerializeField, TextArea(6, 12)] private string creditsText = "";
        [SerializeField] private float creditsStartY = -700f;
        [SerializeField] private float creditsEndY = 80f;
        [SerializeField] private Button backButton;
        [SerializeField] private InputActionReference[] skipActions = new InputActionReference[0];
        [SerializeField, Min(0f)] private float closingSeconds = 6f;
        [SerializeField, Min(0f)] private float creditsSeconds = 14f;

        private InputAction[] subscribed = new InputAction[0];
        private bool[] enabledHere = new bool[0];
        private bool started;

        public float Elapsed { get; private set; } = -1f;
        public EndingStage Stage => started ? EndingTimeline.StageAt(Elapsed, closingSeconds, creditsSeconds) : EndingStage.Waiting;
        public bool IsDone { get; private set; }
        public Button BackButton => backButton;

        public void Configure(AudioManager audioManager, AudioClip music, VideoInterlude interlude, VideoClip video,
            CanvasGroup closing, TMPro.TMP_Text closingLabel, RectTransform credits, TMPro.TMP_Text creditsLabel,
            string creditsText, Button backButton, InputActionReference[] skipActions)
        {
            this.audioManager = audioManager;
            this.music = music;
            this.interlude = interlude;
            this.video = video;
            this.closing = closing;
            this.closingLabel = closingLabel;
            this.credits = credits;
            this.creditsLabel = creditsLabel;
            this.creditsText = creditsText;
            this.backButton = backButton;
            this.skipActions = skipActions ?? new InputActionReference[0];
        }

        private void Awake()
        {
            if (closingLabel != null) closingLabel.text = closingText;
            if (creditsLabel != null && !string.IsNullOrEmpty(creditsText)) creditsLabel.text = creditsText;
            if (backButton != null) backButton.gameObject.SetActive(false);
            Apply();
        }

        private void Start()
        {
            if (audioManager != null && music != null) audioManager.PlayMusic(music, musicFadeSeconds);
            // UI07-AUDIO: the optional video first; without one the sequence starts at once.
            if (interlude != null && video != null) interlude.Play(video, Begin);
            else Begin();
        }

        private void Begin()
        {
            if (started || !isActiveAndEnabled) return;
            started = true;
            Elapsed = 0f;
            SubscribeSkip();
            Apply();
        }

        private void Update()
        {
            if (started && !IsDone) Tick(Time.unscaledDeltaTime);
        }

        public void Tick(float deltaTime)
        {
            if (!started || IsDone) return;
            Elapsed += deltaTime;
            Apply();
            if (Stage == EndingStage.Done) Finish();
        }

        public void Skip()
        {
            if (!started || IsDone) return;
            Elapsed = closingSeconds + creditsSeconds;
            Apply();
            Finish();
        }

        private void Apply()
        {
            if (closing != null) closing.alpha = started ? EndingTimeline.ClosingAlpha(Elapsed, closingSeconds) : 0f;
            if (credits != null)
            {
                var progress = started ? EndingTimeline.CreditsProgress(Elapsed, closingSeconds, creditsSeconds) : 0f;
                var position = credits.anchoredPosition;
                credits.anchoredPosition = new Vector2(position.x, Mathf.Lerp(creditsStartY, creditsEndY, progress));
            }
        }

        private void Finish()
        {
            IsDone = true;
            UnsubscribeSkip();
            if (backButton != null) StartCoroutine(ShowBackButton());
        }

        // A frame later, so the Enter that skipped cannot also press the button it reveals.
        private IEnumerator ShowBackButton()
        {
            yield return null;
            backButton.gameObject.SetActive(true);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(backButton.gameObject);
        }

        private void OnSkip(InputAction.CallbackContext _) => Skip();

        // Shared actions: enable only what is off, and turn off only what this enabled.
        private void SubscribeSkip()
        {
            subscribed = new InputAction[skipActions.Length];
            enabledHere = new bool[skipActions.Length];
            for (var i = 0; i < skipActions.Length; i++)
            {
                var action = skipActions[i] != null ? skipActions[i].action : null;
                if (action == null) continue;
                subscribed[i] = action;
                action.performed += OnSkip;
                enabledHere[i] = !action.enabled;
                if (enabledHere[i]) action.Enable();
            }
        }

        private void UnsubscribeSkip()
        {
            for (var i = 0; i < subscribed.Length; i++)
            {
                if (subscribed[i] == null) continue;
                subscribed[i].performed -= OnSkip;
                if (enabledHere[i]) subscribed[i].Disable();
            }
            subscribed = new InputAction[0];
        }

        private void OnDisable() => UnsubscribeSkip();
    }
}
