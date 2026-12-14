using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Media.Imaging;

namespace Frost.Core;

// Four original families that share the watch hand's colourways. Everything is drawn on a 64-unit grid.
// fold: one sheet of paper folded once. float: a flat arrow whose shadow breathes.
// eclipse: a dark disc with a sliver of light, clicked at its centre. edge: a matte blade with light running round it.
public static class MinimalArtwork
{
    private sealed record Ink(string A,string A2,string B,string B2,string Main,string Accent,string Plate,string Light,string Fold);
    public sealed record Family(string Id,string Name,string Description,ThemeMotion Motion);
    public static readonly Family[] Families=
    [
        new("fold","一折","一张纸，只折一次。明暗两个面就是全部。",new(){TrailEffect="ribbon",Length=130,Duration=260,Opacity=.6,ClickEffect="corners",HaloDuration=480,ClickRadius=42}),
        new("float","浮影","一枚箭头浮在屏幕上方，一起一落，动的只有影子。",new(){TrailEffect="shadow",Length=120,Duration=300,Opacity=.6,ClickEffect="press",HaloDuration=520,ClickRadius=40}),
        new("eclipse","月食","一个圆点，边上留一弯光，圆心就是点击位置。",new(){TrailEffect="wake",Length=110,Duration=240,Opacity=.6,ClickEffect="arc",HaloDuration=520,ClickRadius=34}),
        new("edge","边光","一片哑光深色，一线光沿着边缘缓缓绕行。",new(){TrailEffect="needle",Length=170,Duration=380,Opacity=.85,ClickEffect="outline",HaloDuration=480,ClickRadius=30})
    ];
    private static readonly Dictionary<string,Ink> Inks=new()
    {
        ["mono"]=new("#FFFFFF","#F1F0ED","#A9A9AB","#24262A","#FFFFFF","#D9381E","#131315","#FFDCAC","#CFCFD0"),
        ["klein"]=new("#EEF2FF","#B9C8FF","#1F3FE0","#0D1F8F","#2145F0","#FF5A1F","#0A1138","#82A5FF","#2145F0"),
        ["cinnabar"]=new("#FFE9E1","#FFBFAE","#D22A1A","#8A120C","#E8402C","#F2B233","#2B0806","#FF8264","#E8402C"),
        ["turquoise"]=new("#F3E3C3","#D4AE72","#0F6B56","#063A30","#128A6E","#E0A24A","#04221C","#6EEBBE","#128A6E"),
        ["champagne"]=new("#FFF6DF","#E9CD93","#A9803A","#5E4314","#D3A955","#D9381E","#231A0A","#FFDC96","#D3A955"),
        ["violet"]=new("#F4ECFF","#CDB5F5","#6B43C4","#3A1F7D","#8A63E6","#FFB03A","#160C2E","#C3A0FF","#8A63E6")
    };
    public static Point HotSpot(string family,string role)=>role switch
    {
        "Handwriting"=>new(8,56),
        "Alternate"=>family=="eclipse"?new(32,16):new(32,4),
        "Help" or "Working" when family=="eclipse"=>new(24,32),
        "Normal" or "Link" when family=="eclipse"=>new(32,32),
        "Normal" or "Link" or "Help" or "Working"=>new(12,8),
        _=>new(32,32)
    };
    public static uint[] Rates(string family,string role)=>(family,role) switch
    {
        ("fold","Normal")=>Enumerable.Repeat(4u,24).Append(144u).ToArray(),
        ("fold","Busy" or "Working")=>Enumerable.Repeat(3u,40).ToArray(),
        ("float","Normal")=>Enumerable.Repeat(5u,48).ToArray(),
        ("float","Busy" or "Working")=>Enumerable.Repeat(2u,30).ToArray(),
        ("eclipse","Normal")=>Enumerable.Repeat(5u,48).ToArray(),
        ("eclipse","Busy")=>Enumerable.Repeat(4u,45).ToArray(),
        ("eclipse","Working")=>Enumerable.Repeat(3u,40).ToArray(),
        ("edge","Normal")=>Enumerable.Repeat(4u,60).ToArray(),
        ("edge","Busy" or "Working")=>Enumerable.Repeat(3u,40).ToArray(),
        ("edge","Text")=>Enumerable.Repeat(6u,40).ToArray(),
        _=>[]
    };
    private static SolidColorBrush B(string hex,double alpha=1){var c=CursorArtwork.ColorFrom(hex);c.A=(byte)Math.Round(255*Math.Clamp(alpha,0,1));return new(c);}
    private static Pen P(string hex,double width,double alpha=1)=>new(B(hex,alpha),width){LineJoin=PenLineJoin.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
    private static Brush Slope(string from,string to,Point start,Point end,double glint=9)
    {
        Color a=CursorArtwork.ColorFrom(from),b=CursorArtwork.ColorFrom(to);var stops=new GradientStopCollection{new(a,0)};
        if(glint is >-.14 and <1.14){stops.Add(new(a,Math.Clamp(glint-.14,0,1)));stops.Add(new(Colors.White,Math.Clamp(glint,0,1)));stops.Add(new(b,Math.Clamp(glint+.14,0,1)));}
        stops.Add(new(b,1));return new LinearGradientBrush(stops,start,end){MappingMode=BrushMappingMode.Absolute};
    }
    private static Geometry Poly(params double[] xy)
    {
        var g=new StreamGeometry();using(var c=g.Open()){c.BeginFigure(new(xy[0],xy[1]),true,true);for(int i=2;i<xy.Length;i+=2)c.LineTo(new(xy[i],xy[i+1]),true,true);}g.Freeze();return g;
    }
    private static Geometry Bar(double x,double y,double w,double h,double r)=>new RectangleGeometry(new Rect(x,y,w,h),r,r);
    private static Geometry Turn(Geometry g,double angle,double x=32,double y=32)
    {
        var copy=g.Clone();var t=new TransformGroup();t.Children.Add(new RotateTransform(angle));t.Children.Add(new TranslateTransform(x,y));copy.Transform=t;return copy;
    }
    private static Geometry Mix(Geometry a,Geometry b,GeometryCombineMode mode)=>Geometry.Combine(a,b,mode,null,.01,ToleranceType.Absolute);
    private static Geometry Join(IEnumerable<Geometry> parts)=>parts.Aggregate((a,b)=>Mix(a,b,GeometryCombineMode.Union));
    private static void At(DrawingContext dc,double x,double y,double angle,double scale,Action draw)
    {
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new RotateTransform(angle));dc.PushTransform(new ScaleTransform(scale,scale));draw();dc.Pop();dc.Pop();dc.Pop();
    }
    private static readonly Geometry Pill=Geometry.Parse("M1.2,2.8 L1.2,40 Q1.4,44.5 5,42 L14.5,33.4 Q16,32 18.5,32 L31,32 Q35,31.6 32.2,28.4 L4,1 Q1.2,-1 1.2,2.8 Z");
    private static readonly Geometry Question=Geometry.Parse("M-7,-6 C-7,-14.5 7.5,-14.5 7.5,-6 C7.5,0 0,-.5 0,6");
    private static readonly Point[] Blade=[new(0,0),new(0,46),new(13.5,34),new(33,32)];
    private static readonly Geometry BladeShape=Poly(0,0,0,46,13.5,34,33,32);

