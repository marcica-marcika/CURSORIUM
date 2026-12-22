using System.Windows;
using System.Windows.Media;

namespace Frost.Core;

// Twelve more flat families, each a small object. Most share one plan (Kit): the object itself is the pointer, upright for Alternate and
// tilted for Handwriting, and the other shapes are the plain ones drawn in its colours. Stamp and meccano cut every shape their own way.
public static partial class NicheArtwork
{
    private static readonly Family[] Objects=
    [
        new("plane","纸飞机","机头就是点击处","一架纸飞机，等待时绕着圈飞。","折痕",280,"wake","arc",32,3,36,[new("paper","白纸","#F6F4EE","#23262B","#A9A498","#23262B")]),
        new("arrow","箭","箭头就是点击处","一支红羽箭，等待时射中靶心。","靶心",290,"needle","press",32,3,30,[new("red","红羽","#D23A2A","#2D3036","#B07A45","#D23A2A")]),
        new("compass","指南针","红的那头指着点击处","一根指南针，红头是点击位置，等待时转一圈。","刻度",300,"needle","ticks",34,3,36,[new("red","红白","#D8402E","#23262B","#9A9890","#D8402E")]),
        new("divider","圆规","针脚扎在点击处","一把圆规，等待时画一个圆。","画圆",310,"needle","arc",34,3,36,[new("steel","钢","#4A5059","#23262B","#D8402E","#D8402E")]),
        new("boomerang","回旋镖","扔出去还会回来","一只回旋镖，尖角是点击位置，等待时转着飞。","弧线",320,"wake","arc",34,3,30,[new("wood","木","#B8652A","#3A2416","#D69A62","#B8652A")]),
        new("leaf","落叶","叶尖就是点击处","一片叶子，等待时左右飘。","涟漪",330,"ribbon","press",34,3,36,[new("green","橄榄绿","#4F7A3B","#22301A","#8FAF6E","#4F7A3B")]),
        new("flag","小旗","旗杆顶就是点击处","一面三角小旗，能点时换成方格旗，等待时迎风飘。","插旗",340,"ribbon","press",32,3,30,[new("red","红旗","#D8402E","#2A2D33","#D8402E","#D8402E")]),
        new("drop","墨滴","一滴墨落下来","一滴墨，尖头是点击位置，等待时滴下去泛起涟漪。","涟漪",350,"wake","press",36,3,36,[new("ink","墨蓝","#1F3F7A","#0E1B36","#5A77AD","#1F3F7A")]),
        new("stamp","邮票","锯齿边的小纸片","所有形状都剪成带齿孔的邮票，等待时盖上邮戳。","邮戳",360,"minimal","corners",34,3,30,[new("red","朱红","#C8452F","#2B2B2B","#C8452F","#C8452F")]),
        new("meccano","孔条","带孔的铁条拼起来","每个形状都是带孔的铁条用螺丝拼成，等待时转轮子。","螺丝",370,"minimal","corners",34,3,24,[new("red","红漆","#C23B2B","#2A2A2E","#C23B2B","#C23B2B")]),
        new("rocket","火箭","一飞冲天","一枚小火箭，等待时喷着火往上冲。","点火",380,"needle","press",32,3,24,[new("white","白红","#F2F0EA","#23262B","#F08A24","#D8402E")]),
        new("match","火柴","一划就着","一根火柴，红头是点击位置，等待时点着了。","火星",390,"minimal","press",32,3,24,[new("wood","红头","#B8322A","#2A2420","#F08A24","#B8322A")])
    ];

