using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace UltimaChamada.Tests
{
    [Category("BuildingAssets")]
    public class PlazaBuildingAssetsTests
    {
        [Serializable] public class Slice {public string id,role,state,pair,decision,destination,derivedSha256;public int fringeThreshold=-1;}
        [Serializable] public class Manifest {public string source,sourceSha256;public Slice[] slices;}
        const string ManifestPath="docs/plaza-buildings-slices.json";
        static Manifest Load()=>JsonUtility.FromJson<Manifest>(File.ReadAllText(ManifestPath));
        static Slice[] Accepted(){var a=Load().slices.Where(s=>s.decision=="accepted").ToArray();Assert.That(a,Is.Not.Empty,"BLD-01: no accepted slices");return a;}
        static string Hash(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}
        static Vector2 Pivot(Sprite s)=>new Vector2(s.pivot.x/s.rect.width,s.pivot.y/s.rect.height);

        [Test] public void ApprovedSelectionIncludesActualPartners()
        {
            // Contact sheet labels identify Before slices; After numbering differs for roofs and extras.
            var expected=new[]{"storefront00","storefront01","storefront02","storefront03","storefront04",
                "roof01","roof03","roof05","roof08","roof10","roof13","roof11","roof12","roof15",
                "extra04","extra07","extra08","extra11","extra00","extra02","extra09"};
            var all=Load().slices;var accepted=Accepted();
            Assert.That(accepted.Where(s=>s.state=="Before").Select(s=>s.id),
                Is.EquivalentTo(expected.Select(id=>id+"Before")),"BLD-01 approved contact sheet selection");
            Assert.That(accepted.Length,Is.EqualTo(42));
            foreach(var id in expected)
            {
                var before=all.Single(s=>s.id==id+"Before");
                var after=accepted.SingleOrDefault(s=>s.id==before.pair);
                Assert.That(after,Is.Not.Null,"Actual partner of "+before.id);
                Assert.That(after.state,Is.EqualTo("After"));
                Assert.That(after.pair,Is.EqualTo(before.id));
            }
        }

        [Test] public void AcceptedSlicesExistWithImportSettings()
        {
            foreach(var s in Accepted())
            {
                Assert.That(s.destination,Does.StartWith("Assets/Art/Environment/Plaza/Buildings/"+s.state+"/"),"BLD-01 destination "+s.id);
                var importer=AssetImporter.GetAtPath(s.destination) as TextureImporter;Assert.That(importer,Is.Not.Null,"BLD-01 missing import "+s.id);
                Assert.That(importer.spritePixelsPerUnit,Is.EqualTo(48.5f),"PPU "+s.id);
                Assert.That(importer.filterMode,Is.EqualTo(FilterMode.Point),"filter "+s.id);
                Assert.That(importer.mipmapEnabled,Is.False,"mipmaps "+s.id);
                Assert.That(importer.textureCompression,Is.EqualTo(TextureImporterCompression.Uncompressed),"compression "+s.id);
                var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(s.destination);Assert.That(sprite,Is.Not.Null,"sprite "+s.id);
                Assert.That(Vector2.Distance(Pivot(sprite),new Vector2(.5f,0)),Is.LessThan(.001f),"pivot "+s.id);
            }
        }
        [Test] public void PairsShareWidthAndPivot()
        {
            var accepted=Accepted();
            foreach(var s in accepted.Where(s=>s.state=="Before"))
            {
                var partner=accepted.SingleOrDefault(a=>a.id==s.pair);Assert.That(partner,Is.Not.Null,"BLD-01 accepted slice without accepted pair: "+s.id);
                var before=AssetDatabase.LoadAssetAtPath<Sprite>(s.destination);var after=AssetDatabase.LoadAssetAtPath<Sprite>(partner.destination);
                Assert.That(Mathf.Abs(before.bounds.size.x-after.bounds.size.x),Is.LessThan(.0001f),"width "+s.id);
                Assert.That(Vector2.Distance(Pivot(before),Pivot(after)),Is.LessThan(.001f),"pivot pair "+s.id);
            }
        }
        [Test] public void FringeThresholdIsRecordedAndRespected()
        {
            foreach(var s in Accepted())
            {
                Assert.That(s.fringeThreshold,Is.InRange(0,64),"BLD-02 threshold "+s.id);
                var bytes=File.ReadAllBytes(s.destination);Assert.That(Hash(bytes),Is.EqualTo(s.derivedSha256),"BLD-02 hash "+s.id);
                var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
                try
                {
                    Assert.That(texture.LoadImage(bytes),Is.True);
                    int low=texture.GetPixels32().Count(p=>p.a>0&&p.a<=s.fringeThreshold);
                    Assert.That(low,Is.Zero,"BLD-02 pixels at or below threshold in "+s.id);
                }
                finally{Object.DestroyImmediate(texture);}
            }
        }
        [Test] public void SourceSheetIsUnchanged()
        {
            var m=Load();Assert.That(Hash(File.ReadAllBytes(m.source)),Is.EqualTo(m.sourceSha256),"BLD-01 source sheet changed");
        }
    }
}
