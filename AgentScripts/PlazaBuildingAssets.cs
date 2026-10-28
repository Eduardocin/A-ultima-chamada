using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using Newtonsoft.Json.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Editor-only authoring entry points for BLD-01/02, run with `unity command run_script`; self-contained (run_script compiles one file).
// Coordinates follow the existing slice manifests: x from the left, top from the top of the source image.
public static class PlazaBuildingAssets
{
    const string Source="Assets/Art/Environment/Plaza/Source/ChatGPT Image Oct 22, 2026, 06_02_41 PM-1.png";
    const string Manifest="docs/plaza-buildings-slices.json";
    const int Half=724,AlphaCut=64,MinArea=400,Margin=2,StorefrontTop=868;
    static readonly (string Role,int Top,int Bottom)[] Regions={("storefront",860,1086),("roof",0,200),("extra",680,850)};
    static void Require(bool valid,string message){if(!valid)throw new InvalidOperationException(message);}
    static string Hash(byte[] bytes){using(var sha=SHA256.Create())return BitConverter.ToString(sha.ComputeHash(bytes)).Replace("-","");}

    sealed class Island{public int MinX=int.MaxValue,MaxX,MinTop=int.MaxValue,MaxTop,Area;public float CenterX=>(MinX+MaxX)/2f;public float CenterTop=>(MinTop+MaxTop)/2f;}
    // 8-connected components of pixels with alpha >= AlphaCut over the whole sheet, so pieces are never cut by a region border.
    static List<Island> Islands(Color32[] pixels,int w,int h)
    {
        var seen=new bool[pixels.Length];var result=new List<Island>();var queue=new Queue<int>();
        for(int start=0;start<pixels.Length;start++)
        {
            if(seen[start]||pixels[start].a<AlphaCut)continue;
            var island=new Island();seen[start]=true;queue.Enqueue(start);
            while(queue.Count>0)
            {
                int p=queue.Dequeue(),x=p%w,top=h-1-p/w;island.Area++;
                island.MinX=Math.Min(island.MinX,x);island.MaxX=Math.Max(island.MaxX,x);island.MinTop=Math.Min(island.MinTop,top);island.MaxTop=Math.Max(island.MaxTop,top);
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++)
                {
                    int nx=x+dx,ny=p/w+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;int n=ny*w+nx;
                    if(!seen[n]&&pixels[n].a>=AlphaCut){seen[n]=true;queue.Enqueue(n);}
                }
            }
            if(island.Area>=MinArea)result.Add(island);
        }
        return result;
    }

    // Storefronts touch each other and the stair row above, so they are split at column valleys inside the band instead of by islands.
    static List<Island> ColumnSegments(Color32[] pixels,int w,int h,int top0,int top1)
    {
        int band=top1-top0;var profile=new int[w];
        for(int x=0;x<w;x++)for(int top=top0;top<top1;top++)if(pixels[(h-1-top)*w+x].a>=AlphaCut)profile[x]++;
        var cuts=new List<int>{0};
        for(int x=2;x<w-2;x++)
        {
            bool valley=profile[x]<band*.35f;for(int d=-2;d<=2;d++)valley&=profile[x]<=profile[x+d];
            if(valley&&x-cuts[cuts.Count-1]>6)cuts.Add(x);
        }
        cuts.Add(w);var result=new List<Island>();
        for(int c=1;c<cuts.Count;c++)
        {
            var s=new Island();
            for(int x=cuts[c-1];x<cuts[c];x++)for(int top=top0;top<top1;top++)if(pixels[(h-1-top)*w+x].a>=AlphaCut)
            {s.Area++;s.MinX=Math.Min(s.MinX,x);s.MaxX=Math.Max(s.MaxX,x);s.MinTop=Math.Min(s.MinTop,top);s.MaxTop=Math.Max(s.MaxTop,top);}
            if(s.Area>=MinArea)result.Add(s);
        }
        return result;
    }
    // One-to-one pairing by relative position: the After half repeats the Before layout shifted by about PairShift pixels.
    const int PairShift=722,PairTolerance=60;
    static Dictionary<Island,Island> Pair(List<Island> before,List<Island> after)
    {
        var candidates=from b in before from a in after let cost=Math.Abs(a.CenterX-b.CenterX-PairShift)+Math.Abs(a.CenterTop-b.CenterTop) where cost<PairTolerance orderby cost select (b,a);
        var result=new Dictionary<Island,Island>();var used=new HashSet<Island>();
        foreach(var (b,a) in candidates)if(!result.ContainsKey(b)&&!used.Contains(a)){result[b]=a;used.Add(a);}
        return result;
    }

    public static string Propose()
    {
        var bytes=File.ReadAllBytes(Source);var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
        try
        {
            Require(texture.LoadImage(bytes),"Source sheet unreadable");int w=texture.width,h=texture.height;var pixels=texture.GetPixels32();
            var islands=Islands(pixels,w,h);var slices=new JArray();var summary=new List<string>();
            foreach(var region in Regions)
            {
                var inRegion=region.Role=="storefront"?ColumnSegments(pixels,w,h,StorefrontTop,region.Bottom):islands.Where(i=>i.CenterTop>=region.Top&&i.CenterTop<region.Bottom).ToList();
                var before=inRegion.Where(i=>i.CenterX<Half).OrderBy(i=>i.CenterX).ToList();var after=inRegion.Where(i=>i.CenterX>=Half).OrderBy(i=>i.CenterX).ToList();
                var pairs=Pair(before,after);summary.Add(region.Role+": "+before.Count+" Before / "+after.Count+" After / "+pairs.Count+" pairs");
                var ids=new Dictionary<Island,string>();
                for(int i=0;i<before.Count;i++)ids[before[i]]=region.Role+i.ToString("00")+"Before";
                for(int i=0;i<after.Count;i++)ids[after[i]]=region.Role+i.ToString("00")+"After";
                foreach(var s in before.Concat(after))
                {
                    var partner=pairs.ContainsKey(s)?pairs[s]:pairs.Where(p=>p.Value==s).Select(p=>p.Key).FirstOrDefault();
                    int x=Math.Max(0,s.MinX-Margin),top=Math.Max(0,s.MinTop-Margin);
                    slices.Add(new JObject
                    {
                        ["id"]=ids[s],["role"]=region.Role,["state"]=s.CenterX<Half?"Before":"After",["pair"]=partner!=null?ids[partner]:null,
                        ["x"]=x,["top"]=top,["width"]=Math.Min(w,s.MaxX+Margin+1)-x,["height"]=Math.Min(h,s.MaxTop+Margin+1)-top,["area"]=s.Area,
                        ["decision"]="pending"
                    });
                }
            }
            var manifest=new JObject{["source"]=Source,["sourceSha256"]=Hash(bytes),["alphaCut"]=AlphaCut,["minArea"]=MinArea,["margin"]=Margin,["slices"]=slices};
            File.WriteAllText(Manifest,manifest.ToString());
            return string.Join("; ",summary)+"; "+slices.Count+" proposals written to "+Manifest;
        }
        finally{Object.DestroyImmediate(texture);}
    }

    // Records the user's selection: base ids (e.g. "storefront02") accept both states of the pair; everything else is rejected.
    public static string Decide(string[] accepted)
    {
        var manifest=JObject.Parse(File.ReadAllText(Manifest));var slices=(JArray)manifest["slices"];
        var byId=slices.ToDictionary(s=>(string)s["id"]);var wanted=new HashSet<string>();
        foreach(string baseId in accepted)
        {
            Require(byId.TryGetValue(baseId+"Before",out var before),"Unknown selection: "+baseId);
            string partner=(string)before["pair"];
            Require(partner!=null&&byId.ContainsKey(partner),"Accepted slice has no pair: "+before["id"]);
            Require((string)byId[partner]["pair"]==(string)before["id"]&&(string)byId[partner]["state"]=="After","Invalid pair: "+partner);
            wanted.Add((string)before["id"]);wanted.Add(partner);
            string role=(string)before["role"];
            if(new[]{"roof11","roof12","roof15"}.Contains(baseId))role="chimney";
            if(baseId=="extra04")role="sign";
            if(new[]{"extra07","extra08","extra11"}.Contains(baseId))role="lantern";
            if(new[]{"extra00","extra02","extra09"}.Contains(baseId))role="banner";
            before["role"]=role;byId[partner]["role"]=role;
        }
        foreach(var s in slices)
        {
            bool ok=wanted.Contains((string)s["id"]);
            s["decision"]=ok?"accepted":"rejected";
        }
        int count=slices.Count(s=>(string)s["decision"]=="accepted");Require(count==accepted.Length*2,"Unknown ids in selection");
        manifest["selection"]=new JObject{["approvedBy"]="user",["date"]="2026-10-23",["ids"]=new JArray(accepted)};
        File.WriteAllText(Manifest,manifest.ToString());return count+" slices accepted";
    }

    const string Folder="Assets/Art/Environment/Plaza/Buildings/";const string Evidence="docs/evidence/buildings-3a";const float Ppu=48.5f;
    static readonly int[] Thresholds={16,32,48,64};
    static Color32[] Crop(Color32[] pixels,int w,int h,int x,int top,int cw,int ch)
    {var c=new Color32[cw*ch];for(int y=0;y<ch;y++)for(int i=0;i<cw;i++)c[y*cw+i]=pixels[(h-1-(top+ch-1-y))*w+x+i];return c;}
    // Removes components (alpha >= AlphaCut) that touch the crop border and are under 20% of the largest, then any pixel farther than 2px from what is kept.
    static int RemoveBorderFragments(Color32[] p,int w,int h)
    {
        var label=new int[p.Length];var sizes=new List<int>{0};var border=new List<bool>{false};var queue=new Queue<int>();
        for(int start=0;start<p.Length;start++)
        {
            if(label[start]!=0||p[start].a<AlphaCut)continue;int id=sizes.Count;sizes.Add(0);border.Add(false);label[start]=id;queue.Enqueue(start);
            while(queue.Count>0)
            {
                int q=queue.Dequeue(),x=q%w,y=q/w;sizes[id]++;if(x==0||y==0||x==w-1||y==h-1)border[id]=true;
                for(int dy=-1;dy<=1;dy++)for(int dx=-1;dx<=1;dx++){int nx=x+dx,ny=y+dy;if(nx<0||ny<0||nx>=w||ny>=h)continue;int n=ny*w+nx;if(label[n]==0&&p[n].a>=AlphaCut){label[n]=id;queue.Enqueue(n);}}
            }
        }
        int largest=sizes.Max();var keep=new bool[p.Length];
        for(int i=0;i<p.Length;i++)if(label[i]!=0&&!(border[label[i]]&&sizes[label[i]]<largest*.2f))
            for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++){int nx=i%w+dx,ny=i/w+dy;if(nx>=0&&ny>=0&&nx<w&&ny<h)keep[ny*w+nx]=true;}
        int removed=0;for(int i=0;i<p.Length;i++)if(p[i].a>0&&!keep[i]){p[i].a=0;removed++;}
        return removed;
    }
    static bool Reddish(Color32 c)=>c.r-Math.Max(c.g,c.b)>40;
    // Smallest listed threshold that covers every reddish low-alpha pixel not touching an opaque one; 64 when none does (residual recorded).
    static (int threshold,int residual) MeasureFringe(Color32[] p,int w,int h)
    {
        var fringe=new List<int>();
        for(int i=0;i<p.Length;i++)
        {
            if(p[i].a==0||p[i].a>=128||!Reddish(p[i]))continue;bool nearOpaque=false;
            for(int dy=-1;dy<=1&&!nearOpaque;dy++)for(int dx=-1;dx<=1;dx++){int nx=i%w+dx,ny=i/w+dy;if(nx>=0&&ny>=0&&nx<w&&ny<h&&p[ny*w+nx].a>=200){nearOpaque=true;break;}}
            if(!nearOpaque)fringe.Add(p[i].a);
        }
        foreach(int t in Thresholds)if(fringe.All(a=>a<=t))return (t,0);
        return (64,fringe.Count(a=>a>64));
    }
    static Color32[] PadWidth(Color32[] p,int w,int h,int target)
    {
        if(w==target)return p;int left=(target-w)/2;var r=new Color32[target*h];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)r[y*target+left+x]=p[y*w+x];return r;
    }
    static void Review(string name,Color32[] raw,Color32[] treated,int w,int h)
    {
        var bgs=new[]{new Color32(255,255,255,255),new Color32(0,0,0,255),new Color32(92,102,97,255)};int pad=4,cw=w+pad;
        var panel=new Texture2D(cw*6,h+2*pad,TextureFormat.RGBA32,false);
        try
        {
            var fill=new Color32[panel.width*panel.height];for(int i=0;i<fill.Length;i++)fill[i]=new Color32(40,40,40,255);
            for(int k=0;k<6;k++)
            {
                var src=k<3?raw:treated;var bg=bgs[k%3];
                for(int y=0;y<h;y++)for(int x=0;x<w;x++){var f=src[y*w+x];float a=f.a/255f;fill[(y+pad)*panel.width+k*cw+x+pad/2]=new Color32((byte)(f.r*a+bg.r*(1-a)),(byte)(f.g*a+bg.g*(1-a)),(byte)(f.b*a+bg.b*(1-a)),255);}
            }
            panel.SetPixels32(fill);panel.Apply();File.WriteAllBytes(Evidence+"/review-"+name+".png",panel.EncodeToPNG());
        }
        finally{Object.DestroyImmediate(panel);}
    }
    static string FileName(string id)=>char.ToUpperInvariant(id[0])+id.Substring(1).Replace("Before","").Replace("After","");

    public static string Extract()
    {
        var manifest=JObject.Parse(File.ReadAllText(Manifest));var bytes=File.ReadAllBytes(Source);
        Require(Hash(bytes)==(string)manifest["sourceSha256"],"Source sheet changed since Propose");
        var slices=((JArray)manifest["slices"]).Where(s=>(string)s["decision"]=="accepted").ToDictionary(s=>(string)s["id"]);
        var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);Directory.CreateDirectory(Evidence);var written=new List<string>();
        try
        {
            Require(texture.LoadImage(bytes),"Source sheet unreadable");int w=texture.width,h=texture.height;var pixels=texture.GetPixels32();
            foreach(var before in slices.Values.Where(s=>(string)s["state"]=="Before").ToList())
            {
                var after=slices[(string)before["pair"]];int target=Math.Max((int)before["width"],(int)after["width"]);
                foreach(var s in new[]{before,after})
                {
                    int cw=(int)s["width"],ch=(int)s["height"];var raw=Crop(pixels,w,h,(int)s["x"],(int)s["top"],cw,ch);var p=(Color32[])raw.Clone();
                    s["fragmentPixelsRemoved"]=RemoveBorderFragments(p,cw,ch);
                    var (t,residual)=MeasureFringe(p,cw,ch);int cleared=0;for(int i=0;i<p.Length;i++)if(p[i].a>0&&p[i].a<=t){p[i].a=0;cleared++;}
                    s["fringeThreshold"]=t;s["fringePixelsCleared"]=cleared;s["fringeResidualReddish"]=residual;
                    raw=PadWidth(raw,cw,ch,target);p=PadWidth(p,cw,ch,target);s["paddedWidth"]=target;
                    string name=FileName((string)before["id"]),state=(string)s["state"],destination=Folder+state+"/"+name+".png";
                    Review(name+"-"+state,raw,p,target,ch);
                    var output=new Texture2D(target,ch,TextureFormat.RGBA32,false);
                    try{output.SetPixels32(p);output.Apply();var png=output.EncodeToPNG();Directory.CreateDirectory(Folder+state);File.WriteAllBytes(destination,png);s["derivedSha256"]=Hash(png);}
                    finally{Object.DestroyImmediate(output);}
                    s["destination"]=destination;s["review"]=Evidence+"/review-"+name+"-"+state+".png";written.Add(destination);
                }
            }
        }
        finally{Object.DestroyImmediate(texture);}
        File.WriteAllText(Manifest,manifest.ToString());
        AssetDatabase.Refresh();
        foreach(string path in written)
        {
            var importer=(TextureImporter)AssetImporter.GetAtPath(path);Require(importer!=null,"Import failed "+path);
            importer.textureType=TextureImporterType.Sprite;importer.spriteImportMode=SpriteImportMode.Single;importer.spritePixelsPerUnit=Ppu;
            importer.filterMode=FilterMode.Point;importer.mipmapEnabled=false;importer.textureCompression=TextureImporterCompression.Uncompressed;importer.alphaIsTransparency=true;
            var settings=new TextureImporterSettings();importer.ReadTextureSettings(settings);settings.spriteAlignment=(int)SpriteAlignment.Custom;settings.spritePivot=new Vector2(.5f,0);settings.spriteMeshType=SpriteMeshType.FullRect;importer.SetTextureSettings(settings);
            importer.SaveAndReimport();
        }
        return written.Count+" derivatives written and imported; reviews in "+Evidence;
    }

    public static string Validate()
    {
        var manifest=JObject.Parse(File.ReadAllText(Manifest));
        Require(Hash(File.ReadAllBytes(Source))==(string)manifest["sourceSha256"],"Source sheet changed");
        var slices=((JArray)manifest["slices"]).Where(s=>(string)s["decision"]=="accepted").ToDictionary(s=>(string)s["id"]);
        Require(slices.Count>0,"No accepted slices");
        foreach(var s in slices.Values)
        {
            string id=(string)s["id"],path=(string)s["destination"],pairId=(string)s["pair"];
            Require(pairId!=null&&slices.ContainsKey(pairId),"Missing accepted partner: "+id);
            Require((string)slices[pairId]["pair"]==id,"Non-reciprocal pair: "+id);
            Require(path!=null&&File.Exists(path),"Missing derivative: "+id);
            var bytes=File.ReadAllBytes(path);Require(Hash(bytes)==(string)s["derivedSha256"],"Derivative hash changed: "+id);
            var importer=AssetImporter.GetAtPath(path) as TextureImporter;
            Require(importer&&importer.spritePixelsPerUnit==Ppu&&importer.filterMode==FilterMode.Point&&!importer.mipmapEnabled&&importer.textureCompression==TextureImporterCompression.Uncompressed,"Import settings: "+id);
            var sprite=AssetDatabase.LoadAssetAtPath<Sprite>(path);var partner=AssetDatabase.LoadAssetAtPath<Sprite>((string)slices[pairId]["destination"]);
            Require(sprite&&partner,"Missing sprite: "+id);
            Require(Vector2.Distance(new Vector2(sprite.pivot.x/sprite.rect.width,sprite.pivot.y/sprite.rect.height),new Vector2(.5f,0))<.001f,"Pivot: "+id);
            Require(Mathf.Abs(sprite.bounds.size.x-partner.bounds.size.x)<.0001f,"Pair width: "+id);
            int threshold=(int)s["fringeThreshold"];Require(threshold>=0&&threshold<=64,"Fringe threshold: "+id);
            var texture=new Texture2D(2,2,TextureFormat.RGBA32,false);
            try{Require(texture.LoadImage(bytes),"Unreadable derivative: "+id);Require(!texture.GetPixels32().Any(p=>p.a>0&&p.a<=threshold),"Residual low alpha: "+id);}
            finally{Object.DestroyImmediate(texture);}
        }
        return "PASS BLD-01/02: "+slices.Count+" derivatives; source hash, reciprocal pairs, import settings, pivots, widths, thresholds and derivative hashes";
    }
}
