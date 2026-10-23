using UnityEngine;
namespace UltimaChamada.Camera
{
    [RequireComponent(typeof(UnityEngine.Camera))]
    public sealed class PlazaCameraFollow : MonoBehaviour
    {
        [SerializeField] private Transform target;
        [SerializeField] private Rect mapBounds = new Rect(-32,-24,64,48);
        private UnityEngine.Camera view;
        private float depth;

        private void OnEnable()
        {
            view = GetComponent<UnityEngine.Camera>();
            depth = transform.position.z;
        }

        private void LateUpdate()
        {
            if (target && view)
                transform.position = ClampToMap(target.position, mapBounds, view.orthographicSize, view.aspect, depth);
        }

        public static Vector3 ClampToMap(Vector3 targetPosition, Rect mapBounds, float halfHeight, float aspect, float depth)
        {
            float halfWidth = halfHeight * aspect;
            return new Vector3(
                mapBounds.width <= halfWidth * 2 ? mapBounds.center.x : Mathf.Clamp(targetPosition.x, mapBounds.xMin + halfWidth, mapBounds.xMax - halfWidth),
                mapBounds.height <= halfHeight * 2 ? mapBounds.center.y : Mathf.Clamp(targetPosition.y, mapBounds.yMin + halfHeight, mapBounds.yMax - halfHeight), depth);
        }
    }
}
