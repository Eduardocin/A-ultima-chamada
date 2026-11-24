using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI08-MENU: a scene that simply plays one track from the start, fading in (the title screen).
    public sealed class SceneMusic : MonoBehaviour
    {
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip track;
        [SerializeField, Min(0f)] private float fadeSeconds = 2f;

        public void Configure(AudioManager audioManager, AudioClip track, float fadeSeconds)
        {
            this.audioManager = audioManager;
            this.track = track;
            this.fadeSeconds = fadeSeconds;
        }

        private void Start()
        {
            if (audioManager != null && track != null) audioManager.PlayMusic(track, fadeSeconds);
        }
    }
}
