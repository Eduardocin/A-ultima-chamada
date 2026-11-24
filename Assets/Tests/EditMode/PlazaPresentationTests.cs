using System;
using System.Linq;
using System.Reflection;
using System.Runtime.ExceptionServices;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using UltimaChamada.Player;
using UltimaChamada.World;
using Object = UnityEngine.Object;

namespace UltimaChamada.Tests
{
    public class PlazaPresentationTests
    {
        Scene scene;
        GameObject plaza;
        Type service;

        [SetUp]
        public void LoadPreviewOfV2()
        {
            service = AppDomain.CurrentDomain.GetAssemblies().Select(a => a.GetType("UltimaChamada.EditorTools.PlazaPresentation"))
                .FirstOrDefault(t => t != null);
            Assert.That(service, Is.Not.Null, "PAINEL-01: serviço do painel ainda não existe");
            scene = EditorSceneManager.OpenPreviewScene("Assets/Scenes/PlazaTerrainV2Prototype.unity");
            plaza = scene.GetRootGameObjects().Single(g => g.name == "Plaza");
            Apply(false);
        }

        [TearDown]
        public void ClosePreview()
        {
            if (!scene.IsValid()) return;
            foreach (var t in plaza.GetComponentsInChildren<Transform>(true))
            {
                Undo.ClearUndo(t.gameObject);
                foreach (var c in t.GetComponents<Component>()) if (c) Undo.ClearUndo(c);
            }
            EditorSceneManager.ClosePreviewScene(scene);
        }

        object Call(string name, params object[] args)
        {
            try { return service.GetMethod(name, BindingFlags.Public | BindingFlags.Static).Invoke(null, args); }
            catch (TargetInvocationException error)
            {
                ExceptionDispatchInfo.Capture(error.InnerException).Throw(); throw;
            }
        }
        void Apply(bool after) => Call("Apply", scene, after);
        Tilemap Ground => plaza.transform.Find("Grid/TerrainV2Ground").GetComponent<Tilemap>();
        SpriteRenderer Fountain => plaza.transform.Find("Environment/CentralFountain").GetComponent<SpriteRenderer>();
        // ScreenSpaceOverlay layout drives its entire RectTransform subtree during undo and redraw.
        string Transforms() => string.Join("|", plaza.GetComponentsInChildren<Transform>(true)
            .Where(t => t.GetComponentInParent<Canvas>() == null).Select(t =>
            t.GetEntityId() + ":" + t.localPosition.ToString("R") + t.localRotation.ToString("R") + t.localScale.ToString("R")));
        string Geometry() => string.Join("|", plaza.GetComponentsInChildren<Collider2D>(true).Select(c => EditorJsonUtility.ToJson(c)));
        string Sprites() => string.Join("|", plaza.GetComponentsInChildren<SpriteRenderer>(true).Select(r => r.GetEntityId() + ":" + AssetDatabase.GetAssetPath(r.sprite)));
        string Cells()
        {
            var cells = new System.Text.StringBuilder();
            foreach (var map in plaza.GetComponentsInChildren<Tilemap>(true).Where(m => m.name.StartsWith("TerrainV2")))
            foreach (var p in map.cellBounds.allPositionsWithin)
                if (map.HasTile(p)) cells.Append(map.name).Append(p).Append(AssetDatabase.GetAssetPath(map.GetTile(p)))
                    .Append(map.GetColor(p).ToString("R")).Append(map.GetTransformMatrix(p).ToString("R"))
                    .Append(map.GetTileFlags(p)).Append('|');
            return cells.ToString();
        }

        void AssertDecor(bool after)
        {
            foreach (var controller in plaza.GetComponentsInChildren<VillageDecorPresentation>(true))
            {
                var bindings = new SerializedObject(controller).FindProperty("bindings");
                Assert.That(bindings.arraySize, Is.GreaterThan(250));
                for (int i = 0; i < bindings.arraySize; i++)
                {
                    var item = bindings.GetArrayElementAtIndex(i);
                    var renderer = (SpriteRenderer)item.FindPropertyRelative("renderer").objectReferenceValue;
                    var expected = item.FindPropertyRelative(after ? "after" : "before").objectReferenceValue;
                    if (!renderer) continue; // binding whose object was deleted from the scene; the controller ignores it too
                    Assert.That(renderer.sprite, Is.SameAs(expected), renderer.name);
                }
            }
            Assert.That(Fountain.GetComponent<FountainWaterEffect>().GetComponentInChildren<ParticleSystem>(true).gameObject.activeInHierarchy, Is.EqualTo(after));
        }

