using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.Video;
using UltimaChamada.Interaction;

namespace UltimaChamada.UI
{
    // UI04-TITLE: Jogar plays the intro video and then fades into the first scene; Sair quits.
    public sealed class TitleMenu : MonoBehaviour
    {
        [SerializeField] private Button playButton;
        [SerializeField] private Button quitButton;
        [SerializeField] private VideoInterlude interlude;
        [SerializeField] private VideoClip introVideo;
        [SerializeField] private SceneFader fader;
        [SerializeField] private string firstScene = "";

        public bool HasStarted { get; private set; }

        public void Configure(Button playButton, Button quitButton, VideoInterlude interlude, VideoClip introVideo,
            SceneFader fader, string firstScene)
        {
            this.playButton = playButton;
            this.quitButton = quitButton;
            this.interlude = interlude;
            this.introVideo = introVideo;
            this.fader = fader;
            this.firstScene = firstScene;
        }

        private void OnEnable()
        {
            if (playButton != null) playButton.onClick.AddListener(Play);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
        }

        private void OnDisable()
        {
            if (playButton != null) playButton.onClick.RemoveListener(Play);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
        }

        private void Start()
        {
            if (playButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(playButton.gameObject);
        }

        public void Play()
        {
            if (HasStarted) return;
            SceneTravelSession.Reset();
            HasStarted = true;
            if (playButton != null) playButton.interactable = false;
            if (quitButton != null) quitButton.interactable = false;
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (interlude != null) interlude.Play(introVideo, EnterGame);
            else EnterGame();
        }

        private void EnterGame()
        {
            if (fader != null) fader.FadeTo(firstScene);
        }

        public void Quit()
        {
            if (HasStarted) return;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
