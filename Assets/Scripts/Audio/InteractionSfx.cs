using UltimaChamada.Interaction;
using UnityEngine;
using UnityEngine.InputSystem;

namespace UltimaChamada.Audio
{
    // UI03-SFX: click when E will interact. The action callback runs before the reader flushes E to the
    // router and reads the target from the last Update; the router refreshes it once more, so turning away
    // in the very same frame may disagree (accepted for a placeholder). While a dialogue is open,
    // PlayerInteraction has no target, so advancing lines stays silent.
    public sealed class InteractionSfx : MonoBehaviour
    {
        [SerializeField] private InputActionReference interactAction;
        [SerializeField] private PlayerInteraction interaction;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip clip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.7f;
        private InputAction subscribedAction;
        private bool enabledHere;

        public void Configure(InputActionReference interactAction, PlayerInteraction interaction,
            AudioManager audioManager, AudioClip clip)
        {
            this.interactAction = interactAction;
            this.interaction = interaction;
            this.audioManager = audioManager;
            this.clip = clip;
        }

        private void OnEnable()
        {
            subscribedAction = interactAction != null ? interactAction.action : null;
            if (subscribedAction == null) return;
            subscribedAction.performed += OnInteract;
            enabledHere = !subscribedAction.enabled;
            if (enabledHere) subscribedAction.Enable();
        }

        // The same InputAction instance feeds the PlayerInputReader: turn it off only if this turned it on.
        private void OnDisable()
        {
            if (subscribedAction != null)
            {
                subscribedAction.performed -= OnInteract;
                if (enabledHere) subscribedAction.Disable();
            }
            subscribedAction = null;
            enabledHere = false;
        }

        private void OnInteract(InputAction.CallbackContext _)
        {
            if (interaction == null || !interaction.isActiveAndEnabled || audioManager == null) return;
            var target = interaction.CurrentTarget;
            if (target != null && target.CanInteract) audioManager.PlaySfx(clip, volume);
        }
    }
}
