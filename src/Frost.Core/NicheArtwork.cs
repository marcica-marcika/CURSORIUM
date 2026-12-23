using System.Text.Encodings.Web;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Frost.Core;

// Five flat families, each with one rule and its own colours, drawn on a 64-unit grid.
// wire: one bent wire. pin: a needle and a ball. bit: 16 x 16 black and white pixels. tangram: a few boards, rearranged. swallow: one silhouette.
// Themes and skin folders are both written from here; the app itself only reads the pictures.
public static partial class NicheArtwork
{
    public sealed record Tint(string Id,string Name,string Light,string Dark,string Trail,string Accent);
    public sealed record Family(string Id,string Name,string Note,string Description,string Click,double Order,string TrailEffect,string ClickEffect,double ClickRadius,uint Rate,int Frames,Tint[] Tints);
    public static Family[] Families=>[..First,..Curios,..Techs,..Objects,..Crafts,..Animes];
    private static readonly Family[] First=
    [
        new("wire","铁丝","一根铁丝弯到底","一根铁丝弯出所有状态，粗细始终一样。","圆环",70,"needle","press",34,3,36,[new("steel","铁","#ECEAE4","#1B1C1F","#A9A8A3","#D9381E")]),
        new("pin","大头针","一根针，一颗红珠","一根细针加一颗红珠，针尖就是点击位置。","针脚",80,"needle","ticks",34,3,36,[new("red","红","#D5311E","#1A1B1E","#D5311E","#D5311E")]),
        new("bit","一比特","只有黑和白，明暗靠网点","十六格见方的黑白像素，明暗全靠网点。","方角",90,"minimal","corners",34,8,12,[new("bw","黑白","#FFFFFF","#000000","#8C8C8C","#8C8C8C")]),
        new("tangram","拼板","换个摆法就换个状态","几块板，换个摆法就换个状态。","三角",100,"ribbon","corners",38,4,48,[new("wood","松绿","#D98A2B","#1F4A3C","#D98A2B","#1F4A3C")]),
        new("swallow","燕","喙尖就是点击处","一只燕子的剪影，喙尖就是点击位置。","弧线",110,"wake","arc",32,3,36,[new("ink","墨","#4A4C52","#14171D","#77797F","#D9381E"),new("white","白","#FFFFFF","#D8D8DA","#E4E4E6","#D9381E")])
    ];
    private static readonly Dictionary<string,SolidColorBrush> brushes=new();
    private static SolidColorBrush B(string hex){if(!brushes.TryGetValue(hex,out var b)){b=new(CursorArtwork.ColorFrom(hex));b.Freeze();brushes[hex]=b;}return b;}
    private static Pen P(string hex,double width,PenLineJoin join=PenLineJoin.Round)=>new(B(hex),width){LineJoin=join,StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,MiterLimit=1.5};
    private static Geometry Poly(params Point[] p){var g=new StreamGeometry();using(var c=g.Open()){c.BeginFigure(p[0],true,true);c.PolyLineTo(p[1..],true,true);}g.Freeze();return g;}
    private static Point Polar(double degrees,double r,double x=32,double y=32)=>new(x+r*Math.Sin(degrees*Math.PI/180),y-r*Math.Cos(degrees*Math.PI/180));
    private static void At(DrawingContext dc,double x,double y,double turn,double scale,Action draw)
    {
        dc.PushTransform(new TranslateTransform(x,y));dc.PushTransform(new RotateTransform(turn));dc.PushTransform(new ScaleTransform(scale,scale));draw();dc.Pop();dc.Pop();dc.Pop();
    }
    // Turns a drawing made around the middle of the grid.
    private static void Spin(DrawingContext dc,double turn,Action draw){dc.PushTransform(new RotateTransform(turn,32,32));draw();dc.Pop();}
    public static uint[] Rates(Family f,string role)=>role is "Busy" or "Working"?Enumerable.Repeat(f.Rate,f.Frames).ToArray():[];
    public static Point HotSpot(string family,string role)=>(family,role) switch
    {
        ("bit","Normal" or "Help" or "Working")=>new(5,5),("bit","Link")=>new(20,5),("bit","Handwriting")=>new(6,58),("bit","Text")=>new(30,32),("bit","Alternate")=>new(32,5),
        ("neuron","Normal" or "Link" or "Help" or "Working")=>new(9,9),("neuron","Alternate")=>new(32,9),("metro","Normal" or "Link" or "Help" or "Working")=>new(10,10),("metro","Handwriting")=>new(10,54),("metro","Alternate")=>new(32,9),
        (_,"Handwriting")=>new(8,56),(_,"Alternate")=>new(32,5),("swallow","Normal" or "Link" or "Help" or "Working")=>new(8,8),(_,"Normal" or "Link" or "Help" or "Working")=>new(8,7),_=>new(32,32)
    };

