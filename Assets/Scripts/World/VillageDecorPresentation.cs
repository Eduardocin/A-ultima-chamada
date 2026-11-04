using System;
using UnityEngine;
using UnityEngine.Rendering.Universal;

namespace UltimaChamada.World
{
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(110)]
    public sealed class VillageDecorPresentation : MonoBehaviour
    {
        [Serializable]
        public struct Binding
        {
            public SpriteRenderer renderer;
            public Sprite before;
            public Sprite after;
            public Light2D light;
        }

        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private Sprite afterSprite;
        [SerializeField] private Binding[] bindings;

        private void OnEnable() => RefreshPresentation();
        private void LateUpdate() => RefreshPresentation();
        private void OnDisable() => Apply(false);

        public void RefreshPresentation()
        {
            bool after = isActiveAndEnabled && sourceRenderer && sourceRenderer.enabled
                && sourceRenderer.gameObject.activeInHierarchy && afterSprite && sourceRenderer.sprite == afterSprite;
            Apply(after);
        }

        private void Apply(bool after)
        {
            if (bindings == null) return;
            foreach (var binding in bindings)
            {
                bool valid = binding.renderer && binding.before && binding.after;
                if (binding.renderer)
                {
                    var sprite = after && valid ? binding.after : binding.before;
                    if (sprite && binding.renderer.sprite != sprite) binding.renderer.sprite = sprite;
                }
                if (binding.light)
                    binding.light.enabled = after && valid && binding.renderer.enabled && binding.renderer.gameObject.activeInHierarchy;
            }
        }
    }
}
