using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Editor-only authoring through Pipeline run_script; never a runtime dependency.
public static class PlazaDressingAssets
{
    const string Catalog="docs/plaza-dressing-slices.json";
    const string Evidence="docs/evidence/plaza-dressing";
    static JArray Slices()=> (JArray)JObject.Parse(File.ReadAllText(Catalog))["slices"];
    static void RequireCleanEditMode()
    {
        if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode first");
        for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved; asset authoring refused");
    }
    static string Hash(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}
    static Texture2D Load(string path){var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!ImageConversion.LoadImage(texture,File.ReadAllBytes(path))){Object.DestroyImmediate(texture);throw new IOException("Invalid PNG "+path);}return texture;}
    static void ValidateCatalog(JArray slices)
    {
        if(slices.Select(s=>(string)s["id"]).Distinct().Count()!=slices.Count||slices.Select(s=>(string)s["destination"]).Distinct().Count()!=slices.Count)throw new InvalidOperationException("Duplicate IDs/destinations");
        foreach(var s in slices)
        {
            string path=(string)s["destination"];
            if(!path.StartsWith("Assets/Art/Environment/Plaza/",StringComparison.Ordinal)||path.Contains("..")||!path.EndsWith("Before.png",StringComparison.Ordinal))throw new InvalidOperationException("Invalid destination");
            if(Hash(File.ReadAllBytes((string)s["source"]))!=(string)s["sourceSha256"])throw new InvalidOperationException("Source hash changed");
            if((float)s["ppu"]<=0||(float)s["pivotX"]<0||(float)s["pivotX"]>1||(float)s["pivotY"]<0||(float)s["pivotY"]>1)throw new InvalidOperationException("Invalid scale/pivot");
            var source=Load((string)s["source"]);
            try{if((int)s["x"]<0||(int)s["top"]<0||(int)s["width"]<=0||(int)s["height"]<=0||(int)s["x"]+(int)s["width"]>source.width||(int)s["top"]+(int)s["height"]>source.height)throw new InvalidOperationException("Crop outside source");}
            finally{Object.DestroyImmediate(source);}
        }
    }
    public static string ExtractCandidates()
    {
        RequireCleanEditMode();var slices=Slices();ValidateCatalog(slices);Directory.CreateDirectory(Evidence);
        foreach(JObject s in slices.Where(s=>(string)s["decision"]!="rejected"))
        {
            var source=Load((string)s["source"]);Texture2D crop=null;
            try
            {
                int w=(int)s["width"],h=(int)s["height"];
                crop=new Texture2D(w,h,TextureFormat.RGBA32,false);crop.SetPixels(source.GetPixels((int)s["x"],source.height-(int)s["top"]-h,w,h));crop.Apply();
                byte[] bytes=crop.EncodeToPNG();s["derivedSha256"]=Hash(bytes);
                File.WriteAllBytes(Evidence+"/"+s["id"]+"-candidate.png",bytes);WritePanel(crop,(string)s["id"]);
            }
            finally{Object.DestroyImmediate(source);if(crop)Object.DestroyImmediate(crop);}
        }
        File.WriteAllText(Catalog,new JObject{["slices"]=slices}.ToString());
        return "Candidate panels written outside Assets; no accepted import implied";
    }
    public static string WriteContexts()
    {
        foreach(var s in Slices().Where(s=>new[]{"PlazaShutteredStorefrontBefore","PlazaStoneWallBefore","PlazaWoodenCrateBefore"}.Contains((string)s["id"])))
        {
            var source=Load((string)s["source"]);Texture2D context=null;
            try
            {
                int x=Mathf.Max(0,(int)s["x"]-20),top=Mathf.Max(0,(int)s["top"]-20),w=Mathf.Min(source.width-x,(int)s["width"]+40),h=Mathf.Min(source.height-top,(int)s["height"]+40);
                context=new Texture2D(w,h,TextureFormat.RGBA32,false);context.SetPixels(source.GetPixels(x,source.height-top-h,w,h));context.Apply();File.WriteAllBytes(Evidence+"/"+s["id"]+"-context.png",context.EncodeToPNG());
            }finally{Object.DestroyImmediate(source);if(context)Object.DestroyImmediate(context);}
        }
        return "Context crops written for boundary inspection";
    }
    static void WritePanel(Texture2D crop,string id)
    {
        const int margin=10;int cell=crop.width+margin*2;
        var panel=new Texture2D(cell*3,crop.height+margin*2,TextureFormat.RGBA32,false);var floor=Load("Assets/Art/Environment/Plaza/Terrain/PlazaStoneFloor.png");
        try
        {
            for(int y=0;y<panel.height;y++)for(int x=0;x<panel.width;x++)
            {
                int col=x/cell,px=x%cell-margin,py=y-margin;
                Color bg=col==0?Color.white:col==1?Color.black:floor.GetPixel(x%floor.width,y%floor.height);bg.a=1;
                if(px>=0&&py>=0&&px<crop.width&&py<crop.height){Color fg=crop.GetPixel(px,py);bg=fg*fg.a+bg*(1-fg.a);bg.a=1;}
                panel.SetPixel(x,y,bg);
            }
            panel.Apply();File.WriteAllBytes(Evidence+"/"+id+"-review.png",panel.EncodeToPNG());
        }
        finally{Object.DestroyImmediate(panel);Object.DestroyImmediate(floor);}
    }
    public static string ConfigureAcceptedImports()
    {
        RequireCleanEditMode();var slices=Slices();ValidateCatalog(slices);
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string path=(string)s["destination"];var bytes=File.ReadAllBytes(Evidence+"/"+s["id"]+"-candidate.png");
            if(Hash(bytes)!=(string)s["derivedSha256"])throw new InvalidOperationException("Candidate hash mismatch");
            if(File.Exists(path)&&Hash(File.ReadAllBytes(path))!=Hash(bytes))throw new InvalidOperationException("Divergent destination preserved: "+path);
        }
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string path=(string)s["destination"];Directory.CreateDirectory(Path.GetDirectoryName(path));
            if(!File.Exists(path))File.Copy(Evidence+"/"+s["id"]+"-candidate.png",path);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;
            importer.filterMode=FilterMode.Point;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.mipmapEnabled=false;importer.alphaIsTransparency=true;importer.spritePixelsPerUnit=(float)s["ppu"];
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2((float)s["pivotX"],(float)s["pivotY"]);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);return ValidateAcceptedAssets();
    }
    public static string ValidateAcceptedAssets()
    {
        var slices=Slices();ValidateCatalog(slices);int count=0;
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string path=(string)s["destination"];if(Hash(File.ReadAllBytes(path))!=(string)s["derivedSha256"])throw new InvalidOperationException("Derivative hash changed");
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);
            if(!sprite||importer.textureType!=TextureImporterType.Sprite||importer.spriteImportMode!=SpriteImportMode.Single||importer.filterMode!=FilterMode.Point||importer.mipmapEnabled||importer.textureCompression!=TextureImporterCompression.Uncompressed||Mathf.Abs(importer.spritePixelsPerUnit-(float)s["ppu"])>.001f)throw new InvalidOperationException("Invalid sprite import: "+path);
            if(Vector2.Distance(sprite.pivot,new Vector2((float)s["pivotX"]*sprite.rect.width,(float)s["pivotY"]*sprite.rect.height))>.01f)throw new InvalidOperationException("Wrong pivot");count++;
        }
        if(slices.Any(s=>(bool)s["required"]&&(string)s["decision"]!="accepted"))throw new InvalidOperationException("Required candidates not accepted");
        return "PASS: "+count+" accepted imports, hashes, PPU/pivots and originals valid";
    }
    public static string CheckValidationGuards()
    {
        var slices=Slices();ValidateCatalog(slices);int rejected=0;
        var mutations=new Action<JArray>[] {a=>a[1]["destination"]=a[0]["destination"],a=>a[0]["sourceSha256"]="bad",a=>a[0]["x"]=100000};
        foreach(var mutate in mutations){var copy=(JArray)slices.DeepClone();mutate(copy);try{ValidateCatalog(copy);}catch(InvalidOperationException){rejected++;}}
        if(rejected!=3)throw new InvalidOperationException("Guard accepted invalid catalog");return "PASS: duplicate destination, wrong source hash and out-of-bounds crop rejected before writes";
    }
}
