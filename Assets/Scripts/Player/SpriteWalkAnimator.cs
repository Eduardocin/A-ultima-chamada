using UnityEngine;

namespace UltimaChamada.Player
{
    // Presentation only: reads the body velocity and swaps sprite frames; never drives movement.
    public sealed class SpriteWalkAnimator : MonoBehaviour
    {
        public enum Facing { Down, Left, Right, Up }

        [SerializeField] private Rigidbody2D body;
        [SerializeField] private SpriteRenderer spriteRenderer;
        [SerializeField] private Sprite[] down;
        [SerializeField] private Sprite[] left;
        [SerializeField] private Sprite[] right;
        [SerializeField] private Sprite[] up;
        [SerializeField, Min(0.1f)] private float framesPerSecond = 8f;
        [SerializeField, Min(0f)] private float movingThreshold = 0.05f;

        private Facing facing = Facing.Down;
        private float time;

        public static Facing SelectFacing(Vector2 velocity, Facing current)
        {
            if (velocity.sqrMagnitude < 0.0001f) return current;
            if (Mathf.Abs(velocity.x) > Mathf.Abs(velocity.y)) return velocity.x < 0f ? Facing.Left : Facing.Right;
            if (Mathf.Abs(velocity.y) > Mathf.Abs(velocity.x)) return velocity.y < 0f ? Facing.Down : Facing.Up;
            // Pure diagonal: keep the current axis when it still matches, otherwise prefer horizontal.
            var horizontal = velocity.x < 0f ? Facing.Left : Facing.Right;
            var vertical = velocity.y < 0f ? Facing.Down : Facing.Up;
            return current == vertical ? vertical : horizontal;
        }

        // Every walking frame of the generated sheets lifts the same leg (viewer's left in the front/back rows), so a plain
        // 0-1-2-3 loop looked like one-legged walking. Front/back alternate by mirroring the stride frame around its pivot;
        // side views alternate stride and passing frames, since mirroring would reverse the direction.
        public static (int frame, bool flip) WalkStep(Facing facing, int step)
        {
            step = ((step % 4) + 4) % 4;
            if (facing == Facing.Down || facing == Facing.Up)
                return step == 0 ? (1, false) : step == 2 ? (1, true) : (0, false);
            return step == 0 ? (1, false) : step == 2 ? (2, false) : (3, false);
        }

        private Sprite[] Frames(Facing value) => value switch
        {
            Facing.Left => left,
            Facing.Right => right,
            Facing.Up => up,
            _ => down
        };

        private void LateUpdate()
        {
            if (body == null || spriteRenderer == null) return;
            var velocity = body.linearVelocity;
            var moving = velocity.magnitude > movingThreshold;
            facing = SelectFacing(moving ? velocity : Vector2.zero, facing);
            var frames = Frames(facing);
            if (frames == null || frames.Length == 0) return;
            if (!moving)
            {
                time = 0f;
                spriteRenderer.flipX = false;
                spriteRenderer.sprite = frames[0];
                return;
            }
            time += Time.deltaTime * framesPerSecond;
            var (frame, flip) = WalkStep(facing, Mathf.FloorToInt(time));
            spriteRenderer.sprite = frames[Mathf.Min(frame, frames.Length - 1)];
            spriteRenderer.flipX = flip;
        }
    }
}