    // ---- wire
    private static readonly string Spiral="M"+string.Join(" L",Enumerable.Range(0,181).Select(i=>{double a=i/180d*Math.PI*5.2,r=3+i/180d*21;return FormattableString.Invariant($"{r*Math.Cos(a):F2},{r*Math.Sin(a):F2}");}));
    private const string Clip="M30,29 L0,-1 L0,36 Q0,44 7,40.5 L19.5,34 Q25,30.5 20.5,26.5 L10,16.5";
    private static void Wire(DrawingContext dc,double scale,params string[] paths)
    {
        var shapes=paths.Select(Geometry.Parse).ToArray();foreach(var s in shapes)dc.DrawGeometry(null,P("#1B1C1F",6.6/scale),s);foreach(var s in shapes)dc.DrawGeometry(null,P("#ECEAE4",3.6/scale),s);
    }
    private static void DrawWire(DrawingContext dc,string role,double t)
    {
        const string two="M32,32 C42,18 52,26 60,32 C52,38 42,46 32,32 C22,18 12,26 4,32 C12,38 22,46 32,32";
        switch(role)
        {
            case "Normal":At(dc,9.5,10.5,0,1,()=>Wire(dc,1,Clip));break;
            case "Link":Wire(dc,1,"M9.5,8.5 L29,28 A11,11 0 1 1 27.5,41 L22,34");break;
            case "Help":At(dc,9.5,9.5,0,.74,()=>Wire(dc,.86,Clip));Wire(dc,1.1,"M41,17 C41,5 59,5 59,17 C59,26 50,25 50,35","M50,44.4 L50,44.5");break;
            case "Working":At(dc,9.5,9.5,0,.74,()=>Wire(dc,.86,Clip));At(dc,47,47,t*360,.56,()=>Wire(dc,.72,"M0,0 C0,-9 13,-7 13,3 C13,17 -9,19 -15,7 C-21,-8 -9,-21 5,-21"));break;
            case "Busy":At(dc,32,32,t*360,1,()=>Wire(dc,1,Spiral));break;
            case "Text":Wire(dc,1,"M40,11 Q32,5 32,15 L32,49 Q32,59 24,53");break;
            case "Precision":Wire(dc,1,"M32,5 L32,23","M32,41 L32,59","M5,32 L23,32","M41,32 L59,32");dc.DrawEllipse(B("#ECEAE4"),P("#1B1C1F",1.2),new(32,32),2.2,2.2);break;
            case "Handwriting":Wire(dc,1,"M10,54 L16,39 L44,11 A7.4,7.4 0 0 1 54.5,21.5 L27,49 L20,42 L43,19");break;
            case "Unavailable":Wire(dc,1,"M17,47 A21,21 0 1 1 22,50.5 M17,47 L46,18");break;
            case "Horizontal":Wire(dc,1,two);break;
            case "Vertical":Spin(dc,90,()=>Wire(dc,1,two));break;
            case "DiagonalNWSE":Spin(dc,45,()=>Wire(dc,1,two));break;
            case "DiagonalNESW":Spin(dc,-45,()=>Wire(dc,1,two));break;
            case "Move":Wire(dc,1,"M32,32 C20,22 27,12 32,5 C37,12 44,22 32,32 C42,20 52,27 59,32 C52,37 42,44 32,32 C44,42 37,52 32,59 C27,52 20,42 32,32 C22,44 12,37 5,32 C12,27 22,20 32,32");break;
            case "Alternate":Wire(dc,1,"M32,58 L32,9 L47,30 Q50,36 43,36 L21,36 Q14,36 17,30 L26,17.5");break;
        }
    }

