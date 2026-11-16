using System.Collections;
using UltimaChamada.Audio;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UltimaChamada.UI
{
    // UI04-FADE (S4-MA-03): one per scene. The scene opens black and clears; FadeTo darkens, silences the
    // music, disables the given input behaviours and loads the next scene. Runs on unscaled time.
    public sealed class SceneFader : MonoBehaviour
    {
        [SerializeField] private CanvasGroup curtain;
        [SerializeField, Min(0f)] private float fadeSeconds = 0.6f;
        [SerializeField, Tooltip("Desabilitados durante a saída (router e interação do jogador).")]
        private Behaviour[] disabledWhileLeaving = new Behaviour[0];
        [SerializeField] private AudioManager audioManager;

        private Coroutine running;

        public bool IsLeaving { get; private set; }
        public string PendingScene { get; private set; } = "";
        public float CurtainAlpha => curtain != null ? curtain.alpha : 0f;

        public void Configure(CanvasGroup curtain, float fadeSeconds, Behaviour[] disabledWhileLeaving, AudioManager audioManager)
        {
            this.curtain = curtain;
            this.fadeSeconds = fadeSeconds;
            this.disabledWhileLeaving = disabledWhileLeaving ?? new Behaviour[0];
            this.audioManager = audioManager;
        }

        private void Start()
        {
            if (curtain == null) return;
            curtain.alpha = 1f;
            curtain.blocksRaycasts = false;
            running = StartCoroutine(Fade(1f, 0f));
        }

        public void FadeTo(string sceneName)
        {
            if (IsLeaving || string.IsNullOrEmpty(sceneName)) return;
            // A scene missing from the build would leave a black screen with no input.
            if (!Application.CanStreamedLevelBeLoaded(sceneName))
            {
                Debug.LogError("SceneFader: scene not in the build: " + sceneName);
                return;
            }
            IsLeaving = true;
            PendingScene = sceneName;
            foreach (var behaviour in disabledWhileLeaving) if (behaviour != null) behaviour.enabled = false;
            if (running != null) StopCoroutine(running);
            running = StartCoroutine(Leave(sceneName));
        }

        private IEnumerator Leave(string sceneName)
        {
            if (curtain != null) curtain.blocksRaycasts = true;
            yield return Fade(CurtainAlpha, 1f);
            Time.timeScale = 1f; // a scene left from the pause must not start frozen
            SceneManager.LoadScene(sceneName);
        }

        private IEnumerator Fade(float from, float to)
        {
            for (var elapsed = 0f; ; elapsed += Time.unscaledDeltaTime)
            {
                var progress = AudioManager.FadeProgress(elapsed, fadeSeconds);
                var alpha = Mathf.Lerp(from, to, progress);
                if (curtain != null) curtain.alpha = alpha;
                if (IsLeaving && audioManager != null) audioManager.MusicDuck = 1f - alpha;
                if (progress >= 1f) yield break;
                yield return null;
            }
        }
    }
}
