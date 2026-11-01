using UltimaChamada.Dialogue;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class InvestigationNpc : MonoBehaviour, IInteractable
    {
        public enum Stage { NoClues, Partial, Ready, Recovered }

        [SerializeField] private string npcId;
        [SerializeField] private MemoryData memory;
        [SerializeField] private InvestigationState state;
        [SerializeField] private DialogueController dialogueController;
        [SerializeField] private DialogueData noCluesDialogue;
        [SerializeField] private DialogueData partialDialogue;
        [SerializeField] private DialogueData readyDialogue;
        [SerializeField] private DialogueData recoveredDialogue;

        public static Stage SelectStage(int found, int required, bool recovered)
        {
            if (recovered) return Stage.Recovered;
            if (found >= required) return Stage.Ready;
            return found > 0 ? Stage.Partial : Stage.NoClues;
        }

        public Stage CurrentStage => !state.IsDiscovered(memory) ? Stage.NoClues
            : SelectStage(state.CountFound(memory), memory.RequiredClues.Count, state.IsRecovered(memory));
        public string Prompt => HasReferences && memory.AssociatedNpcId == npcId && CurrentStage == Stage.Ready ? "Mostrar pistas" : "Conversar";
        private bool HasReferences => state != null && memory != null && dialogueController != null;

        public bool CanInteract => isActiveAndEnabled && HasReferences && dialogueController.isActiveAndEnabled
            && !dialogueController.IsOpen && Dialogue(CurrentStage) != null && Dialogue(CurrentStage).IsValid;

        private DialogueData Dialogue(Stage stage) => stage switch
        {
            Stage.Partial => partialDialogue,
            Stage.Ready => readyDialogue,
            Stage.Recovered => recoveredDialogue,
            _ => noCluesDialogue
        };

        public void Interact()
        {
            if (!CanInteract) return;
            var stage = CurrentStage;
            if (!dialogueController.TryOpen(Dialogue(stage))) return;
            if (stage == Stage.Ready && memory.AssociatedNpcId == npcId) state.TryReconstruct(memory, npcId);
        }
    }
}
