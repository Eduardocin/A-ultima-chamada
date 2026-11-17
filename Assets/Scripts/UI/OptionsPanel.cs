using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI08-VOLUME: the title screen's "Opções". Opening shows the volume sliders and locks the main buttons;
    // "Voltar" closes and gives the selection back to "Opções".
    public sealed class OptionsPanel : MonoBehaviour
    {
        [SerializeField] private Button openButton;
        [SerializeField] private GameObject panel;
        [SerializeField] private Selectable firstControl;
        [SerializeField] private Button backButton;
        [SerializeField] private Button[] lockedWhileOpen = new Button[0];

        public bool IsOpen => panel != null && panel.activeSelf;

        public void Configure(Button openButton, GameObject panel, Selectable firstControl, Button backButton,
            Button[] lockedWhileOpen)
        {
            this.openButton = openButton;
            this.panel = panel;
            this.firstControl = firstControl;
            this.backButton = backButton;
            this.lockedWhileOpen = lockedWhileOpen ?? new Button[0];
        }

        private void Awake()
        {
            if (panel != null) panel.SetActive(false);
        }

        private void OnEnable()
        {
            if (openButton != null) openButton.onClick.AddListener(Open);
            if (backButton != null) backButton.onClick.AddListener(Close);
        }

        private void OnDisable()
        {
            if (openButton != null) openButton.onClick.RemoveListener(Open);
            if (backButton != null) backButton.onClick.RemoveListener(Close);
        }

        public void Open()
        {
            if (panel == null || IsOpen) return;
            panel.SetActive(true);
            foreach (var button in lockedWhileOpen) if (button != null) button.interactable = false;
            Select(firstControl);
        }

        public void Close()
        {
            if (!IsOpen) return;
            panel.SetActive(false);
            foreach (var button in lockedWhileOpen) if (button != null) button.interactable = true;
            Select(openButton);
        }

        private static void Select(Selectable selectable)
        {
            if (selectable != null && EventSystem.current != null)
                EventSystem.current.SetSelectedGameObject(selectable.gameObject);
        }
    }
}
