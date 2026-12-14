using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Frost.Core;

namespace Frost.App.Glass;

// One colour of a skin and the cursor theme it stands for. The two hex colours paint its dot.
internal sealed class SkinColour
{
    public string Id{get;set;}="";
    public string Name{get;set;}="";
    public string Theme{get;set;}="";
    public string Light{get;set;}="#FFFFFF";
    public string Dark{get;set;}="#808080";
}

// A skin is a folder in Catalog/skins with a skin.json. A skin has as many colours as its design needs, often just one.
// Shape "sheet" needs no code: <colour>/Object.png (the 64-grid drawing, 512 px, transparent), an optional Normal.png for facets
// (green up), and <colour>/States/<Role>.png for the glass, square or with its frames stacked downwards.
internal sealed class Skin
{
    // Grid is the size the outline is measured at, Kept the size that goes to the window.
    public const int Sheet=5,Grid=512,Kept=256;
    public static readonly string[] Shapes=["hand","fold","float","eclipse","edge","sheet"];
    private static readonly double[][] Middles=[[12.4,24],[14.4,24],[16.8,24],[0,0],[14.4,24]];
    public string Id{get;set;}="";
    public string Name{get;set;}="";
    public string Note{get;set;}="";
    public string Click{get;set;}="";
    public double Order{get;set;}
    public string Shape{get;set;}="sheet";
    public double[] Hotspot{get;set;}=[0,0];
    public Dictionary<string,uint> Rates{get;set;}=new();
    public List<SkinColour> Colours{get;set;}=new();
    public string Folder="";
    public int Kind;
    // Middle of the drawing, measured from the hotspot in grid units.
    public double MiddleX,MiddleY;
    // Filled in beside the animation; null until then. Per colour: the drawing, then its relief.
    public volatile byte[][]? Pictures;
    public bool Ready=>Kind!=Sheet||Pictures!=null;

    public int Find(string colour){int at=Colours.FindIndex(c=>c.Id==colour);return at<0?0:at;}

    public static List<Skin> Load(IEnumerable<string> roots,Func<string,bool> themeExists)
    {
        var result=new List<Skin>();
        foreach(var root in roots.Where(Directory.Exists))foreach(var file in Directory.EnumerateFiles(root,"skin.json",SearchOption.AllDirectories))
            try
            {
                var skin=JsonSerializer.Deserialize<Skin>(File.ReadAllText(file))??throw new InvalidDataException("empty");skin.Folder=Path.GetDirectoryName(file)!;skin.Kind=Array.IndexOf(Shapes,skin.Shape);
                skin.Colours.RemoveAll(c=>!themeExists(c.Theme));
                if(skin.Kind<0||skin.Colours.Count==0||skin.Name.Length==0||skin.Hotspot.Length!=2||result.Any(s=>s.Id==skin.Id)||skin.Colours.Any(c=>c.Id.Length==0||c.Id.AsSpan().ContainsAny('/','\\','.')))throw new InvalidDataException("incomplete");
                if(skin.Kind!=Sheet)(skin.MiddleX,skin.MiddleY)=(Middles[skin.Kind][0],Middles[skin.Kind][1]);else skin.Measure();result.Add(skin);
            }
            catch(Exception ex){Storage.Log("Skin skipped: "+file+": "+ex.Message);}
        return result.OrderBy(s=>s.Order).ThenBy(s=>s.Id,StringComparer.Ordinal).ToList();
    }

    private string Picture(int colour,string name)=>Path.Combine(Folder,Colours[colour].Id,name);
    internal static byte[]? Read(string path,int width,int height,Int32Rect? part=null)
    {
        if(!File.Exists(path))return null;using var stream=File.OpenRead(path);BitmapSource image=BitmapFrame.Create(stream,BitmapCreateOptions.IgnoreColorProfile,BitmapCacheOption.OnLoad);
        if(part is {} cut)image=new CroppedBitmap(image,cut);if(image.PixelWidth!=width||image.PixelHeight!=height)image=new TransformedBitmap(image,new ScaleTransform(width/(double)image.PixelWidth,height/(double)image.PixelHeight));
        var pixels=new byte[width*height*4];new FormatConvertedBitmap(image,PixelFormats.Pbgra32,null,0).CopyPixels(pixels,width*4,0);return pixels;
    }
    private void Measure()
    {
        var drawing=Read(Picture(0,"Object.png"),64,64)??throw new FileNotFoundException("Object.png");int left=64,right=-1,top=64,bottom=-1;
        for(int i=0;i<4096;i++)if(drawing[i*4+3]>127){left=Math.Min(left,i%64);right=Math.Max(right,i%64);top=Math.Min(top,i/64);bottom=Math.Max(bottom,i/64);}
        if(right<0)throw new InvalidDataException("empty drawing");MiddleX=(left+right+1)/2d-Hotspot[0];MiddleY=(top+bottom+1)/2d-Hotspot[1];
    }
    public void Prepare()
    {
        if(Ready)return;var pictures=new byte[Colours.Count*2][];
        for(int i=0;i<Colours.Count;i++){var drawing=Read(Picture(i,"Object.png"),Grid,Grid)??throw new FileNotFoundException(Picture(i,"Object.png"));pictures[i*2]=Halve(drawing);pictures[i*2+1]=Halve(Relief(drawing,Read(Picture(i,"Normal.png"),Grid,Grid)));}
        Pictures=pictures;
    }

