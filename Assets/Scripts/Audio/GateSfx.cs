using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-SFX: creaks once when the MemoryGate goes from closed to open. The first tick only records
    // the state, so a scene that loads with the gate already open stays silent whatever the OnEnable order.
    // The creak waits a moment, so the recovery bell rings first (UI03-ALIGN).
    public sealed class GateSfx : MonoBehaviour
    {
        [SerializeField] private MemoryGate gate;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip openClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.9f;
        [SerializeField, Min(0f)] private float delaySeconds = 1.5f;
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

        private void Update() => Tick(Time.deltaTime);

        public void Tick(float deltaTime)
        {
            if (gate == null) return;
            var open = gate.IsOpen;
            if (initialized && open && !wasOpen) pending = delaySeconds;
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
