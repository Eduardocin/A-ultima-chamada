using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Editor authoring only: experimental visual test, outside sprite scope (art replacement is planned for sprint 7).
// run_script --file AgentScripts/PracaTesteSetup.cs --entry PracaTesteSetup.ImportSprites
public static class PracaTesteSetup
{
    private const string Characters = "Assets/Art/Characters/";
    private const string MapPath = "Assets/Art/Environment/PracaDaFonte.png";
    private const float MapPpu = 64f;
    private const float CharacterPpu = 256f;
    private static readonly string[] Rows = { "Down", "Left", "Right", "Up" };

    // Initialize missing frames on a grid; retain existing IDs, tight crops and custom pivots on reimport.
    // For new sheets, run compute_sprite_rects.py + ApplySpriteRects.Apply afterwards.
    public static string ImportSprites()
    {
        foreach (var name in new[] { "Caio", "DonaMarta", "Elias", "Helena" })
        {
            var path = Characters + name + ".png";
            var importer = Configure(path, CharacterPpu, SpriteImportMode.Multiple);
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            const int cell = 313;
            var existing = new System.Collections.Generic.List<SpriteRect>(provider.GetSpriteRects());
            var rects = new System.Collections.Generic.List<SpriteRect>();
            for (var row = 0; row < 4; row++)
                for (var col = 0; col < 4; col++)
                {
                    var frameName = $"{name}_{Rows[row]}_{col}";
                    var previous = existing.Find(rect => rect.name == frameName);
                    rects.Add(previous ?? new SpriteRect
                    {
                        name = frameName,
                        spriteID = GUID.Generate(),
                        rect = new Rect(col * cell, texture.height - (row + 1) * cell, cell, cell),
                        alignment = SpriteAlignment.Custom,
                        pivot = new Vector2(0.5f, 0.12f)
                    });
                }
            provider.SetSpriteRects(rects.ToArray());
            provider.Apply();
            importer.SaveAndReimport();
        }
        Configure(MapPath, MapPpu, SpriteImportMode.Single);
        return "Imported 4 character sheets (4x4) and the map.";
    }

    private static TextureImporter Configure(string path, float ppu, SpriteImportMode mode)
    {
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = mode;
        importer.spritePixelsPerUnit = ppu;
        importer.mipmapEnabled = false;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.maxTextureSize = 2048;
        importer.SaveAndReimport();
        return importer;
    }

}
