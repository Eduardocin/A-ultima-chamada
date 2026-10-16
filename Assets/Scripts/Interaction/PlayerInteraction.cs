using System;
using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    public sealed class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Transform interactionPoint;
        [SerializeField, Min(0f)] private float range = 1.25f;
        [SerializeField] private LayerMask interactionLayers = ~0;
        [SerializeField] private UltimaChamada.UI.InteractionPromptView promptView;
        private readonly List<Collider2D> colliders = new List<Collider2D>();
        private readonly List<MonoBehaviour> components = new List<MonoBehaviour>();
        private readonly Dictionary<MonoBehaviour, float> candidates = new Dictionary<MonoBehaviour, float>();
        private MonoBehaviour current;
        private bool interactionEnabled = true;

        public IInteractable CurrentTarget => current != null ? (IInteractable)current : null;
        public event Action<IInteractable> TargetChanged;

        private void Update() => RefreshTarget();

        public void RefreshTarget()
        {
            if (!isActiveAndEnabled || !interactionEnabled || interactionPoint == null)
            {
                SetCurrent(null);
                return;
            }

            var point = (Vector2)interactionPoint.position;
            var radius = Mathf.Max(0f, range);
            var filter = new ContactFilter2D { useTriggers = true };
            filter.SetLayerMask(interactionLayers);
            colliders.Clear();
            candidates.Clear();
            Physics2D.OverlapCircle(point, radius, filter, colliders);
            foreach (var collider in colliders)
            {
                if (collider == null || !collider.enabled || !collider.gameObject.activeInHierarchy
                    || collider.transform.IsChildOf(transform)) continue;
                var component = Resolve(collider.transform);
                if (component == null || !component.isActiveAndEnabled
                    || !((IInteractable)component).CanInteract) continue;
                var distance = (collider.ClosestPoint(point) - point).sqrMagnitude;
                if (distance > radius * radius) continue;
                if (!candidates.TryGetValue(component, out var previous) || distance < previous)
                    candidates[component] = distance;
            }

            MonoBehaviour best = null;
            var bestDistance = float.PositiveInfinity;
            foreach (var candidate in candidates)
            {
                if (candidate.Value < bestDistance || (candidate.Value == bestDistance
                    && (best == null || candidate.Key == current
                        || (best != current && candidate.Key.GetEntityId() < best.GetEntityId()))))
                {
                    best = candidate.Key;
                    bestDistance = candidate.Value;
                }
            }
            SetCurrent(best);
        }

        private MonoBehaviour Resolve(Transform origin)
        {
            for (var ancestor = origin; ancestor != null; ancestor = ancestor.parent)
            {
                ancestor.GetComponents(components);
                foreach (var component in components)
                    if (component is IInteractable) return component;
            }
            return null;
        }

        public bool TryInteract()
        {
            RefreshTarget();
            if (!isActiveAndEnabled || !interactionEnabled || current == null
                || !current.isActiveAndEnabled || !((IInteractable)current).CanInteract) return false;
            ((IInteractable)current).Interact();
            return true;
        }

        public void SetInteractionEnabled(bool enabled)
        {
            interactionEnabled = enabled;
            if (!enabled) SetCurrent(null);
        }

        private void SetCurrent(MonoBehaviour target)
        {
            // ReferenceEquals distinguishes a destroyed Unity wrapper from an actual null.
            if (!ReferenceEquals(current, target))
            {
                current = target;
                TargetChanged?.Invoke(CurrentTarget);
            }
            if (promptView == null) return;
            var interactable = CurrentTarget;
            if (interactable == null) promptView.Hide();
            else promptView.Show(interactable.Prompt);
        }

        private void OnDisable() => SetCurrent(null);
    }
}
