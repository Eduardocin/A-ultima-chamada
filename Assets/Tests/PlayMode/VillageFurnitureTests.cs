#if UNITY_EDITOR
using System.Collections;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class VillageFurnitureTests
    {
        [System.Serializable] public class FurnitureEntry { public string path; }
        [System.Serializable] public class FurnitureBaseline { public FurnitureEntry[] items; }
        const string Art = "Assets/Art/Environment/Plaza/VillageFurniture/After/";
        Scene loaded; Transform plaza; VillageDecorPresentation presenter;
        [UnitySetUp] public IEnumerator LoadCurrentV2()
        {
            loaded = EditorSceneManager.LoadSceneInPlayMode("Assets/Scenes/PlazaTerrainV2Prototype.unity", new LoadSceneParameters(LoadSceneMode.Additive, LocalPhysicsMode.Physics2D));
            yield return null; plaza = loaded.GetRootGameObjects().Single(g => g.name == "Plaza").transform;
            presenter = plaza.GetComponentInChildren<VillageDecorPresentation>();
        }
        [UnityTearDown] public IEnumerator Cleanup()
        { if (loaded.IsValid() && loaded.isLoaded) { foreach (var root in loaded.GetRootGameObjects()) Object.DestroyImmediate(root); yield return SceneManager.UnloadSceneAsync(loaded); } }
        SpriteRenderer[] Items()
        {
            var paths = JsonUtility.FromJson<FurnitureBaseline>(File.ReadAllText("docs/evidence/village-furniture/baseline.json")).items.Select(e => e.path).ToArray();
            return plaza.GetComponentsInChildren<SpriteRenderer>(true).Where(sr => paths.Contains(AnimationUtility.CalculateTransformPath(sr.transform,null))).ToArray();
        }
        [UnityTest] public IEnumerator EveryCurrentFurnitureChangesAndReturnsWithoutPhysicalChanges()
        {
            var items = Items(); Assert.That(items.Length, Is.EqualTo(45));
            var before = items.ToDictionary(sr => sr, sr => sr.sprite);
            var physical = items.ToDictionary(sr => sr, sr => EditorJsonUtility.ToJson(sr.transform) + string.Join("|", sr.GetComponents<Collider2D>().Select(c => EditorJsonUtility.ToJson(c))) + string.Join("|", sr.sharedMaterials.Select(m => AssetDatabase.GetAssetPath(m))) + sr.sortingLayerID + ":" + sr.sortingOrder);
            var source = plaza.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>(); var original = source.sprite;
            source.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Environment/Plaza/LevelDesign/LDFountainAfter.png"); presenter.RefreshPresentation(); yield return null;
            foreach (var sr in items)
            {
                string family = before[sr].name.Contains("Bench") ? "Bench" : "Wall";
                Assert.That(AssetDatabase.GetAssetPath(sr.sprite), Is.EqualTo(Art + family + "After.png"), "MOB-01 unchanged: " + sr.name);
                Assert.That(EditorJsonUtility.ToJson(sr.transform) + string.Join("|", sr.GetComponents<Collider2D>().Select(c => EditorJsonUtility.ToJson(c))) + string.Join("|", sr.sharedMaterials.Select(m => AssetDatabase.GetAssetPath(m))) + sr.sortingLayerID + ":" + sr.sortingOrder, Is.EqualTo(physical[sr]), sr.name);
            }
            presenter.enabled = false; foreach (var sr in items) Assert.That(sr.sprite, Is.SameAs(before[sr]), "Disable " + sr.name);
            presenter.enabled = true; presenter.RefreshPresentation(); foreach (var sr in items) Assert.That(sr.sprite, Is.Not.SameAs(before[sr]), "Re-enable " + sr.name);
            source.sprite = original; presenter.RefreshPresentation(); yield return null; foreach (var sr in items) Assert.That(sr.sprite, Is.SameAs(before[sr]), "Before " + sr.name);
        }
        static float SolidFoot(Sprite sprite)
        {
            var image = new Texture2D(2,2); try {
                image.LoadImage(File.ReadAllBytes(AssetDatabase.GetAssetPath(sprite))); var pixels = image.GetPixels32();
                for (int y = 0; y < image.height; y++) for (int x = 0; x < image.width; x++) if (pixels[y * image.width + x].a >= 128) return (y - sprite.pivot.y) / sprite.pixelsPerUnit;
                Assert.Fail("Empty sprite"); return 0;
            } finally { Object.DestroyImmediate(image); }
        }
        [UnityTest] public IEnumerator SavedFurniturePairsKeepWidthSolidFootAndReferences()
        {
            var bindings = new SerializedObject(presenter).FindProperty("bindings"); var originals = Items(); int benches = 0, walls = 0;
            for (int i = 0; i < bindings.arraySize; i++)
            {
                var b = bindings.GetArrayElementAtIndex(i); if (!originals.Contains(b.FindPropertyRelative("renderer").objectReferenceValue as SpriteRenderer)) continue; var before = b.FindPropertyRelative("before").objectReferenceValue as Sprite;
                if (!before || (!before.name.Contains("PlazaBenchBefore") && !before.name.Contains("PlazaStoneWallBefore"))) continue;
                var after = b.FindPropertyRelative("after").objectReferenceValue as Sprite; Assert.That(after, Is.Not.Null);
                Assert.That(b.FindPropertyRelative("renderer").objectReferenceValue, Is.Not.Null);
                Assert.That(after.bounds.size.x, Is.EqualTo(before.bounds.size.x).Within(.0001f));
                Assert.That(SolidFoot(after), Is.EqualTo(SolidFoot(before)).Within(.001f), before.name + " ground contact");
                Assert.That(after.texture.filterMode, Is.EqualTo(FilterMode.Point));
                if (before.name.Contains("Bench")) benches++; else walls++;
            }
            Assert.That(benches, Is.EqualTo(11), "MOB-01 saved bench bindings"); Assert.That(walls, Is.EqualTo(34), "MOB-01 saved wall bindings"); yield return null;
        }
    }
}
#endif
