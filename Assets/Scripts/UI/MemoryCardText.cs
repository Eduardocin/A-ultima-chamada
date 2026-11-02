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

        public static string Opening(MemoryData memory) => memory?.OpeningFragment?.Trim() ?? "";

        public static string Reconstructed(MemoryData memory)
        {
            if (memory == null) return "";
            var text = memory.ReconstructedText?.Trim();
            if (!string.IsNullOrEmpty(text)) return text;
            var parts = new[] { Opening(memory) }.Concat(memory.RequiredClues.Select(Fragment)).Where(p => p.Length > 0);
            return string.Join(", ", parts) + ".";
        }

        // Partial: the opening fragment (adendo ADR-006) and then the found clue fragments in RequiredClues order,
        // each followed by "…" and separated by " ". The highlighted part is wrapped in <color=Gold>…</color>.
        // With nothing to show yet, the phrase is a lone "…".
        public static string Phrase(InvestigationNpc.Stage stage, MemoryData memory, Func<ClueData, bool> isFound,
            ClueData highlight = null, bool highlightOpening = false)
        {
            if (memory == null || stage == InvestigationNpc.Stage.NoClues) return "";
            if (stage != InvestigationNpc.Stage.Partial) return Reconstructed(memory);

            var pieces = memory.RequiredClues
                .Where(clue => clue != null && isFound(clue))
                .Select(clue => Piece(Fragment(clue), clue == highlight))
                .ToList();
            var opening = Opening(memory);
            if (opening.Length > 0) pieces.Insert(0, Piece(opening, highlightOpening));
            return pieces.Count == 0 ? "…" : string.Join(" ", pieces);
        }

        private static string Piece(string text, bool highlighted) => highlighted ? $"<color={Gold}>{text}…</color>" : text + "…";

        public static string Kicker(InvestigationNpc.Stage stage, MemoryData memory) => stage switch
        {
            InvestigationNpc.Stage.Partial => "Memória fragmentada",
            InvestigationNpc.Stage.Ready => "Memória reconstruída",
            InvestigationNpc.Stage.Recovered => "Memória recuperada · " + memory?.Title,
            _ => ""
        };
    }
}
