using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI03-AUDIO (S4-MA-01): music, ambience and effects channels. Music and ambience each crossfade linearly
    // between two sources. A scene component referenced explicitly by its users; fades run on unscaled time
    // so they survive the pause.
    public sealed class AudioManager : MonoBehaviour
    {
        [SerializeField] private AudioSource musicA;
        [SerializeField] private AudioSource musicB;
        [SerializeField] private AudioSource ambienceA;
        [SerializeField] private AudioSource ambienceB;
        [SerializeField] private AudioSource sfx;
        [SerializeField, Range(0f, 1f)] private float musicVolume = 0.7f;
        [SerializeField, Range(0f, 1f)] private float ambienceVolume = 0.25f;
        [SerializeField, Range(0f, 1f)] private float sfxVolume = 1f;

        private Channel music, ambience;

        public float MusicVolume { get => musicVolume; set => musicVolume = Mathf.Clamp01(value); }
        public float AmbienceVolume { get => ambienceVolume; set => ambienceVolume = Mathf.Clamp01(value); }
        public float SfxVolume { get => sfxVolume; set => sfxVolume = Mathf.Clamp01(value); }
        // Multiplier over music and ambience (the pause menu lowers it).
        public float MusicDuck { get; set; } = 1f;
        public AudioClip CurrentMusic => Music.Current != null ? Music.Current.clip : null;
        public AudioSource CurrentMusicSource => Music.Primary;
        public AudioSource AmbienceSource => Ambience.Primary;
        public AudioSource SfxSource => sfx;
        public bool IsFading => Music.IsFading;
        public bool IsAmbienceFading => Ambience.IsFading;
        public AudioClip LastSfx { get; private set; }
        public int SfxPlayCount { get; private set; }

        private Channel Music => music ??= new Channel(musicA, musicB);
        private Channel Ambience => ambience ??= new Channel(ambienceA, ambienceB);

        // Linear: two sample-aligned copies of the same material sum to a constant level.
        public static float FadeProgress(float elapsed, float duration)
            => duration <= 0f ? 1f : Mathf.Clamp01(elapsed / duration);

        public void Configure(AudioSource musicA, AudioSource musicB, AudioSource ambienceA, AudioSource ambienceB,
            AudioSource sfx)
        {
            this.musicA = musicA;
            this.musicB = musicB;
            this.ambienceA = ambienceA;
            this.ambienceB = ambienceB;
            this.sfx = sfx;
            music = ambience = null;
            PrepareSources();
        }

        private void Awake() => PrepareSources();

        private void PrepareSources()
        {
            foreach (var source in new[] { musicA, musicB, ambienceA, ambienceB })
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

        // Over silence the track fades in (instantly with no fade); otherwise it crossfades.
        public void PlayMusic(AudioClip clip, float fadeSeconds, bool keepPosition = false)
        {
            if (Music.Play(clip, fadeSeconds, keepPosition)) Tick(0f);
        }

        public void PlayAmbience(AudioClip clip, float fadeSeconds, bool keepPosition = false)
        {
            if (Ambience.Play(clip, fadeSeconds, keepPosition)) Tick(0f);
        }

        public void PlaySfx(AudioClip clip, float volumeScale = 1f)
        {
            if (clip == null || sfx == null || !sfx.isActiveAndEnabled) return;
            sfx.PlayOneShot(clip, Mathf.Clamp01(volumeScale));
            LastSfx = clip;
            SfxPlayCount++;
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        // Without Update a fade would freeze halfway, so finish it.
        private void OnDisable() => Tick(float.MaxValue);

        public void Tick(float deltaTime)
        {
            // UI08-VOLUME: the player's music and sounds volumes multiply each channel's scene volume.
            Music.Tick(deltaTime, AudioPreferences.Effective(musicVolume, AudioPreferences.Music, MusicDuck));
            Ambience.Tick(deltaTime, AudioPreferences.Effective(ambienceVolume, AudioPreferences.Sounds, MusicDuck));
            if (sfx != null) sfx.volume = AudioPreferences.Effective(sfxVolume, AudioPreferences.Sounds);
        }

        // Two looping sources; Play swaps which one is current and fades between them.
        private sealed class Channel
        {
            private readonly AudioSource a, b;
            private AudioSource previous;
            private float elapsed, duration;

            public Channel(AudioSource a, AudioSource b)
            {
                this.a = a;
                this.b = b;
            }

            public AudioSource Current { get; private set; }
            public AudioSource Primary => Current != null ? Current : a;
            public bool IsFading => previous != null;

            public bool Play(AudioClip clip, float fadeSeconds, bool keepPosition)
            {
                if (clip == null || a == null || b == null) return false;
                if (Current != null && Current.clip == clip && Current.isPlaying) return false;
                if (previous != null) previous.Stop();
                var outgoing = Current != null && Current.isPlaying ? Current : null;
                var incoming = Current == a ? b : a;
                incoming.clip = clip;
                incoming.volume = 0f;
                incoming.Play();
                if (keepPosition && outgoing != null && outgoing.clip != null)
                    incoming.timeSamples = outgoing.timeSamples % clip.samples;
                Current = incoming;
                previous = outgoing;
                elapsed = 0f;
                duration = Mathf.Max(0f, fadeSeconds);
                return true;
            }

            public void Tick(float deltaTime, float volume)
            {
                elapsed += deltaTime;
                var progress = FadeProgress(elapsed, duration);
                if (Current != null && Current.isPlaying) Current.volume = volume * progress;
                if (previous == null) return;
                previous.volume = volume * (1f - progress);
                if (progress < 1f) return;
                previous.Stop();
                previous = null;
            }
        }
    }
}
