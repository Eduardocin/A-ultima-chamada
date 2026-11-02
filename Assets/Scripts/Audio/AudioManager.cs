using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-AUDIO (S4-MA-01): music, ambience and effects channels with a linear music crossfade.
    // A scene component referenced explicitly by its users; fades run on unscaled time so they survive the pause.
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicA;
        [SerializeField] private AudioSource musicB;
        [SerializeField] private AudioSource ambience;
        [SerializeField] private AudioSource sfx;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.25f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

        private AudioSource currentMusic, previousMusic;
        private float musicElapsed, musicDuration;
        private float ambienceElapsed, ambienceDuration;

        public float MusicVolume { get => musicVolume; set => musicVolume = Mathf.Clamp01(value); }
        public float AmbienceVolume { get => ambienceVolume; set => ambienceVolume = Mathf.Clamp01(value); }
        public float SfxVolume { get => sfxVolume; set => sfxVolume = Mathf.Clamp01(value); }
        // Multiplier over music and ambience (the pause menu lowers it).
        public float MusicDuck { get; set; } = 1f;
        public AudioClip CurrentMusic => currentMusic != null ? currentMusic.clip : null;
        public AudioSource CurrentMusicSource => currentMusic != null ? currentMusic : musicA;
        public AudioSource AmbienceSource => ambience;
        public AudioSource SfxSource => sfx;
        public bool IsFading => previousMusic != null;
        public AudioClip LastSfx { get; private set; }
        public int SfxPlayCount { get; private set; }

        // Linear: two sample-aligned copies of the same material sum to a constant level.
        public static float FadeProgress(float elapsed, float duration)
            => duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);

        public void Configure(AudioSource musicA, AudioSource musicB, AudioSource ambience, AudioSource sfx)
        {
            this.musicA = musicA;
            this.musicB = musicB;
            this.ambience = ambience;
            this.sfx = sfx;
            PrepareSources();
        }

        private void Awake() => PrepareSources();

        private void PrepareSources()
        {
            foreach (var source in new[] { musicA, musicB, ambience })
            {
                if (source == null) continue;
                source.playOnAwake = false;
                source.loop = true;
                source.spatialBlend = 0f;
                source.ignoreListenerPause = true; // keeps playing under the pause menu
            }
            if (sfx == null) return;
            sfx.playOnAwake = false;
            sfx.loop = false;
            sfx.spatialBlend = 0f;
            sfx.ignoreListenerPause = false;
        }

        public void PlayMusic(AudioClip clip, float fadeSeconds, bool keepPosition = false)
        {
            if (clip == null || musicA == null || musicB == null) return;
            if (currentMusic != null && currentMusic.clip == clip && currentMusic.isPlaying) return;
            if (previousMusic != null) previousMusic.Stop();
            var outgoing = currentMusic != null && currentMusic.isPlaying ? currentMusic : null;
            var incoming = currentMusic == musicA ? musicB : musicA;
            incoming.clip = clip;
            incoming.volume = 0f;
            incoming.Play();
            if (keepPosition && outgoing != null && outgoing.clip != null)
                incoming.timeSamples = outgoing.timeSamples % clip.samples;
            currentMusic = incoming;
            previousMusic = outgoing;
            musicElapsed = 0f;
            musicDuration = outgoing != null ? Mathf.Max(0f, fadeSeconds) : 0f;
            Tick(0f);
        }

        public void PlayAmbience(AudioClip clip, float fadeSeconds)
        {
            if (clip == null || ambience == null) return;
            if (ambience.clip == clip && ambience.isPlaying) return;
            ambience.clip = clip;
            ambience.volume = 0f;
            ambience.Play();
            ambienceElapsed = 0f;
            ambienceDuration = Mathf.Max(0f, fadeSeconds);
            Tick(0f);
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || sfx == null) return;
            sfx.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
            LastSfx = clip;
            SfxPlayCount++;
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        // Without Update a fade would freeze halfway, so finish it.
        private void OnDisable() => Tick(float.MaxValue);

        public void Tick(float deltaTime)
        {
            var duck = Mathf.Clamp01(MusicDuck);
            musicElapsed += deltaTime;
            var progress = FadeProgress(musicElapsed, musicDuration);
            if (currentMusic != null) currentMusic.volume = musicVolume * duck * progress;
            if (previousMusic != null)
            {
                previousMusic.volume = musicVolume * duck * (1f - progress);
                if (progress >= 1f)
                {
                    previousMusic.Stop();
                    previousMusic = null;
                }
            }
            ambienceElapsed += deltaTime;
            if (ambience != null && ambience.isPlaying)
                ambience.volume = ambienceVolume * duck * FadeProgress(ambienceElapsed, ambienceDuration);
            if (sfx != null) sfx.volume = sfxVolume;
        }
    }
}
