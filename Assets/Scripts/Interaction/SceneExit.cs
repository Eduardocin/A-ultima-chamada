using System;
using UltimaChamada.Investigation;
using UltimaChamada.Player;
using UltimaChamada.UI;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    // UI04-EXIT: a 2D trigger past the gate. Walking into it with the gate open leaves for the target scene,
    // or for the fallback while the target is not in the build (the Cafeteria does not exist yet).
    [RequireComponent(typeof(Collider2D))]
    public sealed class SceneExit : MonoBehaviour
    {
        [SerializeField] private MemoryGate gate;
        [SerializeField] private SceneFader fader;
        [SerializeField] private string targetScene = "";
        [SerializeField] private string fallbackScene = "";
        [SerializeField] private InvestigationState state;
        [SerializeField] private string arrivalId = "";

        // S6-MA-03: raised as the player crosses, right before the fade (the door sound listens).
        public event Action<SceneExit> Leaving;

        public void Configure(MemoryGate gate, SceneFader fader, string targetScene, string fallbackScene)
        {
            this.gate = gate;
            this.fader = fader;
            this.targetScene = targetScene;
            this.fallbackScene = fallbackScene;
        }

        public static string Resolve(string target, string fallback, Func<string, bool> isInBuild)
            => !string.IsNullOrEmpty(target) && isInBuild(target) ? target : fallback;

        public string Destination => Resolve(targetScene, fallbackScene, Application.CanStreamedLevelBeLoaded);

        private void OnTriggerEnter2D(Collider2D other)
        {
            if (other.GetComponentInParent<PlayerMovement>() == null) return;
            if (gate != null && !gate.IsOpen) return;
            var destination = Destination;
            if (fader == null || fader.IsLeaving || state == null
                || string.IsNullOrEmpty(destination) || !Application.CanStreamedLevelBeLoaded(destination)) return;
            SceneTravelSession.Prepare(destination, arrivalId, state.Capture());
            Leaving?.Invoke(this);
            fader.FadeTo(destination);
        }
    }
}
