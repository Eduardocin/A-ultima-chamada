using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class InteractionHighlightPresenter : MonoBehaviour
    {
        [SerializeField] private PlayerInteraction interaction;
        private PlayerInteraction subscribedInteraction;
        private TargetHighlight activeHighlight;

        private void OnEnable()
        {
            subscribedInteraction = interaction;
            if (subscribedInteraction == null) return;
            subscribedInteraction.TargetChanged += HandleTargetChanged;
            HandleTargetChanged(subscribedInteraction.CurrentTarget);
        }

        private void OnDisable()
        {
            if (subscribedInteraction != null)
                subscribedInteraction.TargetChanged -= HandleTargetChanged;
            subscribedInteraction = null;
            Clear();
        }

        private void HandleTargetChanged(IInteractable target)
        {
            var component = target as MonoBehaviour;
            var next = component != null ? component.GetComponent<TargetHighlight>() : null;
            if (activeHighlight == next) return;
            Clear();
            activeHighlight = next;
            if (activeHighlight != null) activeHighlight.SetHighlighted(true);
        }

        private void Clear()
        {
            if (activeHighlight != null) activeHighlight.SetHighlighted(false);
            activeHighlight = null;
        }
    }
}