    // ---- pin
    private const string Steel="#1A1B1E",Red="#D5311E",White="#FFFFFF";
    private static void Needle(DrawingContext dc,double x1,double y1,double x2,double y2,double half=1.9)
    {
        double a=Math.Atan2(y2-y1,x2-x1),nx=-Math.Sin(a)*half,ny=Math.Cos(a)*half;var g=Poly(new(x1,y1),new(x2+nx,y2+ny),new(x2-nx,y2-ny));dc.DrawGeometry(B(White),P(White,2.8),g);dc.DrawGeometry(B(Steel),null,g);
    }
    private static void Ball(DrawingContext dc,double x,double y,double r){dc.DrawEllipse(B(White),null,new(x,y),r+1.5,r+1.5);dc.DrawEllipse(B(Red),null,new(x,y),r,r);}
    private static void Clock(DrawingContext dc,double t,int holes,double size,double ball)
    {
        for(int i=0;i<holes;i++){var p=Polar(i*360d/holes,25);dc.DrawEllipse(B(Steel),P(White,1.2/Math.Sqrt(size)),p,size,size);}
        var end=Polar(t*360,22);Needle(dc,32,32,end.X,end.Y,size*.9);Ball(dc,end.X,end.Y,ball);
    }
    private static void DrawPin(DrawingContext dc,string role,double t)
    {
        void Two(){Needle(dc,4,32,32,32,2.6);Needle(dc,60,32,32,32,2.6);Ball(dc,32,32,7.5);}
        switch(role)
        {
            case "Normal":Needle(dc,8,7,40,43);Ball(dc,41,44,8.5);break;
            case "Link":Needle(dc,8,7,24,25);Ball(dc,28,29.5,12);break;
            case "Help":
                Needle(dc,8,7,31,33);Ball(dc,32,34,7);var hook=Geometry.Parse("M43,17 C43,7 58,7 58,17 C58,25 50.5,25 50.5,33");dc.DrawGeometry(null,P(White,7),hook);dc.DrawGeometry(null,P(Steel,4.2),hook);Ball(dc,50.5,43,3.6);break;
            case "Working":Needle(dc,8,7,29,31);Ball(dc,30,32,6.5);At(dc,48,48,0,.5,()=>At(dc,-32,-32,0,1,()=>Clock(dc,t,6,3.6,8.5)));break;
            case "Busy":Clock(dc,t,12,2.1,6.5);break;
            case "Text":Needle(dc,32,60,32,12,1.8);Ball(dc,32,11,6.5);break;
            case "Precision":foreach(var a in new[]{0,90,180,270}){var tip=Polar(a,6);var end=Polar(a,27);Needle(dc,tip.X,tip.Y,end.X,end.Y,2.2);}dc.DrawEllipse(B(Red),P(White,1),new(32,32),2.2,2.2);break;
            case "Handwriting":Needle(dc,8,56,42,21,2.2);Ball(dc,44,19,8.5);break;
            case "Unavailable":Needle(dc,12,56,46,15);Needle(dc,52,56,18,15);Ball(dc,47,14,7);Ball(dc,17,14,7);break;
            case "Horizontal":Two();break;
            case "Vertical":Spin(dc,90,Two);break;
            case "DiagonalNWSE":Spin(dc,45,Two);break;
            case "DiagonalNESW":Spin(dc,-45,Two);break;
            case "Move":foreach(var a in new[]{0,90,180,270}){var tip=Polar(a,28);Needle(dc,tip.X,tip.Y,32,32,2.6);}Ball(dc,32,32,7.5);break;
            case "Alternate":Needle(dc,32,5,32,46);Ball(dc,32,48,8.5);break;
        }
    }

