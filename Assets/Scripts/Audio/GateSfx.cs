using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-SFX: creaks once when the MemoryGate goes from closed to open. The first tick only records
    // the state, so a scene that loads with the gate already open stays silent whatever the OnEnable order.
    // The creak waits a moment, so the recovery bell rings first (UI03-ALIGN). With a MemoryPresentation,
    // that wait starts once the memory video is over (UI04-VIDEO).
    public sealed class GateSfx : MonoBehaviour
    {
        [SerializeField] private MemoryGate gate;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip openClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.9f;
        [SerializeField, Min(0f)] private float delaySeconds = 1.5f;
        [SerializeField] private MemoryPresentation presentation;
        private MemoryPresentation subscribedPresentation;
        private bool initialized;
        private bool wasOpen;
        private float pending = -1f;

        public void Configure(MemoryGate gate, AudioManager audioManager, AudioClip openClip)
        {
            this.gate = gate;
            this.audioManager = audioManager;
            this.openClip = openClip;
            initialized = false;
            pending = -1f;
        }

        public void WaitFor(MemoryPresentation presentation) => this.presentation = presentation;

        private void OnEnable()
        {
            subscribedPresentation = presentation;
            if (subscribedPresentation != null) subscribedPresentation.Presented += OnPresented;
        }

        private void OnDisable()
        {
            if (subscribedPresentation != null) subscribedPresentation.Presented -= OnPresented;
            subscribedPresentation = null;
        }

        private void OnPresented(MemoryData _)
        {
            if (gate != null && gate.IsOpen) pending = delaySeconds;
        }

        private void Update() => Tick(Time.deltaTime);

        public void Tick(float deltaTime)
        {
            if (gate == null) return;
            var open = gate.IsOpen;
            if (initialized && open && !wasOpen && presentation == null) pending = delaySeconds;
            wasOpen = open;
            initialized = true;
            if (pending < 0f) return;
            pending -= deltaTime;
            if (pending > 0f) return;
            pending = -1f;
            if (audioManager != null) audioManager.PlaySfx(openClip, volume);
        }
    }
}
