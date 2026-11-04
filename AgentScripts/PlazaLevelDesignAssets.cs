using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEditor.U2D.Sprites;
using UnityEngine;
using Object=UnityEngine.Object;

// Candidate extraction is outside Assets. Only reviewed entries can be imported.
public static class PlazaLevelDesignAssets
{
    const string Catalog="docs/plaza-level-design-slices.json";
    const string Evidence="docs/evidence/plaza-level-design";
    const string Destination="Assets/Art/Environment/Plaza/LevelDesign";
    const string Sources="Assets/Art/Environment/Plaza/Source/";
    static string Hash(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}
    static Texture2D Load(string path){var t=new Texture2D(2,2,TextureFormat.RGBA32,false);if(!ImageConversion.LoadImage(t,File.ReadAllBytes(path))){Object.DestroyImmediate(t);throw new IOException("Invalid image");}return t;}
    static JArray Slices()=>(JArray)JObject.Parse(File.ReadAllText(Catalog))["slices"];
    static void Guard(){if(EditorApplication.isPlayingOrWillChangePlaymode)throw new InvalidOperationException("Exit Play Mode");for(int i=0;i<UnityEngine.SceneManagement.SceneManager.sceneCount;i++)if(UnityEngine.SceneManagement.SceneManager.GetSceneAt(i).isDirty)throw new InvalidOperationException("Dirty scene preserved");}
    static JObject Crop(string id,string source,int x,int top,int w,int h,float ppu,string role)
    {
        return new JObject{["id"]=id,["source"]=source,["sourceSha256"]=Hash(File.ReadAllBytes(source)),["x"]=x,["top"]=top,["width"]=w,["height"]=h,["ppu"]=ppu,["pivotX"]=.5f,["pivotY"]=role=="tile"||role=="paving"?.5f:0f,["role"]=role,["destination"]=Destination+"/"+id+".png",["decision"]="candidate",["treatment"]="Rectangular source-pixel crop only; no RGB/alpha edits"};
    }
    public static string InitializeCatalog()
    {
        Guard();if(File.Exists(Catalog))return "Existing catalogue preserved";
        string terrain=Sources+"ChatGPT Image Oct 22, 2026, 06_00_35 PM-1.png",architecture=Sources+"ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png",vegetation=Sources+"ChatGPT Image Oct 22, 2026, 06_02_42 PM-2.png",objects=Sources+"ChatGPT Image Oct 22, 2026, 06_00_36 PM-2.png";
        var list=new JArray
        {
            Crop("LDStoneNeutralA",terrain,126,30,48,48,48,"tile"),
            Crop("LDStoneNeutralB",terrain,321,69,48,48,48,"tile"),
            Crop("LDStonePath",terrain,337,136,64,64,64,"tile"),
            Crop("LDBedLitter",vegetation,477,241,48,48,48,"tile"),
            Crop("LDRoofLeft",architecture,18,3,104,135,45,"structurePart"),
            Crop("LDRoofMiddle",architecture,125,25,113,98,45,"structurePart"),
            Crop("LDRoofRight",architecture,241,2,103,132,45,"structurePart"),
            Crop("LDWallPanel",architecture,15,214,122,99,60,"structurePart"),
            Crop("LDWindow",architecture,15,329,64,94,45,"structurePart"),
            Crop("LDMarketStall",objects,14,695,257,183,62,"object"),
            Crop("LDStoneRock",vegetation,132,225,67,64,65,"object"),
            Crop("LDDryShrubAlternate",vegetation,322,4,104,105,100,"object"),
            Crop("LDDryShrubNarrow",vegetation,642,17,68,76,80,"object"),
            Crop("LDLongHedge",vegetation,43,176,203,43,85,"object"),
            Crop("LDCornerWall",terrain,386,510,78,66,60,"object"),
            Crop("LDStoneSteps",terrain,19,567,102,86,64,"paving"),
            Crop("LDShopSign",architecture,408,709,100,85,75,"object")
        };
        int[] xs={18,129,239},ys={206,305,404},ws={104,104,101},hs={94,94,92};
        for(int row=0;row<3;row++)for(int column=0;column<3;column++)list.Add(Crop("LDPaving"+row+column,terrain,xs[column],ys[row],ws[column],hs[row],21,"paving"));
        string fountain="Assets/Art/Environment/Plaza/Structures/PlazaFountainBefore.png",tree="Assets/Art/Environment/Plaza/Vegetation/CherryTreeBeforeRestored.png";
        foreach(var pair in new[]{new{path=fountain,id="LDFountainBefore",ppu=77f},new{path=tree,id="LDHeroTreeBefore",ppu=235f}})
        {var t=Load(pair.path);list.Add(Crop(pair.id,pair.path,0,0,t.width,t.height,pair.ppu,"object"));Object.DestroyImmediate(t);}
        File.WriteAllText(Catalog,new JObject{["slices"]=list}.ToString());return list.Count+" proposed pieces; no import approved yet";
    }
    public static string FindQuietSoilCandidate()
    {
        Guard();var slices=Slices();if(slices.Any(s=>(string)s["id"]=="LDBedSoil"))return "Existing soil candidate preserved";
        string source=Sources+"ChatGPT Image Oct 22, 2026, 06_02_42 PM-2.png";var texture=Load(source);float best=float.MaxValue;int bx=0,by=0;
        try{for(int top=120;top<300;top+=4)for(int x=430;x<670;x+=4)
        {var pixels=texture.GetPixels(x,texture.height-top-32,32,32);if(pixels.Any(p=>p.a<.98f))continue;var mean=pixels.Aggregate(Color.clear,(sum,p)=>sum+p)/pixels.Length;if(mean.r<mean.b*1.08f)continue;float variance=pixels.Sum(p=>(p.r-mean.r)*(p.r-mean.r)+(p.g-mean.g)*(p.g-mean.g)+(p.b-mean.b)*(p.b-mean.b))/pixels.Length;if(variance<best){best=variance;bx=x;by=top;}}
        }finally{Object.DestroyImmediate(texture);}
        if(best==float.MaxValue)throw new InvalidOperationException("No opaque quiet soil patch; retain declared base material");var entry=Crop("LDBedSoil",source,bx,by,32,32,32,"tile");entry["review"]="Candidate selected by alpha/variance only; visual mosaic inspection still required";slices.Add(entry);File.WriteAllText(Catalog,new JObject{["slices"]=slices}.ToString());return "Soil candidate at "+bx+","+by+" variance "+best+"; not yet accepted";
    }
    static void Validate(JArray slices)
    {
        if(slices.Select(s=>(string)s["id"]).Distinct().Count()!=slices.Count||slices.Select(s=>(string)s["destination"]).Distinct().Count()!=slices.Count)throw new InvalidOperationException("Duplicate IDs/destinations");
        foreach(var s in slices)
        {
            if(Hash(File.ReadAllBytes((string)s["source"]))!=(string)s["sourceSha256"])throw new InvalidOperationException("Source changed");
            if((float)s["ppu"]<=0||!((string)s["destination"]).StartsWith(Destination+"/",StringComparison.Ordinal)||((string)s["destination"]).Contains(".."))throw new InvalidOperationException("Invalid importer/destination");
            var t=Load((string)s["source"]);try{if((int)s["x"]<0||(int)s["top"]<0||(int)s["width"]<=0||(int)s["height"]<=0||(int)s["x"]+(int)s["width"]>t.width||(int)s["top"]+(int)s["height"]>t.height)throw new InvalidOperationException("Crop outside source");}finally{Object.DestroyImmediate(t);}
        }
    }
    public static string ExtractCandidates()
    {
        Guard();var slices=Slices();Validate(slices);
        foreach(var s in slices.Where(s=>(string)s["decision"]!="rejected"))
        {
            var source=Load((string)s["source"]);Texture2D crop=null;
            try
            {
                int w=(int)s["width"],h=(int)s["height"];crop=new Texture2D(w,h,TextureFormat.RGBA32,false);crop.SetPixels(source.GetPixels((int)s["x"],source.height-(int)s["top"]-h,w,h));
                if((bool?)s["keepLargestComponent"]==true)s["removedDisconnectedPixels"]=KeepLargest(crop);
                crop.Apply();byte[] bytes=crop.EncodeToPNG();s["derivedSha256"]=Hash(bytes);File.WriteAllBytes(Evidence+"/"+s["id"]+"-candidate.png",bytes);Panel(crop,(string)s["id"],(string)s["role"]=="tile");
            }
            finally{Object.DestroyImmediate(source);if(crop)Object.DestroyImmediate(crop);}
        }
        File.WriteAllText(Catalog,new JObject{["slices"]=slices}.ToString());return "Review panels and mosaics written outside Assets";
    }
    static int KeepLargest(Texture2D texture)
    {
        var pixels=texture.GetPixels32();var seen=new bool[pixels.Length];var largest=new List<int>();int w=texture.width,h=texture.height;
        for(int start=0;start<pixels.Length;start++)
        {
            if(seen[start]||pixels[start].a<64)continue;var component=new List<int>();var queue=new Queue<int>();queue.Enqueue(start);seen[start]=true;
            while(queue.Count>0){int p=queue.Dequeue();component.Add(p);int x=p%w,y=p/w;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;int next=ny*w+nx;if(!seen[next]&&pixels[next].a>=64){seen[next]=true;queue.Enqueue(next);}}}
            if(component.Count>largest.Count)largest=component;
        }
        var keep=new HashSet<int>(largest);foreach(int p in largest)for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){int nx=p%w+dx,ny=p/w+dy;if(nx>=0&&ny>=0&&nx<w&&ny<h)keep.Add(ny*w+nx);}
        int removed=0;for(int i=0;i<pixels.Length;i++)if(pixels[i].a>0&&!keep.Contains(i)){pixels[i].a=0;removed++;}
        texture.SetPixels32(pixels);return removed;
    }
    static void Panel(Texture2D crop,string id,bool tiled)
    {
        int width=tiled?crop.width*3:crop.width*3+32,height=tiled?crop.height*3:crop.height+16;var panel=new Texture2D(width,height,TextureFormat.RGBA32,false);
        try
        {
            for(int y=0;y<height;y++)for(int x=0;x<width;x++)
            {
                Color color;
                if(tiled)color=crop.GetPixel(x%crop.width,y%crop.height);
                else{int col=x/(crop.width+8),px=x%(crop.width+8)-4,py=y-8;color=col==0?Color.white:col==1?Color.black:new Color(.36f,.4f,.38f);if(px>=0&&px<crop.width&&py>=0&&py<crop.height){var fg=crop.GetPixel(px,py);color=fg*fg.a+color*(1-fg.a);color.a=1;}}
                panel.SetPixel(x,y,color);
            }
            panel.Apply();File.WriteAllBytes(Evidence+"/"+id+"-review.png",panel.EncodeToPNG());
        }
        finally{Object.DestroyImmediate(panel);}
    }
    public static string ConfigureAcceptedImports()
    {
        Guard();var slices=Slices();Validate(slices);Directory.CreateDirectory(Destination);
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string dest=(string)s["destination"],candidate=Evidence+"/"+s["id"]+"-candidate.png";
            if(Hash(File.ReadAllBytes(candidate))!=(string)s["derivedSha256"]||File.Exists(dest)&&Hash(File.ReadAllBytes(dest))!=(string)s["derivedSha256"])throw new InvalidOperationException("Divergent candidate/destination "+s["id"]);
        }
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string dest=(string)s["destination"];if(!File.Exists(dest))File.Copy(Evidence+"/"+s["id"]+"-candidate.png",dest);AssetDatabase.ImportAsset(dest,ImportAssetOptions.ForceSynchronousImport);
            var importer=(TextureImporter)AssetImporter.GetAtPath(dest);importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=(float)s["ppu"];importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;
            var factory=new SpriteDataProviderFactories();factory.Init();var provider=factory.GetSpriteEditorDataProviderFromObject(importer);provider.InitSpriteEditorDataProvider();var capability=provider.GetDataProvider<ISpriteFrameEditCapability>();
            if(capability==null||!capability.GetEditCapability().HasCapability(EEditCapability.EditPivot))throw new InvalidOperationException("Pivot edit unsupported "+dest);
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2((float)s["pivotX"],(float)s["pivotY"]);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);importer.SaveAndReimport();
        }
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);return ValidateAcceptedAssets();
    }
    public static string ValidateAcceptedAssets()
    {
        var slices=Slices();Validate(slices);int count=0;
        foreach(var s in slices.Where(s=>(string)s["decision"]=="accepted"))
        {
            string dest=(string)s["destination"];var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(dest);var importer=AssetImporter.GetAtPath(dest) as TextureImporter;
            if(!sprite||!importer||Hash(File.ReadAllBytes(dest))!=(string)s["derivedSha256"]||Mathf.Abs(sprite.pixelsPerUnit-(float)s["ppu"])>.001f||importer.filterMode!=FilterMode.Point||importer.mipmapEnabled||importer.textureCompression!=TextureImporterCompression.Uncompressed)throw new InvalidOperationException("Invalid accepted asset "+s["id"]);count++;
        }
        return "PASS: "+count+" reviewed assets, source hashes/imports valid";
    }
}
