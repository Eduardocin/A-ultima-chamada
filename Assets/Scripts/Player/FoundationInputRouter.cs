using UnityEngine;

namespace UltimaChamada.Player
{
    public sealed class FoundationInputRouter : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private PlayerMovement movement;

        private void Update()
        {
            if (movement != null) movement.SetMoveInput(inputReader != null ? inputReader.Move : Vector2.zero);
        }

        private void OnDisable()
        {
            if (movement == null) return;
            movement.SetMoveInput(Vector2.zero);
            // Stop immediately, including when the router is disabled between physics ticks.
            var wasEnabled = movement.ControlEnabled;
            movement.SetControlEnabled(false);
            movement.SetControlEnabled(wasEnabled);
        }

        // World interaction and dialogue destinations are added in tasks 3 and 4.
        public void HandleInteractPressed() { }
        public void HandleCancelPressed() { }
    }
}
