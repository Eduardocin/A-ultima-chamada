using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-MUSIC (S3-MA-05): plaza music; recovering the memory crossfades, in place, to the same
    // track with an extra layer, so the layer is heard entering over an unbroken base.
    public sealed class PlazaMusic : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip baseTrack;
        [SerializeField] private AudioClip recoveredTrack;
        [SerializeField] private AudioClip ambienceClip;
        [SerializeField, Min(0f)] private float layerFadeSeconds = 3f;
        [SerializeField, Min(0f)] private float ambienceFadeSeconds = 2f;
        private InvestigationState subscribedState;
        private bool started;

        public void Configure(InvestigationState state, MemoryData memory, AudioManager audioManager,
            AudioClip baseTrack, AudioClip recoveredTrack, AudioClip ambienceClip, float layerFadeSeconds)
        {
            this.state = state;
            this.memory = memory;
            this.audioManager = audioManager;
            this.baseTrack = baseTrack;
            this.recoveredTrack = recoveredTrack;
            this.ambienceClip = ambienceClip;
            this.layerFadeSeconds = layerFadeSeconds;
        }

        private void OnEnable()
        {
            subscribedState = state;
            if (subscribedState == null) return;
            subscribedState.MemoryRecovered += OnRecovered;
            // Catch up with a recovery that happened while disabled.
            if (started && subscribedState.IsRecovered(memory)) OnRecovered(memory);
        }

        private void OnDisable()
        {
            if (subscribedState != null) subscribedState.MemoryRecovered -= OnRecovered;
            subscribedState = null;
        }

        private void Start()
        {
            started = true;
            if (audioManager == null) return;
            var recovered = state != null && state.IsRecovered(memory);
            audioManager.PlayMusic(recovered ? recoveredTrack : baseTrack, 0f);
            audioManager.PlayAmbience(ambienceClip, ambienceFadeSeconds);
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered == memory && audioManager != null)
                audioManager.PlayMusic(recoveredTrack, layerFadeSeconds, keepPosition: true);
        }
    }
}
