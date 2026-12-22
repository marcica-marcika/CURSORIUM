using System.Windows;
using System.Windows.Media;

namespace Frost.Core;

// Thirteen more families. Ten are ways of making a shape (a print, paper, cloth, glass, tape, bamboo); three are things from the weather and the sky.
// The making ones share Skin: the same plain shapes, an arrow for Normal and an arrow with a tail for Link, each family filling them its own way.
public static partial class NicheArtwork
{
    private static readonly Family[] Crafts=
    [
        new("bauhaus","包豪斯","圆、方、三角","红黄蓝三块和一条黑边，每个形状露出不同的一角，等待时三块绕着转。","三角",400,"minimal","corners",34,3,36,[new("primary","三原色","#F2B829","#1B1B1B","#1F4E9C","#D83A2B")]),
        new("papercut","剪纸","红纸上镂空的花","红纸剪出来的形状，里面镂着细细的菱形花，等待时一朵窗花在转。","花",410,"ribbon","press",34,3,24,[new("red","中国红","#C8202B","#7A1218","#E0505A","#C8202B")]),
        new("stitch","缝线","牛仔布和一圈明线","牛仔布剪的形状，沿边一圈橙色明线，等待时线在走。","针脚",420,"minimal","corners",34,3,24,[new("denim","牛仔","#2F4F7F","#1A2C47","#E8A23A","#E8A23A")]),
        new("blueprint","蓝图","白线画在蓝格子上","蓝底细格加白边，像工程图纸，等待时圆规画一个圆。","格线",430,"needle","corners",34,3,36,[new("blue","图纸蓝","#2A5DA0","#163764","#9FBDE3","#FFFFFF")]),
        new("sketch","铅笔稿","铅笔起的草稿","白纸上的铅笔线，描了两遍，里面打着斜线，等待时随手画个圈。","圈",440,"minimal","press",34,3,36,[new("graphite","铅灰","#FBFAF6","#2E2E2E","#9A9A9A","#2E2E2E")]),
        new("stained","彩窗","彩色玻璃拼起来","彩色玻璃一块块拼成，黑色铅条隔开，等待时一扇圆窗在亮。","玻璃",450,"ribbon","corners",34,3,24,[new("jewel","宝石色","#B8243A","#1B1B1B","#2752A8","#E3A028")]),
        new("knit","针织","一针一针织出来","红毛线织的形状，满是 V 字针脚，等待时毛线团在滚。","线头",460,"ribbon","press",34,3,36,[new("wool","毛线红","#B8402F","#6E231A","#DE6E5C","#B8402F")]),
        new("tape","胶带","几条牛皮纸胶带贴出来","每个形状都是几条牛皮纸胶带贴的，叠起来的地方颜色深一点，等待时胶带卷在转。","撕开",470,"minimal","corners",34,3,24,[new("kraft","牛皮纸","#D9B56A","#6E5830","#C9A25A","#6E5830")]),
        new("bamboo","竹节","一节一节的竹子","每个形状都是竹竿拼的，带着竹节，等待时几根竹子在风里晃。","竹叶",480,"wake","press",34,3,36,[new("green","竹青","#6F9E3C","#3E6522","#A7C77A","#6F9E3C")]),
        new("polka","波点","红底白点","红底白点，每个形状都像剪自同一块花布，等待时圆点在流动。","圆点",490,"ribbon","press",34,3,24,[new("red","红白点","#D7263D","#6B0F1C","#F08A98","#D7263D")]),
        new("bolt","闪电","劈下来的那一道","一道闪电，尖头是点击位置，等待时云里打闪。","闪光",500,"needle","ticks",34,3,36,[new("yellow","电光黄","#F5C518","#23262B","#F5C518","#F5C518")]),
        new("snowflake","雪花","六个角都一样","一根冰晶枝，等待时一整片雪花慢慢转。","冰晶",510,"wake","ticks",34,3,36,[new("ice","冰蓝","#CFE8F7","#2F6E9E","#8FC1E3","#2F6E9E")]),
        new("feather","羽毛","轻轻落下","一根羽毛，羽管尖就是点击位置，等待时左右飘着落。","飘落",520,"ribbon","arc",34,3,36,[new("slate","青灰","#2F4F5F","#1A2B33","#7F9AA6","#2F4F5F")])
    ];

