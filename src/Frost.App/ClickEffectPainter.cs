using System.Windows;
using System.Windows.Media;
using Frost.Core;

namespace Frost.App;
public static class ClickEffectPainter
{
    private static string accentKey="";
    private static Pen[] accents=[];
    private static void Accents(Settings settings,double scale)
    {
        if(accentKey==settings.AccentColor+scale)return;
        accentKey=settings.AccentColor+scale;var c=CursorArtwork.ColorFrom(settings.AccentColor);
        accents=Enumerable.Range(0,21).Select(i=>{var accent=new Pen(new SolidColorBrush(Color.FromArgb((byte)(i*255/20),c.R,c.G,c.B)),2.2/scale);accent.Freeze();return accent;}).ToArray();
    }
    private static StreamGeometry Shape(bool closed,params Point[] points)
    {
        var g=new StreamGeometry();using(var c=g.Open()){c.BeginFigure(points[0],closed,closed);c.PolyLineTo(points[1..],true,true);}g.Freeze();return g;
    }
    // Fold: four paper corners spring outwards. Float: a shallow dent. Eclipse: light closes into a ring. Edge: the blade's outline expands.
    private static void DrawShape(DrawingContext dc,Point p,Halo click,Settings settings,double t,double scale,Func<double,Brush> brush,Func<double,double,Pen> pen)
    {
        Accents(settings,scale);bool right=click.Button==ClickButton.Right;double ease=1-Math.Pow(1-t,4),fade=Math.Clamp(settings.ClickOpacity*Math.Pow(1-t,1.6),0,1),radius=settings.ClickRadius/scale;
        Pen Line(double alpha,double width)=>right?accents[(int)Math.Round(alpha*20)]:pen(alpha,width/scale);
        Brush Fill(double alpha)=>right?accents[(int)Math.Round(alpha*20)].Brush:brush(alpha);
        if(settings.ClickEffect=="corners")
        {
            double r=radius*(.3+.7*ease),s=9*(1-t)/scale;
            for(int i=0;i<4;i++)
            {
                double a=i*Math.PI/2+Math.PI/4,c=Math.Cos(a),n=Math.Sin(a);Point At(double x,double y)=>new(p.X+x*c-y*n,p.Y+x*n+y*c);
                dc.DrawGeometry(Fill(fade),null,Shape(true,At(r,0),At(r+s,-s*.6),At(r+s,0)));dc.DrawGeometry(Fill(fade*.45),null,Shape(true,At(r,0),At(r+s,s*.6),At(r+s,0)));
            }
        }
        else if(settings.ClickEffect=="press")
        {
            double r=radius*(.15+.85*ease),o=.8/scale;dc.DrawEllipse(brush(fade*.1),null,p,r,r);dc.DrawEllipse(null,Line(fade*.9,2.2*(1-t)+.4),new Point(p.X-o,p.Y-o),r,r);dc.DrawEllipse(null,pen(fade*.35,(2.2*(1-t)+.4)/scale),new Point(p.X+o,p.Y+o),r,r);
        }
        else if(settings.ClickEffect=="arc")
        {
            double r=radius*(.35+.65*ease),half=Math.PI*Math.Clamp(t*3,.02,1);var points=new Point[41];for(int i=0;i<=40;i++){double a=-.7-half+half*2*i/40;points[i]=new(p.X+Math.Cos(a)*r,p.Y+Math.Sin(a)*r);}
            var arc=Shape(false,points);dc.DrawGeometry(null,pen(fade*.3,(5-2*t)/scale),arc);dc.DrawGeometry(null,Line(fade,2.4*(1-t*.5)),arc);
        }
        else
        {
            double z=1+settings.ClickRadius*.02*ease;Point At(double x,double y)=>new(p.X+(11.6+(x-11.6)*z)/scale,p.Y+(20+(y-20)*z)/scale);
            var edge=Shape(true,At(0,0),At(0,46),At(13.5,34),At(33,32));dc.DrawGeometry(null,pen(fade*.25,4/scale),edge);dc.DrawGeometry(null,Line(fade,1.8*(1-t)+.4),edge);
        }
    }
    // Twelve hour marks light up clockwise and fade. A right click lights them all in the accent colour.
    private static void DrawTicks(DrawingContext dc,Point p,ClickButton button,Settings settings,double t,double scale,Func<double,double,Pen> pen)
    {
        Accents(settings,scale);
        double r=settings.ClickRadius*(.62+.38*(1-Math.Pow(1-t,4)))/scale;
        for(int i=0;i<12;i++)
        {
            double alpha=settings.ClickOpacity*Math.Clamp(Math.Clamp(t*3.2-i/16d,0,1)*(1-t)*1.6,0,1);if(alpha<.02)continue;
            double a=i*Math.PI/6,inner=r*(i%3==0?.74:.84);var from=new Point(p.X+Math.Sin(a)*r,p.Y-Math.Cos(a)*r);var to=new Point(p.X+Math.Sin(a)*inner,p.Y-Math.Cos(a)*inner);
            dc.DrawLine(i==0||button==ClickButton.Right?accents[(int)Math.Round(alpha*20)]:pen(alpha,2/scale),from,to);
        }
    }
    public static void Draw(DrawingContext dc,IReadOnlyList<Halo> events,Settings settings,double now,double scale,Func<double,double,Point> local,Func<double,Brush> brush,Func<double,double,Pen> pen)
    {
        if(!settings.ClickHalo||settings.ClickEffect=="off")return;
        foreach(var click in events)
        {
            double t=Math.Clamp((now-click.Time)/settings.HaloDuration,0,1),opacity=settings.ClickOpacity*(1-t);
            if(settings.ClickEffect=="ticks"){DrawTicks(dc,local(click.X,click.Y),click.Button,settings,t,scale,pen);continue;}
            if(settings.ClickEffect is "corners" or "press" or "arc" or "outline"){DrawShape(dc,local(click.X,click.Y),click,settings,t,scale,brush,pen);continue;}
            var p=local(click.X,click.Y);double r=(5+(settings.ClickRadius-5)*t)/scale;
            if(settings.ClickEffect=="halo"){dc.DrawEllipse(brush(opacity*.06),null,p,r,r);dc.DrawEllipse(null,pen(opacity*.3,4/scale),p,r,r);}
            dc.DrawEllipse(null,pen(opacity,1.2/scale),p,r,r);
            // Right clicks use a second ring; left clicks use a single ring, with no synthetic input.
            if(click.Button==ClickButton.Right)dc.DrawEllipse(null,pen(opacity*.65,1/scale),p,r*.7,r*.7);
        }
    }
}
