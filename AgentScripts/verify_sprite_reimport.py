#!/usr/bin/env python3
"""Run the real authoring script on disposable textures in a connected Editor.

Only its two asset-path constants are redirected; the import implementation is
compiled unchanged. Requires Unity Pipeline, not changes to test assemblies.
"""
import argparse
import json
from pathlib import Path
import subprocess
import tempfile
import uuid

parser = argparse.ArgumentParser()
parser.add_argument("--project-path", required=True, help="Project open in Unity")
parser.add_argument("--output", required=True, help="JSON evidence destination")
args = parser.parse_args()
source_root = Path(__file__).resolve().parent.parent
fixture_root = "Assets/__SpriteReimport_" + uuid.uuid4().hex
source = (source_root / "AgentScripts/PracaTesteSetup.cs").read_text()
for constant, original, redirected in (
    ("Characters", "Assets/Art/Characters/", fixture_root + "/"),
    ("MapPath", "Assets/Art/Environment/PracaDaFonte.png", fixture_root + "/Map.png"),
):
    declaration = f'private const string {constant} = {json.dumps(original)};'
    if source.count(declaration) != 1:
        raise SystemExit(f"Expected exactly one {constant} declaration; refusing to run on unredirected assets.")
    source = source.replace(declaration, f'private const string {constant} = {json.dumps(redirected)};')
