using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace UltimaChamada.Tests
{
    // UI09-SPRITES: the interface sprites exist, are 9-sliced where they stretch and stay crisp (Point, no mipmaps).
    public class Ui09SpriteTests
    {
        [TestCase("UI_Panel", 5)]
        [TestCase("UI_Button", 4)]
        [TestCase("UI_SliderTrack", 2)]
        [TestCase("UI_SliderHandle", 0)]
        public void SpriteIsImportedForPixelArt(string name, int border)
        {
            var path = "Assets/Art/UI/" + name + ".png";
            var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(path);
            Assert.That(sprite, Is.Not.Null, path + " (run AgentScripts/generate_ui_sprites.py and Ui09Setup.ImportSprites)");
            Assert.That(sprite.border, Is.EqualTo(new Vector4(border, border, border, border)));
            var importer = (TextureImporter)AssetImporter.GetAtPath(path);
            Assert.That(importer.filterMode, Is.EqualTo(FilterMode.Point));
            Assert.That(importer.mipmapEnabled, Is.False);
            Assert.That(importer.textureCompression, Is.EqualTo(TextureImporterCompression.Uncompressed));
        }
    }
}
