using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class InspectableObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Color inspectedColor = Color.yellow;
        [SerializeField] private bool tintOnInspect = true;
        [SerializeField] private ClueData clue;
        [SerializeField] private DialogueData examineDialogue;
        [SerializeField] private ClueManager clueManager;
        [SerializeField] private DialogueController dialogueController;
        private Color initialColor;
        private bool inspected;

        public bool CanInteract => isActiveAndEnabled && spriteRenderer != null
            && (clue == null || (clue.IsValid && clueManager != null && clueManager.CanRegister))
            && (examineDialogue == null
                ? clue == null
                : examineDialogue.IsValid && dialogueController != null
                    && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen);
        public string Prompt => "Examinar objeto";

        private void Awake()
        {
            initialColor = spriteRenderer != null ? spriteRenderer.color : Color.white;
        }

        public void Interact()
        {
            if (!CanInteract) return;
            if (examineDialogue != null && !dialogueController.TryOpen(examineDialogue)) return;
            if (clue != null)
            {
                clueManager.RegisterClue(clue);
                inspected = true;
            }
            else inspected = !inspected;
            if (tintOnInspect) spriteRenderer.color = inspected ? inspectedColor : initialColor;
        }
    }
}