fixture = r'''
public static class SpriteReimportVerification
{
    [Serializable] public class Report
    {
        public string unityVersion;
        public int freshSprites, reimports, referencedSprites;
        public bool idsStable = true, fileIdsStable = true, geometryStable = true, referencesValid = true;
        public bool missingFrameRestored = true;
    }
    private sealed class Snapshot
    {
        public string id; public long fileId; public Rect rect; public Vector2 pivot;
        public SpriteAlignment alignment;
    }
    private static UnityEditor.U2D.Sprites.ISpriteEditorDataProvider Provider(string path)
    {
        var factory = new UnityEditor.U2D.Sprites.SpriteDataProviderFactories();
        factory.Init();
        var provider = factory.GetSpriteEditorDataProviderFromObject(AssetImporter.GetAtPath(path));
        provider.InitSpriteEditorDataProvider();
        return provider;
    }
    private static System.Collections.Generic.Dictionary<string, Snapshot> Capture(string path)
    {
        var sprites = new System.Collections.Generic.Dictionary<string, Sprite>();
        foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
            if (asset is Sprite sprite) sprites.Add(sprite.name, sprite);
        var result = new System.Collections.Generic.Dictionary<string, Snapshot>();
        foreach (var rect in Provider(path).GetSpriteRects())
        {
            AssetDatabase.TryGetGUIDAndLocalFileIdentifier(sprites[rect.name], out string guid, out long fileId);
            result.Add(rect.name, new Snapshot { id = rect.spriteID.ToString(), fileId = fileId,
                rect = rect.rect, pivot = rect.pivot, alignment = rect.alignment });
        }
        return result;
    }
    public static string Run()
    {
        const string root = FIXTURE_ROOT;
        const string originals = SOURCE_ROOT;
        const string output = REPORT_PATH;
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode first.");
        var report = new Report { unityVersion = Application.unityVersion };
        var names = new[] { "Caio", "DonaMarta", "Elias", "Helena" };
        var previousScene = SceneManager.GetActiveScene();
        var testScene = default(Scene);
        GameObject references = null;
        AssetDatabase.CreateFolder("Assets", root.Substring("Assets/".Length));
        try
        {
            foreach (var name in names)
                File.Copy(originals + "/Assets/Art/Characters/" + name + ".png", root + "/" + name + ".png");
            File.Copy(originals + "/Assets/Art/Environment/PracaDaFonte.png", root + "/Map.png");
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            PracaTesteSetup.ImportSprites();
            var before = new System.Collections.Generic.Dictionary<string, System.Collections.Generic.Dictionary<string, Snapshot>>();
            testScene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Additive);
            SceneManager.SetActiveScene(testScene);
            references = new GameObject("Sprite references");
            foreach (var name in names)
            {
                var path = root + "/" + name + ".png";
                var provider = Provider(path);
                var rects = provider.GetSpriteRects();
                if (rects.Length != 16) throw new Exception("Fresh import must create 16 frames per sheet.");
                report.freshSprites += rects.Length;
                // Independent fixture: tight crop/custom pivot that the grid initializer must not overwrite.
                rects[0].rect = new Rect(12, 24, 128, 192);
                rects[0].pivot = new Vector2(0.25f, 0.15f);
                rects[0].alignment = SpriteAlignment.Custom;
                provider.SetSpriteRects(rects);
                provider.Apply();
                ((TextureImporter)AssetImporter.GetAtPath(path)).SaveAndReimport();
                if (name == "Elias")
                {
                    provider = Provider(path);
                    var partial = new System.Collections.Generic.List<SpriteRect>(provider.GetSpriteRects());
                    partial.RemoveAt(partial.Count - 1);
                    provider.SetSpriteRects(partial.ToArray());
                    provider.Apply();
                    ((TextureImporter)AssetImporter.GetAtPath(path)).SaveAndReimport();
                    var retained = Capture(path);
                    PracaTesteSetup.ImportSprites();
                    var filled = Capture(path);
                    report.missingFrameRestored = filled.Count == 16;
                    foreach (var pair in retained)
                        report.missingFrameRestored &= filled[pair.Key].id == pair.Value.id
                            && filled[pair.Key].fileId == pair.Value.fileId
                            && filled[pair.Key].rect == pair.Value.rect && filled[pair.Key].pivot == pair.Value.pivot;
                }
                before.Add(name, Capture(path));
                foreach (var asset in AssetDatabase.LoadAllAssetsAtPath(path))
                    if (asset is Sprite sprite)
                    {
                        var child = new GameObject(sprite.name);
                        child.transform.SetParent(references.transform, false);
                        child.AddComponent<SpriteRenderer>().sprite = sprite;
                    }
            }
            var prefabPath = root + "/References.prefab";
            PrefabUtility.SaveAsPrefabAsset(references, prefabPath);
            Object.DestroyImmediate(references);
            references = null;
            // Save/reload a scene as well: in-memory object equality cannot prove serialized references survive.
            PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath), testScene);
            var scenePath = root + "/References.unity";
            EditorSceneManager.SaveScene(testScene, scenePath);
            EditorSceneManager.CloseScene(testScene, true);
            for (var iteration = 0; iteration < 2; iteration++)
            {
                PracaTesteSetup.ImportSprites();
                report.reimports++;
                foreach (var name in names)
                {
                    var after = Capture(root + "/" + name + ".png");
                    foreach (var pair in before[name])
                    {
                        if (!after.TryGetValue(pair.Key, out var value)) throw new Exception("Missing frame " + pair.Key);
                        report.idsStable &= pair.Value.id == value.id;
                        report.fileIdsStable &= pair.Value.fileId == value.fileId;
                        report.geometryStable &= pair.Value.rect == value.rect && pair.Value.pivot == value.pivot
                            && pair.Value.alignment == value.alignment;
                    }
                }
            }
            testScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            foreach (var go in testScene.GetRootGameObjects())
                foreach (var renderer in go.GetComponentsInChildren<SpriteRenderer>(true))
                {
                    report.referencedSprites++;
                    report.referencesValid &= renderer.sprite != null;
                }
            report.referencesValid &= report.referencedSprites == 64;
            File.WriteAllText(output, JsonUtility.ToJson(report, true));
            if (!report.idsStable || !report.fileIdsStable || !report.geometryStable || !report.referencesValid || !report.missingFrameRestored)
                throw new Exception("Sprite reimport regression: " + JsonUtility.ToJson(report));
            return JsonUtility.ToJson(report);
        }
        finally
        {
            if (references != null) Object.DestroyImmediate(references);
            if (testScene.IsValid() && testScene.isLoaded) EditorSceneManager.CloseScene(testScene, true);
            if (previousScene.IsValid() && previousScene.isLoaded) SceneManager.SetActiveScene(previousScene);
            AssetDatabase.DeleteAsset(root);
        }
    }
}
'''
fixture = fixture.replace("FIXTURE_ROOT", json.dumps(fixture_root))
fixture = fixture.replace("SOURCE_ROOT", json.dumps(str(source_root)))
fixture = fixture.replace("REPORT_PATH", json.dumps(str(Path(args.output).resolve())))
with tempfile.TemporaryDirectory(prefix="sprite-reimport-") as directory:
    script = Path(directory) / "SpriteReimportVerification.cs"
    script.write_text(source + "\n" + fixture)
    result = subprocess.run([
        "unity", "command", "run_script", "--project-path", args.project_path,
        "--caller", "plugin", "--skill", "unity-cli", "--format", "json",
        "--timeout", "120", "--file", str(script), "--entry", "SpriteReimportVerification.Run",
        "--timeout_ms", "120000",
    ], capture_output=True, text=True)
    print(result.stdout, end="")
    print(result.stderr, end="")
    if result.returncode:
        raise SystemExit(result.returncode)
    envelope = json.loads(result.stdout)
    passed = envelope.get("success") and envelope.get("data", {}).get("result", {}).get("success")
    raise SystemExit(0 if passed else 1)
