using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class MemoryPickup : MonoBehaviour, IInteractable
    {
        [SerializeField] private MemoryData memory;
        [SerializeField] private InvestigationState state;
        [SerializeField] private DialogueData pickupDialogue;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [Tooltip("Optional clue registered by this pickup after it discovers its memory.")]
        [SerializeField] private ClueData clue;
        [SerializeField] private ClueManager clueManager;

        public string Prompt => "Coletar fragmento";
        public bool CanInteract => isActiveAndEnabled && memory != null && memory.IsValid
            && state != null && !state.IsDiscovered(memory)
            && pickupDialogue != null && pickupDialogue.IsValid && spriteRenderer != null
            && dialogueController != null && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen
            && HasValidClueConfiguration;

        private bool HasValidClueConfiguration => clue == null && clueManager == null
            || clue != null && clue.IsValid && clueManager != null && clueManager.CanRegister;

        private void Start()
        {
            if (spriteRenderer != null && state != null && state.IsDiscovered(memory)) spriteRenderer.enabled = false;
        }

        public void Interact()
        {
            if (!CanInteract || !dialogueController.TryOpen(pickupDialogue)) return;
            if (!state.DiscoverMemory(memory)) return;
            if (clue != null) clueManager.RegisterClue(clue);
            spriteRenderer.enabled = false;
        }
    }
}
