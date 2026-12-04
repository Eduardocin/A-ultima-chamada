using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class ClueInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private ClueData clue;
        [SerializeField] private DialogueData examineDialogue;
        [SerializeField] private ClueData conditionClue;
        [SerializeField] private DialogueData dialogueAfterCondition;
        [SerializeField] private InvestigationState state;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite examinedSprite;
        [Tooltip("Collected clues disappear and stop being interactable once examined.")]
        [SerializeField] private bool collectOnExamine;
        private bool examined;

        private void Start()
        {
            if (state == null || !state.HasClue(clue)) return;
            examined = true;
            if (spriteRenderer == null) return;
            if (collectOnExamine) spriteRenderer.enabled = false;
            else if (examinedSprite != null) spriteRenderer.sprite = examinedSprite;
        }

        public string Prompt => examined ? "Examinar novamente" : "Examinar";
        public bool CanInteract => isActiveAndEnabled && !(collectOnExamine && examined) && clue != null && clue.IsValid
            && state != null && dialogueController != null && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen;

        public void Interact()
        {
            if (!CanInteract) return;
            var selectedDialogue = conditionClue != null && state.HasClue(conditionClue)
                && dialogueAfterCondition != null ? dialogueAfterCondition : examineDialogue;
            if (selectedDialogue != null && selectedDialogue.IsValid && !dialogueController.TryOpen(selectedDialogue)) return;
            state.DiscoverClue(clue);
            examined = true;
            if (spriteRenderer == null) return;
            if (collectOnExamine) spriteRenderer.enabled = false;
            else if (examinedSprite != null) spriteRenderer.sprite = examinedSprite;
        }
    }
}