        [Test]
        public void RoundTripPreservesEditedPositionsCustomCellsAndPlayer()
        {
            var player = plaza.GetComponentInChildren<PlayerMovement>();
            var playerJson = EditorJsonUtility.ToJson(player.GetComponent<EliasWalkAnimator>());
            var moved = plaza.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.name.Contains("Bench")).transform;
            moved.localPosition += new Vector3(.37f, .19f, 0);
            var position = new Vector3Int(-31, -23, 0);
            var extra = new Vector3Int(32, -23, 0);
            Ground.SetTile(extra, Ground.GetTile(position));
            Ground.SetTileFlags(position, TileFlags.None);
            var custom = new Color(.21f, .43f, .57f, .63f);
            var matrix = Matrix4x4.Translate(new Vector3(.125f, .0625f, 0));
            Ground.SetColor(position, custom); Ground.SetTransformMatrix(position, matrix);
            Ground.SetTileFlags(position, TileFlags.LockColor | TileFlags.LockTransform);
            string transforms = Transforms(), geometry = Geometry(), cells = Cells(), sprites = Sprites();
            Apply(true);
            Assert.That(Call("GetState", scene), Is.EqualTo("After"));
            Assert.That(AssetDatabase.GetAssetPath(Ground.GetTile(extra)), Does.Contain("/After/"));
            Assert.That(Ground.GetColor(position), Is.EqualTo(custom));
            Assert.That(Ground.GetTransformMatrix(position), Is.EqualTo(matrix));
            Assert.That(Ground.GetTileFlags(position), Is.EqualTo(TileFlags.LockColor | TileFlags.LockTransform));
            AssertDecor(true);
            Apply(false);
            AssertDecor(false);
            Assert.That(Transforms(), Is.EqualTo(transforms));
            Assert.That(Geometry(), Is.EqualTo(geometry));
            Assert.That(Cells(), Is.EqualTo(cells));
            Assert.That(Sprites(), Is.EqualTo(sprites));
            Assert.That(EditorJsonUtility.ToJson(player.GetComponent<EliasWalkAnimator>()), Is.EqualTo(playerJson));
        }

        [Test]
        public void DuplicatedBenchAlsoUsesItsPairWithoutDuplicatingMap()
        {
            var source = plaza.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.name.Contains("Bench"));
            var clone = Object.Instantiate(source.gameObject, source.transform.parent);
            clone.transform.localPosition += Vector3.right * .5f;
            var renderer = clone.GetComponent<SpriteRenderer>();
            var before = renderer.sprite; string transforms = Transforms();
            var roots = scene.GetRootGameObjects().Select(g => g.name).ToArray();
            Apply(true);
            Assert.That(renderer.sprite, Is.Not.SameAs(before));
            Assert.That(AssetDatabase.GetAssetPath(renderer.sprite), Does.Contain("BenchAfter"));
            Apply(false);
            Assert.That(renderer.sprite, Is.SameAs(before));
            Assert.That(Transforms(), Is.EqualTo(transforms));
            Assert.That(scene.GetRootGameObjects().Select(g => g.name), Is.EqualTo(roots));
        }

        [Test]
        public void UndoRedoRestoresVisualsAndKeepsPositionEditedBetweenSwitches()
        {
            Apply(true);
            var moved = plaza.GetComponentsInChildren<SpriteRenderer>(true).First(r => r.name.Contains("Bench")).transform;
            moved.localPosition += new Vector3(.3f, .4f, 0);
            string transforms = Transforms(), after = Cells();
            Apply(false);
            Undo.PerformUndo();
            Assert.That(Call("GetState", scene), Is.EqualTo("After"));
            Assert.That(Cells(), Is.EqualTo(after)); AssertDecor(true);
            Assert.That(Transforms(), Is.EqualTo(transforms));
            Undo.PerformRedo();
            Assert.That(Call("GetState", scene), Is.EqualTo("Before")); AssertDecor(false);
            Assert.That(Transforms(), Is.EqualTo(transforms));
        }

        [Test]
        public void InvalidContextFailsBeforeChangingAnyCellOrSprite()
        {
            Fountain.gameObject.name = "TemporarilyMissingFountain";
            string cells = Cells(), sprites = Sprites();
            Assert.Throws<InvalidOperationException>(() => Apply(true));
            Assert.That(Cells(), Is.EqualTo(cells)); Assert.That(Sprites(), Is.EqualTo(sprites));
            var empty = EditorSceneManager.NewPreviewScene();
            try { Assert.Throws<InvalidOperationException>(() => Call("Apply", empty, true)); }
            finally { EditorSceneManager.ClosePreviewScene(empty); }
        }
    }
}
