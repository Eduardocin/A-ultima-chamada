using System;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    [DefaultExecutionOrder(-9000)]
    public sealed class SceneArrival : MonoBehaviour
    {
        [Serializable]
        public struct Marker
        {
            public string id;
            public Transform point;
        }

        [SerializeField] private Rigidbody2D player;
        [SerializeField] private Marker[] markers = new Marker[0];

        private void Awake()
        {
            if (!SceneTravelSession.TryGet(gameObject.scene.name, out var arrival, out _)) return;
            if (player != null && !string.IsNullOrEmpty(arrival))
                foreach (var marker in markers)
                    if (marker.id == arrival && marker.point != null)
                    {
                        player.position = marker.point.position;
                        player.transform.position = marker.point.position;
                        break;
                    }
            SceneTravelSession.Complete(gameObject.scene.name);
        }
    }
}
