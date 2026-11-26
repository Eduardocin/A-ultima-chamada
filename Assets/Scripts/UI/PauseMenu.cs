using UltimaChamada.Audio;
using UltimaChamada.Dialogue;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI03-PAUSE (S3-MA-03): Esc toggles the pause when no dialogue or memory journal is open.
    // UI04: a playing video keeps Esc for skipping, and Sair returns to the title screen when there is one.
    public sealed class PauseMenu : MonoBehaviour
    {
        [SerializeField] private InputActionReference cancelAction;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField, Tooltip("Opcional: impede pausar no mesmo Esc que fecha o Quadro de Memórias.")]
        private MemoryJournalView memoryJournal;
        [SerializeField, Tooltip("Desabilitados durante a pausa (router e interação do jogador).")]
        private Behaviour[] disabledWhilePaused = new Behaviour[0];
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private GameObject panel;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button quitButton;
        [SerializeField, Range(0f, 1f)] private float pausedMusicDuck = 0.5f;
        [SerializeField] private VideoInterlude interlude;
        [SerializeField] private SceneFader fader;
        [SerializeField] private string titleScene = "";

        private InputAction subscribedAction;
        private bool enabledHere;
        private GameFreeze freeze;

        public bool IsPaused => freeze != null && freeze.IsFrozen;

        public void Configure(InputActionReference cancelAction, DialogueController dialogueController,
            Behaviour[] disabledWhilePaused, AudioManager audioManager, GameObject panel, Button continueButton, Button quitButton)
        {
            this.cancelAction = cancelAction;
            this.dialogueController = dialogueController;
            this.disabledWhilePaused = disabledWhilePaused ?? new Behaviour[0];
            this.audioManager = audioManager;
            this.panel = panel;
            this.continueButton = continueButton;
            this.quitButton = quitButton;
            freeze = null;
        }

        public void ConfigureFlow(VideoInterlude interlude, SceneFader fader, string titleScene)
        {
            this.interlude = interlude;
            this.fader = fader;
            this.titleScene = titleScene ?? "";
        }

        public void SetMemoryJournal(MemoryJournalView journal) => memoryJournal = journal;

        private void OnEnable()
        {
            if (panel != null) panel.SetActive(false);
            if (continueButton != null) continueButton.onClick.AddListener(Resume);
            if (quitButton != null) quitButton.onClick.AddListener(Quit);
            subscribedAction = cancelAction != null ? cancelAction.action : null;
            if (subscribedAction == null) return;
            subscribedAction.performed += OnCancel;
            enabledHere = !subscribedAction.enabled;
            if (enabledHere) subscribedAction.Enable();
        }

        // The same InputAction instance feeds the PlayerInputReader: turn it off only if this turned it on.
        private void OnDisable()
        {
            InputSystem.onAfterUpdate -= ResumeAfterFlush;
            Resume();
            if (continueButton != null) continueButton.onClick.RemoveListener(Resume);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
            if (subscribedAction != null)
            {
                subscribedAction.performed -= OnCancel;
                if (enabledHere) subscribedAction.Disable();
            }
            subscribedAction = null;
            enabledHere = false;
        }

        private void OnCancel(InputAction.CallbackContext _)
        {
            if (IsPaused)
            {
                InputSystem.onAfterUpdate -= ResumeAfterFlush;
                InputSystem.onAfterUpdate += ResumeAfterFlush;
            }
            else if ((dialogueController == null || !dialogueController.IsOpen)
                && (memoryJournal == null || !memoryJournal.IsOpen)
                && (interlude == null || !interlude.IsPlaying)
                && (fader == null || !fader.IsLeaving))
            {
                Pause();
            }
        }

        private void ResumeAfterFlush()
        {
            InputSystem.onAfterUpdate -= ResumeAfterFlush;
            Resume();
        }

        public void Pause()
        {
            if (IsPaused || !isActiveAndEnabled) return;
            freeze ??= new GameFreeze(disabledWhilePaused);
            freeze.Freeze();
            AudioListener.pause = true;
            if (audioManager != null) audioManager.MusicDuck = pausedMusicDuck;
            if (panel != null) panel.SetActive(true);
            if (continueButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }

        public void Resume()
        {
            if (!IsPaused) return;
            if (panel != null) panel.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (audioManager != null) audioManager.MusicDuck = 1f;
            AudioListener.pause = false;
            freeze.Release();
        }

        public void Quit()
        {
            Resume();
            if (fader != null && !string.IsNullOrEmpty(titleScene))
            {
                fader.FadeTo(titleScene);
                return;
            }
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
