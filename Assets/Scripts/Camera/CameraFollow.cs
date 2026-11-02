using UnityEngine;

namespace UltimaChamada.Camera
{
    public sealed class CameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Vector2 offset;
        [SerializeField] private bool useRoomBounds;
        [SerializeField] private Rect roomBounds;
        private UnityEngine.Camera viewCamera;
        private float initialZ;

        private void Awake()
        {
            initialZ = transform.position.z;
            viewCamera = GetComponent<UnityEngine.Camera>();
        }

        public void SetTarget(Transform target) => this.target = target;

        public void SetRoomBounds(Rect bounds)
        {
            roomBounds = bounds;
            useRoomBounds = true;
        }

        public void ClearRoomBounds() => useRoomBounds = false;

        public static Vector2 ClampToRoom(Vector2 desired, Rect room, float halfHeight, float aspect)
        {
            var halfWidth = halfHeight * aspect;
            return new Vector2(
                room.width <= 2f * halfWidth ? room.center.x : Mathf.Clamp(desired.x, room.xMin + halfWidth, room.xMax - halfWidth),
                room.height <= 2f * halfHeight ? room.center.y : Mathf.Clamp(desired.y, room.yMin + halfHeight, room.yMax - halfHeight));
        }

        private void LateUpdate()
        {
            if (target == null) return;

            var position = (Vector2)target.position + offset;
            if (useRoomBounds && viewCamera != null && viewCamera.orthographic)
                position = ClampToRoom(position, roomBounds, viewCamera.orthographicSize, viewCamera.aspect);
            transform.position = new Vector3(position.x, position.y, initialZ);
        }
    }
}
