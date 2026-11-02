using System;
using System.Collections.Generic;
using System.Linq;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.World
{
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(130)]
    public sealed class BlueButterflyFlight : MonoBehaviour
    {
        [Serializable] public struct Butterfly
        {
            public Transform body;
            public Transform leftWing;
            public Transform rightWing;
            public Vector3 home;
            public float phase;
        }

        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private Sprite afterSprite;
        [SerializeField] private UnityEngine.Camera viewCamera;
        [SerializeField] private Butterfly[] butterflies = Array.Empty<Butterfly>();
        [SerializeField] private MeshRenderer[] renderers = Array.Empty<MeshRenderer>();
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        private MeshRenderer[] childRenderers;
        private readonly Dictionary<Transform, Transform[]> wings = new Dictionary<Transform, Transform[]>();

        private void OnEnable() { RefreshBindings(); RefreshPresentation(); }
        private void LateUpdate() => RefreshPresentation();
        private void OnDisable() => SetVisible(false);

        // Resolve only this effect's hierarchy once, including manually duplicated wing parts.
        public void RefreshBindings()
        {
            childRenderers = GetComponentsInChildren<MeshRenderer>(true);
            wings.Clear();
            foreach (var butterfly in butterflies)
                if (butterfly.body)
                    wings[butterfly.body] = butterfly.body.GetComponentsInChildren<Transform>(true)
                        .Where(part => part.name.StartsWith("LeftWing", StringComparison.Ordinal)
                            || part.name.StartsWith("RightWing", StringComparison.Ordinal)).ToArray();
        }

        public void RefreshPresentation()
        {
            bool playing = Application.IsPlaying(gameObject);
            bool after = playing ? state && memory && state.IsRecovered(memory)
                : afterSprite && sourceRenderer && sourceRenderer.sprite == afterSprite;
            bool visible = isActiveAndEnabled && sourceRenderer && sourceRenderer.enabled
                && sourceRenderer.gameObject.activeInHierarchy && after;
            if (playing) visible &= NearCamera();
            SetVisible(visible);
            if (!visible || butterflies == null) return;
            float time = playing ? Time.time : 0f;
            foreach (var butterfly in butterflies)
            {
                if (!butterfly.body || !butterfly.leftWing || !butterfly.rightWing) continue;
                float t = time * .7f + butterfly.phase;
                butterfly.body.localPosition = butterfly.home + new Vector3(
                    Mathf.Sin(t) * .65f, Mathf.Sin(t * 1.7f) * .35f + Mathf.Sin(t * 4f) * .045f, 0f);
                butterfly.body.localRotation = Quaternion.Euler(0f, 0f, Mathf.Cos(t) * 24f);
                float flap = playing ? .18f + .82f * Mathf.Abs(Mathf.Sin(time * 12f + butterfly.phase)) : .9f;
                butterfly.leftWing.localScale = butterfly.rightWing.localScale = new Vector3(flap, 1f, 1f);
                if (wings.TryGetValue(butterfly.body, out var parts))
                    foreach (var part in parts) if (part) part.localScale = new Vector3(flap, part.localScale.y, part.localScale.z);
            }
            int order = WorldDepthOrder.CalculateOrder(transform.position.y, 2);
            foreach (var renderer in childRenderers ?? renderers)
                if (renderer) { renderer.sortingLayerID = sourceRenderer.sortingLayerID; renderer.sortingOrder = order; }
        }

        private bool NearCamera()
        {
            if (!viewCamera || !viewCamera.isActiveAndEnabled || !viewCamera.orthographic) return false;
            var delta = transform.position - viewCamera.transform.position;
            return Mathf.Abs(delta.x) <= viewCamera.orthographicSize * viewCamera.aspect + 3f
                && Mathf.Abs(delta.y) <= viewCamera.orthographicSize + 3f;
        }

        private void SetVisible(bool visible)
        {
            var targets = childRenderers ?? renderers;
            if (targets == null) return;
            foreach (var renderer in targets) if (renderer) renderer.enabled = visible;
        }
    }
}
