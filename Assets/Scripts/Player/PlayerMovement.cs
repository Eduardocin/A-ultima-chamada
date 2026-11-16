using UnityEngine;

namespace UltimaChamada.Player
{
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float speed = 3f;
        private Rigidbody2D body;
        private Vector2 moveInput;

        public bool ControlEnabled { get; private set; } = true;

        public static Vector2 CalculateVelocity(Vector2 input, float speed)
            => Vector2.ClampMagnitude(input, 1f) * Mathf.Max(0f, speed);

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Dynamic;
            body.gravityScale = 0f;
            body.freezeRotation = true;
            body.linearDamping = 0f;
            body.interpolation = RigidbodyInterpolation2D.Interpolate;
            body.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        public void SetMoveInput(Vector2 input) => moveInput = Vector2.ClampMagnitude(input, 1f);

        public void SetControlEnabled(bool enabled)
        {
            ControlEnabled = enabled;
            if (!enabled && body != null) body.linearVelocity = Vector2.zero;
        }

        private void FixedUpdate()
        {
            body.linearVelocity = ControlEnabled ? CalculateVelocity(moveInput, speed) : Vector2.zero;
        }

        private void OnDisable()
        {
            moveInput = Vector2.zero;
            if (body != null) body.linearVelocity = Vector2.zero;
        }
    }
}
