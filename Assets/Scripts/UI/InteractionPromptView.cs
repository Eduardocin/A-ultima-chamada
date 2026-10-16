using UnityEngine;

namespace UltimaChamada.UI
{
    public sealed class InteractionPromptView : MonoBehaviour
    {
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private TMPro.TMP_Text label;

        private void Awake() => Hide();

        public void Show(string text)
        {
            if (!isActiveAndEnabled || contentRoot == null || label == null)
            {
                Hide();
                return;
            }
            label.text = $"E — {text}";
            contentRoot.SetActive(true);
        }

        public void Hide()
        {
            if (contentRoot != null) contentRoot.SetActive(false);
        }

        private void OnDisable() => Hide();
    }
}
