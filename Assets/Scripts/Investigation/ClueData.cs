using UnityEngine;

namespace UltimaChamada.Investigation
{
    [CreateAssetMenu(menuName = "Última Chamada/Clue")]
    public sealed class ClueData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 4)] private string description;
        [SerializeField, TextArea(1, 2), Tooltip("Trecho que a pista acrescenta à frase da memória, sem pontuação final. Até 30 caracteres.")]
        private string memoryFragment;

        public string Id => id;
        public string Title => title;
        public string Description => description;
        public string MemoryFragment => memoryFragment;
        public bool IsValid => !string.IsNullOrWhiteSpace(id);

        public void Initialize(string id, string title, string description, string memoryFragment = "")
        {
            this.id = id;
            this.title = title;
            this.description = description;
            this.memoryFragment = memoryFragment;
        }
    }
}
