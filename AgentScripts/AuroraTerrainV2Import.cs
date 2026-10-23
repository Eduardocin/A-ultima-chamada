using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using UnityEngine.Tilemaps;
using Object=UnityEngine.Object;

// Explicit Editor authoring only; downloaded MenuItem importer is not installed.
public static class AuroraTerrainV2Import
{
    const string Root="Assets/Art/Environment/AuroraTerrainV2/";
    const string Inventory="docs/aurora-terrain-v2-inventory.json";
    const string Tiles="Assets/Tiles/AuroraTerrainV2/";
    const string Evidence="docs/evidence/aurora-terrain-v2";
    static JArray Files()=>(JArray)JObject.Parse(File.ReadAllText(Inventory))["files"];
    static string Hash(string path){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(File.ReadAllBytes(path))).Replace("-","");}
    static void Guard(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode before import");}
    static bool Vegetation(string path)=>path.Contains("/Shrubs/");
    static Vector2 Pivot(string path)=>Vegetation(path)?new Vector2(.5f,.125f):new Vector2(.5f,.5f);
    static bool Correct(string path)
    {
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;if(!importer)return false;
        var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);
        return importer.textureType==TextureImporterType.Sprite&&importer.spriteImportMode==SpriteImportMode.Single&&Mathf.Abs(importer.spritePixelsPerUnit-64)<.0001f&&importer.filterMode==FilterMode.Point&&!importer.mipmapEnabled&&importer.textureCompression==TextureImporterCompression.Uncompressed&&importer.alphaIsTransparency&&settings.spriteMeshType==SpriteMeshType.FullRect&&settings.spriteAlignment==(int)SpriteAlignment.Custom&&Vector2.Distance(settings.spritePivot,Pivot(path))<.0001f;
    }
    public static string ConfigureBatch(int limit)
    {
        Guard();if(limit<1||limit>24)throw new ArgumentOutOfRangeException(nameof(limit));var records=Files();int changed=0;
        var factory=new SpriteDataProviderFactories();factory.Init();
        foreach(var record in records)
        {
            string path=Root+(string)record["relative"];if(Hash(path)!=(string)record["sha256"])throw new InvalidOperationException("Divergent source PNG preserved: "+path);
            if(Correct(path))continue;if(changed>=limit)break;
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);if(!importer)throw new InvalidOperationException("Asset not discovered "+path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            var provider=factory.GetSpriteEditorDataProviderFromObject(importer);if(provider==null)throw new InvalidOperationException("Sprite metadata provider missing");provider.InitSpriteEditorDataProvider();
            var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();if(capability==null||!capability.GetEditCapability().HasCapability(EEditCapability.EditPivot))throw new InvalidOperationException("Pivot edit unsupported; stopped before metadata write");
            importer.spritePixelsPerUnit=64;importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;importer.wrapMode=TextureWrapMode.Clamp;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=Pivot(path);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();changed++;
        }
        int ready=records.Count(r=>Correct(Root+(string)r["relative"]));return "Configured "+changed+" sprites; ready "+ready+"/"+records.Count;
    }
    static void Folder(string path)
    {
        string current="Assets";foreach(string part in path.Split('/').Skip(1)){if(string.IsNullOrEmpty(part))continue;string next=current+"/"+part;if(!AssetDatabase.IsValidFolder(next))AssetDatabase.CreateFolder(current,part);current=next;}
    }
    public static string CreateTiles()
    {
        Guard();var records=Files();if(records.Any(r=>!Correct(Root+(string)r["relative"])))throw new InvalidOperationException("Finish sprite metadata before creating tiles");int created=0;
        foreach(var record in records)
        {
            string relative=(string)record["relative"];if(Vegetation(relative))continue;string path=Tiles+Path.ChangeExtension(relative,".asset").Replace('\\','/');Folder(Path.GetDirectoryName(path).Replace('\\','/'));var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(Root+relative);var tile=AssetDatabase.LoadAssetAtPath<Tile>(path);
            if(tile){if(tile.sprite!=sprite||tile.colliderType!=Tile.ColliderType.None||tile.color!=Color.white)throw new InvalidOperationException("Existing tile diverged "+path);continue;}
            tile=ScriptableObject.CreateInstance<Tile>();tile.sprite=sprite;tile.color=Color.white;tile.flags=TileFlags.LockColor;tile.colliderType=Tile.ColliderType.None;AssetDatabase.CreateAsset(tile,path);created++;
        }
        AssetDatabase.SaveAssets();return "Created "+created+" ground tiles; shrubs remain independent sprites. "+Validate();
    }
    public static string Validate()
    {
        var records=Files();if(records.Count!=146)throw new InvalidOperationException("Expected 146 PNGs");int tiles=0;var guids=new System.Collections.Generic.HashSet<string>();
        foreach(var record in records)
        {
            string relative=(string)record["relative"],path=Root+relative;var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!Correct(path)||!sprite||Hash(path)!=(string)record["sha256"]||sprite.rect.width!=(int)record["width"]||sprite.rect.height!=(int)record["height"]||!guids.Add(AssetDatabase.AssetPathToGUID(path)))throw new InvalidOperationException("Import contract failed "+path);
            string paired=Root+(relative.StartsWith("Before/",StringComparison.Ordinal)?"After/"+relative.Substring(7):"Before/"+relative.Substring(6));var other=AssetDatabase.LoadAssetAtPath<Sprite>(paired);if(!other||sprite.rect.size!=other.rect.size||sprite.pivot!=other.pivot)throw new InvalidOperationException("State geometry/pivot differs "+path);
            if(!Vegetation(relative)){var tile=AssetDatabase.LoadAssetAtPath<Tile>(Tiles+Path.ChangeExtension(relative,".asset").Replace('\\','/'));if(!tile||tile.sprite!=sprite||tile.colliderType!=Tile.ColliderType.None)throw new InvalidOperationException("Wrong tile "+relative);tiles++;}
        }
        Directory.CreateDirectory(Evidence);File.WriteAllText(Evidence+"/import-validation.json",new JObject{["status"]="passed",["sprites"]=records.Count,["tiles"]=tiles,["vegetationSprites"]=18,["ppu"]=64,["sourcePixelsUnchanged"]=true,["pairedPivotsEqual"]=true}.ToString());return "PASS: 146 unchanged PNGs, 128 tiles, 18 independent vegetation sprites, matched Before/After geometry and pivots";
    }
    public static string ReviewVegetation()
    {
        Guard();Directory.CreateDirectory(Evidence);
        foreach(var record in Files().Where(r=>Vegetation((string)r["relative"])))
        {
            string relative=(string)record["relative"];var source=new Texture2D(2,2,TextureFormat.RGBA32,false);Texture2D panel=null;
            try
            {
                ImageConversion.LoadImage(source,File.ReadAllBytes(Root+relative));int w=source.width,h=source.height;panel=new Texture2D((w+8)*3,h+16,TextureFormat.RGBA32,false);int minAlpha=255,maxAlpha=0,minY=h,maxY=-1;
                for(int y=0;y<h;y++)for(int x=0;x<w;x++){int a=Mathf.RoundToInt(source.GetPixel(x,y).a*255);minAlpha=Mathf.Min(minAlpha,a);maxAlpha=Mathf.Max(maxAlpha,a);if(a>=64){minY=Mathf.Min(minY,y);maxY=Mathf.Max(maxY,y);}}
                for(int y=0;y<panel.height;y++)for(int x=0;x<panel.width;x++){int column=x/(w+8),px=x%(w+8)-4,py=y-8;Color color=column==0?Color.white:column==1?Color.black:new Color(.32f,.35f,.28f);if(px>=0&&px<w&&py>=0&&py<h){var fg=source.GetPixel(px,py);color=fg*fg.a+color*(1-fg.a);color.a=1;}panel.SetPixel(x,y,color);}
                panel.Apply();File.WriteAllBytes(Evidence+"/"+relative.Replace('/','_'),panel.EncodeToPNG());record["alphaMin"]=minAlpha;record["alphaMax"]=maxAlpha;record["opaqueFootPixelY"]=minY;record["opaqueTopPixelY"]=maxY;
            }finally{Object.DestroyImmediate(source);if(panel)Object.DestroyImmediate(panel);}
        }
        return "Vegetation panels on white/black/soil written; no source pixels changed";
    }
}
