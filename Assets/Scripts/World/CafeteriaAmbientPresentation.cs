using System;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.World
{
    [ExecuteAlways, DefaultExecutionOrder(-140), DisallowMultipleComponent]
    public sealed class CafeteriaAmbientPresentation : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private TowerSpriteSequence[] layers = Array.Empty<TowerSpriteSequence>();
        [SerializeField] private SpriteRenderer[] staticSources = Array.Empty<SpriteRenderer>();
        private InvestigationState subscribedState;
        private bool presentedAfter;
        private float elapsed;

        public void Configure(InvestigationState stateRef, MemoryData memoryRef,
            TowerSpriteSequence[] layerRefs, SpriteRenderer[] sourceRefs)
        {
            var nextLayers = layerRefs ?? Array.Empty<TowerSpriteSequence>();
            var nextSources = sourceRefs ?? Array.Empty<SpriteRenderer>();
            if (nextLayers.Length != nextSources.Length)
                throw new ArgumentException("Layers and static sources must have matching lengths.");
            Unsubscribe();
            Restore();
            state = stateRef; memory = memoryRef;
            layers = (TowerSpriteSequence[])nextLayers.Clone();
            staticSources = (SpriteRenderer[])nextSources.Clone();
            elapsed = 0f; presentedAfter = false;
            Subscribe();
            RefreshPresentation();
        }

        private bool IsAfter => isActiveAndEnabled && state && memory && state.IsPresented(memory);
        private void Subscribe()
        {
            if (!isActiveAndEnabled || !state) return;
            subscribedState = state;
            subscribedState.PresentationChanged += OnRecovered;
        }
        private void Unsubscribe()
        {
            if (subscribedState) subscribedState.PresentationChanged -= OnRecovered;
            subscribedState = null;
        }
        private void OnEnable()
        {
            elapsed = 0f; presentedAfter = false;
            Subscribe(); RefreshPresentation();
        }
        private void OnDisable()
        {
            Unsubscribe(); Restore();
            elapsed = 0f; presentedAfter = false;
        }
        private void OnRecovered(MemoryData recovered)
        {
            if (recovered == memory) RefreshPresentation();
        }
        private void Restore()
        {
            foreach (var layer in layers) if (layer) layer.SetVisible(false);
            foreach (var source in staticSources) if (source) source.enabled = true;
        }
        public void RefreshPresentation()
        {
            bool after = IsAfter;
            if (!after) { Restore(); presentedAfter = false; elapsed = 0f; return; }
            if (!presentedAfter) elapsed = 0f;
            presentedAfter = true;
            EvaluateAt(elapsed);
        }
        public void EvaluateAt(float elapsedSeconds)
        {
            if (!IsAfter) { Restore(); return; }
            elapsed = float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds)
                ? 0f : Mathf.Max(0f, elapsedSeconds);
            for (int i = 0; i < layers.Length; i++)
            {
                var layer = layers[i];
                bool visible = false;
                if (layer)
                {
                    layer.EvaluateAt(elapsed);
                    layer.SetVisible(true);
                    var renderer = layer.GetComponent<SpriteRenderer>();
                    visible = renderer && renderer.enabled;
                }
                if (i < staticSources.Length && staticSources[i]) staticSources[i].enabled = !visible;
            }
        }
        private void Update()
        {
            if (!Application.isPlaying) return;
            RefreshPresentation();
            if (presentedAfter) EvaluateAt(elapsed + Time.deltaTime);
        }
    }
}
