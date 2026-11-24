#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UltimaChamada.Investigation;
using UltimaChamada.UI;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace UltimaChamada.Tests
{
    // UI01-COMPACT evidence: renders PracaTeste with the memory card at 1280x720 and 1920x1080.
    // Explicit: run on demand with -testFilter MemoryCardCaptures; writes PNGs to docs/sprints/evidence/ui-01.
    [Explicit]
    public class MemoryCardCaptures
    {
        private const string ScenePath = "Assets/Scenes/PracaTeste.unity";
        private const string OutDir = "docs/sprints/evidence/ui-01";
        private GameObject fixture;
        private UnityEngine.Camera captureCamera;
        private RenderTexture previousTarget;

        [TearDown]
        public void TearDown()
        {
            if (captureCamera != null) captureCamera.targetTexture = previousTarget;
            if (fixture != null) Object.DestroyImmediate(fixture);
        }

        [UnityTest]
        public IEnumerator CaptureStages()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(ScenePath, new LoadSceneParameters(LoadSceneMode.Single));
            var scene = SceneManager.GetSceneByPath(ScenePath);
            T One<T>() where T : Component => scene.GetRootGameObjects().SelectMany(r => r.GetComponentsInChildren<T>(true)).Single();
            var state = One<InvestigationState>();
            var dialogue = One<UltimaChamada.Dialogue.DialogueController>();
            var camera = captureCamera = UnityEngine.Camera.main;
            previousTarget = camera.targetTexture;
            var memory = Resources.FindObjectsOfTypeAll<MemoryData>().Single(m => m.Id == "friendship");
            var clues = memory.RequiredClues;
            Directory.CreateDirectory(OutDir);
            fixture = new GameObject("MemoryCard Capture Fixture", typeof(RectTransform), typeof(Canvas));
            var canvas = fixture.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            var card = MemoryCardTestFixture.Build(canvas.transform, state, memory, dialogue, out _);

            state.DiscoverMemory(memory);
            card.Tick(5f);
            yield return Capture(camera, "1-compacto");

            state.DiscoverClue(clues[0]);
            yield return Capture(camera, "2-expandido");

            foreach (var clue in clues.Skip(1)) state.DiscoverClue(clue);
            yield return Capture(camera, "3-reconstruida");

            Assert.That(state.TryReconstruct(memory, memory.AssociatedNpcId), Is.True);
            card.Tick(3.01f);
            yield return Capture(camera, "4-entregue");
        }

        private static IEnumerator Capture(UnityEngine.Camera camera, string name)
        {
            foreach (var (w, h) in new[] { (1280, 720), (1920, 1080) })
            {
                var target = new RenderTexture(w, h, 24);
                camera.targetTexture = target;
                yield return null;
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture.active = target;
                var image = new Texture2D(w, h, TextureFormat.RGB24, false);
                image.ReadPixels(new Rect(0, 0, w, h), 0, 0);
                image.Apply();
                File.WriteAllBytes($"{OutDir}/{name}-{w}x{h}.png", image.EncodeToPNG());
                RenderTexture.active = null;
                camera.targetTexture = null;
                Object.Destroy(image);
                target.Release();
                Object.Destroy(target);
            }
        }
    }
}
#endif
