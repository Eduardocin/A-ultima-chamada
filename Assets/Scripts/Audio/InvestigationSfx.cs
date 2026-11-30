using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI02-SFX: provisional one-shot sounds for investigation events (clue, memory found, memory recovered).
    // With a MemoryPresentation, the recovered sound waits for the memory video (UI04-VIDEO).
    public sealed class InvestigationSfx : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private AudioSource source;
        [SerializeField] private AudioClip clueClip;
        [SerializeField] private AudioClip memoryFoundClip;
        [SerializeField] private AudioClip memoryRecoveredClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.8f;
        [SerializeField] private MemoryPresentation presentation;
        private InvestigationState subscribedState;
        private MemoryPresentation subscribedPresentation;

        public AudioClip LastPlayed { get; private set; }
        public int PlayCount { get; private set; }

        public void Configure(InvestigationState state, AudioSource source, AudioClip clue, AudioClip memoryFound, AudioClip memoryRecovered)
        {
            this.state = state;
            this.source = source;
            clueClip = clue;
            memoryFoundClip = memoryFound;
            memoryRecoveredClip = memoryRecovered;
            Resubscribe();
        }

        public void WaitFor(MemoryPresentation presentation)
        {
            this.presentation = presentation;
            Resubscribe();
        }

        // BUG-019: reconfigured while active, it follows the new references. Not in edit-time authoring, where OnEnable never ran.
        private void Resubscribe()
        {
            if (!Application.isPlaying || !isActiveAndEnabled) return;
            Unsubscribe();
            Subscribe();
        }

        private void OnEnable() => Subscribe();
        private void OnDisable() => Unsubscribe();

        private void Subscribe()
        {
            subscribedState = state;
            if (subscribedState == null) return;
            subscribedState.ClueDiscovered += OnClue;
            subscribedState.MemoryDiscovered += OnMemoryFound;
            subscribedPresentation = presentation;
            if (subscribedPresentation != null) subscribedPresentation.Presented += OnMemoryRecovered;
            else subscribedState.MemoryRecovered += OnMemoryRecovered;
        }

        private void Unsubscribe()
        {
            if (subscribedState != null)
            {
                subscribedState.ClueDiscovered -= OnClue;
                subscribedState.MemoryDiscovered -= OnMemoryFound;
                subscribedState.MemoryRecovered -= OnMemoryRecovered;
            }
            if (subscribedPresentation != null) subscribedPresentation.Presented -= OnMemoryRecovered;
            subscribedState = null;
            subscribedPresentation = null;
        }

        private void OnClue(ClueData _) => Play(clueClip);
        private void OnMemoryFound(MemoryData _) => Play(memoryFoundClip);
        private void OnMemoryRecovered(MemoryData _) => Play(memoryRecoveredClip);

        private void Play(AudioClip clip)
        {
            if (clip == null || source == null || !source.isActiveAndEnabled) return;
            source.PlayOneShot(clip, volume);
            LastPlayed = clip;
            PlayCount++;
        }
    }
}
