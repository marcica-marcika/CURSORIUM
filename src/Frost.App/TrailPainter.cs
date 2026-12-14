using System.Windows;
using System.Windows.Media;
using Frost.Core;

namespace Frost.App;
public sealed class TrailPainter:FrameworkElement
{
    public TrailModel Model {get;}
    public Settings Settings {get;}
    public double Now {get;set;}
    public double OriginX {get;set;}
    public double OriginY {get;set;}
    public bool PhysicalCoordinates {get;set;}=true;
    private string lastColor="";
    private Color color;
    private readonly Dictionary<int,Pen> pens=new();
    private readonly Dictionary<int,Brush> brushes=new();
    private readonly Func<double,Brush> brushFunction;
    private readonly Func<double,double,Pen> penFunction;
    private readonly Func<double,double,Point> localFunction;
    private double scaleX=1,scaleY=1;
    public long PaintCount {get;private set;}
    public long PaintTicks {get;private set;}
    public TrailPainter(TrailModel model,Settings settings){Model=model;Settings=settings;brushFunction=Brush;penFunction=Pen;localFunction=Local;IsHitTestVisible=false;ClipToBounds=true;}
    private Point Local(double x,double y)=>new((x-OriginX)/scaleX,(y-OriginY)/scaleY);
    private Brush Brush(double alpha)
    {
        int key=Math.Clamp((int)(alpha*100),0,100);if(!brushes.TryGetValue(key,out var brush)){brush=new SolidColorBrush(Color.FromArgb((byte)(key*255/100),color.R,color.G,color.B));brush.Freeze();brushes[key]=brush;}return brush;
    }
    private Pen Pen(double alpha,double width)
    {
        int a=Math.Clamp((int)(alpha*100),0,100),w=Math.Max(1,(int)(width*10)),key=a*1000+w;
        if(!pens.TryGetValue(key,out var pen)){pen=new Pen(Brush(a/100d),w/10d){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};pen.Freeze();if(pens.Count>4096)pens.Clear();pens[key]=pen;}return pen;
    }
    protected override void OnRender(DrawingContext dc)
    {
        long started=System.Diagnostics.Stopwatch.GetTimestamp();
        try{Paint(dc);}finally{PaintCount++;PaintTicks+=System.Diagnostics.Stopwatch.GetTimestamp()-started;}
    }
    // One ribbon that tapers to nothing: full width behind the pointer, thinner and fainter with age.
    private void DrawNeedle(DrawingContext dc)
    {
        var points=Model.Points;if(points.Count<3)return;
        double travelled=0;for(int i=1;i<points.Count;i++)travelled+=Math.Abs(points[i].X-points[i-1].X)+Math.Abs(points[i].Y-points[i-1].Y);if(travelled<6)return;
        double gone=0;
        for(int i=1;i<points.Count;i++)
        {
            var a=points[i-1];var b=points[i];var p=Local(a.X,a.Y);var q=Local(b.X,b.Y);gone+=Math.Abs(b.X-a.X)+Math.Abs(b.Y-a.Y);
            if(Math.Max(p.X,q.X)<-30||Math.Min(p.X,q.X)>ActualWidth+30||Math.Max(p.Y,q.Y)<-30||Math.Min(p.Y,q.Y)>ActualHeight+30)continue;
            double along=gone/travelled,age=Math.Clamp((Now-b.Time)/Settings.Duration,0,1),strength=Settings.Opacity*along*(1-age);
            if(strength>.01)dc.DrawLine(Pen(strength,(.4+2.4*along)*(1-age*.5)/scaleX),p,q);
        }
    }
    // One filled shape, so overlapping segments never show as beads.
    private void DrawRibbon(DrawingContext dc,double width,double offsetX,double offsetY)
    {
        var points=Model.Points;int first=0;while(first<points.Count&&Now-points[first].Time>Settings.Duration)first++;
        int count=points.Count-first;if(count<3)return;
        var left=new Point[count];var right=new Point[count];double travelled=0;
        for(int i=0;i<count;i++)
        {
            var a=points[first+Math.Max(0,i-1)];var b=points[first+Math.Min(count-1,i+1)];double x=b.X-a.X,y=b.Y-a.Y,d=Math.Max(.001,Math.Sqrt(x*x+y*y)),r=width*.5*Math.Pow(i/(count-1d),1.3);
            if(i>0)travelled+=Math.Abs(points[first+i].X-points[first+i-1].X)+Math.Abs(points[first+i].Y-points[first+i-1].Y);
            var p=points[first+i];left[i]=Local(p.X+offsetX-y/d*r,p.Y+offsetY+x/d*r);right[i]=Local(p.X+offsetX+y/d*r,p.Y+offsetY-x/d*r);
        }
        if(travelled<6)return;
        var shape=new StreamGeometry{FillRule=FillRule.Nonzero};using(var c=shape.Open()){c.BeginFigure(left[0],true,true);for(int i=1;i<count;i++)c.LineTo(left[i],false,true);for(int i=count-1;i>=0;i--)c.LineTo(right[i],false,true);}shape.Freeze();
        double fresh=1-Math.Clamp((Now-points[^1].Time)/Settings.Duration,0,1);
        var fill=new LinearGradientBrush(Color.FromArgb(0,color.R,color.G,color.B),Color.FromArgb((byte)(255*Math.Clamp(Settings.Opacity,0,1)*fresh),color.R,color.G,color.B),left[0],left[^1]){MappingMode=BrushMappingMode.Absolute};fill.Freeze();dc.DrawGeometry(fill,null,shape);
    }
    private void DrawShadow(DrawingContext dc)
    {
        var points=Model.Points;
        for(int i=0;i<points.Count;i+=2)
        {
            var p=points[i];double age=Math.Clamp((Now-p.Time)/Settings.Duration,0,1),speed=Math.Clamp(p.Speed/900,0,1),alpha=Settings.Opacity*.06*(1-age)*speed;if(alpha<.01)continue;
            var q=Local(p.X+14,p.Y+20);for(int k=1;k<4;k++)dc.DrawEllipse(Brush(alpha),null,q,k*5/scaleX,k*5/scaleY);
        }
    }
    private void Paint(DrawingContext dc)
    {
        base.OnRender(dc);if(lastColor!=Settings.Color){lastColor=Settings.Color;color=CursorArtwork.ColorFrom(lastColor);pens.Clear();brushes.Clear();}
        var dpi=VisualTreeHelper.GetDpi(this);scaleX=PhysicalCoordinates?dpi.DpiScaleX:1;scaleY=PhysicalCoordinates?dpi.DpiScaleY:1;
        var points=Model.Points;
        if(Settings.TrailEnabled&&Settings.TrailEffect=="needle")DrawNeedle(dc);
        if(Settings.TrailEnabled&&Settings.TrailEffect=="ribbon")DrawRibbon(dc,9,5,9);
        if(Settings.TrailEnabled&&Settings.TrailEffect=="wake")DrawRibbon(dc,13,0,0);
        if(Settings.TrailEnabled&&Settings.TrailEffect=="shadow")DrawShadow(dc);
        for(int i=1;Settings.TrailEnabled&&Settings.TrailEffect is not ("stardust" or "needle" or "ribbon" or "wake" or "shadow")&&i<points.Count;i++)
        {
            var a=points[i-1];var b=points[i];double age=Math.Clamp((Now-b.Time)/Settings.Duration,0,1);
            double speed=Math.Clamp(b.Speed/1800,0,1),strength=Settings.Opacity*(1-age)*(1-age)*(.28+.72*speed)*(i/(double)points.Count);
            var p=Local(a.X,a.Y);var q=Local(b.X,b.Y);
            if(Math.Max(p.X,q.X)<-30||Math.Min(p.X,q.X)>ActualWidth+30||Math.Max(p.Y,q.Y)<-30||Math.Min(p.Y,q.Y)>ActualHeight+30)continue;
            if(Settings.TrailEffect=="minimal"){dc.DrawLine(Pen(strength,1.5),p,q);continue;}
            if(Settings.TrailEffect=="neon")
            {
                dc.DrawLine(Pen(strength*.14,12),p,q);dc.DrawLine(Pen(strength*.4,5),p,q);dc.DrawLine(Pen(strength,2),p,q);continue;
            }
            dc.DrawLine(Pen(strength*.12,8+speed*5),p,q);dc.DrawLine(Pen(strength*.25,3.5+speed*2),p,q);dc.DrawLine(Pen(strength,1.1+speed*.5),p,q);
            // A restrained second filament follows the same history, never cursor copies.
            if(speed>.55&&Settings.Preset!="Minimal")dc.DrawLine(Pen(strength*.24,.7),new Point(p.X,p.Y+2.2),new Point(q.X,q.Y+2.2));
        }
        int count=Settings.TrailEnabled&&Settings.TrailEffect is "comet" or "stardust"?Math.Min(Settings.Particles,Math.Max(0,points.Count-1)):0;
        for(int i=0;i<count;i++)
        {
            int index=(int)((i+1d)/(count+1)*(points.Count-1));var p=points[index];double age=Math.Clamp((Now-p.Time)/Settings.Duration,0,1),speed=Math.Clamp(p.Speed/1800,0,1);
            double alpha=Settings.Opacity*(1-age)*(1-age)*speed*.6; if(alpha<.01)continue;
            var q=Local(p.X,p.Y);double drift=Math.Sin(p.Time*.027+i)*2.8*speed;q.Offset(drift,-drift);
            if(Settings.TrailEffect=="stardust")
            {
                double phase=p.Time*.027+i*2.4,spread=3+age*32; q.Offset(Math.Cos(phase)*spread,Math.Sin(phase)*spread);
                alpha=Settings.Opacity*(1-age)*(.4+.6*speed);
            }
            dc.DrawEllipse(Brush(alpha*.15),null,q,3,3);dc.DrawEllipse(Brush(alpha),null,q,.8,.8);
        }
        if(Model.Halos.Count>0&&Settings.ClickHalo&&Settings.ClickEffect!="off")ClickEffectPainter.Draw(dc,Model.Halos,Settings,Now,scaleX,localFunction,brushFunction,penFunction);
    }
}
