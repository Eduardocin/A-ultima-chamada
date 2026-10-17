using System;
using System.Linq;
using UltimaChamada.Investigation;

namespace UltimaChamada.UI
{
    // UI01-TEXT: pure composition of the memory card text. Never adds digits or "???".
    public static class MemoryCardText
    {
        public const string Gold = "#E0B45A";

        public static string Fragment(ClueData clue)
        {
            if (clue == null) return "";
            var fragment = clue.MemoryFragment?.Trim();
            return string.IsNullOrEmpty(fragment) ? clue.Title?.Trim() ?? "" : fragment;
        }

        public static string Reconstructed(MemoryData memory)
        {
            if (memory == null) return "";
            var text = memory.ReconstructedText?.Trim();
            if (!string.IsNullOrEmpty(text)) return text;
            return string.Join(", ", memory.RequiredClues.Select(Fragment)) + ".";
        }

        // Partial: found fragments in RequiredClues order, each followed by "…", separated by " ".
        // The fragment equal to `highlight` is wrapped in <color=Gold>…</color> (ellipsis included).
        public static string Phrase(InvestigationNpc.Stage stage, MemoryData memory, Func<ClueData, bool> isFound, ClueData highlight = null)
        {
            if (memory == null || stage == InvestigationNpc.Stage.NoClues) return "";
            if (stage != InvestigationNpc.Stage.Partial) return Reconstructed(memory);

            var pieces = memory.RequiredClues
                .Where(clue => clue != null && isFound(clue))
                .Select(clue => clue == highlight
                    ? $"<color={Gold}>{Fragment(clue)}…</color>"
                    : Fragment(clue) + "…");
            return string.Join(" ", pieces);
        }

        public static string Kicker(InvestigationNpc.Stage stage, MemoryData memory) => stage switch
        {
            InvestigationNpc.Stage.Partial => "Memória fragmentada",
            InvestigationNpc.Stage.Ready => "Memória reconstruída",
            InvestigationNpc.Stage.Recovered => "Memória recuperada · " + memory?.Title,
            _ => ""
        };
    }
}
