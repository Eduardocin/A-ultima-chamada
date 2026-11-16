using UnityEngine;

namespace UltimaChamada.Player
{
    public sealed class FoundationInputRouter : MonoBehaviour
    {
        [SerializeField] private PlayerInputReader inputReader;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private UltimaChamada.Interaction.PlayerInteraction interaction;
        [SerializeField] private UltimaChamada.Dialogue.DialogueController dialogueController;
        private PlayerInputReader subscribedReader;
        private UltimaChamada.Dialogue.DialogueController subscribedController;
        private bool dialogueLockApplied;

        private void OnEnable()
        {
            subscribedReader = inputReader;
            if (subscribedReader != null)
            {
                subscribedReader.InteractPressed += HandleInteractPressed;
                subscribedReader.CancelPressed += HandleCancelPressed;
            }
            subscribedController = dialogueController;
            if (subscribedController != null) subscribedController.OpenChanged += HandleDialogueOpenChanged;
            HandleDialogueOpenChanged(subscribedController != null && subscribedController.IsOpen);
        }

        private void Update()
        {
            var input = inputReader != null ? inputReader.Move : Vector2.zero;
            if (movement != null) movement.SetMoveInput(input);
            UpdateFacing(input);
        }

        private void UpdateFacing(Vector2 input)
        {
            if (subscribedController != null && subscribedController.IsOpen) return;
            if (movement != null && !movement.ControlEnabled) return;
            if (interaction != null) interaction.SetFacingInput(input);
        }

        private void OnDisable()
        {
            // Close while subscribed, so UI and both control gates can release together.
            if (subscribedController != null && subscribedController.IsOpen) subscribedController.Close();
            HandleDialogueOpenChanged(false);
            if (subscribedController != null) subscribedController.OpenChanged -= HandleDialogueOpenChanged;
            subscribedController = null;
            if (subscribedReader != null)
            {
                subscribedReader.InteractPressed -= HandleInteractPressed;
                subscribedReader.CancelPressed -= HandleCancelPressed;
            }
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
            if (!isActiveAndEnabled) return;
            if (subscribedController != null && subscribedController.IsOpen)
            {
                subscribedController.Advance();
                return;
            }
            UpdateFacing(inputReader != null ? inputReader.Move : Vector2.zero);
            if (interaction != null) interaction.TryInteract();
        }

        public void HandleCancelPressed()
        {
            if (isActiveAndEnabled && subscribedController != null && subscribedController.IsOpen)
                subscribedController.Close();
        }

        private void HandleDialogueOpenChanged(bool open)
        {
            if (open)
            {
                dialogueLockApplied = true;
                if (movement != null) movement.SetControlEnabled(false);
                if (interaction != null) interaction.SetInteractionEnabled(false);
            }
            else if (dialogueLockApplied)
            {
                dialogueLockApplied = false;
                if (movement != null)
                {
                    movement.SetControlEnabled(true);
                    movement.SetMoveInput(inputReader != null ? inputReader.Move : Vector2.zero);
                }
                if (interaction != null) interaction.SetInteractionEnabled(true);
            }
        }
    }
}
