using UnityEngine;
namespace UltimaChamada.World
{
    public sealed class WorldDepthOrder : MonoBehaviour
    {
        [SerializeField] private Transform feetAnchor;
        [SerializeField] private SpriteRenderer targetRenderer;
        [SerializeField, Range(0,3)] private int tiePriority;
        public static int CalculateOrder(float footY,int tiePriority)
            => -Mathf.RoundToInt(footY * 100) * 4 + Mathf.Clamp(tiePriority,0,3);

        private void LateUpdate()
        {
            if (feetAnchor && targetRenderer)
                targetRenderer.sortingOrder = CalculateOrder(feetAnchor.position.y,tiePriority);
        }
    }
}
