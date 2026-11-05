using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-SFX: footsteps read from the player's Rigidbody2D, so Scripts/Player stays untouched.
    // Dialogue and pause stop the body (or the clock), which silences the steps on their own.
    public sealed class FootstepSfx : MonoBehaviour
    {
        [SerializeField] private Rigidbody2D body;
        [SerializeField] private AudioManager audioManager;
        [SerializeField] private AudioClip[] clips = new AudioClip[0];
        [SerializeField, Min(0.01f)] private float strideDistance = 0.9f;
        [SerializeField, Min(0f)] private float minSpeed = 0.2f;
        [SerializeField, Range(0f, 1f)] private float volume = 0.5f;
        private FootstepCadence cadence;
        private int next;

        public void Configure(Rigidbody2D body, AudioManager audioManager, AudioClip[] clips)
        {
            this.body = body;
            this.audioManager = audioManager;
            this.clips = clips ?? new AudioClip[0];
            cadence = null;
        }

        private void Update() => Tick(Time.deltaTime);

        public void Tick(float deltaTime)
        {
            if (body == null || audioManager == null || clips.Length == 0) return;
            cadence ??= new FootstepCadence(strideDistance, minSpeed);
            if (!cadence.Advance(body.linearVelocity.magnitude, deltaTime)) return;
            audioManager.PlaySfx(clips[next], volume);
            next = (next + 1) % clips.Length;
        }
    }
}