    private const string Ink="#23262B";
    // A white halo under the whole object, then each part with a thin dark rim, so it reads on light and dark screens alike.
    private static void Duo(DrawingContext dc,string ink,double edge,params (Geometry Shape,string Colour)[] parts)
    {
        var all=Join(parts.Select(p=>p.Shape).ToArray());dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",edge*2+2.8),all);Flat(dc,ink,edge,parts);
    }
    private static Pen Dots(string colour,double width)=>new(B(colour),width){DashStyle=new DashStyle([.05,2.3],0),DashCap=PenLineCap.Round,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};
    // Evenly spaced points along every outline of a shape (or along a path), with the spacing stretched so the ends meet.
    private static List<Point> Along(Geometry g,double step)
    {
        var list=new List<Point>();
        foreach(var fig in g.GetFlattenedPathGeometry(.05,ToleranceType.Absolute).Figures)
        {
            var pts=new List<Point>{fig.StartPoint};foreach(var s in fig.Segments){if(s is PolyLineSegment pl)pts.AddRange(pl.Points);else if(s is LineSegment l)pts.Add(l.Point);}
            if(fig.IsClosed&&(pts[^1]-pts[0]).Length>.01)pts.Add(pts[0]);
            double total=0;for(int i=1;i<pts.Count;i++)total+=(pts[i]-pts[i-1]).Length;if(total<.01){list.Add(pts[0]);continue;}
            int count=Math.Max(1,(int)Math.Round(total/step));double gap=total/count,next=0,walked=0;
            for(int i=1;i<pts.Count;i++)
            {
                var a=pts[i-1];var b=pts[i];double len=(b-a).Length;
                while(next<=walked+len+1e-6&&list.Count<4000){list.Add(a+(b-a)*(len<1e-9?0:(next-walked)/len));next+=gap;}walked+=len;
            }
            if(fig.IsClosed&&list.Count>1&&(list[^1]-pts[0]).Length<gap*.5)list.RemoveAt(list.Count-1);
        }
        return list;
    }
    private static string Through(IEnumerable<Point> points)=>"M"+string.Join(" L",points.Select(p=>FormattableString.Invariant($"{p.X:F2},{p.Y:F2}")));

    // The shared plan. hero(x,y,turn,scale) draws the object with its tip at x,y; its body runs along +y before turning.
    private static void Kit(DrawingContext dc,string role,Action<double,double,double,double> hero,Action<Geometry> paint,Action link,Action busy)
    {
        switch(role)
        {
            case "Normal":hero(8,7,-45,1);break;
            case "Link":link();break;
            case "Busy":busy();break;
            case "Alternate":hero(32,5,0,1);break;
            case "Handwriting":hero(8,56,-135,.92);break;
            case "Help":paint(Ask);break;
            default:paint(Plain(role));break;
        }
    }

