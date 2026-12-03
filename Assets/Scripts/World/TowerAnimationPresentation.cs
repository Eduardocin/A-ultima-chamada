using System;
using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.World
{
    [ExecuteAlways, DefaultExecutionOrder(-150), DisallowMultipleComponent]
    public sealed class TowerAnimationPresentation : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private TowerSpriteSequence[] sequences = Array.Empty<TowerSpriteSequence>();
        [SerializeField] private Renderer[] materialTargets = Array.Empty<Renderer>();
        [SerializeField] private Texture[] beforeTextures = Array.Empty<Texture>();
        [SerializeField] private Texture[] afterTextures = Array.Empty<Texture>();
        private InvestigationState subscribedState;
        private bool hasPresentation;
        private bool presentedAfter;
        private float elapsed;

        public void Configure(InvestigationState stateRef, MemoryData memoryRef, TowerSpriteSequence[] sequenceRefs)
        {
            Unsubscribe();
            Hide();
            state = stateRef;
            memory = memoryRef;
            sequences = sequenceRefs ?? Array.Empty<TowerSpriteSequence>();
            hasPresentation = false;
            Subscribe();
            RefreshPresentation();
        }

        private void OnEnable()
        {
            hasPresentation = false;
            Subscribe();
            RefreshPresentation();
        }
        private void OnDisable()
        {
            Unsubscribe();
            Hide();
            hasPresentation = false;
            presentedAfter = false;
            elapsed = 0f;
            ApplyMaterials(false);
        }
        public void ConfigureMaterials(Renderer[] targets, Texture[] before, Texture[] after)
        {
            if (targets == null || before == null || after == null || targets.Length != before.Length || targets.Length != after.Length)
                throw new ArgumentException("Material presentation arrays must have matching lengths.");
            ApplyMaterials(false);
            materialTargets = targets;
            beforeTextures = before;
            afterTextures = after;
            hasPresentation = false;
            RefreshPresentation();
        }
        private void ApplyMaterials(bool after)
        {
            var textures = after ? afterTextures : beforeTextures;
            if (materialTargets == null || textures == null) return;
            var block = new MaterialPropertyBlock();
            for (int i=0;i<materialTargets.Length && i<textures.Length;i++)
            {
                if (!materialTargets[i] || !textures[i]) continue;
                materialTargets[i].GetPropertyBlock(block);
                block.SetTexture("_MainTex", textures[i]);
                materialTargets[i].SetPropertyBlock(block);
                block.Clear();
            }
        }
        private void Subscribe()
        {
            if (!isActiveAndEnabled || !state || subscribedState == state) return;
            subscribedState = state;
            subscribedState.PresentationChanged += OnRecovered;
        }
        private void Unsubscribe()
        {
            if (subscribedState) subscribedState.PresentationChanged -= OnRecovered;
            subscribedState = null;
        }
        private void OnRecovered(MemoryData recovered) { if (recovered == memory) RefreshPresentation(); }
        private void Hide()
        {
            if (sequences == null) return;
            foreach (var sequence in sequences) if (sequence) sequence.SetVisible(false);
        }

        public void RefreshPresentation()
        {
            bool after = isActiveAndEnabled && state && memory && state.IsPresented(memory);
            if (hasPresentation && after == presentedAfter) return;
            hasPresentation = true;
            presentedAfter = after;
            elapsed = 0f;
            ApplyMaterials(after);
            EvaluateAt(0f);
        }

        public void EvaluateAt(float elapsedSeconds)
        {
            if (!isActiveAndEnabled || !state || !memory || !state.IsPresented(memory)) { Hide(); return; }
            elapsed = float.IsNaN(elapsedSeconds) || float.IsInfinity(elapsedSeconds) ? 0f : Mathf.Max(0f, elapsedSeconds);
            foreach (var sequence in sequences)
            {
                if (!sequence) continue;
                sequence.EvaluateAt(elapsed);
                sequence.SetVisible(true);
            }
        }
        private void Update()
        {
            RefreshPresentation();
            if (Application.isPlaying && presentedAfter) EvaluateAt(elapsed + Time.deltaTime);
        }
    }
}
