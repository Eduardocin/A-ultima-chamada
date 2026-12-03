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
        [SerializeField] private GameObject openVisuals;
        [SerializeField] private Sprite closedSprite;
        [SerializeField] private MemoryData afterMemory;
        [SerializeField] private Sprite closedAfterSprite;
        [SerializeField] private Sprite openAfterSprite;

        public bool IsOpen { get; private set; }
        public string Prompt => "Examinar portão";
        public bool CanInteract => isActiveAndEnabled && !IsOpen && dialogueController != null
            && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen
            && lockedDialogue != null && lockedDialogue.IsValid;

        private void OnEnable()
        {
            if (state == null) return;
            state.PresentationChanged += OnRecovered;
            RefreshPresentation();
        }

        private void OnDisable()
        {
            if (state != null) state.PresentationChanged -= OnRecovered;
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered == memory || recovered == afterMemory) RefreshPresentation();
        }

        public void Interact()
        {
            if (CanInteract) dialogueController.TryOpen(lockedDialogue);
        }

        public void RefreshPresentation()
        {
            IsOpen = state != null && state.IsPresented(memory);
            bool after = state != null && afterMemory != null && state.IsPresented(afterMemory);
            if (blocker != null) blocker.enabled = !IsOpen;

            bool useAfterOpenSprite = IsOpen && after && openAfterSprite != null;
            if (openVisuals != null)
            {
                // UI12-GATE: the After open sprite draws its own columns, so only the old art hides; the columns'
                // colliders inside openVisuals keep blocking.
                openVisuals.SetActive(IsOpen);
                foreach (var post in openVisuals.GetComponentsInChildren<SpriteRenderer>(true))
                    post.enabled = !useAfterOpenSprite;
            }
            if (spriteRenderer == null) return;

            spriteRenderer.enabled = !IsOpen || useAfterOpenSprite || openVisuals == null;
            var sprite = IsOpen
                ? (useAfterOpenSprite ? openAfterSprite : openSprite)
                : (after && closedAfterSprite != null ? closedAfterSprite : closedSprite);
            if (sprite != null) spriteRenderer.sprite = sprite;
        }
    }
}
