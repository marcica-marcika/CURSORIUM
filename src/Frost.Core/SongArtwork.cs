using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Frost.Core;

// song: every state is a stroke of Song printing type. Ink with a thin paper edge, or reversed out in white for dark desktops. No shadow. Drawn on a 64-unit grid.
// The theme and the skin folder are both written from here; the app itself only reads the pictures.
public static class SongArtwork
{
    private const double Edge=1.6;
    private static readonly Brush Ink=Fixed("#121212"),Paper=Fixed("#FFFFFF");
    private static readonly Geometry Dot=Geometry.Parse("M0,0 C13,7 31,18 34,33 C35.5,42 26,47 20,39 C13,29 6,13 0,0 Z");
    private static readonly Geometry Upright=Geometry.Parse("M26,5 L37,11.5 L35,14 L35,56 L29,60 L29,12 Z");
    private static readonly Geometry Level=Geometry.Parse("M4,32 L14,22.5 L21,30 L43,30 L50,22.5 L60,32 L43,34 L21,34 Z");
    private static readonly Geometry Cross=Geometry.Parse("M32,4 L41,14 L34.4,21 L34.4,29.6 L43,29.6 L50,23 L60,32 L50,41 L43,34.4 L34.4,34.4 L34.4,43 L41,50 L32,60 L23,50 L29.6,43 L29.6,34.4 L21,34.4 L14,41 L4,32 L14,23 L21,29.6 L29.6,29.6 L29.6,21 L23,14 Z");
    private static readonly Geometry LeftFalling=Geometry.Parse("M46,6 L54,11 C46,30 30,47 9,57 L8,55 C26,43 39,26 46,6 Z"),RightFalling=Geometry.Parse("M12,12 L15,10 C27,26 40,39 58,46 L49,55 C33,45 20,30 12,12 Z");
    private static readonly Geometry Pen=Geometry.Parse("M8,56 C26,44 39,28 45,8 L56,15 C47,34 30,50 8,56 Z");
    private static readonly Geometry Question=Geometry.Parse("F1 M42,16 C42,7 61,6 61,18 C61,27 52.5,27 52,36 L50,36 C49.5,26 54,25 54,17.5 C54,10.5 47,11 48,16 C48.6,20.5 42,21.5 42,16 Z M51,39.6 L54.4,43.4 L51,47.2 L47.6,43.4 Z");
    private static readonly (double X,double Y,double Turn,double Scale)[] Four=[(13,21,50,.36),(20,22,12,.42),(33,22,4,.46),(45,20,-2,.56)];
    public static uint[] Rates(string role)=>role is "Busy" or "Working"?Enumerable.Repeat(3u,36).ToArray():[];
    public static Point HotSpot(string role)=>role switch{"Handwriting"=>new(8,56),"Alternate"=>new(32,5),"Normal" or "Link" or "Help" or "Working"=>new(8,7),_=>new(32,32)};
    private static Brush Fixed(string hex){var b=new SolidColorBrush(CursorArtwork.ColorFrom(hex));b.Freeze();return b;}
    private static Geometry Place(Geometry shape,double x,double y,double turn,double scale)
    {
        var t=new TransformGroup();t.Children.Add(new ScaleTransform(scale,scale));t.Children.Add(new RotateTransform(turn));t.Children.Add(new TranslateTransform(x,y));
        // Baking the transform keeps the paper edge equally thick on every stroke.
        return Geometry.Combine(shape,Geometry.Empty,GeometryCombineMode.Union,t,.005,ToleranceType.Absolute);
    }
    private static Geometry Turn(Geometry shape,double angle){var copy=shape.Clone();copy.Transform=new RotateTransform(angle,32,32);return copy;}
    private static void Stroke(DrawingContext dc,bool white,params Geometry[] shapes)
    {
        Brush body=white?Paper:Ink,rim=white?Ink:Paper;var edge=new Pen(rim,Edge*2){LineJoin=PenLineJoin.Round};foreach(var shape in shapes)dc.DrawGeometry(rim,edge,shape);foreach(var shape in shapes)dc.DrawGeometry(body,null,shape);
    }
    // The four dots under a character, pressed down one after the other.
    private static Geometry[] Waiting(double time,double x,double y,double size)=>Four.Select((d,i)=>
    {
        double at=((time-i*.16)%1+1)%1,press=at<.5?Math.Pow(Math.Sin(at*2*Math.PI),2):0,scale=d.Scale*size*(.5+.5*press);
        return Place(Dot,x+d.X*size,y+d.Y*size,d.Turn,scale);
    }).ToArray();
    private static void Draw(DrawingContext dc,string role,int frame,bool white)
    {
        double time=frame/36d;var arrow=Place(Dot,8,7,0,.8);
        switch(role)
        {
            case "Normal":Stroke(dc,white,Place(Dot,8,7,0,1));break;
            case "Link":Stroke(dc,white,Place(Dot,8,7,0,.82),Place(Dot,32,5,0,.62));break;
            case "Help":Stroke(dc,white,arrow,Question);break;
            case "Working":Stroke(dc,white,[arrow,..Waiting(time,22,32,.62)]);break;
            case "Busy":Stroke(dc,white,Waiting(time,-1.6,2,.96));break;
            case "Text":Stroke(dc,white,Upright);break;
            case "Precision":Stroke(dc,white,Geometry.Parse("M28.4,4 L35.2,8 L33.9,9.6 L33.9,24 L30.1,24 L30.1,8 Z"),Geometry.Parse("M30.1,40 L33.9,40 L33.9,58 L30.1,60.5 Z"),Geometry.Parse("M4,31 L24,31 L24,33 L4,33 Z"),Geometry.Parse("M40,31 L50,31 L55,26 L60,33 L40,33 Z"),new EllipseGeometry(new Point(32,32),1.7,1.7));break;
            case "Handwriting":Stroke(dc,white,Pen);break;
            case "Unavailable":Stroke(dc,white,LeftFalling);Stroke(dc,white,RightFalling);break;
            case "Horizontal":Stroke(dc,white,Level);break;
            case "Vertical":Stroke(dc,white,Turn(Level,90));break;
            case "DiagonalNWSE":Stroke(dc,white,Turn(Level,45));break;
            case "DiagonalNESW":Stroke(dc,white,Turn(Level,-45));break;
            case "Move":Stroke(dc,white,Cross);break;
            case "Alternate":Stroke(dc,white,Place(Dot,32,5,35,1.06));break;
            default:throw new ArgumentException("Unknown cursor role: "+role);
        }
    }
    public static BitmapSource Render(string role,int size,bool white,int frame=0,int frames=1)
    {
        var visual=new DrawingVisual();
        using(var dc=visual.RenderOpen())for(int i=0;i<frames;i++){dc.PushTransform(new TranslateTransform(0,i*size));dc.PushTransform(new ScaleTransform(size/64d,size/64d));Draw(dc,role,frame+i,white);dc.Pop();dc.Pop();}
        var image=new RenderTargetBitmap(size,size*frames,96,96,PixelFormats.Pbgra32);image.Render(visual);image.Freeze();return image;
    }
    private static void Save(string path,BitmapSource image){Directory.CreateDirectory(Path.GetDirectoryName(path)!);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));using var stream=File.Create(path);png.Save(stream);}
    public static string Generate(string themes,string skins,bool white)
    {
        string colour=white?"white":"ink",output=Path.Combine(themes,"song-"+colour),pictures=Path.Combine(skins,"song",colour);Directory.CreateDirectory(output);var files=new Dictionary<string,string>();
        foreach(var role in CursorRoles.All)
        {
            var rates=Rates(role.Name);var hot=HotSpot(role.Name);var file=role.Name+(rates.Length>0?".ani":".cur");files[role.Name]=file;
            byte[] Cur(int frame)=>CursorArtwork.PackCur(s=>Render(role.Name,s,white,frame),hot.X/64,hot.Y/64);
            File.WriteAllBytes(Path.Combine(output,file),rates.Length>0?CursorArtwork.PackAni(Enumerable.Range(0,rates.Length).Select(Cur).ToArray(),rates):Cur(0));
            Save(Path.Combine(output,"preview",role.Name+".png"),Render(role.Name,96,white,rates.Length/3));Save(Path.Combine(pictures,"States",role.Name+".png"),Render(role.Name,256,white,0,Math.Max(1,rates.Length)));
        }
        Save(Path.Combine(pictures,"Object.png"),Render("Normal",512,white));
        var manifest=Path.Combine(output,"theme.json");
        Storage.Write(manifest,new CursorTheme
        {
            Id="song-"+colour,Name="宋刻 · "+(white?"白":"墨"),Author="CURSORIUM",Description="宋体字的笔画：一点是指针，四点是等待，一撇一捺是禁止。",Preview="preview/Normal.png",Roles=files,Collection="original",IsAnimated=true,
            Motion=new(){TrailEffect="wake",Length=110,Duration=240,Opacity=.5,Color=white?"#E4E4E6":"#77797F",ClickEffect="corners",AccentColor="#D9381E",HaloDuration=460,ClickRadius=34,ClickOpacity=.85}
        });
        return manifest;
    }
}