    private static readonly Geometry Arrowhead=Shape("M8,7 L8,55 L20,44.5 L46,44.5 Z"),Tailed=Shape("M8,7 L8,49 L18.5,39.5 L26,56 L33,53 L25.5,36.5 L39.5,36.5 Z");
    private static void Halo(DrawingContext dc,Geometry g,double width=4.4)=>dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",width),g);
    private static void Inside(DrawingContext dc,Geometry g,Action draw){dc.PushClip(g);draw();dc.Pop();}
    private static Geometry Fat(Geometry g,double width)=>width<=0?g:Join(g,g.GetWidenedPathGeometry(new Pen(Brushes.Black,width)));
    private static Geometry Shrunk(Geometry g,double by)=>Geometry.Combine(g,g.GetWidenedPathGeometry(new Pen(Brushes.Black,by*2)),GeometryCombineMode.Exclude,null,.01,ToleranceType.Absolute);
    // The shared plan for the making families: the same shapes, each filled its own way.
    private static void Skin(DrawingContext dc,string role,Action<Geometry> paint,Action busy,double fat=0)
    {
        switch(role)
        {
            case "Normal":paint(Arrowhead);break;
            case "Link":paint(Tailed);break;
            case "Busy":busy();break;
            case "Help":paint(Fat(Ask,fat));break;
            default:paint(Fat(Plain(role),fat));break;
        }
    }
    // Strips laid along paths: the skeleton the tape and bamboo families are built from, and how far it is turned.
    private static (string[] Paths,double Turn) Bones(string role)
    {
        string[] both=["M9,32 L55,32","M9,32 L17,24","M9,32 L17,40","M55,32 L47,24","M55,32 L47,40"];
        return role switch
        {
            "Normal"=>(["M10,9 L10,50","M10,9 L40,39","M10,50 L40,39"],0),
            "Link"=>(["M10,9 L10,50","M10,9 L40,39","M10,50 L40,39","M10,30 L25,24.2"],0),
            "Help"=>([Hook,"M50.5,43.5 L50.5,43.51"],0),
            "Text"=>(["M32,10 L32,54","M24,10 L40,10","M24,54 L40,54"],0),
            "Precision"=>(["M32,6 L32,20","M32,44 L32,58","M6,32 L20,32","M44,32 L58,32"],0),
            "Unavailable"=>(["M32,10 A22,22 0 1 1 31.99,10","M16.4,16.4 L47.6,47.6"],0),
            "Handwriting"=>(["M10,54 L48,16"],0),
            "Alternate"=>(["M32,8 L32,56","M32,8 L19,21","M32,8 L45,21"],0),
            "Horizontal"=>(both,0),"Vertical"=>(both,90),"DiagonalNWSE"=>(both,45),"DiagonalNESW"=>(both,-45),
            _=>(["M32,8 L32,56","M8,32 L56,32","M32,8 L25,15","M32,8 L39,15","M32,56 L25,49","M32,56 L39,49","M8,32 L15,25","M8,32 L15,39","M56,32 L49,25","M56,32 L49,39"],0)
        };
    }
    private static Geometry Pattern(Func<int,int,(double X,double Y)?> at,Func<double,double,Geometry> mark,double step)
    {
        var parts=new List<Geometry>();int rows=(int)(70/step);
        for(int r=0;r<rows;r++)for(int c=0;c<rows;c++)if(at(r,c) is {} p)parts.Add(mark(p.X,p.Y));
        var group=new GeometryGroup{FillRule=FillRule.Nonzero};foreach(var p in parts)group.Children.Add(p);group.Freeze();return group;
    }

