using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Investigation
{
    [CreateAssetMenu(menuName = "Última Chamada/Memory")]
    public sealed class MemoryData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField] private string associatedNpcId;
        [SerializeField] private ClueData[] requiredClues = Array.Empty<ClueData>();
        [SerializeField, TextArea(2, 4)] private string reconstructedText;

        public string Id => id;
        public string Title => title;
        public string AssociatedNpcId => associatedNpcId;
        public IReadOnlyList<ClueData> RequiredClues => Array.AsReadOnly(requiredClues ?? Array.Empty<ClueData>());
        public string ReconstructedText => reconstructedText;
        public bool IsValid => !string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(associatedNpcId);

        public void Initialize(string id, string title, string associatedNpcId, ClueData[] requiredClues,
            string reconstructedText = null)
        {
            this.id = id;
            this.title = title;
            this.associatedNpcId = associatedNpcId;
            this.requiredClues = requiredClues != null ? (ClueData[])requiredClues.Clone() : Array.Empty<ClueData>();
            this.reconstructedText = reconstructedText;
        }
    }
}
