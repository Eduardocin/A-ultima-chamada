using UnityEngine;

namespace UltimaChamada.UI
{
    // Pure deterministic helpers for lightweight uGUI micro-animations (unscaled time).
    public static class UiMotion
    {
        public static float EaseOutCubic(float t)
        {
            var clamped = Mathf.Clamp01(t);
            var inv = 1f - clamped;
            return 1f - inv * inv * inv;
        }

        public static float Advance(float current, float target, float unscaledDelta, float duration)
        {
            if (duration <= 0f) return target;
            var step = Mathf.Max(0f, unscaledDelta) / duration;
            return Mathf.MoveTowards(current, target, step);
        }

        // Smooth single-pulse scale that rises from 1 to peak and settles back to 1 over progress [0,1].
        public static float PopScale(float progress, float peak)
        {
            var clamped = Mathf.Clamp01(progress);
            var wave = Mathf.Sin(clamped * Mathf.PI);
            return Mathf.Lerp(1f, peak, wave);
        }

        public static float BobOffset(float time, float amplitude, float cyclesPerSecond)
            => Mathf.Sin(time * cyclesPerSecond * Mathf.PI * 2f) * amplitude;

        public static float Pulse01(float time, float periodSeconds)
        {
            if (periodSeconds <= 0f) return 0f;
            return 0.5f - 0.5f * Mathf.Cos((time / periodSeconds) * Mathf.PI * 2f);
        }
    }
}
