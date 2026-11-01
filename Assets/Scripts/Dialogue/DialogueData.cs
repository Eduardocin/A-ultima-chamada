using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Dialogue
{
    [CreateAssetMenu(menuName = "Última Chamada/Dialogue")]
    public sealed class DialogueData : ScriptableObject
    {
        [SerializeField] private string speaker;
        [SerializeField, TextArea(2, 6)] private string[] lines = System.Array.Empty<string>();

        public string Speaker => speaker;
        public IReadOnlyList<string> Lines => System.Array.AsReadOnly(lines ?? System.Array.Empty<string>());
        public bool IsValid
        {
            get
            {
                if (string.IsNullOrWhiteSpace(speaker) || lines == null) return false;
                foreach (var line in lines)
                    if (!string.IsNullOrWhiteSpace(line)) return true;
                return false;
            }
        }

        public void Initialize(string speaker, string[] lines)
        {
            this.speaker = speaker;
            this.lines = lines != null ? (string[])lines.Clone() : System.Array.Empty<string>();
        }
    }
}
