using UnityEngine;

namespace UltimaChamada.Player
{
    public sealed class FoundationInputRouter : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private UltimaChamada.Interaction.PlayerInteraction interaction;
        private PlayerInputReader subscribedReader;

        private void OnEnable()
        {
            subscribedReader = inputReader;
            if (subscribedReader != null) subscribedReader.InteractPressed += HandleInteractPressed;
        }

        private void Update()
        {
            if (movement != null) movement.SetMoveInput(inputReader != null ? inputReader.Move : Vector2.zero);
        }

        private void OnDisable()
        {
            if (subscribedReader != null) subscribedReader.InteractPressed -= HandleInteractPressed;
            subscribedReader = null;
            if (movement == null) return;
            movement.SetMoveInput(Vector2.zero);
            // Stop immediately, including when the router is disabled between physics ticks.
            var wasEnabled = movement.ControlEnabled;
            movement.SetControlEnabled(false);
            movement.SetControlEnabled(wasEnabled);
        }

        public void HandleInteractPressed()
        {
            if (isActiveAndEnabled && interaction != null) interaction.TryInteract();
        }

        // Dialogue cancellation is connected in task 4.
        public void HandleCancelPressed() { }
    }
}