    // ---- bauhaus: one fixed composition behind every shape
    private static void Bauhaus(DrawingContext dc,string role,double t)
    {
        const string red="#D83A2B",yellow="#F2B829",blue="#1F4E9C",black="#1B1B1B";
        void Paint(Geometry g)
        {
            Halo(dc,g);Inside(dc,g,()=>{dc.DrawRectangle(B(blue),null,new Rect(0,0,64,64));dc.DrawGeometry(B(yellow),null,Disc(26,38,14));dc.DrawGeometry(B(red),null,Poly(new(0,0),new(64,0),new(0,34)));dc.DrawRectangle(B(black),null,new Rect(42,46,22,18));});
            dc.DrawGeometry(null,P(black,1.6),g);
        }
        Skin(dc,role,Paint,()=>
        {
            var shapes=new (Geometry G,string C)[]{(Poly(new(0,-10),new(9,6),new(-9,6)),red),(Disc(0,0,8.4),yellow),(Box(-7.5,-7.5,15,15),blue)};
            for(int k=0;k<3;k++){var p=Polar(t*360+k*120,14);At(dc,p.X,p.Y,-t*360,1,()=>{Halo(dc,shapes[k].G,4);dc.DrawGeometry(B(shapes[k].C),P(black,1.6),shapes[k].G);});}
        },3);
    }

    // ---- papercut: red paper with small diamonds cut out, away from the edge
    private static readonly Geometry PaperHoles=Pattern((r,c)=>(c*7+(r%2)*3.5,r*6+2),(x,y)=>Poly(new(x,y-2.3),new(x+1.6,y),new(x,y+2.3),new(x-1.6,y)),6);
    private static void Papercut(DrawingContext dc,string role,double t)
    {
        const string red="#C8202B",dark="#7A1218";
        void Cut(Geometry g,Geometry holes)
        {
            var inner=Shrunk(g,4.6);var cut=inner.IsEmpty()?Geometry.Empty:Geometry.Combine(holes,inner,GeometryCombineMode.Intersect,null,.01,ToleranceType.Absolute);
            var paper=cut.IsEmpty()?g:Without(g,cut);dc.DrawGeometry(null,P("#FFFFFF",4.4),g);dc.DrawGeometry(B(red),P(dark,.9),paper);
        }
        Skin(dc,role,g=>Cut(g,PaperHoles),()=>
        {
            var petals=Join(Enumerable.Range(0,8).Select(i=>Moved(new EllipseGeometry(new Point(0,-14),2.8,6.2),32,32,i*45+t*45)).ToArray());
            var dots=Join(Enumerable.Range(0,8).Select(i=>{var p=Polar(i*45+22.5+t*45,21);return Disc(p.X,p.Y,1.6);}).ToArray());
            var flower=Without(Disc(32,32,25),Join(petals,dots,Disc(32,32,3.6)));dc.DrawGeometry(null,P("#FFFFFF",4.4),Disc(32,32,25));dc.DrawGeometry(B(red),P(dark,.9),flower);
        },3);
    }

    // ---- stitch: denim with a dashed seam inside the edge
    private static void Stitch(DrawingContext dc,string role,double t)
    {
        const string denim="#2F4F7F",dark="#1A2C47",thread="#E8A23A";
        Pen Seam(double shift)=>new(B(thread),1.35){DashStyle=new DashStyle([1.6,1.2],shift),DashCap=PenLineCap.Flat};
        void Paint(Geometry g){Halo(dc,g,3.4);dc.DrawGeometry(B(denim),P(dark,1),g);var inner=Shrunk(g,3.2);if(!inner.IsEmpty())dc.DrawGeometry(null,Seam(0),inner);}
        Skin(dc,role,Paint,()=>
        {
            Halo(dc,Disc(32,32,23),3.4);dc.DrawGeometry(B(denim),P(dark,1),Disc(32,32,23));dc.DrawEllipse(null,Seam(-t*2.8*3),new(32,32),19.4,19.4);
            dc.DrawEllipse(B("#C9B98F"),P(dark,1),new(32,32),6.4,6.4);foreach(var (x,y) in new[]{(-2.2,-2.2),(2.2,-2.2),(-2.2,2.2),(2.2,2.2)})dc.DrawEllipse(B(dark),null,new(32+x,32+y),1,1);
        },3);
    }