    // ---- bit
    private static readonly int[][] Bayer=[[0,8,2,10],[12,4,14,6],[3,11,1,9],[15,7,13,5]];
    private static HashSet<(int X,int Y)> Cells(int left,int top,params string[] rows)=>rows.SelectMany((row,y)=>row.Select((c,x)=>(c,x)).Where(v=>v.c=='#').Select(v=>(v.x+left,y+top))).ToHashSet();
    private static HashSet<(int X,int Y)> Where(Func<double,double,bool> inside)=>Enumerable.Range(1,14).SelectMany(x=>Enumerable.Range(1,14).Select(y=>(x,y))).Where(c=>inside(c.x-7.5,c.y-7.5)).ToHashSet();
    private static void Bits(DrawingContext dc,HashSet<(int X,int Y)> cells,Func<int,int,double> tone)
    {
        void Square(int x,int y,bool black)=>dc.DrawRectangle(B(black?"#000000":White),null,new Rect(x*4,y*4,4,4));
        (int,int)[] beside=[(1,0),(-1,0),(0,1),(0,-1)];
        foreach(var c in cells)foreach(var (a,b) in beside)if(!cells.Contains((c.X+a,c.Y+b)))Square(c.X+a,c.Y+b,false);
        foreach(var c in cells)Square(c.X,c.Y,beside.Any(d=>!cells.Contains((c.X+d.Item1,c.Y+d.Item2)))||tone(c.X,c.Y)*16>Bayer[c.Y%4][c.X%4]);
    }
    private static HashSet<(int X,int Y)> Heads(params (double X,double Y)[] ways)=>Where((x,y)=>ways.Any(w=>{double u=x*w.X+y*w.Y,v=Math.Abs(x*w.Y-y*w.X);return u>2.6&&u<7.6&&v<7.8-u||u>=0&&u<=3.6&&v<1.1;}));
    private static readonly string[] Pointer=["#","##","###","####","#####","######","#######","########","#########","##########","#######","###.###","##..###","#....##"];
    private static readonly string[] Little=["#","##","###","####","#####","######","####","#.##"];
    private static void DrawBit(DrawingContext dc,string role,int frame)
    {
        Func<int,int,double> black=(_,_)=>2,half=(_,_)=>.5;
        switch(role)
        {
            case "Normal":Bits(dc,Cells(1,1,Pointer),(x,y)=>y>11?2:1.1-(x+y-1)/19d);break;
            case "Link":Bits(dc,Cells(1,1,"...##","...##","...##","...##","...##","...######","...#########","##.##########","#############",".############","..###########","..###########","...#########","...#########"),(x,y)=>(y-6)/12d);break;
            case "Help":Bits(dc,Cells(1,1,Little),black);Bits(dc,Cells(9,1,".####.","##..##","....##","...##.","..##..","..##..","......","..##..","..##.."),black);break;
            case "Working":
                Bits(dc,Cells(1,1,Little),black);(int X,int Y)[] ring=[(9,9),(12,9),(12,12),(9,12)];for(int i=0;i<4;i++)if(i!=frame/3%4)Bits(dc,Cells(ring[i].X,ring[i].Y,"##","##"),black);break;
            case "Busy":
                // Ten steps of falling sand, then the glass is turned over.
                var glass=Cells(2,1,"############",".##########.",".##########.","..########..","...######...","....####....",".....##.....","....####....","...######...","..########..",".##########.",".##########.","############");
                if(frame>=10){Spin(dc,frame==10?90:0,()=>At(dc,0,frame==10?2:0,0,1,()=>Bits(dc,glass,(x,y)=>y<7?.95:0)));break;}
                Bits(dc,glass,(x,y)=>y<7?(y-1>frame*.55?.95:0):x is 7 or 8?2:12-y<frame*.5?.95:0);break;
            case "Text":Bits(dc,Cells(4,1,"###.###","#######","..###..","..###..","..###..","..###..","..###..","..###..","..###..","..###..","..###..","..###..","#######","###.###"),half);break;
            case "Precision":Bits(dc,Where((x,y)=>Math.Min(Math.Abs(x),Math.Abs(y))<1&&Math.Max(Math.Abs(x),Math.Abs(y))>2),black);break;
            case "Handwriting":Bits(dc,Where((x,y)=>{double along=(x+6.5+6.5-y)/2,off=Math.Abs(x+y);return along<11&&off<=Math.Min(along*2,3);}),(x,y)=>x<4?2:x>10?.9:.35);break;
            case "Unavailable":Bits(dc,Where((x,y)=>Math.Abs(x-y)<=1||Math.Abs(x+y)<=1),black);break;
            case "Horizontal":Bits(dc,Heads((1,0),(-1,0)),half);break;
            case "Vertical":Bits(dc,Heads((0,1),(0,-1)),half);break;
            case "DiagonalNWSE":Bits(dc,Where((x,y)=>Math.Abs(x-y)<=1&&Math.Abs(x)<6||Math.Abs(x)+Math.Abs(y)>7.5&&x*y>0&&Math.Max(Math.Abs(x),Math.Abs(y))<7),black);break;
            case "DiagonalNESW":Bits(dc,Where((x,y)=>Math.Abs(x+y)<=1&&Math.Abs(x)<6||Math.Abs(x)+Math.Abs(y)>7.5&&x*y<0&&Math.Max(Math.Abs(x),Math.Abs(y))<7),black);break;
            case "Move":Bits(dc,Where((x,y)=>{double a=Math.Abs(x),b=Math.Abs(y),far=Math.Max(a,b),near=Math.Min(a,b);return near<1||far>4&&near<7.2-far;}),black);break;
            case "Alternate":Bits(dc,Where((x,y)=>y<1?Math.Abs(x)<(y+7.5)*.85:Math.Abs(x)<2),(_,y)=>1.1-y/15d);break;
        }
    }

