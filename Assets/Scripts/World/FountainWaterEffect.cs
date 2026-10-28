using UnityEngine;
using UnityEngine.Rendering;

namespace UltimaChamada.World
{
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(100)]
    public sealed class FountainWaterEffect : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private Sprite afterSprite;
        [SerializeField] private SortingGroup sortingGroup;
        [SerializeField] private GameObject visualsRoot;
        [SerializeField] private SpriteRenderer[] overlayRenderers;
        [SerializeField] private ParticleSystem[] particles;

        private void OnEnable() => RefreshPresentation();
        private void LateUpdate() => RefreshPresentation();
        private void OnDisable()
        {
            HideWater();
            if (sortingGroup) sortingGroup.enabled = false;
        }

        public void RefreshPresentation()
        {
            bool ready = isActiveAndEnabled && sourceRenderer && afterSprite && sortingGroup && visualsRoot
                && overlayRenderers != null && overlayRenderers.Length > 0 && particles != null && particles.Length > 0;
            if (ready)
            {
                foreach (var overlay in overlayRenderers) if (!overlay) ready = false;
                foreach (var emitter in particles) if (!emitter) ready = false;
            }
            if (!ready)
            {
                HideWater();
                if (sortingGroup) sortingGroup.enabled = false;
                return;
            }

            // The source keeps its depth rule; the group makes all water share its external depth.
            sortingGroup.enabled = true;
            sortingGroup.sortingLayerID = sourceRenderer.sortingLayerID;
            sortingGroup.sortingOrder = sourceRenderer.sortingOrder;
            for (int i = 0; i < overlayRenderers.Length; i++)
            {
                var overlay = overlayRenderers[i];
                overlay.sprite = afterSprite;
                overlay.sortingLayerID = sourceRenderer.sortingLayerID;
                overlay.sortingOrder = sourceRenderer.sortingOrder + i + 1;
            }
            foreach (var emitter in particles)
            {
                var renderer = emitter.GetComponent<ParticleSystemRenderer>();
                renderer.sortingLayerID = sourceRenderer.sortingLayerID;
                renderer.sortingOrder = sourceRenderer.sortingOrder + overlayRenderers.Length + 1;
            }
            if (sourceRenderer.sprite != afterSprite)
            {
                HideWater();
                return;
            }
            if (!visualsRoot.activeSelf) visualsRoot.SetActive(true);
            if (Application.IsPlaying(gameObject))
                foreach (var emitter in particles) if (!emitter.isPlaying) emitter.Play(true);
        }

        private void HideWater()
        {
            if (particles != null)
                foreach (var emitter in particles)
                    if (emitter && (emitter.isPlaying || emitter.particleCount > 0))
                        emitter.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            if (visualsRoot && visualsRoot.activeSelf) visualsRoot.SetActive(false);
        }
    }
}
