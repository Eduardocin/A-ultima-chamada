using UltimaChamada.Dialogue;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class SceneEndingInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData requiredMemory;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private DialogueData beforeDialogue;
        [SerializeField] private DialogueData afterDialogue;
        [SerializeField] private SceneFader fader;
        [SerializeField] private string targetScene = "Ending";
        private bool inspectedAfter;

        private bool IsRecovered => state != null && state.IsRecovered(requiredMemory);
        public bool CanInteract
        {
            get
            {
                if (!isActiveAndEnabled || dialogueController == null || !dialogueController.isActiveAndEnabled
                    || dialogueController.IsOpen) return false;
                if (IsRecovered && inspectedAfter)
                    return fader != null && !fader.IsLeaving && Application.CanStreamedLevelBeLoaded(targetScene);
                var dialogue = IsRecovered ? afterDialogue : beforeDialogue;
                return dialogue != null && dialogue.IsValid;
            }
        }
        public string Prompt => IsRecovered && inspectedAfter ? "Concluir a história" : "Examinar sino";

        public void Interact()
        {
            if (!CanInteract) return;
            if (!IsRecovered || !inspectedAfter)
            {
                if (dialogueController.TryOpen(IsRecovered ? afterDialogue : beforeDialogue) && IsRecovered)
                    inspectedAfter = true;
                return;
            }
            SceneTravelSession.Prepare(targetScene, "", state.Capture());
            fader.FadeTo(targetScene);
        }
    }
}
