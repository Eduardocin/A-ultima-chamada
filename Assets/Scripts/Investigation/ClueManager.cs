using UnityEngine;

namespace UltimaChamada.Investigation
{
    public sealed class ClueManager : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;

        public bool CanRegister => isActiveAndEnabled && state != null && state.isActiveAndEnabled;

        public bool RegisterClue(ClueData clue)
            => CanRegister && state.DiscoverClue(clue);

        public bool HasClue(ClueData clue)
            => CanRegister && state.HasClue(clue);
    }
}
