using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Tests
{
    public sealed class InteractionTestTarget : MonoBehaviour, IInteractable
    {
        public bool Available = true;
        public string PromptText = "Examinar objeto";
        public int Calls { get; private set; }
        public bool CanInteract => Available;
        public string Prompt => PromptText;
        public void Interact() => Calls++;
    }
}
