using System;
using System.Collections.Generic;
using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    // Match state lives here; ClueData/MemoryData assets are never modified at runtime.
    [DefaultExecutionOrder(-10000)]
    public sealed class InvestigationState : MonoBehaviour
    {
        private readonly HashSet<string> clues = new HashSet<string>();
        private readonly HashSet<string> discoveredMemories = new HashSet<string>();
        private readonly HashSet<string> memories = new HashSet<string>();
        private readonly HashSet<string> presentedByVideo = new HashSet<string>();
        private readonly HashSet<string> presentationPending = new HashSet<string>();

        public int ClueCount => clues.Count;
        public event Action Changed;
        public event Action<ClueData> ClueDiscovered;
        public event Action<MemoryData> MemoryRecovered;
        public event Action<MemoryData> PresentationChanged;
        public event Action<MemoryData> MemoryDiscovered;

        private void Awake()
        {
            if (SceneTravelSession.TryGet(gameObject.scene.name, out _, out var snapshot) && snapshot != null)
                Restore(snapshot);
        }

        public SceneTravelSession.Snapshot Capture()
            => new SceneTravelSession.Snapshot(clues, discoveredMemories, memories);

        public void Restore(SceneTravelSession.Snapshot snapshot)
        {
            if (snapshot == null) return;
            clues.Clear();
            discoveredMemories.Clear();
            memories.Clear();
            presentationPending.Clear();
            foreach (var id in snapshot.Clues) clues.Add(id);
            foreach (var id in snapshot.DiscoveredMemories) discoveredMemories.Add(id);
            foreach (var id in snapshot.RecoveredMemories) memories.Add(id);
            Changed?.Invoke();
        }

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

        // A video presentation defers only the visual reward, not the recovered memory or its dialogue.
        public bool IsPresented(MemoryData memory)
            => IsRecovered(memory) && !presentationPending.Contains(memory.Id);

        public void RegisterPresentation(MemoryData memory)
        {
            if (memory != null && memory.IsValid) presentedByVideo.Add(memory.Id);
        }

        public void CompletePresentation(MemoryData memory)
        {
            if (memory != null && presentationPending.Remove(memory.Id))
            {
                PresentationChanged?.Invoke(memory);
                Changed?.Invoke();
            }
        }

        public void UnregisterPresentation(MemoryData memory)
        {
            if (memory == null) return;
            presentedByVideo.Remove(memory.Id);
            CompletePresentation(memory);
        }

        public bool TryReconstruct(MemoryData memory, string npcId)
        {
            if (!CanReconstruct(memory) || memory.AssociatedNpcId != npcId) return false;
            memories.Add(memory.Id);
            if (presentedByVideo.Contains(memory.Id)) presentationPending.Add(memory.Id);
            MemoryRecovered?.Invoke(memory);
            if (!presentedByVideo.Contains(memory.Id)) PresentationChanged?.Invoke(memory);
            Changed?.Invoke();
            return true;
        }
    }
}
