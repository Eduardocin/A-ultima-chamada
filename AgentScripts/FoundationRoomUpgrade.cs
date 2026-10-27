using System;
using UltimaChamada.Camera;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Tilemaps;
using Object = UnityEngine.Object;

// Editor authoring only. Preserves scene actors, GUIDs and unrelated scene objects.
public static class FoundationRoomUpgrade
{
    public static string Apply()
    {
        if (EditorApplication.isPlaying) throw new InvalidOperationException("Stop Play Mode before upgrading Foundation.");
        for (var i = 0; i < SceneManager.sceneCount; i++)
            if (SceneManager.GetSceneAt(i).isDirty) throw new InvalidOperationException("Save the open scene before upgrading Foundation.");
        const string scenePath = "Assets/Scenes/Foundation.unity";
        const string tilePath = "Assets/Art/Placeholders/FoundationWall.asset";
        var scene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Single);
        var environment = GameObject.Find("Environment").transform;
        var tile = AssetDatabase.LoadAssetAtPath<Tile>(tilePath);
        if (tile == null)
        {
            tile = ScriptableObject.CreateInstance<Tile>();
            tile.sprite = AssetDatabase.LoadAssetAtPath<Sprite>("Assets/Art/Placeholders/Square.png");
            tile.color = new Color(0.42f, 0.48f, 0.55f);
            tile.colliderType = Tile.ColliderType.Grid;
            AssetDatabase.CreateAsset(tile, tilePath);
        }
        var grid = environment.Find("RoomGrid");
        if (grid == null)
        {
            grid = new GameObject("RoomGrid", typeof(Grid)).transform;
            grid.SetParent(environment, false);
            // One unit sprite and grid cell become 0.5 world units together.
            grid.localScale = new Vector3(0.5f, 0.5f, 1f);
            grid.localPosition = new Vector3(-0.25f, -0.25f, 0);
            var walls = new GameObject("Walls", typeof(Tilemap), typeof(TilemapRenderer));
            walls.transform.SetParent(grid, false);
            var renderer = walls.GetComponent<TilemapRenderer>();
            renderer.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Placeholders/FoundationSprite.mat");
            var map = walls.GetComponent<Tilemap>();
            for (var x = -24; x <= 24; x++)
                for (var y = -16; y <= 16; y++)
                    if (x == -24 || x == 24 || y == -16 || y == 16)
                        map.SetTile(new Vector3Int(x, y, 0), tile);
            var body = walls.AddComponent<Rigidbody2D>();
            body.bodyType = RigidbodyType2D.Static;
            var composite = walls.AddComponent<CompositeCollider2D>();
            composite.geometryType = CompositeCollider2D.GeometryType.Polygons;
            composite.generationType = CompositeCollider2D.GenerationType.Synchronous;
            var collider = walls.AddComponent<TilemapCollider2D>();
            collider.compositeOperation = Collider2D.CompositeOperation.Merge;
            collider.ProcessTilemapChanges();
        }
        foreach (var name in new[] { "WestWall", "EastWall", "NorthWall", "SouthWall" })
        {
            var wall = environment.Find(name);
            if (wall != null) Object.DestroyImmediate(wall.gameObject);
        }
        var follow = Object.FindAnyObjectByType<CameraFollow>();
        follow.SetRoomBounds(new Rect(-12.25f, -8.25f, 24.5f, 16.5f));
        EditorUtility.SetDirty(follow);
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene, scenePath)) throw new InvalidOperationException("Foundation could not be saved.");

        const string prefabPath = "Assets/Prefabs/Player/Player.prefab";
        var player = PrefabUtility.LoadPrefabContents(prefabPath);
        try
        {
            var interaction = player.GetComponent<UltimaChamada.Interaction.PlayerInteraction>();
            var so = new SerializedObject(interaction);
            so.FindProperty("facingDistance").floatValue = 0.5f;
            var point = (Transform)so.FindProperty("interactionPoint").objectReferenceValue;
            point.localPosition = new Vector3(0,-0.5f,point.localPosition.z);
            so.ApplyModifiedPropertiesWithoutUndo();
            PrefabUtility.SaveAsPrefabAsset(player, prefabPath);
        }
        finally { PrefabUtility.UnloadPrefabContents(player); }
        AssetDatabase.SaveAssets();
        return "Foundation walls merged as Tilemap/Composite, camera bounds assigned, Player point persisted.";
    }
}