    // ---- blueprint: blue, a fine grid and a white edge
    private static readonly Geometry Grid=Geometry.Parse(string.Join(" ",Enumerable.Range(0,17).Select(i=>FormattableString.Invariant($"M{i*4},0 L{i*4},64 M0,{i*4} L64,{i*4}"))));
    private static void Blueprint(DrawingContext dc,string role,double t)
    {
        const string blue="#2A5DA0",line="#5C88C4",white="#FFFFFF";
        void Paint(Geometry g){Halo(dc,g,3.6);dc.DrawGeometry(B(blue),null,g);Inside(dc,g,()=>dc.DrawGeometry(null,P(line,.6),Grid));dc.DrawGeometry(null,P("#163764",3.2),g);dc.DrawGeometry(null,P(white,1.4),g);}
        Skin(dc,role,Paint,()=>
        {
            var sheet=Box(7,7,50,50,3);Paint(sheet);double a=t*360;
            dc.DrawEllipse(null,Dots("#9FBDE3",1.4),new(32,32),18,18);dc.DrawGeometry(null,P(white,1.2),Geometry.Parse("M26,32 L38,32 M32,26 L32,38"));
            if(a>1)dc.DrawGeometry(null,P(white,2),Geometry.Parse(Through(Enumerable.Range(0,49).Select(i=>Polar(a*i/48,18)))));var end=Polar(a,18);
            dc.DrawLine(P(white,1.2),new(32,32),end);dc.DrawEllipse(B(white),null,end,2,2);
        },3);
    }

    // ---- sketch: white paper, a pencil edge drawn twice and some hatching
    private static readonly Geometry Hatch=Geometry.Parse(string.Join(" ",Enumerable.Range(-20,40).Select(i=>FormattableString.Invariant($"M{i*3.4},0 L{i*3.4+64},64"))));
    private static void Sketch(DrawingContext dc,string role,double t)
    {
        const string paper="#FBFAF6",lead="#2E2E2E",soft="#A5A5A5";
        void Twice(Geometry g,double width)
        {
            foreach(var (turn,x,y) in new[]{(.9,.5,-.4),(-.7,-.4,.5)}){var m=new TransformGroup();m.Children.Add(new RotateTransform(turn,32,32));m.Children.Add(new TranslateTransform(x,y));dc.PushTransform(m);dc.DrawGeometry(null,P(lead,width),g);dc.Pop();}
        }
        void Paint(Geometry g){Halo(dc,g,4);dc.DrawGeometry(B(paper),null,g);Inside(dc,Shrunk(g,1.2),()=>dc.DrawGeometry(null,P(soft,.8),Hatch));Twice(g,1.2);}
        Skin(dc,role,Paint,()=>
        {
            double first=Math.Min(1,.12+t*1.5)*360,second=Math.Max(0,t*1.6-.6)*360;dc.DrawEllipse(null,Dots(soft,1.6),new(32,32),20,20);
            Geometry Arc(double upto,double r)=>Geometry.Parse(Through(Enumerable.Range(0,61).Select(i=>Polar(-20+upto*i/60,r))));
            foreach(var (upto,r) in new[]{(first,20d),(second,21.4d)})if(upto>2){dc.DrawGeometry(null,P("#FFFFFF",4),Arc(upto,r));dc.DrawGeometry(null,P(lead,1.4),Arc(upto,r));}
        },3);
    }

