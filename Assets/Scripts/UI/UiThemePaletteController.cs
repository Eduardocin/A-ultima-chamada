using UltimaChamada.Investigation;
using UnityEngine;
using UnityEngine.UI;

namespace UltimaChamada.UI
{
    // UI04-THEME: smoothly shifts HUD borders and accents from Before (purple/lavender) to After (gold).
    public sealed class UiThemePaletteController : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private Graphic[] panelBorders = System.Array.Empty<Graphic>();
        [SerializeField] private Graphic[] highlightBorders = System.Array.Empty<Graphic>();
        [SerializeField] private Graphic[] accentGraphics = System.Array.Empty<Graphic>();
        [SerializeField, Min(0f)] private float transitionSeconds = 0.7f;

        private InvestigationState subscribedState;
        private float targetWeight;

        public float AfterWeight { get; private set; }

        public void Configure(
            InvestigationState state,
            MemoryData memory,
            Graphic[] panelBorders,
            Graphic[] highlightBorders,
            Graphic[] accentGraphics,
            float transitionSeconds = 0.7f)
        {
            this.state = state;
            this.memory = memory;
            this.panelBorders = panelBorders ?? System.Array.Empty<Graphic>();
            this.highlightBorders = highlightBorders ?? System.Array.Empty<Graphic>();
            this.accentGraphics = accentGraphics ?? System.Array.Empty<Graphic>();
            this.transitionSeconds = Mathf.Max(0f, transitionSeconds);
            if (isActiveAndEnabled) ResubscribeAndSync();
        }

        private void OnEnable() => ResubscribeAndSync();

        private void OnDisable()
        {
            if (subscribedState != null)
            {
                subscribedState.PresentationChanged -= OnMemoryRecovered;
                subscribedState.Changed -= OnStateChanged;
            }
            subscribedState = null;
        }

        private void ResubscribeAndSync()
        {
            if (subscribedState != null)
            {
                subscribedState.PresentationChanged -= OnMemoryRecovered;
                subscribedState.Changed -= OnStateChanged;
            }
            subscribedState = state;
            if (subscribedState != null)
            {
                subscribedState.PresentationChanged += OnMemoryRecovered;
                subscribedState.Changed += OnStateChanged;
            }

            targetWeight = IsRecovered() ? 1f : 0f;
            AfterWeight = targetWeight;
            ApplyColors(AfterWeight);
        }

        private bool IsRecovered() => state != null && memory != null && state.IsPresented(memory);

        private void OnMemoryRecovered(MemoryData recovered)
        {
            if (recovered == memory) targetWeight = 1f;
        }

        private void OnStateChanged() => targetWeight = IsRecovered() ? 1f : 0f;

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            if (Mathf.Approximately(AfterWeight, targetWeight)) return;
            AfterWeight = UiMotion.Advance(AfterWeight, targetWeight, unscaledDelta, transitionSeconds);
            ApplyColors(AfterWeight);
        }

        private void ApplyColors(float weight)
        {
            Apply(panelBorders, UiThemePalette.PanelBorder(weight));
            Apply(highlightBorders, UiThemePalette.HighlightBorder(weight));
            Apply(accentGraphics, UiThemePalette.Accent(weight));
        }

        private static void Apply(Graphic[] targets, Color color)
        {
            if (targets == null) return;
            for (var i = 0; i < targets.Length; i++)
                if (targets[i] != null) targets[i].color = color;
        }
    }
}
