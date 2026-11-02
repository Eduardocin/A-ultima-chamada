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
        [SerializeField, TextArea(2, 3), Tooltip("Frase completa exibida com todas as pistas. Até 100 caracteres. Não cite o dono.")]
        private string reconstructedText;
        [SerializeField, TextArea(1, 2), Tooltip("Trecho mostrado ao descobrir a memória, sem pontuação final. Até 30 caracteres.")]
        private string openingFragment;

        public string Id => id;
        public string Title => title;
        public string AssociatedNpcId => associatedNpcId;
        public IReadOnlyList<ClueData> RequiredClues => Array.AsReadOnly(requiredClues ?? Array.Empty<ClueData>());
        public string ReconstructedText => reconstructedText;
        public string OpeningFragment => openingFragment;
        public bool IsValid => !string.IsNullOrWhiteSpace(id) && !string.IsNullOrWhiteSpace(associatedNpcId);

        public void Initialize(string id, string title, string associatedNpcId, ClueData[] requiredClues, string reconstructedText = "", string openingFragment = "")
        {
            this.reconstructedText = reconstructedText;
            this.openingFragment = openingFragment;
            this.id = id;
            this.title = title;
            this.associatedNpcId = associatedNpcId;
            this.requiredClues = requiredClues != null ? (ClueData[])requiredClues.Clone() : Array.Empty<ClueData>();
        }
    }
}
