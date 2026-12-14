using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace Frost.Core;

// One colourway of the watch-hand cursor. Motion is the trail colour that stays visible on light and dark desktops.
public sealed record HandPalette(string Id,string Name,string Light,string Light2,string Dark,string Dark2,string Accent,string Motion);

// Original artwork: a two-sided watch hand. Everything is drawn on a 64-unit grid.
public static class WatchHandArtwork
{
    public static readonly HandPalette[] Palettes=
    [
        new("hand-klein","表针 · 克莱因蓝","#EEF2FF","#B9C8FF","#1F3FE0","#0D1F8F","#FF5A1F","#4F74FF"),
        new("hand-mono","表针 · 黑白","#FBFBFA","#D4D5D8","#4A4C52","#24262A","#D9381E","#8E939C"),
        new("hand-cinnabar","表针 · 朱砂","#FFE9E1","#FFBFAE","#D22A1A","#8A120C","#F2B233","#F0553F"),
        new("hand-turquoise","表针 · 松石","#F3E3C3","#D4AE72","#0F6B56","#063A30","#E0A24A","#22A887"),
        new("hand-champagne","表针 · 香槟金","#FFF6DF","#E9CD93","#A9803A","#5E4314","#D9381E","#CFA04A"),
        new("hand-violet","表针 · 雾紫","#F4ECFF","#CDB5F5","#6B43C4","#3A1F7D","#FFB03A","#9A74F0")
    ];
    // Multiples of four stay whole pixels at 32, 48, 64 and 96.
    public static Point HotSpot(string role)=>role switch
    {
        "Normal" or "Help" or "Working"=>new(8,4),"Link"=>new(12,12),"Handwriting"=>new(8,56),"Alternate"=>new(32,4),_=>new(32,32)
    };
    // The light sweeps for 1.6 s and then rests; dials turn once every two seconds.
    public static uint[] Rates(string role)=>role switch
    {
        "Normal"=>Enumerable.Repeat(4u,24).Append(144u).ToArray(),
        "Working" or "Busy"=>Enumerable.Repeat(3u,40).ToArray(),
        _=>[]
    };
    private const double Lean=-.48*180/Math.PI;
    private static Color C(string value)=>CursorArtwork.ColorFrom(value);
    private static Brush Face(string top,string bottom,double glint)
    {
        var stops=new GradientStopCollection{new(C(top),0)};
        if(glint is >-.14 and <1.14)
        {
            stops.Add(new(C(top),Math.Clamp(glint-.14,0,1)));stops.Add(new(Colors.White,Math.Clamp(glint,0,1)));stops.Add(new(C(bottom),Math.Clamp(glint+.14,0,1)));
        }
        stops.Add(new(C(bottom),1));return new LinearGradientBrush(stops,new Point(0,0),new Point(0,1));
    }
    private static StreamGeometry Shape(params Point[] points)
    {
        var g=new StreamGeometry();using(var c=g.Open()){c.BeginFigure(points[0],true,true);c.PolyLineTo(points[1..],true,true);}g.Freeze();return g;
    }
    private static void Hand(DrawingContext dc,HandPalette p,double length,double half,double glint=9)
    {
        double b=length*.74;Point tip=new(0,0),left=new(-half,b),tail=new(0,length),right=new(half,b);
        dc.DrawGeometry(Face(p.Light,p.Light2,glint),null,Shape(tip,left,tail));
        dc.DrawGeometry(Face(p.Dark,p.Dark2,glint-.2),null,Shape(tip,right,tail));
        dc.DrawGeometry(null,new Pen(new SolidColorBrush(Color.FromArgb(170,20,20,24)),.7){LineJoin=PenLineJoin.Round},Shape(tip,left,tail,right));
    }
    private static void At(DrawingContext dc,double x,double y,double angle,Action draw)
    {
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new RotateTransform(angle));draw();dc.Pop();dc.Pop();
    }
    private static void Dial(DrawingContext dc,HandPalette p,double x,double y,double radius,double turn,int ticks)
    {
        for(int i=0;i<ticks;i++)
        {
            double behind=((turn*ticks-i)%ticks+ticks)%ticks/ticks,a=i*Math.PI*2/ticks,inner=radius*(i%(ticks/4)==0?.74:.84);
            var line=(new Point(x+Math.Sin(a)*radius,y-Math.Cos(a)*radius),new Point(x+Math.Sin(a)*inner,y-Math.Cos(a)*inner));
            double alpha=1-.62*behind;
            dc.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb((byte)(120*alpha),0,0,0)),radius*.17),line.Item1,line.Item2);
            var tick=C(p.Motion);tick.A=(byte)(255*alpha);dc.DrawLine(new Pen(new SolidColorBrush(tick),radius*.1),line.Item1,line.Item2);
        }
        At(dc,x,y,turn*360,()=>{dc.PushTransform(new TranslateTransform(0,-radius*.8));Hand(dc,p,radius*1.06,radius*.15);dc.Pop();});
        dc.DrawEllipse(new SolidColorBrush(C(p.Accent)),null,new Point(x,y),radius*.1,radius*.1);
    }
    private static void Draw(DrawingContext dc,string role,HandPalette p,int frame)
    {
        double glint=role=="Normal"&&frame<24?frame/23d*1.6-.2:9,turn=frame/40d;
        var accent=new SolidColorBrush(C(p.Accent));
        void Out(double angle,double length,double half,double gap)=>At(dc,32,32,angle,()=>{dc.PushTransform(new TranslateTransform(0,-gap-length));Hand(dc,p,length,half);dc.Pop();});
        void Pair(double angle){Out(angle,24,6,2);Out(angle+180,24,6,2);}
        switch(role)
        {
            case "Normal":At(dc,8,4,Lean,()=>Hand(dc,p,54,7.4,glint));break;
            case "Help":
                At(dc,8,4,Lean,()=>Hand(dc,p,50,7));
                var mark=Geometry.Parse("M40,14 C40,5 55,5 55,14 C55,20.5 47.5,20 47.5,27");
                dc.DrawGeometry(null,new Pen(new SolidColorBrush(Color.FromArgb(150,0,0,0)),5.4){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},mark);dc.DrawEllipse(new SolidColorBrush(Color.FromArgb(150,0,0,0)),null,new Point(47.5,34),3.2,3.2);
                dc.DrawGeometry(null,new Pen(accent,3.6){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},mark);dc.DrawEllipse(accent,null,new Point(47.5,34),2.3,2.3);break;
            case "Working":At(dc,8,4,Lean,()=>Hand(dc,p,50,7));Dial(dc,p,47,16,13,turn,8);break;
            case "Busy":Dial(dc,p,32,32,25,turn,12);break;
            case "Precision":for(int i=0;i<4;i++)Out(i*90+180,22,2.8,4);dc.DrawEllipse(accent,null,new Point(32,32),1.7,1.7);break;
            case "Text":Out(0,26,3,0);Out(180,26,3,0);break;
            case "Handwriting":At(dc,8,56,-135,()=>Hand(dc,p,58,6.6));break;
            case "Unavailable":
                dc.DrawEllipse(null,new Pen(new SolidColorBrush(Color.FromArgb(150,0,0,0)),6.6),new Point(32,32),21,21);dc.DrawEllipse(null,new Pen(accent,4.6),new Point(32,32),21,21);
                At(dc,32,32,-45,()=>{dc.PushTransform(new TranslateTransform(0,-21));Hand(dc,p,42,5);dc.Pop();});break;
            case "Vertical":Pair(0);break;
            case "Horizontal":Pair(90);break;
            case "DiagonalNWSE":Pair(-45);break;
            case "DiagonalNESW":Pair(45);break;
            case "Move":for(int i=0;i<4;i++)Out(i*90,20,5.4,5);dc.DrawEllipse(accent,null,new Point(32,32),2.2,2.2);break;
            case "Alternate":At(dc,32,4,0,()=>Hand(dc,p,54,8));break;
            case "Link":
                dc.DrawEllipse(null,new Pen(new SolidColorBrush(Color.FromArgb(130,0,0,0)),3.4),new Point(12,12),8,8);dc.DrawEllipse(null,new Pen(accent,2.2),new Point(12,12),8,8);
                At(dc,12,12,Lean,()=>Hand(dc,p,50,7));break;
            default:throw new ArgumentException("Unknown cursor role: "+role);
        }
    }
    public static BitmapSource Render(string role,HandPalette palette,int size,int frame=0,bool shadow=true)
    {
        double scale=size/64d;
        DrawingVisual Layer(){var visual=new DrawingVisual();using var dc=visual.RenderOpen();dc.PushTransform(new ScaleTransform(scale,scale));Draw(dc,role,palette,frame);dc.Pop();return visual;}
        if(!shadow){var plain=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);plain.Render(Layer());plain.Freeze();return plain;}
        // Soft contact shadow below the crisp artwork.
        var silhouette=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);silhouette.Render(Layer());
        var mask=new ImageBrush(silhouette);var dark=new DrawingVisual{Effect=new BlurEffect{Radius=3*scale,RenderingBias=RenderingBias.Quality}};
        using(var dc=dark.RenderOpen()){dc.PushOpacityMask(mask);dc.DrawRectangle(new SolidColorBrush(Color.FromArgb(105,0,0,0)),null,new Rect(0,0,size,size));dc.Pop();}
        dark.Offset=new Vector(1*scale,1.8*scale);
        var image=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);image.Render(dark);image.Render(Layer());image.Freeze();return image;
    }
    private static byte[] Cur(string role,HandPalette p,int frame){var hot=HotSpot(role);return CursorArtwork.PackCur(s=>Render(role,p,s,frame),hot.X/64,hot.Y/64);}
    public static void Generate(string output,HandPalette p)
    {
        Directory.CreateDirectory(Path.Combine(output,"preview"));var files=new Dictionary<string,string>();
        foreach(var role in CursorRoles.All)
        {
            var rates=Rates(role.Name);var file=role.Name+(rates.Length>0?".ani":".cur");files[role.Name]=file;
            File.WriteAllBytes(Path.Combine(output,file),rates.Length>0?CursorArtwork.PackAni(Enumerable.Range(0,rates.Length).Select(i=>Cur(role.Name,p,i)).ToArray(),rates):Cur(role.Name,p,0));
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(Render(role.Name,p,96,role.Name=="Busy"?5:0)));using var stream=File.Create(Path.Combine(output,"preview",role.Name+".png"));encoder.Save(stream);
        }
        Storage.Write(Path.Combine(output,"theme.json"),new CursorTheme
        {
            Id=p.Id,Name=p.Name,Author="CURSORIUM",Description="一枚腕表的指针。亮面和暗面沿中线分开，任何背景上都清楚。",Preview="preview/Normal.png",Roles=files,Collection="original",IsAnimated=true,
            Motion=new(){TrailEffect="needle",Length=150,Duration=300,Opacity=.85,Color=p.Motion,ClickEffect="ticks",AccentColor=p.Accent,HaloDuration=420,ClickRadius=30,ClickOpacity=.85}
        });
    }
}