    // ---- tangram. u runs along the axis, v across it.
    private const string Green="#1F4A3C",Cream="#F2EBDC",Night="#17181A",Amber="#D98A2B";private const double H=17;
    private static (Point[] Shape,string Colour) Board(string colour,params double[] xy)=>(Enumerable.Range(0,xy.Length/2).Select(i=>new Point(xy[i*2],xy[i*2+1])).ToArray(),colour);
    private static void Boards(DrawingContext dc,double x,double y,double turn,double scale,params (Point[] Shape,string Colour)[] boards)=>At(dc,x,y,turn,scale,()=>
    {
        double k=1/Math.Max(scale,.75);var shapes=boards.Select(b=>Poly(b.Shape)).ToArray();
        foreach(var s in shapes)dc.DrawGeometry(B(White),P(White,5.6*k,PenLineJoin.Miter),s);foreach(var s in shapes)dc.DrawGeometry(B(Night),P(Night,3.2*k,PenLineJoin.Miter),s);
        for(int i=0;i<shapes.Length;i++)dc.DrawGeometry(B(boards[i].Colour),P(Night,1.1*k,PenLineJoin.Bevel),shapes[i]);
    });
    private static readonly (Point[],string)[] Arrow=[Board(Green,0,0,H,H,H,-H),Board(Cream,H,-H/2,2*H,-H/2,2*H,H/2,H,H/2),Board(Amber,2*H,-H/2,2*H,H/2,3*H,H/2),Board(Green,2*H,-H/2,3*H,H/2,3*H,-H/2)];
    private static void DrawTangram(DrawingContext dc,string role,double t)
    {
        void Two(double turn)=>Boards(dc,32,32,turn,1.25,Board(Cream,-8.5,-8.5,8.5,-8.5,8.5,8.5,-8.5,8.5),Board(Green,8.5,-12,8.5,12,20.5,0),Board(Amber,-8.5,-12,-8.5,12,-20.5,0));
        // Three boards in a frame with room for four: one slides into the gap at a time, twelve moves bring them all home.
        (Point[],string)[] Slide()
        {
            int move=(int)(t*12)%12;double part=t*12%1;part=part*part*(3-2*part);var cells=new[]{0,1,2};int gap=3;Point Cell(int c)=>new(c is 1 or 2?8.75:-8.75,c is 2 or 3?8.75:-8.75);
            for(int i=0;i<move;i++){int from=(gap+3)%4,who=Array.IndexOf(cells,from);cells[who]=gap;gap=from;}
            int next=Array.IndexOf(cells,(gap+3)%4);
            return cells.Select((c,i)=>{var p=Cell(c);if(i==next)p+=(Cell(gap)-p)*part;return Board(i==0?Green:i==1?Cream:Amber,p.X-7,p.Y-7,p.X+7,p.Y-7,p.X+7,p.Y+7,p.X-7,p.Y+7);}).ToArray();
        }
        switch(role)
        {
            case "Normal":Boards(dc,9,8,45,.96,Arrow);break;
            case "Link":Boards(dc,9,8,45,.92,Board(Green,0,0,H,H,H,-H),Board(Cream,H,-H/2,2*H,-H/2,2*H,H/2,H,H/2),Board(Amber,H,H/2,2*H,H/2,H,1.5*H),Board(Amber,H,-H/2,2*H,-H/2,H,-1.5*H));break;
            case "Help":Boards(dc,9,8,45,.68,Arrow);Boards(dc,0,0,0,.94,Board(Green,42,8,61,8,61,26,54,33,54,38,46,38,46,30,53,23,53,16,42,16),Board(Amber,50,43,55.5,48.5,50,54,44.5,48.5));break;
            case "Working":Boards(dc,9,8,45,.68,Arrow);Boards(dc,47,47,0,.75,Slide());break;
            case "Busy":Boards(dc,32,32,0,1.45,Slide());break;
            case "Text":Boards(dc,32,11,0,1.02,Board(Cream,-4.6,5,4.6,5,4.6,36,-4.6,36),Board(Green,-8.5,0,8.5,0,0,8.5),Board(Green,-8.5,41,8.5,41,0,32.5));break;
            case "Precision":foreach(var a in new[]{0,90,180,270})Boards(dc,32,32,a,1.1,Board(a%180==0?Green:Amber,6,0,13,-7,13,7),Board(Cream,13,-3.5,22.5,-3.5,22.5,3.5,13,3.5));break;
            case "Handwriting":Boards(dc,9,55,-45,1,Board(Amber,0,0,7.5,-7.5,7.5,7.5),Board(Cream,7.5,-7.5,39,-7.5,39,7.5,7.5,7.5),Board(Green,39,-7.5,54,-7.5,54,7.5,39,7.5));break;
            case "Unavailable":Boards(dc,32,32,45,1.15,Board(Green,6,-6,22,-6,22,6,6,6),Board(Green,-6,-6,-22,-6,-22,6,-6,6),Board(Amber,-6,6,-6,22,6,22,6,6),Board(Amber,-6,-6,-6,-22,6,-22,6,-6),Board(Cream,-6,-6,6,-6,6,6,-6,6));break;
            case "Horizontal":Two(0);break;
            case "Vertical":Two(90);break;
            case "DiagonalNWSE":Two(45);break;
            case "DiagonalNESW":Two(-45);break;
            case "Move":Boards(dc,32,32,0,1.1,Board(Cream,-8.5,-8.5,8.5,-8.5,8.5,8.5,-8.5,8.5),Board(Green,12,-10,12,10,22,0),Board(Green,-12,-10,-12,10,-22,0),Board(Amber,-10,12,10,12,0,22),Board(Amber,-10,-12,10,-12,0,-22));break;
            case "Alternate":Boards(dc,32,7,90,.96,Arrow);break;
        }
    }