    private static byte[] Halve(byte[] from)
    {
        var to=new byte[Kept*Kept*4];for(int y=0;y<Kept;y++)for(int x=0;x<Kept;x++)for(int c=0;c<4;c++){int at=(y*Grid+x)*8+c;to[(y*Kept+x)*4+c]=(byte)((from[at]+from[at+4]+from[at+Grid*4]+from[at+Grid*4+4]+2)/4);}return to;
    }

    // Red and green lean the surface, blue is the distance to the outline: 0.5 on it, one step of 1/32 for each grid unit, smaller inside.
    private static byte[] Relief(byte[] drawing,byte[]? normal)
    {
        var outside=Distances(drawing,true);var inside=Distances(drawing,false);const float unit=Grid/64f;var signed=new float[Grid*Grid];
        for(int i=0;i<signed.Length;i++)signed[i]=(MathF.Sqrt(outside[i])-MathF.Sqrt(inside[i]))/unit;
        // The distances come from whole pixels; smoothing takes the steps out of slanted edges before they are lit.
        for(int pass=0;pass<4;pass++)
        {
            var from=signed;var to=new float[Grid*Grid];int step=pass%2==0?1:Grid;
            Parallel.For(0,Grid,y=>{for(int x=0;x<Grid;x++){int along=step==1?x:y;float sum=0;for(int k=-3;k<=3;k++)sum+=from[y*Grid+x+(Math.Clamp(along+k,0,Grid-1)-along)*step];to[y*Grid+x]=sum/7;}});signed=to;
        }
        var result=new byte[Grid*Grid*4];float At(int x,int y)=>signed[Math.Clamp(y,0,Grid-1)*Grid+Math.Clamp(x,0,Grid-1)];
        Parallel.For(0,Grid,y=>{for(int x=0;x<Grid;x++)
        {
            int i=y*Grid+x;float d=signed[i],nx,ny;
            if(normal!=null){nx=normal[i*4+2]/127.5f-1;ny=1-normal[i*4+1]/127.5f;}
            else{float gx=At(x+3,y)-At(x-3,y),gy=At(x,y+3)-At(x,y-3),length=MathF.Max(MathF.Sqrt(gx*gx+gy*gy),1e-4f),rise=Math.Clamp((d+2.6f)/2.6f,0,1);rise*=rise*(3-2*rise)*.55f;nx=gx/length*rise;ny=gy/length*rise;}
            result[i*4+2]=(byte)Math.Clamp(nx*127.5f+128,0,255);result[i*4+1]=(byte)Math.Clamp(ny*127.5f+128,0,255);result[i*4]=(byte)Math.Clamp((d/32+.5f)*255+.5f,0,255);result[i*4+3]=255;
        }});
        return result;
    }
    // Squared distance from each pixel to the nearest one on the other side of the outline.
    private static float[] Distances(byte[] drawing,bool toDrawing)
    {
        const float far=1e9f;var f=new float[Grid*Grid];for(int i=0;i<f.Length;i++)f[i]=drawing[i*4+3]>127==toDrawing?0:far;
        void Line(int start,int step)
        {
            Span<int> v=stackalloc int[Grid];Span<float> z=stackalloc float[Grid+1],line=stackalloc float[Grid];for(int i=0;i<Grid;i++)line[i]=f[start+i*step];
            int k=0;v[0]=0;z[0]=float.NegativeInfinity;z[1]=float.PositiveInfinity;
            for(int q=1;q<Grid;q++){float s;do{int r=v[k];s=(line[q]+q*q-line[r]-r*r)/(2*q-2*r);}while(s<=z[k]&&--k>=0);k++;v[k]=q;z[k]=s;z[k+1]=float.PositiveInfinity;}
            k=0;for(int q=0;q<Grid;q++){while(z[k+1]<q)k++;f[start+q*step]=(q-v[k])*(q-v[k])+line[v[k]];}
        }
        Parallel.For(0,Grid,x=>Line(x,Grid));Parallel.For(0,Grid,y=>Line(y*Grid,1));return f;
    }
}
