using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;

// Editor authoring only: applies AgentScripts/sprite_rects.json (from compute_sprite_rects.py) to the character sheets.
// Existing sprite IDs are kept, so scene and prefab references stay valid.
// run_script --file AgentScripts/ApplySpriteRects.cs --entry ApplySpriteRects.Apply
public static class ApplySpriteRects
{
    [Serializable] private class Frame { public string sheet, name; public int x, y, w, h; public float pivotX, pivotY; }
    [Serializable] private class Frames { public Frame[] frames; }

    public static string Apply()
    {
        var data = JsonUtility.FromJson<Frames>(File.ReadAllText("AgentScripts/sprite_rects.json"));
        var applied = 0;
        foreach (var sheet in data.frames.Select(f => f.sheet).Distinct())
        {
            var path = "Assets/Art/Characters/" + sheet + ".png";
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            var factory = new SpriteDataProviderFactories();
            factory.Init();
            var provider = factory.GetSpriteEditorDataProviderFromObject(importer);
            provider.InitSpriteEditorDataProvider();
            var rects = provider.GetSpriteRects();
            foreach (var frame in data.frames.Where(f => f.sheet == sheet))
            {
                var rect = rects.Single(r => r.name == frame.name);
                rect.rect = new Rect(frame.x, frame.y, frame.w, frame.h);
                rect.alignment = SpriteAlignment.Custom;
                rect.pivot = new Vector2(frame.pivotX, frame.pivotY);
                applied++;
            }
            provider.SetSpriteRects(rects);
            provider.Apply();
            importer.SaveAndReimport();
        }
        return applied + " frames applied.";
    }
}
