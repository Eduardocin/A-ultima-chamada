using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI04-EXIT: a button that leaves for another scene through the fader. Selected on start for the keyboard.
    public sealed class SceneButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private SceneFader fader;
        [SerializeField] private string targetScene = "";

        public void Configure(Button button, SceneFader fader, string targetScene)
        {
            this.button = button;
            this.fader = fader;
            this.targetScene = targetScene;
        }

        private void OnEnable() { if (button != null) button.onClick.AddListener(Go); }
        private void OnDisable() { if (button != null) button.onClick.RemoveListener(Go); }

        private void Start()
        {
            if (button != null && EventSystem.current != null) EventSystem.current.SetSelectedGameObject(button.gameObject);
        }

        public void Go()
        {
            if (fader != null) fader.FadeTo(targetScene);
        }
    }
}
