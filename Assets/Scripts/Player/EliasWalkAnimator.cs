using System;
using UnityEngine;

namespace UltimaChamada.Player
{
    /// <summary>Sprite presentation driven by actual physics displacement, without moving the player.</summary>
    [DisallowMultipleComponent]
    public sealed class EliasWalkAnimator : MonoBehaviour
    {
        public enum FacingDirection { Down, Left, Right, Up }

        [Serializable]
        public sealed class DirectionSprites
        {
            public Sprite idle;
            public Sprite[] walk = new Sprite[4];
        }

        [SerializeField] private Rigidbody2D body;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField] private DirectionSprites down = new DirectionSprites();
        [SerializeField] private DirectionSprites left = new DirectionSprites();
        [SerializeField] private DirectionSprites right = new DirectionSprites();
        [SerializeField] private DirectionSprites up = new DirectionSprites();
        [SerializeField] private FacingDirection initialFacing = FacingDirection.Down;

        // Four phases per 2.5 world units: 8 frames/s at the existing speed of 5 units/s.
        private const float FramesPerUnit = 1.6f;
        private const float MinimumStepDistance = .0005f;
        private Vector2 previousPosition;
        private float phase;

        public FacingDirection Facing { get; private set; } = FacingDirection.Down;
        public bool IsWalking { get; private set; }
        public int FrameIndex => IsWalking ? Mathf.FloorToInt(phase) : 0;

        private void OnEnable()
        {
            Facing = initialFacing;
            previousPosition = body ? body.position : Vector2.zero;
            phase = 0;
            IsWalking = false;
            Present();
        }

        private void FixedUpdate()
        {
            if (!body) return;
            var displacement = body.position - previousPosition;
            previousPosition = body.position;
            float distance = displacement.magnitude;
            IsWalking = distance > MinimumStepDistance;
            if (!IsWalking) { phase = 0; return; }

            var next = ResolveFacing(displacement);
            if (next != Facing) phase = 0;
            Facing = next;
            phase = (phase + distance * FramesPerUnit) % 4;
        }

        private FacingDirection ResolveFacing(Vector2 displacement)
        {
            float x = Mathf.Abs(displacement.x), y = Mathf.Abs(displacement.y);
            bool horizontal = x > y;
            // Physics float rounding must not turn a diagonal tie into alternating directions.
            if (Mathf.Abs(x - y) <= Mathf.Max(x, y) * .001f)
                horizontal = Facing == FacingDirection.Left || Facing == FacingDirection.Right;
            return horizontal ? (displacement.x < 0 ? FacingDirection.Left : FacingDirection.Right)
                : (displacement.y < 0 ? FacingDirection.Down : FacingDirection.Up);
        }

        private void LateUpdate() => Present();

        private void Present()
        {
            if (!targetRenderer) return;
            var sprites = Facing == FacingDirection.Left ? left : Facing == FacingDirection.Right ? right
                : Facing == FacingDirection.Up ? up : down;
            if (sprites == null) return;
            var sprite = sprites.idle;
            if (IsWalking && sprites.walk != null && sprites.walk.Length == 4)
                sprite = sprites.walk[FrameIndex];
            if (sprite && targetRenderer.sprite != sprite) targetRenderer.sprite = sprite;
        }

        private void OnDisable()
        {
            phase = 0;
            IsWalking = false;
            Present();
        }
    }
}
