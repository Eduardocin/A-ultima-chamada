using UnityEngine;

namespace UltimaChamada.Investigation
{
    [ExecuteAlways, DisallowMultipleComponent, DefaultExecutionOrder(140)]
    public sealed class ClueAura : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private ClueData clue;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private MeshRenderer halo;
        [SerializeField] private SpriteRenderer paperMarker;

        private void OnEnable() => RefreshPresentation();
        private void LateUpdate() => RefreshPresentation();
        private void OnDisable() => Show(false);

        public void RefreshPresentation()
        {
            bool visible = isActiveAndEnabled && state && clue && targetRenderer
                && targetRenderer.enabled && targetRenderer.gameObject.activeInHierarchy && !state.HasClue(clue);
            Show(visible);
            if (!visible || !halo) return;
            float pulse = Application.IsPlaying(gameObject) ? 1f + Mathf.Sin(Time.time * 2.4f) * .055f : 1f;
            halo.transform.localScale = Vector3.one * pulse;
            halo.sortingLayerID = targetRenderer.sortingLayerID;
            halo.sortingOrder = targetRenderer.sortingOrder - 1;
            if (paperMarker)
            {
                paperMarker.sortingLayerID = targetRenderer.sortingLayerID;
                paperMarker.sortingOrder = targetRenderer.sortingOrder + 1;
            }
        }

        private void Show(bool visible)
        {
            if (halo) halo.enabled = visible;
            if (paperMarker) paperMarker.enabled = visible;
        }
    }
}
