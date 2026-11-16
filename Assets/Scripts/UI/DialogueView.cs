using UltimaChamada.Dialogue;
using UnityEngine;

namespace UltimaChamada.UI
{
    public sealed class DialogueView : MonoBehaviour
    {
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private TMPro.TMP_Text speakerLabel;
        [SerializeField] private TMPro.TMP_Text lineLabel;
        [SerializeField, Min(0f), Tooltip("Caracteres revelados por segundo (tempo não escalado). 0 mostra a fala inteira de uma vez.")]
        private float charactersPerSecond = 40f;
        private DialogueController subscribedController;
        private float revealElapsed;
        private int revealTotal;

        public bool IsRevealing { get; private set; }

        private void OnEnable()
        {
            subscribedController = dialogueController;
            if (subscribedController != null)
            {
                subscribedController.OpenChanged += HandleOpenChanged;
                subscribedController.LineChanged += ShowLine;
                subscribedController.TryCompletePresentation = TryCompleteReveal;
            }
            Synchronize();
        }

        private void HandleOpenChanged(bool open) => Synchronize();

        private void Synchronize()
        {
            if (subscribedController != null && subscribedController.IsOpen)
                ShowLine(subscribedController.CurrentSpeaker, subscribedController.CurrentLine);
            else Hide();
        }

        private void OnDisable()
        {
            if (subscribedController != null)
            {
                subscribedController.OpenChanged -= HandleOpenChanged;
                subscribedController.LineChanged -= ShowLine;
                if (subscribedController.TryCompletePresentation == TryCompleteReveal)
                    subscribedController.TryCompletePresentation = null;
            }
            subscribedController = null;
            Hide();
        }

        public void ShowLine(string speaker, string text)
        {
            if (!isActiveAndEnabled || contentRoot == null || speakerLabel == null || lineLabel == null)
            {
                Hide();
                return;
            }
            speakerLabel.text = speaker;
            lineLabel.text = text;
            contentRoot.SetActive(true);
            lineLabel.ForceMeshUpdate();
            revealTotal = lineLabel.textInfo.characterCount;
            revealElapsed = 0f;
            IsRevealing = DialogueReveal.VisibleCharacters(revealTotal, 0f, charactersPerSecond) < revealTotal;
            lineLabel.maxVisibleCharacters = IsRevealing ? 0 : 99999;
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            if (!IsRevealing || lineLabel == null) return;
            revealElapsed += unscaledDelta;
            var visible = DialogueReveal.VisibleCharacters(revealTotal, revealElapsed, charactersPerSecond);
            if (visible >= revealTotal) CompleteReveal();
            else lineLabel.maxVisibleCharacters = visible;
        }

        public void CompleteReveal()
        {
            IsRevealing = false;
            if (lineLabel != null) lineLabel.maxVisibleCharacters = 99999;
        }

        private bool TryCompleteReveal()
        {
            if (!isActiveAndEnabled || !IsRevealing) return false;
            CompleteReveal();
            return true;
        }
        public void Hide()
        {
            IsRevealing = false;
            if (contentRoot != null) contentRoot.SetActive(false);
        }
    }
}
