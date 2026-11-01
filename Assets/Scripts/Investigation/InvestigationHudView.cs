using System.Text;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class InvestigationHudView : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private ClueData[] clues = System.Array.Empty<ClueData>();
        [SerializeField] private MemoryData memory;
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField] private string recoveredObjective;

        public static string Format(InvestigationState state, ClueData[] clues, MemoryData memory, string recoveredObjective = null)
        {
            var text = new StringBuilder();
            var found = 0;
            foreach (var clue in clues) if (state.HasClue(clue)) found++;
            text.Append("Pistas ").Append(found).Append('/').Append(clues.Length);
            foreach (var clue in clues)
                text.Append('\n').Append(state.HasClue(clue) ? "[x] " + clue.Title : "[ ] ???");
            if (memory != null)
            {
                var status = state.IsRecovered(memory) ? "recuperada"
                    : !state.IsDiscovered(memory) ? "não descoberta"
                    : state.CanReconstruct(memory) ? "pronta para reconstruir" : "descoberta";
                text.Append("\nMemória: ").Append(memory.Title).Append(" — ").Append(status);
                var objective = state.IsRecovered(memory) && !string.IsNullOrWhiteSpace(recoveredObjective)
                    ? recoveredObjective
                    : InvestigationObjective.Text(state.CountFound(memory), memory.RequiredClues.Count,
                        state.IsRecovered(memory), state.IsDiscovered(memory));
                text.Append("\n\n").Append(objective);
            }
            return text.ToString();
        }

        private void OnEnable()
        {
            if (state != null) state.Changed += Refresh;
            Refresh();
        }

        private void OnDisable()
        {
            if (state != null) state.Changed -= Refresh;
        }

        private void Refresh()
        {
            if (state != null && label != null) label.text = Format(state, clues, memory, recoveredObjective);
        }
    }
}
