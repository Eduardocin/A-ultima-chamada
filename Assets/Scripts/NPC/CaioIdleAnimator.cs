using System;
using UnityEngine;

namespace UltimaChamada.NPC
{
    [DisallowMultipleComponent]
    public sealed class CaioIdleAnimator : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private Sprite[] idleFrames = Array.Empty<Sprite>();
        [SerializeField, Min(0.1f)] private float framesPerSecond = 2.5f;
        [SerializeField, Min(0f)] private float restSeconds;

        private float elapsed;
        private int frameIndex;

        public int FrameIndex => frameIndex;
        public bool IsAnimating => isActiveAndEnabled && idleFrames != null && idleFrames.Length > 1;

        private void OnEnable()
        {
            if (targetRenderer == null) targetRenderer = GetComponent<SpriteRenderer>();
            elapsed = -restSeconds;
            frameIndex = 0;
            PresentFrame();
        }

        private void Update()
        {
            if (!targetRenderer || idleFrames == null || idleFrames.Length < 2) return;

            elapsed += Time.deltaTime;
            float frameDuration = 1f / Mathf.Max(0.1f, framesPerSecond);
            while (elapsed >= frameDuration)
            {
                elapsed -= frameDuration;
                frameIndex = (frameIndex + 1) % idleFrames.Length;
                if (frameIndex == 0) elapsed -= restSeconds;
                PresentFrame();
            }
        }

        private void PresentFrame()
        {
            if (targetRenderer && idleFrames != null && idleFrames.Length > 0 && idleFrames[frameIndex])
                targetRenderer.sprite = idleFrames[frameIndex];
        }

        private void OnDisable()
        {
            elapsed = 0f;
            frameIndex = 0;
            PresentFrame();
        }
    }
}
