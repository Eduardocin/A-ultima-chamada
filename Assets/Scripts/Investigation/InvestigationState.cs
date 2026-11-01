using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    // Match state lives here; ClueData/MemoryData assets are never modified at runtime.
    public sealed class InvestigationState : MonoBehaviour
    {
        private readonly HashSet<string> clues = new HashSet<string>();
        private readonly HashSet<string> discoveredMemories = new HashSet<string>();
        private readonly HashSet<string> memories = new HashSet<string>();

        public int ClueCount => clues.Count;
        public event Action Changed;
        public event Action<ClueData> ClueDiscovered;
        public event Action<MemoryData> MemoryRecovered;
        public event Action<MemoryData> MemoryDiscovered;

        public bool IsDiscovered(MemoryData memory)
            => memory != null && memory.IsValid && discoveredMemories.Contains(memory.Id);

        public bool DiscoverMemory(MemoryData memory)
        {
            if (memory == null || !memory.IsValid || !discoveredMemories.Add(memory.Id)) return false;
            MemoryDiscovered?.Invoke(memory);
            Changed?.Invoke();
            return true;
        }

        public bool HasClue(ClueData clue) => clue != null && clue.IsValid && clues.Contains(clue.Id);

        public bool DiscoverClue(ClueData clue)
        {
            if (clue == null || !clue.IsValid || !clues.Add(clue.Id)) return false;
            ClueDiscovered?.Invoke(clue);
            Changed?.Invoke();
            return true;
        }

        public int CountFound(MemoryData memory)
        {
            var found = 0;
            if (memory == null) return found;
            foreach (var clue in memory.RequiredClues)
                if (HasClue(clue)) found++;
            return found;
        }

        public bool CanReconstruct(MemoryData memory)
            => IsDiscovered(memory) && !IsRecovered(memory) && CountFound(memory) == memory.RequiredClues.Count;

        public bool IsRecovered(MemoryData memory) => memory != null && memory.IsValid && memories.Contains(memory.Id);

        public bool TryReconstruct(MemoryData memory, string npcId)
        {
            if (!CanReconstruct(memory) || memory.AssociatedNpcId != npcId) return false;
            memories.Add(memory.Id);
            MemoryRecovered?.Invoke(memory);
            Changed?.Invoke();
            return true;
        }
    }
}
