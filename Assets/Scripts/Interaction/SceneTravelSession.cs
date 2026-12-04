using System.Collections.Generic;
using UnityEngine;

namespace UltimaChamada.Interaction
{
    public static class SceneTravelSession
    {
        public sealed class Snapshot
        {
            public readonly string[] Clues;
            public readonly string[] DiscoveredMemories;
            public readonly string[] RecoveredMemories;

            public Snapshot(IEnumerable<string> clues, IEnumerable<string> discovered, IEnumerable<string> recovered)
            {
                Clues = Copy(clues);
                DiscoveredMemories = Copy(discovered);
                RecoveredMemories = Copy(recovered);
            }

            private static string[] Copy(IEnumerable<string> values)
            {
                var result = new List<string>();
                if (values != null)
                    foreach (var value in values)
                        if (!string.IsNullOrWhiteSpace(value)) result.Add(value);
                return result.ToArray();
            }
        }

        private static Snapshot pendingSnapshot;
        private static string pendingScene;
        private static string pendingArrival;

        public static void Prepare(string scene, string arrival, Snapshot snapshot)
        {
            pendingScene = scene;
            pendingArrival = arrival;
            pendingSnapshot = snapshot == null ? null
                : new Snapshot(snapshot.Clues, snapshot.DiscoveredMemories, snapshot.RecoveredMemories);
        }

        public static bool TryGet(string scene, out string arrival, out Snapshot snapshot)
        {
            arrival = pendingArrival;
            snapshot = pendingSnapshot;
            return !string.IsNullOrEmpty(scene) && scene == pendingScene;
        }

        public static void Complete(string scene)
        {
            if (scene == pendingScene) Reset();
        }

        public static void Reset()
        {
            pendingScene = null;
            pendingArrival = null;
            pendingSnapshot = null;
        }

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetOnLaunch() => Reset();
    }
}
