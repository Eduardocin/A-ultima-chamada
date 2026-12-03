using UnityEngine;

namespace UltimaChamada.Investigation
{
    // Before/after presentation driven by the investigation state (S04-TRANS).
    public sealed class StateSpriteSwap : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite afterSprite;

        private void OnEnable()
        {
            if (state == null) return;
            state.PresentationChanged += OnRecovered;
            Apply();
        }

        private void OnDisable()
        {
            if (state != null) state.PresentationChanged -= OnRecovered;
        }

        private void OnRecovered(MemoryData recovered)
        {
            if (recovered == memory) Apply();
        }

        private void Apply()
        {
            if (spriteRenderer != null && afterSprite != null && state.IsPresented(memory)) spriteRenderer.sprite = afterSprite;
        }
    }
}
