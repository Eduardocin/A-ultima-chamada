using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

// Disposable Editor experiment; compile this file alone with unity run_script.
// Preview never saves/imports assets or changes an existing scene/prefab.
public static class PlazaRoofRepair
{
    const string LayoutPath = "docs/plaza-buildings-layout.json";
    const string SlicesPath = "docs/plaza-buildings-slices.json";
    const string Output = "docs/evidence/plaza-roof-repair";
    const int PreviewLayer = 31;
    const float Spacing = 5.2f;
    static readonly string[] Allowed = { "ShopA", "ShopB", "ShopD", "Cafeteria" };

    sealed class Assets : IDisposable
    {
        public readonly Dictionary<string, Texture2D> Textures = new Dictionary<string, Texture2D>();
        public readonly List<Sprite> Sprites = new List<Sprite>();
        public Material Material;
        public Assets()
        {
            var shader = Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default");
            Require(shader, "URP Sprite-Unlit-Default unavailable");
            Material = new Material(shader) { hideFlags = HideFlags.HideAndDontSave };
        }
        public Sprite Roof(Sprite source, string id)
        {
            string path = AssetDatabase.GetAssetPath(source);
            if (!Textures.TryGetValue(path, out var texture))
            {
                texture = new Texture2D(2, 2, TextureFormat.RGBA32, false);
                Textures.Add(path, texture);
                texture.hideFlags = HideFlags.HideAndDontSave;
                Require(texture.LoadImage(File.ReadAllBytes(path)), "Unreadable roof: " + path);
                texture.filterMode = FilterMode.Point;
                texture.wrapMode = TextureWrapMode.Clamp;
            }
            // Pixel inspection: opaque caps occupy the sides; the top stone band
            // occupies roughly 30px. Keep these out of the repeating/stretching core.
            // Vector4 order is LEFT, BOTTOM, RIGHT, TOP.
            Vector4 border = Border(id);
            Require(border.x + border.z < texture.width && border.y + border.w < texture.height,
                "Borders consume the roof core: " + path);
            var sprite = UnityEngine.Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height),
                new Vector2(.5f, 0), source.pixelsPerUnit, 0, SpriteMeshType.FullRect, border);
            sprite.name = id + "_TemporaryBorder";
            sprite.hideFlags = HideFlags.HideAndDontSave;
            Sprites.Add(sprite);
            return sprite;
        }
        public void Dispose()
        {
            foreach (var sprite in Sprites) Object.DestroyImmediate(sprite);
            foreach (var texture in Textures.Values) Object.DestroyImmediate(texture);
            if (Material) Object.DestroyImmediate(Material);
        }
    }

    static void Require(bool condition, string message)
    { if (!condition) throw new InvalidOperationException(message); }
    static Vector4 Border(string id) => id == "roof03"
        ? new Vector4(14, 10, 14, 34) : new Vector4(12, 10, 12, 32);
    static string[] Select(string csv, string[] allowed)
    {
        var result = csv.Split(',').Select(s => s.Trim()).Where(s => s.Length > 0).Distinct().ToArray();
        Require(result.Length > 0 && result.All(allowed.Contains), "Invalid selection: " + csv);
        return result;
    }
    static Dictionary<string, JToken> Slices() =>
        JObject.Parse(File.ReadAllText(SlicesPath))["slices"].ToDictionary(s => (string)s["id"]);
    static Sprite Sprite(Dictionary<string, JToken> slices, string id, string state)
    {
        var before = slices[id + "Before"];
        var slice = state == "Before" ? before : slices[(string)before["pair"]];
        Require((string)slice["decision"] == "accepted", "Unapproved slice: " + id + state);
        string path = (string)slice["destination"];
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
        Require(sprite, "Missing sprite: " + path);
        return sprite;
    }
    static void SetState(GameObject root, JToken variant, string state, Dictionary<string, JToken> slices)
    {
        SetSprite(root, "Storefront", Sprite(slices, (string)variant["storefront"], state));
        int i = 0;
        foreach (var roof in variant["roof"]) SetSprite(root, "Roof" + i++, Sprite(slices, (string)roof, state));
        if (variant["chimney"] != null) SetSprite(root, "Chimney", Sprite(slices, (string)variant["chimney"], state));
        SetSprite(root, "Extra", Sprite(slices, (string)variant["extra"], state));
    }
    static void SetSprite(GameObject root, string part, Sprite sprite)
    {
        var t = root.transform.Find(part);
        Require(t && t.GetComponent<SpriteRenderer>(), "Missing part: " + root.name + "/" + part);
        t.GetComponent<SpriteRenderer>().sprite = sprite;
    }
    static SpriteRenderer[] Roofs(GameObject root) => root.GetComponentsInChildren<SpriteRenderer>(true)
        .Where(r => r.name.StartsWith("Roof", StringComparison.Ordinal)).ToArray();
    static Bounds RoofBounds(GameObject root)
    {
        var roofs = Roofs(root);
        Require(roofs.Length > 0, "Roof absent: " + root.name);
        // These approved prefabs have direct children at identity rotation/scale.
        var bounds = new Bounds();
        for (int i = 0; i < roofs.Length; i++)
        {
            var t = roofs[i].transform;
            Require(t.parent == root.transform && t.localScale == Vector3.one && t.localRotation == Quaternion.identity,
                "Unexpected roof transform: " + root.name);
            var b = roofs[i].sprite.bounds;
            b.center += t.localPosition;
            if (i == 0) bounds = b; else bounds.Encapsulate(b);
        }
        return bounds;
    }
    static string ColliderSignature(GameObject root) => string.Join("|", root.GetComponentsInChildren<Collider2D>(true)
        .Select(c => c.GetType().FullName + EditorJsonUtility.ToJson(c)));
    static GameObject Clone(GameObject prefab, Scene scene, float x, Assets assets)
    {
        var root = Object.Instantiate(prefab);
        SceneManager.MoveGameObjectToScene(root, scene);
        root.transform.position = new Vector3(x, 0, 0);
        foreach (var t in root.GetComponentsInChildren<Transform>(true)) t.gameObject.layer = PreviewLayer;
        // Prevent ExecuteAlways depth ordering from changing a diagnostic render.
        foreach (var behaviour in root.GetComponentsInChildren<MonoBehaviour>(true)) behaviour.enabled = false;
        foreach (var renderer in root.GetComponentsInChildren<SpriteRenderer>(true))
        {
            renderer.sharedMaterial = assets.Material;
            renderer.sortingOrder = renderer.name == "Extra" ? 2 : renderer.name.StartsWith("Roof") ? 1 : 0;
        }
        return root;
    }
    static JObject Candidate(GameObject root, Sprite roof, SpriteDrawMode mode, Bounds original)
    {
        string before = ColliderSignature(root);
        var parts = Roofs(root);
        var target = root.transform.Find("Roof0").GetComponent<SpriteRenderer>();
        foreach (var part in parts) if (part != target) part.enabled = false;
        target.sprite = roof;
        target.drawMode = mode;
        target.tileMode = SpriteTileMode.Continuous;
        // Preserve original coverage width and its lowest seating line. Keep native
        // height so the roof texture is never tiled vertically or stretched in Y.
        target.size = new Vector2(original.size.x, roof.bounds.size.y);
        target.transform.localPosition = new Vector3(original.center.x, original.min.y, 0);
        Require(ColliderSignature(root) == before, "Collider changed in candidate: " + root.name);
        var report = new JObject
        {
            ["mode"] = mode.ToString(), ["sprite"] = roof.name,
            ["borderPixels"] = roof.border.ToString("R"), ["width"] = target.size.x,
            ["height"] = target.size.y, ["baseY"] = target.transform.localPosition.y,
            ["originalTopY"] = original.max.y,
            ["candidateTopY"] = target.transform.localPosition.y + target.size.y,
            ["colliderUnchanged"] = true,
            ["expectedWidth"] = original.size.x,
            ["beforeBoundsReset"] = BoundsDiagnostic(root, target),
            ["widthValidation"] = "pending Camera.Render"
        };
        // SpriteRenderer may still report its previous Simple-mode bounds in the
        // same Editor callback. Invalidate overrides, record both observations,
        // then enforce the original tolerance after an actual Camera.Render.
        target.ResetBounds();
        target.ResetLocalBounds();
        report["afterBoundsReset"] = BoundsDiagnostic(root, target);
        return report;
    }
    static JObject Vector(Vector3 value) => new JObject { ["x"] = value.x, ["y"] = value.y, ["z"] = value.z };
    static JObject BoundsDiagnostic(GameObject root, SpriteRenderer target) => new JObject
    {
        ["worldBoundsSize"] = Vector(target.bounds.size),
        ["localBoundsSize"] = Vector(target.localBounds.size),
        ["targetSize"] = new JArray(target.size.x, target.size.y),
        ["rootLossyScale"] = Vector(root.transform.lossyScale),
        ["targetLossyScale"] = Vector(target.transform.lossyScale),
        ["drawMode"] = target.drawMode.ToString(),
        ["tileMode"] = target.tileMode.ToString()
    };
    static bool ValidateRenderedWidth(GameObject root, JObject report)
    {
        var target = root.transform.Find("Roof0").GetComponent<SpriteRenderer>();
        float expected = (float)report["expectedWidth"];
        float actual = target.bounds.size.x;
        bool valid = Mathf.Abs(actual - expected) < .001f;
        report["afterCameraRender"] = BoundsDiagnostic(root, target);
        report["worldWidthError"] = actual - expected;
        report["widthTolerance"] = .001f;
        report["widthValidation"] = valid ? "PASS" : "FAIL";
        return valid;
    }
    static void Label(Scene scene, string text, float x, Font font)
    {
        var go = new GameObject("Label");
        SceneManager.MoveGameObjectToScene(go, scene);
        go.layer = PreviewLayer;
        go.transform.position = new Vector3(x, 7.1f, 0);
        var label = go.AddComponent<TextMesh>();
        label.text = text; label.font = font; label.fontSize = 40; label.characterSize = .1f;
        label.anchor = TextAnchor.MiddleCenter; label.color = Color.white;
        go.GetComponent<MeshRenderer>().sharedMaterial = font.material;
        go.GetComponent<MeshRenderer>().sortingOrder = 20;
    }
    static void Capture(Camera camera, string path, int width, int height, float centerX, float centerY, float viewWidth)
    {
        var previous = RenderTexture.active;
        var target = RenderTexture.GetTemporary(width, height, 24);
        Texture2D pixels = null;
        try
        {
            camera.transform.position = new Vector3(centerX, centerY, -10);
            camera.aspect = (float)width / height;
            camera.orthographicSize = viewWidth / camera.aspect / 2;
            camera.targetTexture = target;
            camera.Render();
            RenderTexture.active = target;
            pixels = new Texture2D(width, height, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, width, height), 0, 0); pixels.Apply();
            File.WriteAllBytes(path, pixels.EncodeToPNG());
        }
        finally
        {
            camera.targetTexture = null;
            RenderTexture.active = previous;
            if (pixels) Object.DestroyImmediate(pixels);
            RenderTexture.ReleaseTemporary(target);
        }
    }

    public static string Inspect()
    {
        var result = new JArray();
        foreach (string variant in Allowed)
        {
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Buildings/" + variant + ".prefab");
            Require(prefab, "Missing prefab: " + variant);
            var b = RoofBounds(prefab);
            result.Add(new JObject { ["variant"] = variant, ["coverageWidth"] = b.size.x,
                ["baseY"] = b.min.y, ["topY"] = b.max.y,
                ["parts"] = new JArray(Roofs(prefab).Select(r => new JObject {
                    ["name"] = r.name, ["sprite"] = AssetDatabase.GetAssetPath(r.sprite),
                    ["position"] = r.transform.localPosition.ToString("R") })) });
        }
        return result.ToString();
    }

    public static string Preview(string variantsCsv = "ShopA,ShopB,ShopD,Cafeteria",
        string statesCsv = "Before,After", bool includeSliced = true)
    {
        Require(!EditorApplication.isPlayingOrWillChangePlaymode, "Exit Play Mode before preview");
        var variants = Select(variantsCsv, Allowed);
        var states = Select(statesCsv, new[] { "Before", "After" });
        var layout = JObject.Parse(File.ReadAllText(LayoutPath));
        var slices = Slices();
        var font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
        Require(font, "Preview font unavailable");
        Directory.CreateDirectory(Output);
        var report = new JArray();
        foreach (string variantId in variants) foreach (string state in states)
        {
            var scene = EditorSceneManager.NewPreviewScene();
            Assets assets = null;
            try
            {
                assets = new Assets();
                var variant = layout["variants"].Single(v => (string)v["id"] == variantId);
                var prefab = AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/Buildings/" + variantId + ".prefab");
                Require(prefab, "Missing prefab: " + variantId);
                var original = Clone(prefab, scene, 0, assets);
                SetState(original, variant, state, slices);
                var bounds = RoofBounds(original);
                Label(scene, variantId + " " + state + " / Original", 0, font);
                var candidates = new JArray();
                var renderedCandidates = new List<(GameObject root, JObject report)>();
                int column = 1;
                foreach (var mode in includeSliced ? new[] { SpriteDrawMode.Tiled, SpriteDrawMode.Sliced } : new[] { SpriteDrawMode.Tiled })
                    foreach (string roofId in new[] { "roof03", "roof10" })
                    {
                        var root = Clone(prefab, scene, column * Spacing, assets);
                        SetState(root, variant, state, slices);
                        var roof = assets.Roof(Sprite(slices, roofId, state), roofId);
                        var candidate = Candidate(root, roof, mode, bounds);
                        candidates.Add(candidate);
                        renderedCandidates.Add((root, candidate));
                        Label(scene, roofId + " / " + mode, column * Spacing, font);
                        column++;
                    }
                var cameraGo = new GameObject("RoofPreviewCamera");
                SceneManager.MoveGameObjectToScene(cameraGo, scene);
                var camera = cameraGo.AddComponent<Camera>();
                camera.enabled = false; camera.orthographic = true; camera.cullingMask = 1 << PreviewLayer;
                camera.clearFlags = CameraClearFlags.SolidColor;
                camera.backgroundColor = new Color32(92, 102, 97, 255);
                camera.scene = scene;
                float width = column * Spacing, center = (column - 1) * Spacing / 2;
                string stem = Output + "/" + variantId + "-" + state;
                Capture(camera, stem + ".png", 2560, 850, center, 3.55f, width);
                Capture(camera, stem + "-roof.png", 2560, 400, center, bounds.center.y, width);
                bool widthsValid = true;
                foreach (var candidate in renderedCandidates)
                    if (!ValidateRenderedWidth(candidate.root, candidate.report)) widthsValid = false;
                // Persist observations and the diagnostic renders even on failure;
                // do not silently accept a size/bounds mismatch.
                string boundsPath = stem + "-bounds.json";
                File.WriteAllText(boundsPath, candidates.ToString());
                Require(widthsValid, "Candidate width drift after Camera.Render; " + boundsPath + "\n" + candidates);
                report.Add(new JObject { ["variant"] = variantId, ["state"] = state,
                    ["fullCapture"] = stem + ".png", ["roofCapture"] = stem + "-roof.png",
                    ["candidates"] = candidates });
            }
            finally
            {
                EditorSceneManager.ClosePreviewScene(scene);
                if (assets != null) assets.Dispose();
            }
        }
        var document = new JObject { ["status"] = "preview-only; visual evaluation required",
            ["persistentSceneOrAssetChanges"] = false,
            ["alternative"] = "Sliced avoids repeated ivy but stretches the center shingles horizontally; compare captures before choosing.",
            ["previews"] = report };
        File.WriteAllText(Output + "/preview-report.json", document.ToString());
        return document.ToString();
    }
}
