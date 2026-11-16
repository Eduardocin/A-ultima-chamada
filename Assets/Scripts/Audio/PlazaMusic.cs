using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-MUSIC (S3-MA-05): plaza music; recovering the memory crossfades, in place, to the same
    // track with an extra layer, so the layer is heard entering over an unbroken base. The ambience does
    // the same: the wind gains the fountain running again (UI03-ALIGN). Without a base track the plaza
    // starts with the wind alone and the music fades in on the recovery (UI03-SILENCE). With a
    // MemoryPresentation, the change waits for the memory video instead of the recovery itself (UI04-VIDEO).
    public sealed class PlazaMusic : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip baseTrack; // optional
        [SerializeField] private AudioClip recoveredTrack;
        [SerializeField] private AudioClip ambienceClip;
        [SerializeField] private AudioClip recoveredAmbienceClip;
        [SerializeField, Min(0f)] private float layerFadeSeconds = 3f;
        [SerializeField, Min(0f)] private float ambienceFadeSeconds = 2f;
        [SerializeField] private MemoryPresentation presentation;
        private InvestigationState subscribedState;
        private MemoryPresentation subscribedPresentation;
        private bool started;

        public void Configure(InvestigationState state, MemoryData memory, AudioManager audioManager,
            AudioClip baseTrack, AudioClip recoveredTrack, AudioClip ambienceClip, AudioClip recoveredAmbienceClip,
            float layerFadeSeconds)
        {
            this.state = state;
            this.memory = memory;
            this.audioManager = audioManager;
            this.baseTrack = baseTrack;
            this.recoveredTrack = recoveredTrack;
            this.ambienceClip = ambienceClip;
            this.recoveredAmbienceClip = recoveredAmbienceClip;
            this.layerFadeSeconds = layerFadeSeconds;
        }

        public void WaitFor(MemoryPresentation presentation) => this.presentation = presentation;

        private bool IsRecovered => presentation != null
            ? presentation.IsPresented(memory)
            : state != null && state.IsRecovered(memory);

        private void OnEnable()
        {
            if (presentation != null)
            {
                subscribedPresentation = presentation;
                subscribedPresentation.Presented += OnRecovered;
            }
            else
            {
                subscribedState = state;
                if (subscribedState != null) subscribedState.MemoryRecovered += OnRecovered;
            }
            // Catch up with a recovery that happened while disabled.
            if (started && IsRecovered) OnRecovered(memory);
        }

        private void OnDisable()
        {
            if (subscribedState != null) subscribedState.MemoryRecovered -= OnRecovered;
            if (subscribedPresentation != null) subscribedPresentation.Presented -= OnRecovered;
            subscribedState = null;
            subscribedPresentation = null;
        }

        private void Start()
        {
            started = true;
            if (audioManager == null) return;
            var recovered = IsRecovered;
            audioManager.PlayMusic(recovered ? recoveredTrack : baseTrack, 0f); // a null base leaves only the wind
            audioManager.PlayAmbience(recovered ? recoveredAmbienceClip : ambienceClip, ambienceFadeSeconds);
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered != memory || audioManager == null) return;
            audioManager.PlayMusic(recoveredTrack, layerFadeSeconds, keepPosition: true);
            audioManager.PlayAmbience(recoveredAmbienceClip, layerFadeSeconds, keepPosition: true);
        }
    }
}
