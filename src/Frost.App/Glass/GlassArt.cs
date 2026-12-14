using System.Windows;
using System.Windows.Media.Imaging;
using Frost.Core;

namespace Frost.App.Glass;

// The cursors' own drawings, rendered at the size the window needs and kept as raw pixels.
internal sealed class GlassArt
{
    private readonly Dictionary<(Skin Skin,int Role,int Colour,int Size,int Frame),byte[]> cache=new();
    private readonly Dictionary<(Skin,int),uint[]> rates=new();
    private long held;
    // Only the two waiting states move.
    public static bool Moves(int role)=>role is 3 or 4;
    private static (string Path,int Edge,int Frames) States(Skin skin,int colour,string role)
    {
        var path=Path.Combine(skin.Folder,skin.Colours[colour].Id,"States",role+".png");if(!File.Exists(path))return(path,0,0);
        using var stream=File.OpenRead(path);var image=BitmapFrame.Create(stream,BitmapCreateOptions.DelayCreation,BitmapCacheOption.None);return(path,image.PixelWidth,Math.Max(1,image.PixelHeight/image.PixelWidth));
    }
    public int Frame(Skin skin,int role,double seconds)
    {
        if(!rates.TryGetValue((skin,role),out var steps))
        {
            var id=GlassScene.Roles[role];steps=skin.Kind==0?WatchHandArtwork.Rates(id):skin.Kind<Skin.Sheet?MinimalArtwork.Rates(skin.Shape,id):Enumerable.Repeat(Math.Max(1,skin.Rates.GetValueOrDefault(id,3u)),States(skin,0,id).Frames).ToArray();
            rates[(skin,role)]=steps;
        }
        if(steps.Length<2)return 0;double at=seconds*60%steps.Sum(r=>(double)r);for(int i=0;i<steps.Length;i++){at-=steps[i];if(at<0)return i;}return steps.Length-1;
    }
    public byte[] Pixels(Skin skin,int role,int colour,int size,int frame)
    {
        var key=(skin,role,colour,size,frame);if(cache.TryGetValue(key,out var pixels))return pixels;
        if(held>48_000_000){cache.Clear();held=0;}
        var id=GlassScene.Roles[role];
        if(skin.Kind==Skin.Sheet)
        {
            var (path,edge,frames)=States(skin,colour,id);if(frames>0)pixels=Skin.Read(path,size,size,new Int32Rect(0,Math.Min(frame,frames-1)*edge,edge,edge));
            pixels??=Skin.Read(Path.Combine(AppContext.BaseDirectory,"Themes",skin.Colours[colour].Theme,"preview",id+".png"),size,size)??new byte[size*size*4];
        }
        else
        {
            var image=skin.Kind==0?WatchHandArtwork.Render(id,WatchHandArtwork.Palettes.Single(p=>p.Id=="hand-"+skin.Colours[colour].Id),size,frame,false):MinimalArtwork.Render(skin.Shape,id,skin.Colours[colour].Id,size,frame,false);
            pixels=new byte[size*size*4];image.CopyPixels(pixels,size*4,0);
        }
        cache[key]=pixels;held+=pixels.Length;return pixels;
    }
    public void Clear(){cache.Clear();held=0;}
}
