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
        private DialogueController subscribedController;

        private void OnEnable()
        {
            subscribedController = dialogueController;
            if (subscribedController != null)
            {
                subscribedController.OpenChanged += HandleOpenChanged;
                subscribedController.LineChanged += ShowLine;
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
        }
        public void Hide()
        {
            if (contentRoot != null) contentRoot.SetActive(false);
        }
    }
}
