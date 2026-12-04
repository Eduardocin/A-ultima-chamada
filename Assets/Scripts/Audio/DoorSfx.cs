using UltimaChamada.Interaction;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // S6-MA-03 (door): crossing any of the scene's passages plays the door sound through the effects channel,
    // as the fade out begins (UI04-EXIT addendum).
    public sealed class DoorSfx : MonoBehaviour
    {
        [SerializeField] private SceneExit[] exits = new SceneExit[0];
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip clip;

        public void Configure(SceneExit[] exits, AudioManager audioManager, AudioClip clip)
        {
            this.exits = exits ?? new SceneExit[0];
            this.audioManager = audioManager;
            this.clip = clip;
        }

        private void OnEnable()
        {
            foreach (var exit in exits) if (exit != null) exit.Leaving += Play;
        }

        private void OnDisable()
        {
            foreach (var exit in exits) if (exit != null) exit.Leaving -= Play;
        }

        private void Play(SceneExit _)
        {
            if (audioManager != null) audioManager.PlaySfx(clip);
        }
    }
}
