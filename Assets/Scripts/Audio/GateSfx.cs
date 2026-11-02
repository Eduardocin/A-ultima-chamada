using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-SFX: creaks once when the MemoryGate goes from closed to open. The first tick only records
    // the state, so a scene that loads with the gate already open stays silent whatever the OnEnable order.
    public sealed class GateSfx : MonoBehaviour
    {
        [SerializeField] private MemoryGate gate;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip openClip;
        [SerializeField, Range(0f, 1f)] private float volume = 0.9f;
        private bool initialized;
        private bool wasOpen;

        public void Configure(MemoryGate gate, AudioManager audioManager, AudioClip openClip)
        {
            this.gate = gate;
            this.audioManager = audioManager;
            this.openClip = openClip;
            initialized = false;
        }

        private void Update() => Tick();

        public void Tick()
        {
            if (gate == null) return;
            var open = gate.IsOpen;
            if (initialized && open && !wasOpen && audioManager != null) audioManager.PlaySfx(openClip, volume);
            wasOpen = open;
            initialized = true;
        }
    }
}