    // A shape in the family's own material. shade marks the half that turns away from the light on folded paper.
    private static void Solid(DrawingContext dc,string family,Ink k,Geometry shape,Geometry? shade=null)
    {
        switch(family)
        {
            case "fold":
                dc.DrawGeometry(B(k.A),null,shape);if(shade!=null)dc.DrawGeometry(B(k.B),null,Mix(shape,shade,GeometryCombineMode.Intersect));
                dc.DrawGeometry(null,P("#28282C",.8,.55),shape);break;
            case "float":dc.DrawGeometry(B(k.Main),P("#000000",.7,.34),shape);break;
            case "eclipse":dc.DrawGeometry(B(k.B2),P("#96969C",1,.9),shape);break;
            default:dc.DrawGeometry(B(k.Plate),P("#BEBAB4",1.1,.9),shape);break;
        }
    }
    private static void Arrows(DrawingContext dc,string family,Ink k,params double[] angles)
    {
        const double tip=27,half=7.8,length=10.5;double stem=family=="eclipse"?1.5:2.2;
        var shape=Join(angles.Select(a=>Turn(Mix(Poly(0,-tip,-half,-tip+length,half,-tip+length),Bar(-stem,-tip+length-1,stem*2,tip-length+1,0),GeometryCombineMode.Union),a)));
        if(family=="float"){var round=Mix(shape,shape.GetWidenedPathGeometry(P(k.Main,2.2)),GeometryCombineMode.Union);Solid(dc,family,k,round);return;}
        double inner=angles.Length>2?-stem:0;
        Solid(dc,family,k,shape,Join(angles.Select(a=>Turn(Poly(0,-32,0,inner,12,inner-(angles.Length>2?12:0),12,-32),a))));
        if(family=="eclipse")Moon(dc,k,32,32,7,-40,.42);
        if(family=="edge")foreach(var a in angles)dc.DrawGeometry(null,P(k.Light,1.9),Turn(Geometry.Parse("M-7.8,-16.5 L0,-27 L7.8,-16.5"),a));
    }
    private static void Moon(DrawingContext dc,Ink k,double x,double y,double r,double angle,double w,bool flip=false)
    {
        dc.DrawEllipse(B(k.B2),P("#96969C",.9,.85),new(x,y),r,r);
        double q=r-.3,rx=Math.Max(.01,q*Math.Abs(1-w));var g=new StreamGeometry();
        using(var c=g.Open()){c.BeginFigure(new(0,-q),true,true);c.ArcTo(new(0,q),new(q,q),0,false,SweepDirection.Clockwise,true,true);c.ArcTo(new(0,-q),new(rx,q),0,false,w>1?SweepDirection.Clockwise:SweepDirection.Counterclockwise,true,true);}
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new ScaleTransform(flip?-1:1,1));dc.PushTransform(new RotateTransform(angle));dc.DrawGeometry(B(k.A),null,g);dc.Pop();dc.Pop();dc.Pop();
    }
    private static readonly double[] Sides=Enumerable.Range(0,4).Select(i=>(Blade[(i+1)%4]-Blade[i]).Length).ToArray();
    private static Point OnBlade(double d)
    {
        double total=Sides.Sum();d=((d%total)+total)%total;
        for(int i=0;i<4;i++){if(d<=Sides[i])return Blade[i]+(Blade[(i+1)%4]-Blade[i])*(d/Sides[i]);d-=Sides[i];}
        return Blade[0];
    }
    private static void Arrow(DrawingContext dc,string family,Ink k,double t,bool link,bool animated)
    {
        if(family=="fold")
        {
            double f=link?1.15:0,fx=13+3.5*f,fy=31+9*f,glint=animated&&t<.4?t/.4*1.5-.25:9;
            dc.DrawGeometry(Slope(k.A,k.A2,new(0,0),new(12,44),glint),null,Poly(0,0,0,48,fx,fy));
            dc.DrawGeometry(Slope(k.B,k.Fold,new(8,18),new(32,36)),null,Poly(0,0,fx,fy,34,34));
            if(link)dc.DrawGeometry(B(k.Accent),null,Poly(0,0,0,17,12,12));
            dc.DrawGeometry(null,P("#28282C",.8,.5),Poly(0,0,0,48,fx,fy,34,34));
        }
        else if(family=="float")
        {
            if(link){dc.DrawGeometry(B(k.Plate),P(k.A,1.5),Pill);dc.DrawEllipse(B(k.Accent),null,new(9.6,21),3.6,3.6);}else dc.DrawGeometry(B(k.Main),P("#000000",.7,.3),Pill);
        }
        else
        {
            Solid(dc,family,k,BladeShape);
            if(link){dc.DrawGeometry(null,P(k.Light,2.4),BladeShape);return;}
            double head=(animated?t:.12)*Sides.Sum();for(int i=25;i>=0;i--)dc.DrawLine(P(k.Light,2.1,Math.Pow(1-i/26d,1.6)),OnBlade(head-46*i/26d),OnBlade(head-46*(i+1.2)/26d));
        }
    }
    private static void Wait(DrawingContext dc,string family,Ink k,double t,double x,double y,double scale)=>At(dc,x,y,0,scale,()=>
    {
        if(family=="fold")
        {
            double f=Math.Cos(t*Math.PI*2),e=4*(1-Math.Abs(f));var line=P("#28282C",.8,.5);dc.PushTransform(new RotateTransform(45));
            dc.DrawGeometry(B(k.A),line,Poly(0,-16,-16,-16,-16,16,0,16));dc.DrawGeometry(B(f>0?k.Fold:k.B),line,Poly(0,-16,16*f,-16-e,16*f,16+e,0,16));dc.Pop();
        }
        else if(family=="float"){double h=Math.Abs(Math.Sin(t*Math.PI));dc.DrawEllipse(B("#000000",.34-.2*h),null,new(0,15),9-2.5*h,2.6-.8*h);dc.DrawEllipse(B(k.Main),P("#000000",.7,.34),new(0,4-15*h),9,9);}
        else if(family=="eclipse"){double w=t<.5?t*4:(1-t)*4;Moon(dc,k,0,0,15,-20,Math.Clamp(w,.02,1.98),t>=.5);}
        else
        {
            dc.DrawEllipse(null,P("#BEBAB4",7,.9),new(0,0),16,16);dc.DrawEllipse(null,P(k.Plate,5),new(0,0),16,16);
            for(int i=29;i>=0;i--){double a=t*Math.PI*2-i*.075,b=a-.09;dc.DrawLine(P(k.Light,2.1,Math.Pow(1-i/30d,1.6)),new(Math.Cos(b)*16,Math.Sin(b)*16),new(Math.Cos(a)*16,Math.Sin(a)*16));}
        }
    });
    private static void Draw(DrawingContext dc,string family,string role,Ink k,int frame)
    {
        var rates=Rates(family,role);double t=rates.Length==0?0:family=="fold"&&role=="Normal"?frame/24d*.4:frame/(double)rates.Length;bool moon=family=="eclipse";var hot=HotSpot(family,role);
        switch(role)
        {
            case "Normal" when moon:double s=t*Math.PI*2;Moon(dc,k,32,32,12,-40+12.6*Math.Sin(s),.42+.12*Math.Sin(s+1));break;
            case "Link" when moon:dc.DrawEllipse(null,P(k.B2,4.4),new(32,32),17,17);dc.DrawEllipse(null,P(k.A,2),new(32,32),17,17);Moon(dc,k,32,32,7,-40,.42);break;
            case "Normal" or "Link":At(dc,hot.X,hot.Y,0,1,()=>Arrow(dc,family,k,t,role=="Link",role=="Normal"));break;
            case "Help" or "Working":
                if(moon)Moon(dc,k,hot.X,hot.Y,11,-40,.42);else At(dc,hot.X,hot.Y,0,.92,()=>Arrow(dc,family,k,0,false,false));
                if(role=="Help")At(dc,moon?49:48,moon?22:18,0,1,()=>
                {
                    dc.DrawGeometry(null,P("#000000",5.8,.55),Question);dc.DrawEllipse(B("#000000",.55),null,new(0,13),3.4,3.4);
                    dc.DrawGeometry(null,P(k.Accent,3.8),Question);dc.DrawEllipse(B(k.Accent),null,new(0,13),2.4,2.4);
                });
                else if(moon){double a=t*Math.PI*2-Math.PI/2;dc.DrawEllipse(null,P("#96969C",1,.45),new(24,32),19,19);dc.DrawEllipse(B(k.A),P(k.B2,1.3),new(24+19*Math.Cos(a),32+19*Math.Sin(a)),3.6,3.6);}
                else Wait(dc,family,k,t,48,family=="float"?20:16,family=="float"?.62:.56);
                break;
            case "Busy":Wait(dc,family,k,t,32,32,family=="float"?1.25:1.2);break;
            case "Text":
                if(family=="fold"){var line=P("#28282C",.7,.6);dc.DrawGeometry(B(k.A),line,Poly(28.8,8,32,10,32,56,28.8,54));dc.DrawGeometry(B(k.B),line,Poly(35.2,8,32,10,32,56,35.2,54));}
                else if(family=="float")Solid(dc,family,k,Bar(30,10,4,44,2));
                else if(moon){Solid(dc,family,k,Bar(29.6,10,4.8,44,2.4));dc.DrawGeometry(B(k.A),null,Bar(32.2,11.2,1.6,41.6,.8));}
                else
                {
                    Solid(dc,family,k,Bar(29.4,9,5.2,46,1));double y=32+20*Math.Sin(t*Math.PI*2);
                    for(int i=-10;i<10;i++){double a=y+i*1.2;if(a>=11&&a<=51.8)dc.DrawLine(P(k.Light,1.9,1-Math.Abs(i+.5)/10.5),new(32,a),new(32,a+1.2));}
                }
                break;
            case "Precision":
                var quarter=Enumerable.Range(0,4).Select(i=>i*90d).ToArray();
                Solid(dc,family,k,Join(quarter.Select(a=>Turn(Bar(-1.9,-27,3.8,20,family=="float"?1.9:0),a))),Join(quarter.Select(a=>Turn(Bar(0,-30,6,26,0),a))));
                if(moon||family=="edge")foreach(var a in quarter)dc.DrawGeometry(null,P(moon?k.A:k.Light,1.4),Turn(Geometry.Parse("M0,-25.2 L0,-8.8"),a));
                dc.DrawEllipse(B(k.Accent),null,new(32,32),2,2);break;
            case "Handwriting":At(dc,8,56,45,1,()=>
                {
                    Geometry body=family=="float"?Mix(Poly(0,0,-5,-13,5,-13),Bar(-5,-58,10,49,4),GeometryCombineMode.Union):Poly(0,0,-5,-13,-5,-58,5,-58,5,-13);
                    Solid(dc,family,k,body,Bar(0,-70,10,80,0));
                    if(family is "fold" or "float")dc.DrawGeometry(B(k.Accent),null,Poly(0,0,-2.3,-6,2.3,-6));
                    if(moon)dc.DrawGeometry(B(k.A),null,Bar(1.2,-56,2.2,42,1.1));
                    if(family=="edge")dc.DrawGeometry(null,P(k.Light,1.9),Geometry.Parse("M0,0 L5,-13 L5,-58"));
                });
                break;
            case "Unavailable":
                Solid(dc,family,k,Mix(new EllipseGeometry(new Point(32,32),23,23),new EllipseGeometry(new Point(32,32),15.5,15.5),GeometryCombineMode.Exclude),Bar(32,0,32,64,0));
                if(moon)dc.DrawGeometry(null,P(k.A,1.8),Geometry.Parse("M32,11.5 A20.5,20.5 0 0 1 52.5,32"));
                if(family=="edge")dc.DrawEllipse(null,P(k.Light,1.6),new(32,32),19.2,19.2);
                dc.DrawLine(P("#000000",6.2,.45),new(20.5,20.5),new(43.5,43.5));dc.DrawLine(P(k.Accent,4.6),new(20.5,20.5),new(43.5,43.5));break;
            case "Vertical":Arrows(dc,family,k,0,180);break;
            case "Horizontal":Arrows(dc,family,k,90,270);break;
            case "DiagonalNWSE":Arrows(dc,family,k,-45,135);break;
            case "DiagonalNESW":Arrows(dc,family,k,45,225);break;
            case "Move":Arrows(dc,family,k,0,90,180,270);break;
            case "Alternate":
                if(moon){Solid(dc,family,k,Bar(30.2,16,3.6,42,1.8));Moon(dc,k,32,16,11,-40,.42);break;}
                Solid(dc,family,k,family=="float"?Geometry.Parse("M30.6,5.4 Q32,2.6 33.4,5.4 L48.4,42 Q49.4,46 45.6,44.6 L33.4,38.2 Q32,37.6 30.6,38.2 L18.4,44.6 Q14.6,46 15.6,42 Z"):Poly(32,4,15,46,32,37,49,46),Bar(32,0,32,64,0));
                if(family=="edge")dc.DrawGeometry(null,P(k.Light,2.1),Geometry.Parse("M15,46 L32,4 L49,46"));break;
            default:throw new ArgumentException("Unknown cursor role: "+role);
        }
    }
    public static BitmapSource Render(string family,string role,string colour,int size,int frame=0,bool shadow=true)
    {
        var ink=Inks[colour];double scale=size/64d,blur=3.4,dx=1.2,dy=2.2,alpha=.4;
        if(family=="float")
        {
            double h=role=="Normal"?.5+.5*Math.Sin(frame/48d*Math.PI*2):.5;bool arrow=role is "Normal" or "Link" or "Alternate";
            blur=arrow?3+6*h:3.6;dx=arrow?1.5+4*h:1.5;dy=arrow?2.5+6*h:2.6;alpha=arrow?.5-.14*h:.42;
        }
        if(family=="eclipse"){blur=2.4;dx=.6;dy=1.2;alpha=.34;}
        DrawingVisual Layer(){var v=new DrawingVisual();using var dc=v.RenderOpen();dc.PushTransform(new ScaleTransform(scale,scale));Draw(dc,family,role,ink,frame);dc.Pop();return v;}
        var mask=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);mask.Render(Layer());if(!shadow){mask.Freeze();return mask;}
        var dark=new DrawingVisual{Effect=new BlurEffect{Radius=blur*scale,RenderingBias=RenderingBias.Quality},Offset=new Vector(dx*scale,dy*scale)};
        using(var dc=dark.RenderOpen()){dc.PushOpacityMask(new ImageBrush(mask));dc.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(alpha*255),0,0,0)),null,new Rect(0,0,size,size));dc.Pop();}
        var image=new RenderTargetBitmap(size,size,96,96,PixelFormats.Pbgra32);image.Render(dark);image.Render(Layer());image.Freeze();return image;
    }
    public static CursorTheme Generate(string root,Family family,HandPalette palette)
    {
        string colour=palette.Id["hand-".Length..],id=family.Id+"-"+colour,output=Path.Combine(root,id);Directory.CreateDirectory(Path.Combine(output,"preview"));
        var files=new Dictionary<string,string>();
        foreach(var role in CursorRoles.All)
        {
            var rates=Rates(family.Id,role.Name);var hot=HotSpot(family.Id,role.Name);var file=role.Name+(rates.Length>0?".ani":".cur");files[role.Name]=file;
            byte[] Cur(int frame)=>CursorArtwork.PackCur(s=>Render(family.Id,role.Name,colour,s,frame),hot.X/64,hot.Y/64);
            File.WriteAllBytes(Path.Combine(output,file),rates.Length>0?CursorArtwork.PackAni(Enumerable.Range(0,rates.Length).Select(Cur).ToArray(),rates):Cur(0));
            var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(Render(family.Id,role.Name,colour,96,role.Name is "Busy" or "Working"?rates.Length/6:0)));using var stream=File.Create(Path.Combine(output,"preview",role.Name+".png"));png.Save(stream);
        }
        var m=family.Motion;var theme=new CursorTheme
        {
            Id=id,Name=family.Name+palette.Name[palette.Name.IndexOf(" · ",StringComparison.Ordinal)..],Author="CURSORIUM",Description=family.Description,Preview="preview/Normal.png",Roles=files,Collection="original",IsAnimated=true,
            Motion=new(){TrailEffect=m.TrailEffect,Length=m.Length,Duration=m.Duration,Opacity=m.Opacity,Color=palette.Motion,ClickEffect=m.ClickEffect,AccentColor=palette.Accent,HaloDuration=m.HaloDuration,ClickRadius=m.ClickRadius,ClickOpacity=.85}
        };
        Storage.Write(Path.Combine(output,"theme.json"),theme);return theme;
    }
}