    // ---- stained: coloured triangles of glass, black lead between them
    private static readonly (Geometry Pane,string Colour)[] Panes=MakePanes();
    private static (Geometry,string)[] MakePanes()
    {
        string[] glass=["#B8243A","#2752A8","#E3A028","#2E8B57","#6B3FA0","#2C9CC1","#E3A028","#B8243A"];
        Point At(int i,int j)=>new(i*16+(i is > 0 and < 4?3.6*Math.Sin(i*2.1+j*1.3):0),j*16+(j is > 0 and < 4?3.6*Math.Cos(i*1.7+j*2.6):0));
        var list=new List<(Geometry,string)>();int n=0;
        for(int i=0;i<4;i++)for(int j=0;j<4;j++)
        {
            var (a,b,c,d)=(At(i,j),At(i+1,j),At(i+1,j+1),At(i,j+1));
            if((i+j)%2==0){list.Add((Poly(a,b,c),glass[n++%glass.Length]));list.Add((Poly(a,c,d),glass[(n++*3)%glass.Length]));}
            else{list.Add((Poly(a,b,d),glass[n++%glass.Length]));list.Add((Poly(b,c,d),glass[(n++*3)%glass.Length]));}
        }
        return [..list];
    }
    private static void Stained(DrawingContext dc,string role,double t)
    {
        const string lead="#1B1B1B";
        void Paint(Geometry g){Halo(dc,g,5.2);Inside(dc,g,()=>{foreach(var (pane,colour) in Panes)dc.DrawGeometry(B(colour),P(lead,1.5),pane);});dc.DrawGeometry(null,P(lead,2.6),g);}
        Skin(dc,role,Paint,()=>
        {
            string[] glass=["#B8243A","#2752A8","#E3A028","#2E8B57"];int shift=(int)(t*8);Halo(dc,Disc(32,32,25),4.4);
            for(int i=0;i<8;i++){var a=Polar(i*45,25);var b=Polar(i*45+45,25);var wedge=new PathGeometry([new PathFigure(new Point(32,32),[new LineSegment(a,true),new ArcSegment(b,new Size(25,25),0,false,SweepDirection.Clockwise,true)],true)]);dc.DrawGeometry(B(glass[(i+shift)%4]),P(lead,1.6),wedge);}
            dc.DrawEllipse(B("#F4E7C1"),P(lead,1.6),new(32,32),8,8);dc.DrawEllipse(null,P(lead,2.6),new(32,32),25,25);
        },3);
    }

    // ---- knit: rows of V stitches
    private static readonly Geometry Stitches=Geometry.Parse(string.Join(" ",Enumerable.Range(0,15).SelectMany(r=>Enumerable.Range(0,17).Select(c=>{double x=c*4.4+(r%2)*2.2,y=r*4.6+1;return FormattableString.Invariant($"M{x-1.9:F2},{y-1.9:F2} L{x:F2},{y+1.6:F2} L{x+1.9:F2},{y-1.9:F2}");}))));
    private static void Knit(DrawingContext dc,string role,double t)
    {
        const string wool="#B8402F",light="#DE6E5C",dark="#6E231A";
        void Paint(Geometry g){Halo(dc,g,4);dc.DrawGeometry(B(wool),null,g);Inside(dc,g,()=>dc.DrawGeometry(null,P(light,1.4),Stitches));dc.DrawGeometry(null,P(dark,1.4),g);}
        Skin(dc,role,Paint,()=>
        {
            dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",4),Join(Disc(30,30,18),Line("M44,40 C52,50 40,56 54,58",2.6)));dc.DrawGeometry(null,P(dark,3.6),Geometry.Parse("M44,40 C52,50 40,56 54,58"));dc.DrawGeometry(null,P(wool,2),Geometry.Parse("M44,40 C52,50 40,56 54,58"));
            dc.DrawEllipse(B(wool),P(dark,1.4),new(30,30),18,18);
            Inside(dc,Disc(30,30,17),()=>{for(int k=0;k<3;k++)At(dc,30,30,k*60+t*60,1,()=>dc.DrawEllipse(null,P(light,1.4),new(0,0),18,6.4));});
        },3);
    }

