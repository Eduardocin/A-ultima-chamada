using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class TargetHighlight : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer sourceRenderer;
        [SerializeField] private SpriteRenderer overlayRenderer;
        [SerializeField] private Color glowColor = new Color(1f, 0.84f, 0.25f, 0.28f);

        public bool IsHighlighted { get; private set; }

        private void OnEnable()
        {
            IsHighlighted = false;
            Synchronize();
        }

        private void LateUpdate() => Synchronize();

        public void SetHighlighted(bool highlighted)
        {
            IsHighlighted = highlighted;
            Synchronize();
        }

        private void OnDisable()
        {
            IsHighlighted = false;
            if (overlayRenderer != null && overlayRenderer != sourceRenderer)
                overlayRenderer.enabled = false;
        }

        private void Synchronize()
        {
            if (overlayRenderer == null || overlayRenderer == sourceRenderer) return;
            var visible = isActiveAndEnabled && IsHighlighted && sourceRenderer != null
                && sourceRenderer.enabled && sourceRenderer.gameObject.activeInHierarchy
                && sourceRenderer.sprite != null;
            if (!visible)
            {
                overlayRenderer.enabled = false;
                return;
            }

            overlayRenderer.sprite = sourceRenderer.sprite;
            overlayRenderer.flipX = sourceRenderer.flipX;
            overlayRenderer.flipY = sourceRenderer.flipY;
            overlayRenderer.drawMode = sourceRenderer.drawMode;
            overlayRenderer.size = sourceRenderer.size;
            overlayRenderer.sortingLayerID = sourceRenderer.sortingLayerID;
            overlayRenderer.sortingOrder = sourceRenderer.sortingOrder + 1;
            overlayRenderer.color = glowColor;
            overlayRenderer.enabled = true;
        }
    }
}
