using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public class ClueObject : MonoBehaviour, IInteractable
    {
        [SerializeField] private ClueData clue;
        [SerializeField] private DialogueData examineDialogue;
        [SerializeField] private ClueManager clueManager;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite examinedSprite;
        [Tooltip("Collected clues disappear and stop being interactable once examined.")]
        [SerializeField] private bool collectOnExamine;
        private bool examined;

        private void Start()
        {
            if (clueManager == null || !clueManager.HasClue(clue)) return;
            examined = true;
            if (spriteRenderer == null) return;
            if (collectOnExamine) spriteRenderer.enabled = false;
            else if (examinedSprite != null) spriteRenderer.sprite = examinedSprite;
        }

        public string Prompt => examined ? "Examinar novamente" : "Examinar";
        public bool CanInteract => isActiveAndEnabled && !(collectOnExamine && examined)
            && clue != null && clue.IsValid && clueManager != null && clueManager.CanRegister && (!collectOnExamine || !clueManager.HasClue(clue))
            && examineDialogue != null && examineDialogue.IsValid
            && dialogueController != null && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen
            && spriteRenderer != null;

        public void Interact()
        {
            if (!CanInteract || !dialogueController.TryOpen(examineDialogue)) return;
            clueManager.RegisterClue(clue);
            examined = true;
            if (collectOnExamine) spriteRenderer.enabled = false;
            else if (examinedSprite != null) spriteRenderer.sprite = examinedSprite;
        }
    }
}