    // ---- swallow, drawn flying upwards from the beak
    private static readonly Geometry Flying=Geometry.Parse("M0,0 C1.5,3.5 5,5 5,11 C15,9 27,16 32,32 C23,23.5 13,22 5,25 C5,30 4.6,34 5,37 L10,54 L0,42 L-10,54 L-5,37 C-4.6,34 -5,30 -5,25 C-13,22 -23,23.5 -32,32 C-27,16 -15,9 -5,11 C-5,5 -1.5,3.5 0,0 Z");
    private static readonly Geometry Folded=Geometry.Parse("M0,0 C1.5,3.5 6,5 7,12 C9,24 8,34 5.5,44 L9,56 L0,47 L-9,56 L-5.5,44 C-8,34 -9,24 -7,12 C-6,5 -1.5,3.5 0,0 Z");
    private static readonly Geometry Rod=Geometry.Parse("M25,5 L32,11 L39,5 L34.2,18 L34.2,46 L39,59 L32,53 L25,59 L29.8,46 L29.8,18 Z");
    private static readonly Geometry Quill=Geometry.Parse("M8,56 C13,43 19,27 34,16 C42,10 50,8 57,7 C57,15 54,24 48,31 L41,32 L44,35 C38,41 30,45 22,46 L14,52 Z");
    private static readonly Geometry Mark=Geometry.Parse("F1 M42,16 C42,7 61,6 61,18 C61,27 52.5,27 52,36 L50,36 C49.5,26 54,25 54,17.5 C54,10.5 47,11 48,16 C48.6,20.5 42,21.5 42,16 Z M51,39.6 L54.4,43.4 L51,47.2 L47.6,43.4 Z");
    private static void DrawSwallow(DrawingContext dc,string role,double t,bool white)
    {
        string body=white?White:"#14171D",rim=white?"#14171D":White;
        void Cut(Geometry g,double scale=1){dc.DrawGeometry(B(rim),P(rim,3/scale),g);dc.DrawGeometry(B(body),null,g);}
        void Bird(Geometry g,double x,double y,double turn,double scale)=>At(dc,x,y,turn,scale,()=>Cut(g,scale));
        void Apart(params double[] ways){foreach(var a in ways){var beak=Polar(a,28.5);Bird(Flying,beak.X,beak.Y,a,ways.Length>2?.43:.5);}}
        void Bar()=>Cut(Rod);
        // The middle of the body follows the circle, so the beak lies ahead of it.
        void Circle(double a,double middle,double r,double scale){var on=Polar(a,r,middle,middle);var beak=Polar(a+90,24*scale,on.X,on.Y);Bird(Flying,beak.X,beak.Y,a+90,scale);}
        switch(role)
        {
            case "Normal":Bird(Flying,8,8,-45,1);break;
            case "Link":Bird(Folded,8,8,-45,1);break;
            case "Help":Bird(Flying,8,8,-45,.72);Cut(Mark);break;
            case "Working":Bird(Flying,8,8,-45,.68);Circle(t*360,48,6,.27);break;
            case "Busy":Circle(t*360,32,16,.46);Circle(t*360+180,32,16,.46);break;
            case "Text":Bar();break;
            case "Precision":
                foreach(var a in new[]{0,90,180,270})Spin(dc,a,()=>Cut(Geometry.Parse("M30.6,24 L30.2,14 L27,4 L32,9 L37,4 L33.8,14 L33.4,24 Z")));dc.DrawEllipse(B(body),P(rim,1.4),new(32,32),2.2,2.2);break;
            case "Handwriting":Cut(Quill);break;
            case "Unavailable":Spin(dc,45,Bar);Spin(dc,-45,Bar);break;
            case "Horizontal":Apart(90,270);break;
            case "Vertical":Apart(0,180);break;
            case "DiagonalNWSE":Apart(315,135);break;
            case "DiagonalNESW":Apart(45,225);break;
            case "Move":Apart(0,90,180,270);break;
            case "Alternate":Bird(Flying,32,5,0,.96);break;
        }
    }