    // ---- plane: a paper plane, nose first
    private static void Plane(DrawingContext dc,string role,double t)
    {
        const string paper="#F6F4EE",fold="#D9D5CB",keel="#A9A498";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.3,(Poly(new(0,0),new(-19,44),new(-1.6,35)),paper),(Poly(new(0,0),new(19,44),new(1.6,35)),fold),(Poly(new(0,0),new(-2.6,36),new(0,47),new(2.6,36)),keel)));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.3,(g,paper)),
            ()=>{dc.DrawGeometry(null,Dots(keel,2.4),Geometry.Parse("M36,47 Q44,60 58,54"));Draw(8,7,-45,.9);},
            ()=>{dc.DrawEllipse(null,Dots(keel,2.4),new(32,32),18,18);var p=Polar(t*360,18);Draw(p.X,p.Y,t*360+90,.5);});
    }

    // ---- arrow: steel head, wooden shaft, red feathers
    private static void Archery(DrawingContext dc,string role,double t)
    {
        const string steel="#2D3036",wood="#B07A45",red="#D23A2A";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.1,(Box(-1.5,10,3,42),wood),(Poly(new(-1.5,37),new(-8,45),new(-8,55),new(-1.5,48)),red),(Poly(new(1.5,37),new(8,45),new(8,55),new(1.5,48)),red),(Poly(new(0,0),new(-6.5,13.5),new(0,11),new(6.5,13.5)),steel)));
        void Target(double x,double y,double r){Duo(dc,Ink,1.1,(Disc(x,y,r),red));dc.DrawEllipse(B("#FFFFFF"),null,new(x,y),r*.68,r*.68);dc.DrawEllipse(B(red),null,new(x,y),r*.38,r*.38);}
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,red)),
            ()=>{Target(14,13,9);Draw(8,7,-45,.94);},
            ()=>
            {
                Target(30,34,20);double fly=Math.Clamp(t/.35,0,1),k=1-fly,shake=t>.35?6*Math.Sin((t-.35)*42)*Math.Max(0,1-(t-.35)/.4):0;
                if(t>.04)Draw(30-26*k,34-26*k,135+shake,.62);
            });
    }

    // ---- compass: a red and white needle on a pivot
    private static void Compass(DrawingContext dc,string role,double t)
    {
        const string red="#D8402E",pale="#E9E6DE";
        void Needle(){Duo(dc,Ink,1.2,(Poly(new(0,0),new(-6.5,24),new(6.5,24)),red),(Poly(new(-6.5,24),new(0,48),new(6.5,24)),pale));dc.DrawEllipse(B(Ink),null,new(0,24),2.6,2.6);}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,Needle);
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,red)),
            ()=>{At(dc,8,7,-45,1,()=>{Duo(dc,Ink,.8,(Ring(0,24,11,1.6),"#9A9890"));Needle();});},
            ()=>
            {
                Duo(dc,Ink,1,(Ring(32,32,25,2.6),Ink));foreach(var a in new[]{0,90,180,270}){var p=Polar(a,19.5);dc.DrawEllipse(B(Ink),null,p,1.6,1.6);}
                At(dc,32,32,t*360+28*Math.Sin(t*4*Math.PI),.92,()=>At(dc,0,-24,0,1,Needle));
            });
    }

    // ---- divider: a pair of drawing compasses
    private static void Divider(DrawingContext dc,string role,double t)
    {
        const string steel="#4A5059",red="#D8402E";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.1,
            (Poly(new(0,0),new(2.4,7),new(2.4,41),new(-2.4,41),new(-2.4,7)),steel),(Line("M0,42 L-10.2,15.6",4.4,false),steel),(Poly(new(-13,9),new(-8.4,14.7),new(-12.5,16.4)),red),(Box(-1.8,45,3.6,9,1.4),Ink),(Disc(0,42,4.6),Ink)));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,steel)),
            ()=>{Draw(8,7,-45,1);Duo(dc,Ink,.7,(Ring(8,7,5.4,2.2),red));},
            ()=>
            {
                double a=t*2*Math.PI;Point On(double u)=>new(32+17*Math.Cos(u),50+5.5*Math.Sin(u));
                dc.DrawEllipse(null,Dots("#9A9890",2),new(32,50),17,5.5);if(t>.01)dc.DrawGeometry(null,P(red,2.4),Geometry.Parse(Through(Enumerable.Range(0,41).Select(i=>On(a*i/40)))));
                var pen=On(a);Duo(dc,Ink,1.1,(Line(FormattableString.Invariant($"M32,12 L32,48 M32,12 L{pen.X:F2},{pen.Y-2:F2}"),4,false),steel),(Box(30.2,4,3.6,8,1.4),Ink),(Disc(32,12,4.4),Ink));
                dc.DrawEllipse(B(red),P(Ink,1),pen,2.2,2.2);
            });
    }

    // ---- boomerang: the elbow is the tip
    private static readonly Geometry Boom=Shape("M0,0 C8,10 15,28 19,45 C16.5,49 12.5,49 10.5,46 C7.5,33 4,23 0,16.5 C-4,23 -7.5,33 -10.5,46 C-12.5,49 -16.5,49 -19,45 C-15,28 -8,10 0,0 Z");
    private static void Boomerang(DrawingContext dc,string role,double t)
    {
        const string wood="#B8652A",band="#F1D9B5";
        void Body(){Duo(dc,Ink,1.2,(Boom,wood));foreach(var side in new[]{1,-1})dc.DrawGeometry(B(band),null,Moved(Box(-5.4,-1.2,10.8,2.4),side*13.2,38,side*-16));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,Body);
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,wood)),
            ()=>{dc.DrawGeometry(null,Dots("#D69A62",2.4),Geometry.Parse("M46,50 C60,40 56,20 42,14"));Draw(8,7,-45,.92);},
            ()=>{dc.DrawEllipse(null,Dots("#D69A62",2.2),new(32,32),27,27);At(dc,32,32,t*360,.86,()=>At(dc,0,-30,0,1,Body));});
    }

    // ---- leaf: tip first, veins and a short stem
    private static void Foliage(DrawingContext dc,string role,double t)
    {
        const string green="#4F7A3B",vein="#CFE0B4",stem="#6B4A2B";
        void One(){Duo(dc,Ink,1.1,(Line("M0,40 L0,54",2.6),stem),(Shape("M0,0 C13,10 17,28 0,44 C-17,28 -13,10 0,0 Z"),green));dc.DrawGeometry(B(vein),null,Line("M0,6 L0,41 M0,16 L5.5,11 M0,24 L8,17.5 M0,32 L8,26 M0,16 L-5.5,11 M0,24 L-8,17.5 M0,32 L-8,26",1.3));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,One);
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,green)),
            ()=>At(dc,8,7,-45,.94,()=>{At(dc,0,46,58,.52,()=>At(dc,0,-54,0,1,One));One();}),
            ()=>{double s=Math.Sin(t*2*Math.PI);At(dc,32+11*s,31+2.5*Math.Cos(t*4*Math.PI),-38*s,.88,()=>At(dc,0,-27,0,1,One));});
    }

    // ---- flag: the top of the pole is the tip
    private static void Flag(DrawingContext dc,string role,double t)
    {
        const string red="#D8402E",pole="#2A2D33";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.1,(Poly(new(-1.6,4),new(-18,12),new(-1.6,20)),red),(Box(-1.6,1,3.2,53,1.6),pole),(Disc(0,1.6,2.4),pole)));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,red)),
            ()=>At(dc,8,7,-45,.92,()=>
            {
                Duo(dc,Ink,1.1,(Box(-16,8,14.4,12),"#FFFFFF"),(Box(-1.6,1,3.2,53,1.6),pole),(Disc(0,1.6,2.4),pole));
                for(int r=0;r<3;r++)for(int c=0;c<4;c++)if((r+c)%2==0)dc.DrawRectangle(B(Ink),null,new Rect(-16+c*3.6,8+r*4,3.6,4));
            }),
            ()=>
            {
                var top=Enumerable.Range(0,30).Select(i=>{double x=21.6+i,a=i/29d;return new Point(x,11+3.2*a*Math.Sin(i*.26-t*2*Math.PI));}).ToList();
                var cloth=Poly([..top,..top.AsEnumerable().Reverse().Select(p=>new Point(p.X,p.Y+20))]);
                Duo(dc,Ink,1.1,(cloth,red),(Box(18.5,8,3.2,50,1.6),pole),(Disc(20.1,8.6,2.6),pole));
            });
    }

    // ---- drop: a drop of ink, point first
    private static readonly Geometry Tear=Shape("M0,0 C9,14 15,24 15,33 A15,15 0 0 1 -15,33 C-15,24 -9,14 0,0 Z");
    private static void Drop(DrawingContext dc,string role,double t)
    {
        const string ink="#1F3F7A";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.1,(Tear,ink)));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,ink)),
            ()=>{Draw(8,7,-45,.94);Draw(47,13,-45,.34);},
            ()=>
            {
                if(t<.45)Draw(32,4+30*(t/.45)*(t/.45),0,.5);
                foreach(var delay in new[]{.45,.62}){double p=(t-delay)/.38;if(p<=0||p>1)continue;double rx=5+20*p;var pen=P(ink,2.6*(1-p*.5));dc.DrawEllipse(null,P("#FFFFFF",pen.Thickness+2.4),new(32,48),rx,rx*.3);dc.DrawEllipse(null,pen,new(32,48),rx,rx*.3);}
                if(t>=.45&&t<.6)dc.DrawEllipse(B(ink),P("#FFFFFF",1.2),new(32,46-30*(t-.45)),2.6,2.6);
            });
    }

    // ---- stamp: every shape cut out with a perforated edge and an inner print
    private static void Stamp(DrawingContext dc,string role,double t)
    {
        const string paper="#FBF8F1",red="#C8452F",mark="#3B3B3B";
        void Cut(Geometry g,Point? keep=null)
        {
            var holes=Along(g,4.4).Where(p=>keep is not {} k||(p-k).Length>7).Select(p=>Disc(p.X,p.Y,1.3)).ToArray();var sheet=holes.Length>0?Without(g,Join(holes)):g;
            var inner=Geometry.Combine(g,g.GetWidenedPathGeometry(new Pen(Brushes.Black,7.4)),GeometryCombineMode.Exclude,null,.01,ToleranceType.Absolute);
            dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",3),sheet);dc.DrawGeometry(B(paper),P(mark,1.1),sheet);if(!inner.IsEmpty())dc.DrawGeometry(B(red),null,inner);
        }
        void Postmark(double x,double y,double s)=>At(dc,x,y,-12,s,()=>dc.DrawGeometry(B(mark),null,Join(Ring(0,0,9,1.6),Line("M12,-5 C15,-8 18,-2 21,-5 C24,-8 27,-2 30,-5 M12,0 C15,-3 18,3 21,0 C24,-3 27,3 30,0 M12,5 C15,2 18,8 21,5 C24,2 27,8 30,5",1.4))));
        var pointer=Shape("M8,7 L8,56 L21,44.5 L46,44.5 Z");
        switch(role)
        {
            case "Normal":Cut(pointer,new Point(8,7));break;
            case "Link":Cut(pointer,new Point(8,7));Postmark(22,36,.9);break;
            case "Alternate":Cut(Plain("Alternate"),new Point(32,5));break;
            case "Handwriting":Cut(Plain("Handwriting"),new Point(8,56));break;
            case "Help":Cut(Box(39,5,22,44));At(dc,50,27,0,.62,()=>dc.DrawGeometry(B(paper),null,Moved(Ask,-50.5,-27)));break;
            case "Busy":
                Cut(Box(14,12,36,40));double p=Math.Clamp((t-.3)/.14,0,1);
                if(p>0){dc.PushOpacity(p);Postmark(28,34,1.5-.5*p);dc.Pop();}break;
            default:var g=Plain(role);Cut(Join(g,g.GetWidenedPathGeometry(new Pen(Brushes.Black,4))));break;
        }
    }

    // ---- meccano: strips with holes, bolted together
    private static void Meccano(DrawingContext dc,string role,double t)
    {
        const string red="#C23B2B";
        void Strips(params string[] paths)
        {
            var body=Join(paths.Select(p=>Line(p,8.4)).ToArray());var holes=paths.SelectMany(p=>Along(Geometry.Parse(p),6.2)).Select(p=>Disc(p.X,p.Y,1.6)).ToArray();
            Flat(dc,"#FFFFFF",1.4,(Without(body,Join(holes)),red));
        }
        void Bolt(double x,double y)=>dc.DrawEllipse(B(Ink),P("#FFFFFF",1),new(x,y),2.3,2.3);
        void Both(double turn)=>Spin(dc,turn,()=>Strips("M9,32 L55,32","M9,32 L17,24","M9,32 L17,40","M55,32 L47,24","M55,32 L47,40"));
        switch(role)
        {
            case "Normal":Strips("M10,9 L10,50","M10,9 L40,39","M10,50 L40,39");Bolt(10,9);break;
            case "Link":Strips("M10,9 L10,50","M10,9 L40,39","M10,50 L40,39","M10,30 L25,24.2");Bolt(10,9);Bolt(10,30);break;
            case "Busy":Spin(dc,t*60,()=>Strips("M32,8 L32,56","M11.2,20 L52.8,44","M11.2,44 L52.8,20"));Bolt(32,32);break;
            case "Help":Strips(Hook,"M50.5,43.5 L50.5,43.51");break;
            case "Text":Strips("M32,10 L32,54","M24,10 L40,10","M24,54 L40,54");break;
            case "Precision":Strips("M32,6 L32,20","M32,44 L32,58","M6,32 L20,32","M44,32 L58,32");break;
            case "Unavailable":Strips("M32,10 A22,22 0 1 1 31.99,10","M16.4,16.4 L47.6,47.6");break;
            case "Handwriting":Strips("M15,49 L48,16");dc.DrawGeometry(B(Ink),P("#FFFFFF",1.2),Poly(new(8,56),new(10.5,44.5),new(19.5,53.5)));break;
            case "Alternate":Strips("M32,8 L32,56","M32,8 L19,21","M32,8 L45,21");Bolt(32,8);break;
            case "Horizontal":Both(0);break;
            case "Vertical":Both(90);break;
            case "DiagonalNWSE":Both(45);break;
            case "DiagonalNESW":Both(-45);break;
            case "Move":Strips("M32,8 L32,56","M8,32 L56,32","M32,8 L25,15","M32,8 L39,15","M32,56 L25,49","M32,56 L39,49","M8,32 L15,25","M8,32 L15,39","M56,32 L49,25","M56,32 L49,39");Bolt(32,32);break;
        }
    }

    // ---- rocket: the nose is the tip
    private static void Rocket(DrawingContext dc,string role,double t)
    {
        const string body="#F2F0EA",red="#D8402E",glass="#2B5DA8",fire="#F08A24",core="#FFD25A";
        void Ship(double flame)
        {
            var parts=new List<(Geometry,string)>();if(flame>0){parts.Add((Poly(new(-5.5,43),new(0,43+flame),new(5.5,43)),fire));}
            parts.Add((Poly(new(9.5,25),new(16.5,40),new(16.5,45),new(9.5,40)),red));parts.Add((Poly(new(-9.5,25),new(-16.5,40),new(-16.5,45),new(-9.5,40)),red));
            parts.Add((Box(-5.5,39,11,5,1),Ink));parts.Add((Shape("M0,0 C7,7 9.5,17 9.5,30 L9.5,41 L-9.5,41 L-9.5,30 C-9.5,17 -7,7 0,0 Z"),body));parts.Add((Disc(0,18,3.8),glass));
            Duo(dc,Ink,1.1,[..parts]);if(flame>0)dc.DrawGeometry(B(core),null,Poly(new(-2.6,44),new(0,44+flame*.55),new(2.6,44)));
        }
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Ship(0));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,body)),
            ()=>At(dc,8,7,-45,.9,()=>Ship(11)),
            ()=>
            {
                for(int i=0;i<3;i++){double y=(t*2+i/3d)%1;dc.DrawGeometry(B("#9A9890"),null,Line(FormattableString.Invariant($"M{20+i*12},{40+y*18:F2} L{20+i*12},{46+y*18:F2}"),2.2));}
                At(dc,32,5+1.2*Math.Sin(t*4*Math.PI),0,.82,()=>Ship(9+4*Math.Abs(Math.Sin(t*6*Math.PI))));
            });
    }

    // ---- match: the red head is the tip
    private static void Match(DrawingContext dc,string role,double t)
    {
        const string head="#B8322A",wood="#E7C98F",fire="#F08A24",core="#FFD25A";
        void Stick(){Duo(dc,Ink,1.1,(Box(-2,9,4,45,1),wood),(new EllipseGeometry(new Point(0,6.4),4.6,6.6),head));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,Stick);
        void Flame(double x,double y,double s,double lean)
        {
            At(dc,x,y,lean,s,()=>{Duo(dc,Ink,1,(Shape("M0,-24 C7,-13 9,-7 0,0 C-9,-7 -7,-13 0,-24 Z"),fire));dc.DrawGeometry(B(core),null,Shape("M0,-12 C3.5,-6.5 4.2,-3 0,0 C-4.2,-3 -3.5,-6.5 0,-12 Z"));});
        }
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,wood)),
            ()=>{Draw(8,7,-45,.94);foreach(var a in new[]{45,90,135})dc.DrawGeometry(B(fire),P("#FFFFFF",1),Moved(Line("M0,-7 L0,-11",2.2),13,12,a));},
            ()=>{At(dc,32,22,0,.72,Stick);Flame(32,24,.82+.08*Math.Sin(t*6*Math.PI),5*Math.Sin(t*4*Math.PI));});
    }
}
