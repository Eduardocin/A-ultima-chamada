using UnityEngine;

namespace UltimaChamada.Camera
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset;
        private float initialZ;

        private void Awake()
        {
            initialZ = transform.position.z;
        }

        public void SetTarget(Transform target) => this.target = target;

        private void LateUpdate()
        {
            if (target == null) return;

            var targetPosition = target.position;
            transform.position = new Vector3(
                targetPosition.x + offset.x,
                targetPosition.y + offset.y,
                initialZ);
        }
    }
}
