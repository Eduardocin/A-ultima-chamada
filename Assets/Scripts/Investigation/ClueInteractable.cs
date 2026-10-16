using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class ClueInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ClueData clue;
        [SerializeField] private DialogueData examineDialogue;
        [SerializeField] private InvestigationState state;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite examinedSprite;
        [Tooltip("Collected clues disappear and stop being interactable once examined.")]
        [SerializeField] private bool collectOnExamine;
        private bool examined;

        public string Prompt => examined ? "Examinar novamente" : "Examinar";
        public bool CanInteract => isActiveAndEnabled && !(collectOnExamine && examined) && clue != null && clue.IsValid
            && state != null && dialogueController != null && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen;

        public void Interact()
        {
            if (!CanInteract) return;
            if (examineDialogue != null && examineDialogue.IsValid && !dialogueController.TryOpen(examineDialogue)) return;
            state.DiscoverClue(clue);
            examined = true;
            if (spriteRenderer == null) return;
            if (collectOnExamine) spriteRenderer.enabled = false;
            else if (examinedSprite != null) spriteRenderer.sprite = examinedSprite;
        }
    }
}
