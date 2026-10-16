using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    // Locked until the memory is recovered; opening disables the blocking collider (S04-GATE).
    public sealed class MemoryGate : MonoBehaviour, IInteractable
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private DialogueData lockedDialogue;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite openSprite;
        [SerializeField] private Collider2D blocker;

        public bool IsOpen { get; private set; }
        public string Prompt => "Examinar portão";
        public bool CanInteract => isActiveAndEnabled && !IsOpen && dialogueController != null
            && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen
            && lockedDialogue != null && lockedDialogue.IsValid;

        private void OnEnable()
        {
            if (state == null) return;
            state.MemoryRecovered += OnRecovered;
            if (state.IsRecovered(memory)) Open();
        }

        private void OnDisable()
        {
            if (state != null) state.MemoryRecovered -= OnRecovered;
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered == memory) Open();
        }

        public void Interact()
        {
            if (CanInteract) dialogueController.TryOpen(lockedDialogue);
        }

        private void Open()
        {
            IsOpen = true;
            if (blocker != null) blocker.enabled = false;
            if (spriteRenderer != null && openSprite != null) spriteRenderer.sprite = openSprite;
        }
    }
}
