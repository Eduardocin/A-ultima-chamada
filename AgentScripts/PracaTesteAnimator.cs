using System.Linq;
using UltimaChamada.Player;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Editor authoring only: attaches the walk animator to the player of PracaTeste.
public static class PracaTesteAnimator
{
    public static string Attach()
    {
        var player = GameObject.Find("Player");
        var visual = player.transform.Find("Visual").GetComponent<SpriteRenderer>();
        var animator = player.GetComponent<SpriteWalkAnimator>() ?? player.AddComponent<SpriteWalkAnimator>();
        var all = AssetDatabase.LoadAllAssetsAtPath("Assets/Art/Characters/Elias.png").OfType<Sprite>().ToArray();
        var so = new SerializedObject(animator);
        so.FindProperty("body").objectReferenceValue = player.GetComponent<Rigidbody2D>();
        so.FindProperty("spriteRenderer").objectReferenceValue = visual;
        foreach (var pair in new[] { ("down", "Down"), ("left", "Left"), ("right", "Right"), ("up", "Up") })
        {
            var prop = so.FindProperty(pair.Item1);
            prop.arraySize = 4;
            for (var i = 0; i < 4; i++)
                prop.GetArrayElementAtIndex(i).objectReferenceValue = all.Single(s => s.name == $"Elias_{pair.Item2}_{i}");
        }
        so.ApplyModifiedPropertiesWithoutUndo();
        EditorSceneManager.MarkSceneDirty(player.scene);
        EditorSceneManager.SaveScene(player.scene);
        return "Animator attached";
    }
}