    // ---- tape: strips of paper tape; where two overlap it looks darker
    private static void Tape(DrawingContext dc,string role,double t)
    {
        const string paper="#D9B56A",edge="#6E5830";
        void Strips(string[] paths)
        {
            var bands=paths.Select(p=>Line(p,7.6,false)).ToArray();Halo(dc,Join(bands),3.2);
            foreach(var band in bands){dc.PushOpacity(.88);dc.DrawGeometry(B(paper),P(edge,1),band);dc.Pop();}
        }
        if(role=="Busy")
        {
            Halo(dc,Disc(32,32,19),3.2);dc.DrawGeometry(B(paper),P(edge,1),Ring(32,32,14.5,9));dc.DrawGeometry(B("#C9A877"),P(edge,.8),Ring(32,32,8.6,2.8));
            var at=Polar(t*360,19);var away=Polar(t*360+90,13,at.X,at.Y);dc.PushOpacity(.88);dc.DrawGeometry(B(paper),P(edge,1),Line(FormattableString.Invariant($"M{at.X:F2},{at.Y:F2} L{away.X:F2},{away.Y:F2}"),7.6,false));dc.Pop();return;
        }
        var (paths,turn)=Bones(role);Spin(dc,turn,()=>Strips(paths));
    }

    // ---- bamboo: green canes with knots along them
    private static void Bamboo(DrawingContext dc,string role,double t)
    {
        const string cane="#6F9E3C",dark="#3E6522",leaf="#4E8A2E";
        void Canes(string[] paths)
        {
            var bodies=paths.Select(p=>Line(p,7.4)).ToArray();Halo(dc,Join(bodies),3);foreach(var b in bodies)dc.DrawGeometry(B(cane),P(dark,1),b);
            foreach(var p in paths)
            {
                var spots=Along(Geometry.Parse(p),9);for(int i=1;i<spots.Count-1;i++)
                {
                    var d=spots[i+1]-spots[i-1];if(d.Length<.01)continue;d.Normalize();var n=new Vector(-d.Y,d.X)*3.6;dc.DrawLine(P(dark,1.6),spots[i]-n,spots[i]+n);
                }
            }
        }
        if(role=="Busy")
        {
            for(int k=0;k<3;k++)
            {
                double x=20+k*12,sway=4*Math.Sin(t*2*Math.PI+k*1.3);string path=FormattableString.Invariant($"M{x},58 Q{x},34 {x+sway:F2},{10+k*4}");Canes([path]);
                At(dc,x+sway,10+k*4,40+sway*4,1,()=>{Halo(dc,new EllipseGeometry(new Point(5,0),6,2.2),2.6);dc.DrawGeometry(B(leaf),P(dark,.8),new EllipseGeometry(new Point(5,0),6,2.2));});
            }
            return;
        }
        var (paths,turn)=Bones(role);Spin(dc,turn,()=>Canes(paths));
    }

    // ---- polka: red with white dots
    private static readonly Geometry PolkaDots=Pattern((r,c)=>(c*6+(r%2)*3,r*5.2),(x,y)=>Disc(x,y,1.5),5.2);
    private static void Polka(DrawingContext dc,string role,double t)
    {
        const string red="#D7263D",dark="#6B0F1C";
        void Paint(Geometry g,double shift=0){Halo(dc,g,4);dc.DrawGeometry(B(red),null,g);Inside(dc,g,()=>{dc.PushTransform(new TranslateTransform(shift-6,0));dc.DrawGeometry(B("#FFFFFF"),null,PolkaDots);dc.Pop();});dc.DrawGeometry(null,P(dark,1.2),g);}
        Skin(dc,role,g=>Paint(g),()=>Paint(Disc(32,32,21),t*12),3);
    }

