using System;
using System.Linq;
using UltimaChamada.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using Object = UnityEngine.Object;

// Editor authoring only (UI09, S6-MA-01): the pixel-art interface, style B "Noite de Aurora". Changes appearance only:
// sprites, slicing and colors of existing Images; no object is added, removed or moved.
// Batch: copy this file (with Ui04Setup.cs and Ui03Setup.cs, which call it) to Assets/Editor/_AgentTemp/, run
//   Unity -batchmode -projectPath . -executeMethod Ui09Setup.ApplyAll -quit
// Sprites come from AgentScripts/generate_ui_sprites.py.
public static class Ui09Setup
{
    private const string Art = "Assets/Art/UI/";
    // 1 sprite pixel = 2.5 canvas units at the 1920x1080 reference (sprites at 100 PPU, canvas reference 100):
    // thick enough to read as pixel art, thin enough that existing text keeps clear of the frame.
    private const float PixelScale = 0.4f;
    private static readonly Color Lilac = new Color32(0x6D, 0x5F, 0x8A, 0xFF);
    private static readonly Color Gold = new Color32(0xE0, 0xB4, 0x5A, 0xFF);

    public static readonly string[] Scenes =
    {
        "Assets/Scenes/Title.unity", "Assets/Scenes/PlazaTerrainV2Prototype.unity", "Assets/Scenes/Cafeteria.unity",
        "Assets/Scenes/Ending.unity", "Assets/Scenes/CafeteriaEmBreve.unity", "Assets/Scenes/PracaTeste.unity"
    };

    private static readonly (string name, Vector4 border)[] Sprites =
    {
        ("UI_Panel", new Vector4(5, 5, 5, 5)), ("UI_Button", new Vector4(4, 4, 4, 4)),
        ("UI_SliderTrack", new Vector4(2, 2, 2, 2)), ("UI_SliderHandle", Vector4.zero)
    };

    public static void ApplyAll()
    {
        ImportSprites();
        foreach (var path in Scenes) ApplyToScene(path);
    }

    // UI09-SPRITES: Sprite, 9-slice border, Point filter, uncompressed, no mipmaps.
    public static void ImportSprites()
    {
        foreach (var (name, border) in Sprites)
        {
            var path = Art + name + ".png";
            var importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) throw new InvalidOperationException($"UI09: missing {path}; run generate_ui_sprites.py.");
            importer.textureType = TextureImporterType.Sprite;
            importer.spriteImportMode = SpriteImportMode.Single;
            importer.spritePixelsPerUnit = 100f;
            importer.spriteBorder = border;
            importer.filterMode = FilterMode.Point;
            importer.textureCompression = TextureImporterCompression.Uncompressed;
            importer.mipmapEnabled = false;
            importer.alphaIsTransparency = true;
            importer.SaveAndReimport();
        }
    }

    public static void ApplyToScene(string path)
    {
        var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
        var counts = new int[4];
        foreach (var button in Object.FindObjectsByType<Button>(FindObjectsInactive.Include)) { StyleButton(button); counts[0]++; }
        foreach (var slider in Object.FindObjectsByType<Slider>(FindObjectsInactive.Include)) { StyleSlider(slider); counts[1]++; }
        foreach (var image in Object.FindObjectsByType<Image>(FindObjectsInactive.Include).Where(IsPanel)) { StylePanel(image); counts[2]++; }
        foreach (var view in Object.FindObjectsByType<DialogueView>(FindObjectsInactive.Include))
        {
            var speaker = new SerializedObject(view).FindProperty("speakerLabel").objectReferenceValue as TMPro.TMP_Text;
            if (speaker == null) continue;
            speaker.color = Gold; // the speaker's name in gold, in place of a separate name tag (appearance only)
            EditorUtility.SetDirty(speaker);
            counts[3]++;
        }
        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        Debug.Log($"UI09 styled {path}: {counts[0]} buttons, {counts[1]} sliders, {counts[2]} panels, {counts[3]} speaker names.");
    }

    // A panel is a dark, mostly opaque Image that is not fullscreen and not part of a control.
    public static bool IsPanel(Image image)
    {
        if (image.GetComponent<Selectable>() != null || image.GetComponentInParent<Slider>(true) != null) return false;
        var rect = (RectTransform)image.transform;
        if (rect.anchorMin == Vector2.zero && rect.anchorMax == Vector2.one) return false; // stretched: curtain, overlay, video
        var c = image.color;
        return c.a >= 0.75f && Mathf.Max(c.r, Mathf.Max(c.g, c.b)) <= 0.2f;
    }

    public static void StylePanel(Image image)
    {
        var outline = image.GetComponent<Outline>(); // the old flat border would draw over the pixel frame
        if (outline != null) Object.DestroyImmediate(outline);
        Slice(image, Sprite("UI_Panel"));
        image.color = Color.white; // the sprite carries the colors
        EditorUtility.SetDirty(image);
    }

    public static void StyleButton(Button button)
    {
        var image = button.targetGraphic as Image;
        if (image == null) image = button.GetComponent<Image>(); // Unity objects: no ?? (fake null)
        if (image != null)
        {
            Slice(image, Sprite("UI_Button"));
            image.color = Color.white;
            EditorUtility.SetDirty(image);
        }
        var colors = button.colors;
        colors.normalColor = Lilac;
        colors.highlightedColor = Gold;
        colors.selectedColor = Gold;
        button.colors = colors;
        EditorUtility.SetDirty(button);
    }

    public static void StyleSlider(Slider slider)
    {
        var track = slider.transform.Find("Background")?.GetComponent<Image>();
        if (track != null)
        {
            Slice(track, Sprite("UI_SliderTrack"));
            track.color = Color.white;
            EditorUtility.SetDirty(track);
        }
        var handle = slider.handleRect != null ? slider.handleRect.GetComponent<Image>() : null;
        if (handle != null)
        {
            handle.sprite = Sprite("UI_SliderHandle");
            handle.type = Image.Type.Simple;
            handle.color = Color.white;
            EditorUtility.SetDirty(handle);
        }
    }

    private static void Slice(Image image, Sprite sprite)
    {
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.fillCenter = true;
        image.pixelsPerUnitMultiplier = PixelScale;
    }

    private static Sprite Sprite(string name)
    {
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Art + name + ".png");
        if (sprite == null) throw new InvalidOperationException($"UI09: {name} is not imported as a sprite; run Ui09Setup.ImportSprites.");
        return sprite;
    }
}
