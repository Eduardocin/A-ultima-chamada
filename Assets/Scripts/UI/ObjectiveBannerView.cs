using UltimaChamada.Investigation;
using UnityEngine;

namespace UltimaChamada.UI
{
    // UI04-HUD: top-left objective banner with per-area overrides, area subtitle, crossfade and icon pulse.
    public sealed class ObjectiveBannerView : MonoBehaviour
    {
        [SerializeField] private InvestigationState state;
        [SerializeField] private MemoryData memory;
        [SerializeField] private TMPro.TMP_Text objectiveLabel;
        [SerializeField] private TMPro.TMP_Text subtitleLabel;
        [SerializeField] private RectTransform iconRect;
        [SerializeField] private string areaSubtitle = "Praça de Aurora · WASD mover · Esc pausa";
        [SerializeField] private string undiscoveredObjective = "Explore a praça e procure fragmentos.";
        [SerializeField] private string readyObjective = "Mostre as pistas ao Caio.";
        [SerializeField] private string recoveredObjective = "Atravesse o portão ao norte, rumo à Cafeteria.";
        [SerializeField] private MemoryData nextMemory;
        [SerializeField] private string nextRecoveredObjective = "Atravesse o portão ao sul, rumo à Torre.";
        [SerializeField, Min(0f)] private float fadeSeconds = 0.15f;
        [SerializeField, Min(0f)] private float pulseSeconds = 0.42f;
        [SerializeField, Min(1f)] private float pulsePeakScale = 1.25f;

        private InvestigationState subscribedState;
        private string lastText;
        private float fadeElapsed;
        private float pulseElapsed;
        private bool animatingFade;
        private bool animatingPulse;

        public static string FormatObjective(
            int found,
            int required,
            bool recovered,
            bool discovered,
            string undiscoveredOverride = null,
            string readyOverride = null,
            string recoveredOverride = null)
        {
            if (!discovered)
            {
                return !string.IsNullOrWhiteSpace(undiscoveredOverride)
                    ? undiscoveredOverride
                    : "Explore a praça e procure fragmentos.";
            }

            if (recovered)
            {
                return !string.IsNullOrWhiteSpace(recoveredOverride)
                    ? recoveredOverride
                    : "Atravesse o portão rumo à próxima área.";
            }

            if (found >= required && required > 0)
            {
                return !string.IsNullOrWhiteSpace(readyOverride)
                    ? readyOverride
                    : "Mostre as pistas ao Caio.";
            }

            return found > 0
                ? $"Continue procurando pistas ({found}/{required})."
                : "Continue procurando pistas.";
        }

        public void Configure(
            InvestigationState state,
            MemoryData memory,
            TMPro.TMP_Text objectiveLabel,
            TMPro.TMP_Text subtitleLabel,
            RectTransform iconRect,
            string areaSubtitle,
            string undiscoveredObjective,
            string readyObjective,
            string recoveredObjective)
        {
            this.state = state;
            this.memory = memory;
            this.objectiveLabel = objectiveLabel;
            this.subtitleLabel = subtitleLabel;
            this.iconRect = iconRect;
            this.areaSubtitle = areaSubtitle ?? "";
            this.undiscoveredObjective = undiscoveredObjective ?? "";
            this.readyObjective = readyObjective ?? "";
            this.recoveredObjective = recoveredObjective ?? "";
            if (isActiveAndEnabled) ResubscribeAndSync();
        }

        private void OnEnable() => ResubscribeAndSync();

        private void OnDisable()
        {
            if (subscribedState != null) subscribedState.Changed -= HandleStateChanged;
            subscribedState = null;
            animatingFade = false;
            animatingPulse = false;
            if (objectiveLabel != null) objectiveLabel.alpha = 1f;
            if (iconRect != null) iconRect.localScale = Vector3.one;
        }

        private void ResubscribeAndSync()
        {
            if (subscribedState != null) subscribedState.Changed -= HandleStateChanged;
            subscribedState = state;
            if (subscribedState != null) subscribedState.Changed += HandleStateChanged;
            if (subtitleLabel != null) subtitleLabel.text = areaSubtitle;
            ApplyObjective(animate: false);
        }

        private void HandleStateChanged() => ApplyObjective(animate: true);

        private void ApplyObjective(bool animate)
        {
            if (state == null || memory == null || objectiveLabel == null) return;
            var next = nextMemory != null && state.IsRecovered(nextMemory)
                ? nextRecoveredObjective
                : FormatObjective(
                state.CountFound(memory),
                memory.RequiredClues.Count,
                state.IsRecovered(memory),
                state.IsDiscovered(memory),
                undiscoveredObjective,
                readyObjective,
                recoveredObjective);

            if (!animate)
            {
                lastText = next;
                objectiveLabel.text = next;
                objectiveLabel.alpha = 1f;
                if (iconRect != null) iconRect.localScale = Vector3.one;
                animatingFade = false;
                animatingPulse = false;
                return;
            }

            if (next == lastText) return;
            lastText = next;
            objectiveLabel.text = next;

            if (fadeSeconds > 0f)
            {
                fadeElapsed = 0f;
                animatingFade = true;
                objectiveLabel.alpha = 0.25f;
            }
            else
            {
                objectiveLabel.alpha = 1f;
                animatingFade = false;
            }

            if (iconRect != null && pulseSeconds > 0f)
            {
                pulseElapsed = 0f;
                animatingPulse = true;
            }
        }

        private void Update() => Tick(Time.unscaledDeltaTime);

        public void Tick(float unscaledDelta)
        {
            var dt = Mathf.Max(0f, unscaledDelta);
            if (animatingFade && objectiveLabel != null)
            {
                fadeElapsed += dt;
                var progress = fadeSeconds > 0f ? Mathf.Clamp01(fadeElapsed / fadeSeconds) : 1f;
                objectiveLabel.alpha = Mathf.Lerp(0.25f, 1f, UiMotion.EaseOutCubic(progress));
                if (progress >= 1f) animatingFade = false;
            }

            if (animatingPulse && iconRect != null)
            {
                pulseElapsed += dt;
                var progress = pulseSeconds > 0f ? Mathf.Clamp01(pulseElapsed / pulseSeconds) : 1f;
                var scale = UiMotion.PopScale(progress, pulsePeakScale);
                iconRect.localScale = new Vector3(scale, scale, 1f);
                if (progress >= 1f)
                {
                    iconRect.localScale = Vector3.one;
                    animatingPulse = false;
                }
            }
        }
    }
}
