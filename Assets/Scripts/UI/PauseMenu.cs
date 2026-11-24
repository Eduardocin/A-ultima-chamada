using UltimaChamada.Audio;
using UltimaChamada.Dialogue;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI03-PAUSE (S3-MA-03): Esc toggles the pause when no dialogue is open. The Cancel callback runs before
    // the reader flushes Esc to the router, so with a dialogue open this sees it open and leaves Esc to close it.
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

        private InputAction subscribedAction;
        private bool[] wasEnabled = new bool[0];
        private float savedTimeScale = 1f;

        public bool IsPaused { get; private set; }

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
            subscribedAction.Enable();
        }

        // Never disable the action: the same InputAction instance feeds the PlayerInputReader.
        private void OnDisable()
        {
            InputSystem.onAfterUpdate -= ResumeAfterFlush;
            Resume();
            if (continueButton != null) continueButton.onClick.RemoveListener(Resume);
            if (quitButton != null) quitButton.onClick.RemoveListener(Quit);
            if (subscribedAction != null) subscribedAction.performed -= OnCancel;
            subscribedAction = null;
        }

        private void OnCancel(InputAction.CallbackContext _)
        {
            if (IsPaused)
            {
                // Resume after the reader flushes, so an E queued in the same update is dropped
                // by the still-disabled router instead of interacting as the game resumes.
                InputSystem.onAfterUpdate -= ResumeAfterFlush;
                InputSystem.onAfterUpdate += ResumeAfterFlush;
            }
            else if ((dialogueController == null || !dialogueController.IsOpen)
                && (memoryJournal == null || !memoryJournal.IsOpen))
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
            IsPaused = true;
            savedTimeScale = Time.timeScale;
            Time.timeScale = 0f;
            wasEnabled = new bool[disabledWhilePaused.Length];
            for (var i = 0; i < disabledWhilePaused.Length; i++)
            {
                if (disabledWhilePaused[i] == null) continue;
                wasEnabled[i] = disabledWhilePaused[i].enabled;
                disabledWhilePaused[i].enabled = false;
            }
            AudioListener.pause = true;
            if (audioManager != null) audioManager.MusicDuck = pausedMusicDuck;
            if (panel != null) panel.SetActive(true);
            if (continueButton != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(continueButton.gameObject);
        }

        public void Resume()
        {
            if (!IsPaused) return;
            IsPaused = false;
            if (panel != null) panel.SetActive(false);
            if (EventSystem.current != null) EventSystem.current.SetSelectedGameObject(null);
            if (audioManager != null) audioManager.MusicDuck = 1f;
            AudioListener.pause = false;
            for (var i = 0; i < disabledWhilePaused.Length && i < wasEnabled.Length; i++)
                if (disabledWhilePaused[i] != null) disabledWhilePaused[i].enabled = wasEnabled[i];
            Time.timeScale = savedTimeScale;
        }

        public void Quit()
        {
            Resume();
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
