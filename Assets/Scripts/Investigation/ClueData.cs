using UnityEngine;

namespace UltimaChamada.Investigation
{
    [CreateAssetMenu(menuName = "Última Chamada/Clue")]
    public sealed class ClueData : ScriptableObject
    {
        [SerializeField] private string id;
        [SerializeField] private string title;
        [SerializeField, TextArea(2, 4)] private string description;

        public string Id => id;
        public string Title => title;
        public string Description => description;
        public bool IsValid => !string.IsNullOrWhiteSpace(id);

        public void Initialize(string id, string title, string description)
        {
            this.id = id;
            this.title = title;
            this.description = description;
        }
    }
}
