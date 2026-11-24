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
        [SerializeField] private string readyObjective;
        [SerializeField] private bool showObjectiveLine = true;

        public static string Format(
            InvestigationState state,
            ClueData[] clues,
            MemoryData memory,
            string recoveredObjective = null,
            string readyObjective = null,
            bool showObjectiveLine = true)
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
                if (showObjectiveLine)
                {
                    var objective = state.IsRecovered(memory) && !string.IsNullOrWhiteSpace(recoveredObjective)
                        ? recoveredObjective
                        : HudObjective(state.CountFound(memory), memory.RequiredClues.Count,
                            state.IsRecovered(memory), state.IsDiscovered(memory), readyObjective);
                    text.Append("\n\n").Append(objective);
                }
            }
            return text.ToString();
        }

        // Preserve the PR 8 checklist copy; ObjectiveView keeps the UI01 wording independently.
        private static string HudObjective(int found, int required, bool recovered, bool discovered, string readyOverride = null)
        {
            if (discovered && !recovered)
            {
                if (found >= required)
                    return !string.IsNullOrWhiteSpace(readyOverride) ? readyOverride : "Objetivo: mostre as pistas ao Caio.";
                if (found > 0) return $"Objetivo: continue procurando pistas ({found}/{required}).";
            }
            return InvestigationObjective.Text(found, required, recovered, discovered);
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
            if (state != null && label != null)
                label.text = Format(state, clues, memory, recoveredObjective, readyObjective, showObjectiveLine);
        }
    }
}
