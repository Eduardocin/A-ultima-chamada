using System;
using UnityEngine;

namespace UltimaChamada.World
{
    [DisallowMultipleComponent]
    public sealed class TowerSpriteSequence : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private Sprite[] frames = Array.Empty<Sprite>();
        [SerializeField] private float framesPerSecond = 8f;
        [SerializeField] private float phaseSeconds;
        public int FrameIndex { get; private set; }

        private bool IsValid
        {
            get
            {
                if (!targetRenderer || frames == null || frames.Length == 0 || framesPerSecond <= 0f
                    || float.IsNaN(framesPerSecond) || float.IsInfinity(framesPerSecond)
                    || float.IsNaN(phaseSeconds) || float.IsInfinity(phaseSeconds)) return false;
                foreach (var frame in frames) if (!frame) return false;
                return true;
            }
        }

        public bool Configure(SpriteRenderer target, Sprite[] frameSprites, float fps, float phase = 0f)
        {
            if (targetRenderer) targetRenderer.enabled = false;
            targetRenderer = target;
            frames = frameSprites;
            framesPerSecond = fps;
            phaseSeconds = phase;
            FrameIndex = 0;
            SetVisible(false);
            EvaluateAt(0f);
            return IsValid;
        }

        public void SetVisible(bool visible)
        {
            if (targetRenderer) targetRenderer.enabled = visible && IsValid && isActiveAndEnabled;
        }

        public void EvaluateAt(float elapsedSeconds)
        {
            if (!IsValid) { SetVisible(false); return; }
            if (float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds)) elapsedSeconds = 0f;
            double ticks = Math.Floor(Math.Max(0d, (double)elapsedSeconds + phaseSeconds) * framesPerSecond);
            FrameIndex = (int)(ticks % frames.Length);
            targetRenderer.sprite = frames[FrameIndex];
        }

        private void OnDisable() => SetVisible(false);
    }
}
