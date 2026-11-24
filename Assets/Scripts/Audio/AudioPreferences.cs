using System;
using UnityEngine;

namespace UltimaChamada.Audio
{
    // UI08-VOLUME (S6-MA-04): the player's volume for music and for sounds (ambience and effects), kept in
    // PlayerPrefs as a preference, not match state. It multiplies each scene's own channel volume.
    public static class AudioPreferences
    {
        public enum Channel { Music, Sounds }

        public const string MusicKey = "ui08.volume.music";
        public const string SoundsKey = "ui08.volume.sounds";

        private static float? music, sounds;

        public static event Action Changed;

        public static float Music
        {
            get => music ??= Load(MusicKey);
            set => Store(ref music, MusicKey, value);
        }

        public static float Sounds
        {
            get => sounds ??= Load(SoundsKey);
            set => Store(ref sounds, SoundsKey, value);
        }

        public static float Get(Channel channel) => channel == Channel.Music ? Music : Sounds;

        public static void Set(Channel channel, float value)
        {
            if (channel == Channel.Music) Music = value;
            else Sounds = value;
        }

        // Scene volume × player volume × duck (pause, video, fade), each kept within 0–1.
        public static float Effective(float sceneVolume, float playerVolume, float duck = 1f)
            => Mathf.Clamp01(sceneVolume) * Mathf.Clamp01(playerVolume) * Mathf.Clamp01(duck);

        // Forgets the cached values, so the next read comes from PlayerPrefs again (tests).
        public static void Reload() => music = sounds = null;

        private static float Load(string key) => Mathf.Clamp01(PlayerPrefs.GetFloat(key, 1f));

        private static void Store(ref float? cache, string key, float value)
        {
            var clamped = Mathf.Clamp01(value);
            if (cache.HasValue && Mathf.Approximately(cache.Value, clamped)) return;
            cache = clamped;
            PlayerPrefs.SetFloat(key, clamped);
            PlayerPrefs.Save();
            Changed?.Invoke();
        }
    }
}
