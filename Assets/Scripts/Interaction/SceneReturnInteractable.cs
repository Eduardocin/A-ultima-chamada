using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    [RequireComponent(typeof(Collider2D))]
    public sealed class SceneReturnInteractable : MonoBehaviour, IInteractable
    {
        [SerializeField] private SceneFader fader;
        [SerializeField] private InvestigationState state;
        [SerializeField] private string targetScene = "PlazaTerrainV2Prototype";
        [SerializeField] private string arrivalId = "from_tower";
        [SerializeField] private string prompt = "Voltar à Praça";

        public bool CanInteract => fader != null && !fader.IsLeaving && state != null
            && !string.IsNullOrEmpty(targetScene) && Application.CanStreamedLevelBeLoaded(targetScene);
        public string Prompt => prompt;

        public void Interact()
        {
            if (!CanInteract) return;
            SceneTravelSession.Prepare(targetScene, arrivalId, state.Capture());
            fader.FadeTo(targetScene);
        }
    }
}
