using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.NPC
{
    public sealed class NpcInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private DialogueData dialogueData;
        [SerializeField] private DialogueController dialogueController;
        public string Prompt => "Conversar";
        public bool CanInteract => isActiveAndEnabled && dialogueData != null && dialogueData.IsValid
            && dialogueController != null && dialogueController.isActiveAndEnabled && !dialogueController.IsOpen;
        public void Interact()
        {
            if (CanInteract) dialogueController.TryOpen(dialogueData);
        }
    }
}
