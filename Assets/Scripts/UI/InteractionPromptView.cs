using System;
using UnityEngine;

namespace UltimaChamada.UI
{
    public sealed class InteractionPromptView : MonoBehaviour
    {
        [SerializeField] private GameObject contentRoot;
        [SerializeField] private TMPro.TMP_Text label;

        public bool StripKeyPrefix { get; set; }
        public event Action<string> Shown;
        public event Action Hidden;

        private void Awake() => Hide();

        public void Show(string text)
        {
            if (!isActiveAndEnabled || contentRoot == null || label == null)
            {
                Hide();
                return;
            }
            label.text = StripKeyPrefix ? text : $"E — {text}";
            contentRoot.SetActive(true);
            Shown?.Invoke(text);
        }

        public void Hide()
        {
            if (contentRoot != null) contentRoot.SetActive(false);
            Hidden?.Invoke();
        }

        private void OnDisable() => Hide();
    }
}