    public static BitmapSource Render(Family family,Tint tint,string role,int size,int frame=0,int frames=1)
    {
        var visual=new DrawingVisual();if(family.Id=="bit")RenderOptions.SetEdgeMode(visual,EdgeMode.Aliased);
        using(var dc=visual.RenderOpen())for(int i=0;i<frames;i++)
        {
            int at=frame+i;double t=at/(double)family.Frames;dc.PushTransform(new TranslateTransform(0,i*size));dc.PushClip(new RectangleGeometry(new Rect(0,0,size,size)));dc.PushTransform(new ScaleTransform(size/64d,size/64d));
            switch(family.Id){case "wire":DrawWire(dc,role,t);break;case "pin":DrawPin(dc,role,t);break;case "bit":DrawBit(dc,role,at);break;case "tangram":DrawTangram(dc,role,t);break;case "swallow":DrawSwallow(dc,role,t,tint.Id=="white");break;default:DrawCurio(dc,family.Id,role,t);break;}
            dc.Pop();dc.Pop();dc.Pop();
        }
        var image=new RenderTargetBitmap(size,size*frames,96,96,PixelFormats.Pbgra32);image.Render(visual);image.Freeze();return image;
    }
    private static void Save(string path,BitmapSource image){Directory.CreateDirectory(Path.GetDirectoryName(path)!);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(image));using var stream=File.Create(path);png.Save(stream);}
    private static void Text(string path,object value)=>File.WriteAllText(path,JsonSerializer.Serialize(value,new JsonSerializerOptions{WriteIndented=true,Encoder=JavaScriptEncoder.UnsafeRelaxedJsonEscaping}).ReplaceLineEndings("\n"));
    // The window stretches whatever touches the border of the picture, so pixels that fill the grid are set in a little.
    private const double Margin=4,Shrink=.86;
    private static BitmapSource Inset(BitmapSource image)
    {
        double unit=image.PixelWidth/64d;var visual=new DrawingVisual();using(var dc=visual.RenderOpen())dc.DrawImage(image,new Rect(Margin*unit,Margin*unit,image.PixelWidth*Shrink,image.PixelHeight*Shrink));
        var result=new RenderTargetBitmap(image.PixelWidth,image.PixelHeight,96,96,PixelFormats.Pbgra32);result.Render(visual);result.Freeze();return result;
    }
    public static IEnumerable<string> Generate(string themes,string skins,Family family)
    {
        foreach(var tint in family.Tints)
        {
            string id=family.Id+"-"+tint.Id,output=Path.Combine(themes,id),pictures=Path.Combine(skins,family.Id,tint.Id);Directory.CreateDirectory(output);var files=new Dictionary<string,string>();
            foreach(var role in CursorRoles.All)
            {
                var rates=Rates(family,role.Name);var hot=HotSpot(family.Id,role.Name);var file=role.Name+(rates.Length>0?".ani":".cur");files[role.Name]=file;
                byte[] Cur(int frame)=>CursorArtwork.PackCur(s=>Render(family,tint,role.Name,s,frame),hot.X/64,hot.Y/64);
                File.WriteAllBytes(Path.Combine(output,file),rates.Length>0?CursorArtwork.PackAni(Enumerable.Range(0,rates.Length).Select(Cur).ToArray(),rates):Cur(0));
                Save(Path.Combine(output,"preview",role.Name+".png"),Render(family,tint,role.Name,96,rates.Length/3));Save(Path.Combine(pictures,"States",role.Name+".png"),Render(family,tint,role.Name,256,0,Math.Max(1,rates.Length)));
            }
            Save(Path.Combine(pictures,"Object.png"),family.Id is "bit" or "neuron"?Inset(Render(family,tint,"Normal",512)):Render(family,tint,"Normal",512));var manifest=Path.Combine(output,"theme.json");
            Storage.Write(manifest,new CursorTheme
            {
                Id=id,Name=family.Name+" · "+tint.Name,Author="CURSORIUM",Description=family.Description,Preview="preview/Normal.png",Roles=files,Collection="original",IsAnimated=true,
                Motion=new(){TrailEffect=family.TrailEffect,Length=110,Duration=240,Opacity=.55,Color=tint.Trail,ClickEffect=family.ClickEffect,AccentColor=tint.Accent,HaloDuration=460,ClickRadius=family.ClickRadius,ClickOpacity=.85}
            });
            File.WriteAllText(manifest,File.ReadAllText(manifest).ReplaceLineEndings("\n"));yield return manifest;
        }
        var at=HotSpot(family.Id,"Normal");if(family.Id is "bit" or "neuron")at=new(Margin+at.X*Shrink,Margin+at.Y*Shrink);
        Text(Path.Combine(skins,family.Id,"skin.json"),new{family.Id,family.Name,family.Note,family.Click,family.Order,Shape="sheet",Hotspot=new[]{at.X,at.Y},Rates=new{Busy=family.Rate,Working=family.Rate},Colours=family.Tints.Select(c=>new{c.Id,c.Name,Theme=family.Id+"-"+c.Id,c.Light,c.Dark})});
    }
}
