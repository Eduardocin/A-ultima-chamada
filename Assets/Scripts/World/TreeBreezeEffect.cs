using UnityEngine;

namespace UltimaChamada.World
{
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(120)]
    public sealed class TreeBreezeEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private Sprite beforeSprite;
        [SerializeField] private Sprite afterSprite;
        [SerializeField] private ParticleSystem petals;
        [SerializeField] private UnityEngine.Camera viewCamera;
        [SerializeField, Min(0f)] private float beforeDisplacement = .0225f;
        [SerializeField, Min(0f)] private float afterDisplacement = .045f;
        [SerializeField] private float phaseOffset;
        [SerializeField, Min(.1f)] private float windSpeed = 1f;

        private static readonly int BreezeUv = Shader.PropertyToID("_BreezeUv");
        private static readonly int BreezeTime = Shader.PropertyToID("_BreezeTime");
        private static readonly int TreeUvRect = Shader.PropertyToID("_TreeUvRect");
        private MaterialPropertyBlock properties;
        private Sprite cachedSprite;
        private Vector4 uvRect;
        private ParticleSystem cachedPetals;
        private ParticleSystemRenderer petalRenderer;

        private void OnEnable() => RefreshPresentation();
        private void LateUpdate() => RefreshPresentation();
        private void OnDisable()
        {
            SetWind(0f, 0f);
            StopPetals();
        }

        public void RefreshPresentation()
        {
            if (cachedPetals && cachedPetals != petals)
                cachedPetals.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            bool playing = Application.IsPlaying(gameObject);
            bool valid = isActiveAndEnabled && sourceRenderer && sourceRenderer.enabled
                && sourceRenderer.gameObject.activeInHierarchy && beforeSprite && afterSprite
                && (sourceRenderer.sprite == beforeSprite || sourceRenderer.sprite == afterSprite);
            if (!valid)
            {
                SetWind(0f, 0f);
                StopPetals();
                return;
            }

            bool after = sourceRenderer.sprite == afterSprite;
            var sprite = sourceRenderer.sprite;
            if (cachedSprite != sprite)
            {
                cachedSprite = sprite;
                // These scene sprites are unpacked; normalize the source rectangle instead of assuming texture dimensions.
                var rect = sprite.rect;
                uvRect = new Vector4(rect.x / sprite.texture.width, rect.y / sprite.texture.height,
                    rect.width / sprite.texture.width, rect.height / sprite.texture.height);
            }
            float width = sprite.rect.width / sprite.pixelsPerUnit * Mathf.Abs(sourceRenderer.transform.lossyScale.x);
            float displacement = after ? afterDisplacement : beforeDisplacement;
            SetWind(playing && width > 0f ? displacement / width : 0f,
                playing ? Time.time * windSpeed + phaseOffset : 0f);

            if (petals)
            {
                if (cachedPetals != petals)
                {
                    cachedPetals = petals;
                    petalRenderer = petals.GetComponent<ParticleSystemRenderer>();
                }
                if (petalRenderer)
                {
                    petalRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
                    petalRenderer.sortingOrder = sourceRenderer.sortingOrder + 1;
                }
                if (playing && after && IsNearView())
                {
                    if (!petals.isPlaying) petals.Play(false);
                }
                else StopPetals();
            }
        }

        private bool IsNearView()
        {
            if (!viewCamera || !viewCamera.isActiveAndEnabled || !viewCamera.orthographic) return false;
            // The plaza camera is axis-aligned and orthographic; a small margin avoids edge popping.
            var center = viewCamera.transform.position;
            float halfHeight = viewCamera.orthographicSize + .5f;
            float halfWidth = viewCamera.orthographicSize * viewCamera.aspect + .5f;
            var bounds = sourceRenderer.bounds;
            return bounds.max.x >= center.x - halfWidth && bounds.min.x <= center.x + halfWidth
                && bounds.max.y >= center.y - halfHeight && bounds.min.y <= center.y + halfHeight;
        }

        private void SetWind(float displacement, float time)
        {
            if (!sourceRenderer) return;
            if (properties == null) properties = new MaterialPropertyBlock();
            sourceRenderer.GetPropertyBlock(properties);
            properties.SetFloat(BreezeUv, displacement);
            properties.SetFloat(BreezeTime, time);
            properties.SetVector(TreeUvRect, uvRect);
            sourceRenderer.SetPropertyBlock(properties);
        }

        private void StopPetals()
        {
            if (petals && (petals.isPlaying || petals.particleCount > 0))
                petals.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        }
    }
}
