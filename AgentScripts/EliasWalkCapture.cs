using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering.Universal;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object = UnityEngine.Object;

public static class EliasWalkCapture
{
    const string Evidence = "docs/evidence/elias-walk-integration";
    static void Render(UnityEngine.Camera camera, string path)
    {
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(960, 540, 24);
        var image = new Texture2D(960, 540, TextureFormat.RGB24, false);
        var priorTarget = camera.targetTexture;
        try
        {
            camera.targetTexture = target; camera.Render(); RenderTexture.active = target;
            image.ReadPixels(new Rect(0, 0, 960, 540), 0, 0); image.Apply();
            File.WriteAllBytes(path, image.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = priorTarget; RenderTexture.active = previous;
            RenderTexture.ReleaseTemporary(target); Object.DestroyImmediate(image);
        }
    }

    static async Task Advance()
    {
        int frame = Time.frameCount;
        for (int i = 0; i < 100; i++)
        {
            await Task.Delay(20);
            if (!EditorApplication.isPlaying) throw new Exception("Play ended during capture");
            if (Time.frameCount > frame) return;
        }
        throw new Exception("Player loop did not advance");
    }

    public static async Task<string> Capture()
    {
        var scene = SceneManager.GetSceneByPath("Assets/Scenes/PlazaTerrainV2Prototype.unity");
        if (!EditorApplication.isPlaying || !scene.IsValid() || !scene.isLoaded)
            throw new Exception("Capture requires V2 in Play Mode");
        var plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
        var movement = plaza.GetComponentInChildren<PlayerMovement>();
        var body = movement.GetComponent<Rigidbody2D>();
        var animator = movement.GetComponent<SpriteWalkAnimator>();
        var sr = movement.GetComponent<SpriteRenderer>();
        var router = movement.GetComponent<FoundationInputRouter>();
        var reader = movement.GetComponent<PlayerInputReader>();
        bool routerEnabled = router.enabled, readerEnabled = reader.enabled;
        var originalPosition = body.position;
        var source = plaza.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
        var before = source.sprite;
        var presenter = plaza.GetComponentInChildren<VillageDecorPresentation>();
        var sourceCamera = plaza.GetComponentInChildren<UnityEngine.Camera>();
        var cameraObject = new GameObject("EliasTemporaryEvidenceCamera");
        SceneManager.MoveGameObjectToScene(cameraObject, scene);
        var camera = cameraObject.AddComponent<UnityEngine.Camera>(); camera.CopyFrom(sourceCamera); camera.enabled = false;
        if (sourceCamera.TryGetComponent<UniversalAdditionalCameraData>(out var data))
            EditorUtility.CopySerialized(data, cameraObject.AddComponent<UniversalAdditionalCameraData>());
        camera.orthographicSize = 3.5f; camera.aspect = 16f / 9;
        camera.transform.position = new Vector3(0, 7, -10); camera.transform.rotation = Quaternion.identity;
        var records = new JArray(); Directory.CreateDirectory(Evidence + "/play-frames");
        int firstFrame = Time.frameCount, index = 0;
        try
        {
            router.enabled = false; reader.enabled = false;
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png");
            presenter.RefreshPresentation();
            foreach (var direction in new[] { Vector2.down, Vector2.left, Vector2.right, Vector2.up })
            {
                movement.SetMoveInput(Vector2.zero); body.linearVelocity = Vector2.zero;
                animator.enabled = false; body.position = new Vector2(0, 7); animator.enabled = true;
                Physics2D.SyncTransforms();
                await Advance();
                movement.SetMoveInput(direction);
                for (int step = 0; step < 6; step++)
                {
                    if (step == 4) movement.SetMoveInput(Vector2.zero);
                    float targetTime = Time.unscaledTime + .125f;
                    do { await Advance(); } while (Time.unscaledTime < targetTime);
                    string path = Evidence + "/play-frames/" + index.ToString("00") + ".png";
                    Render(camera, path);
                    records.Add(new JObject { ["image"] = path, ["playing"] = EditorApplication.isPlaying,
                        ["frame"] = Time.frameCount, ["time"] = Time.unscaledTime, ["facing"] = animator.Facing.ToString(),
                        ["walking"] = animator.IsWalking, ["phase"] = animator.FrameIndex, ["sprite"] = sr.sprite.name,
                        ["x"] = body.position.x, ["y"] = body.position.y });
                    index++;
                }
            }
            body.position = new Vector2(0, 7); animator.enabled = false; animator.enabled = true;
            movement.SetMoveInput(Vector2.zero); body.linearVelocity = Vector2.zero;
            await Advance();
            Render(sourceCamera, Evidence + "/gameplay-after.png");
            source.sprite = before; presenter.RefreshPresentation(); await Advance();
            Render(sourceCamera, Evidence + "/gameplay-before.png");
            if (Time.frameCount <= firstFrame) throw new Exception("No real Play frames advanced");
            File.WriteAllText(Evidence + "/play-capture.json", new JObject { ["scene"] = scene.path,
                ["firstFrame"] = firstFrame, ["lastFrame"] = Time.frameCount, ["captures"] = records,
                ["camera"] = "temporary detail camera; source camera unchanged", ["state"] = "After during walk; Before restored" }.ToString());
            return "Captured " + index + " real Play frames; frameCount " + firstFrame + " -> " + Time.frameCount;
        }
        finally
        {
            movement.SetMoveInput(Vector2.zero); body.linearVelocity = Vector2.zero;
            animator.enabled = false; body.position = originalPosition; animator.enabled = true;
            source.sprite = before; presenter.RefreshPresentation();
            reader.enabled = readerEnabled; router.enabled = routerEnabled;
            Object.DestroyImmediate(cameraObject);
        }
    }
}
