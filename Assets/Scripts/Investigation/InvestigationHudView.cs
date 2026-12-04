using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    // Checklist HUD (PR 8, ADR-011). UI05-HUD (S4-MA-04): with a list of memories, the first one not yet
    // recovered is shown in full and the ones before it collapse to one line each. Without a list, the single
    // memory fields below keep working, so scenes authored before UI05 do not change.
    public sealed class InvestigationHudView : MonoBehaviour
    {
        [Serializable]
        public sealed class Entry
        {
            public MemoryData memory;
            [Tooltip("Só as pistas obrigatórias: as opcionais não entram na contagem (UI05, decisão 3).")]
            public ClueData[] clues = Array.Empty<ClueData>();
            [Tooltip("UI05-OBJ: objetivo antes de descobrir a memória. Vazio usa a frase padrão.")]
            public string exploreObjective;
            [Tooltip("UI05-OBJ: objetivo com todas as pistas, citando o dono da memória. Vazio usa a frase do Caio.")]
            public string readyObjective;
            [Tooltip("Objetivo depois de recuperar a memória. Vazio usa a frase padrão.")]
            public string recoveredObjective;

            public Entry(MemoryData memory, ClueData[] clues, string exploreObjective = null, string recoveredObjective = null,
                string readyObjective = null)
            {
                this.readyObjective = readyObjective;
                this.memory = memory;
                this.clues = clues ?? Array.Empty<ClueData>();
                this.exploreObjective = exploreObjective;
                this.recoveredObjective = recoveredObjective;
            }
        }

        [SerializeField] private InvestigationState state;
        [SerializeField] private ClueData[] clues = Array.Empty<ClueData>();
        [SerializeField] private MemoryData memory;
        [SerializeField] private TMPro.TMP_Text label;
        [SerializeField] private string recoveredObjective;
        [SerializeField] private string readyObjective;
        [SerializeField] private bool showObjectiveLine = true;
        [SerializeField, Tooltip("UI05-HUD: em ordem de jogo. Se preenchida, substitui os três campos acima.")]
        private Entry[] memories = Array.Empty<Entry>();
        [SerializeField] private bool fitPanelToText;

        public void Configure(InvestigationState state, TMPro.TMP_Text label, Entry[] memories)
        {
            this.state = state;
            this.label = label;
            this.memories = memories ?? Array.Empty<Entry>();
        }

        public static string Format(
            InvestigationState state,
            ClueData[] clues,
            MemoryData memory,
            string recoveredObjective = null,
            string readyObjective = null,
            bool showObjectiveLine = true)
            => Format(state, new[] { new Entry(memory, clues, null, recoveredObjective, readyObjective) }, showObjectiveLine);

        public static string Format(InvestigationState state, IReadOnlyList<Entry> entries, bool showObjectiveLine = true)
        {
            var text = new StringBuilder();
            if (entries == null || entries.Count == 0) return "";
            var active = ActiveIndex(state, entries);
            for (var i = 0; i < active; i++)
            {
                var title = entries[i].memory != null ? entries[i].memory.Title : "";
                text.Append("Memória: ").Append(title).Append(" — recuperada\n\n");
            }
            AppendBlock(text, state, entries[active], showObjectiveLine);
            return text.ToString();
        }

        // The first memory not yet recovered; with all of them recovered, the last one.
        public static int ActiveIndex(InvestigationState state, IReadOnlyList<Entry> entries)
        {
            for (var i = 0; i < entries.Count; i++)
                if (entries[i].memory == null || !state.IsRecovered(entries[i].memory)) return i;
            return entries.Count - 1;
        }

        private static void AppendBlock(StringBuilder text, InvestigationState state, Entry entry, bool showObjectiveLine)
        {
            var clues = entry.clues ?? Array.Empty<ClueData>();
            var found = 0;
            foreach (var clue in clues) if (state.HasClue(clue)) found++;
            text.Append("Pistas ").Append(found).Append('/').Append(clues.Length);
            foreach (var clue in clues)
                text.Append('\n').Append(state.HasClue(clue) ? "[x] " + clue.Title : "[ ] ???");
            var memory = entry.memory;
            if (memory == null) return;
            var recovered = state.IsRecovered(memory);
            var discovered = state.IsDiscovered(memory);
            var status = recovered ? "recuperada"
                : !discovered ? "não descoberta"
                : state.CanReconstruct(memory) ? "pronta para reconstruir" : "descoberta";
            text.Append("\nMemória: ").Append(memory.Title).Append(" — ").Append(status);
            if (!showObjectiveLine) return;

            string objective;
            if (recovered && !string.IsNullOrWhiteSpace(entry.recoveredObjective)) objective = entry.recoveredObjective;
            else if (!discovered && !recovered && !string.IsNullOrWhiteSpace(entry.exploreObjective)) objective = entry.exploreObjective;
            else if (state.CanReconstruct(memory) && !string.IsNullOrWhiteSpace(entry.readyObjective)) objective = entry.readyObjective;
            else objective = HudObjective(state.CountFound(memory), memory.RequiredClues.Count, recovered, discovered);
            text.Append("\n\n").Append(objective);
        }

        // Preserve the PR 8 checklist copy; ObjectiveView keeps the UI01 wording independently.
        private static string HudObjective(int found, int required, bool recovered, bool discovered)
        {
            if (discovered && !recovered)
            {
                if (found >= required) return "Objetivo: mostre as pistas ao Caio.";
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
            if (state == null || label == null) return;
            label.text = memories != null && memories.Length > 0
                ? Format(state, memories, showObjectiveLine)
                : Format(state, clues, memory, recoveredObjective, readyObjective, showObjectiveLine);
            if (fitPanelToText && label.transform.parent is RectTransform panel)
            {
                var requiredHeight = Mathf.Ceil(label.GetPreferredValues(label.text, label.rectTransform.rect.width, 0).y) + 28f;
                panel.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, Mathf.Max(204f, requiredHeight));
            }
        }
    }
}
