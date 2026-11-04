using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.UI
{
    // UI01-OBJ: objective line in its own label, derived only from progress.
    public sealed class ObjectiveView : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private TMPro.TMP_Text label;
        private InvestigationState subscribedState;

        public void Configure(InvestigationState state, MemoryData memory, TMPro.TMP_Text label)
        {
            this.state = state;
            this.memory = memory;
            this.label = label;
        }

        private void OnEnable()
        {
            subscribedState = state;
            if (subscribedState != null) subscribedState.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (subscribedState != null) subscribedState.Changed -= Refresh;
            subscribedState = null;
        }

        private void Refresh()
        {
            if (state == null || memory == null || label == null) return;
            label.text = InvestigationObjective.Text(state.CountFound(memory), memory.RequiredClues.Count, state.IsRecovered(memory), state.IsDiscovered(memory));
        }
    }
}