    // ---- bolt: the point strikes the click
    private static readonly Geometry Lightning=Poly(new(0,0),new(18,30),new(9,30),new(20,50),new(12,50),new(-2,24),new(7,24));
    private static void Bolt(DrawingContext dc,string role,double t)
    {
        const string yellow="#F5C518",cloud="#C9CDD3";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Ink,1.2,(Lightning,yellow)));
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,yellow)),
            ()=>{Draw(8,7,-45,.94);dc.DrawGeometry(B(yellow),P(Ink,.8),Join(Line("M17,8 L23,5",2.2),Line("M19,14 L25.5,14.5",2.2),Line("M15,18 L19.5,22",2.2)));},
            ()=>
            {
                bool flash=t is >= .15 and < .3 or >= .5 and < .6;if(flash)Draw(30,58,180,.56);
                for(int i=0;i<4;i++){double y=(t*2+i*.27)%1;dc.DrawGeometry(B("#7FA3C8"),null,Line(FormattableString.Invariant($"M{16+i*10},{32+y*22:F2} L{14.5+i*10},{36+y*22:F2}"),1.8));}
                Duo(dc,Ink,1.2,(Join(Disc(21,24,9),Disc(33,18,11.5),Disc(44,24,8.5),Box(12,23,40,10,5)),cloud));
            });
    }

    // ---- snowflake: one branch of ice, six of them when waiting
    private static void Snowflake(DrawingContext dc,string role,double t)
    {
        const string ice="#CFE8F7",rim="#2F6E9E";
        var arm=Join(Poly(new(0,0),new(2.2,5),new(2.2,48),new(-2.2,48),new(-2.2,5)),Line("M0,14 L-7,8 M0,14 L7,8 M0,24 L-9,16 M0,24 L9,16 M0,34 L-7,28 M0,34 L7,28",2.6));
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,rim,1.1,(arm,ice)));
        void Flake(double x,double y,double s,double turn){var all=Join(Enumerable.Range(0,6).Select(k=>Moved(arm,0,-48,0,1)).Select((g,k)=>Moved(g,0,0,k*60)).ToArray());At(dc,x,y,turn,s,()=>Duo(dc,rim,1.1/s*.6,(all,ice)));}
        Kit(dc,role,Draw,g=>Duo(dc,rim,1.2,(g,ice)),
            ()=>{Draw(8,7,-45,.94);Flake(47,15,.2,0);},
            ()=>Flake(32,32,.52,t*60));
    }

    // ---- feather: the quill is the tip
    private static void Feather(DrawingContext dc,string role,double t)
    {
        const string vane="#2F4F5F",quill="#E8E1D2";
        var body=Without(Shape("M0,9 C10,16 12,34 4.5,50 L0,54 L-4.5,50 C-12,34 -10,16 0,9 Z"),Join(Poly(new(13,25),new(1.5,31),new(13,29.5)),Poly(new(-13,37),new(-1.5,41.5),new(-13,42))));
        void One(){Duo(dc,Ink,1.1,(Line("M0,1 L0,14",2.4),quill),(body,vane));dc.DrawGeometry(B(quill),null,Line("M0,12 L0,53",1.3));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,One);
        Kit(dc,role,Draw,g=>Duo(dc,Ink,1.2,(g,vane)),
            ()=>{dc.DrawGeometry(null,Dots("#7F9AA6",2.4),Geometry.Parse("M40,52 Q50,58 58,50"));Draw(8,7,-45,.92);},
            ()=>{double s=Math.Sin(t*2*Math.PI);At(dc,32+12*s,32,-34*s,.9,()=>At(dc,0,-27,0,1,One));});
    }
}
