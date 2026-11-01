using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class InspectableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color inspectedColor = Color.yellow;
        private Color initialColor;
        private bool inspected;

        public bool CanInteract => isActiveAndEnabled && spriteRenderer != null;
        public string Prompt => "Examinar objeto";

        private void Awake()
        {
            initialColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        }

        public void Interact()
        {
            if (!CanInteract) return;
            inspected = !inspected;
            spriteRenderer.color = inspected ? inspectedColor : initialColor;
        }
    }
}
