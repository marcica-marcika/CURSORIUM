using System.Windows;
using System.Windows.Media;

namespace Frost.Core;

// Ten more flat families in the same format as the other niche ones: seven things and three ways of cutting a shape.
// Working and Help are built the same way for all of them: the pointer made smaller, with the waiting picture or a question mark beside it.
public static partial class NicheArtwork
{
    private static readonly Family[] Curios=
    [
        new("scissors","剪刀","等待时咔嚓咔嚓","一把剪刀，刀尖就是点击位置，等待时一张一合。","裁角",120,"minimal","corners",34,3,30,[new("coral","珊瑚","#E8683A","#25272B","#E8683A","#25272B")]),
        new("fan","折扇","收起、半开、全开","一把折扇，靠开合的角度区分状态。","扇形",130,"ribbon","arc",34,3,36,[new("plum","绛紫","#E9D9BC","#7A2E48","#A8607A","#7A2E48")]),
        new("nib","笔尖","写到哪，点到哪","一枚钢笔尖，其他状态是它写下的笔画。","墨圈",140,"needle","press",32,3,36,[new("gold","金尖蓝墨","#DDB765","#2447A8","#2447A8","#DDB765")]),
        new("fishbone","鱼骨","等一会儿，鱼就吃完了","一副鱼骨。能点的地方，鱼还是整条的。","涟漪",150,"minimal","press",34,3,36,[new("bone","骨白","#F4EEDF","#5E7F9E","#8FA5B8","#5E7F9E")]),
        new("breton","海魂","海魂衫的横条","所有形状都用同一组横条裁出来。","方角",160,"ribbon","corners",34,3,24,[new("navy","海军蓝","#FFFFFF","#16305C","#4C6797","#16305C")]),
        new("rings","年轮","一圈一圈往里收","木头的横切面，等待时年轮一圈圈长出来。","年轮",170,"wake","press",36,3,36,[new("oak","橡木","#F0D9AE","#7A4A26","#B98A58","#7A4A26")]),
        new("finder","取景","相机取景框的四个角","取景框的四个角和一个红点，等待时在对焦。","对焦",180,"minimal","corners",34,3,30,[new("white","白","#FFFFFF","#E0301E","#B4B4B6","#E0301E")]),
        new("metro","换乘","三条线交汇的那一站","地铁线路图，换乘站就是点击位置。","到站",190,"needle","press",32,3,36,[new("lines","三线","#C2257B","#1F9D55","#2B6CC4","#C2257B")]),
        new("key","钥匙","齿尖就是点击处","一把老钥匙，等待时在锁里转。","锁孔",200,"needle","arc",32,3,36,[new("patina","铜绿","#8CC7B4","#2E7767","#4C9A86","#2E7767")]),
        new("slab","厚切","切得厚一点","一块切厚的箭头，能点时就压下去。","直角",210,"shadow","corners",34,3,36,[new("butter","黄油","#F6CB45","#B67E1C","#D9A52C","#B67E1C")])
    ];

    private static Geometry Line(string path,double width,bool round=true)
    {
        var cap=round?PenLineCap.Round:PenLineCap.Flat;var g=Geometry.Parse(path).GetWidenedPathGeometry(new Pen(Brushes.Black,width){StartLineCap=cap,EndLineCap=cap,LineJoin=round?PenLineJoin.Round:PenLineJoin.Miter},.01,ToleranceType.Absolute).GetOutlinedPathGeometry();g.Freeze();return g;
    }
    private static Geometry Shape(string path){var g=Geometry.Parse(path);g.Freeze();return g;}
    private static Geometry Box(double x,double y,double width,double height,double round=0)=>new RectangleGeometry(new Rect(x,y,width,height),round,round);
    private static Geometry Disc(double x,double y,double r)=>new EllipseGeometry(new Point(x,y),r,r);
    private static Geometry Ring(double x,double y,double r,double width)=>Without(Disc(x,y,r+width/2),Disc(x,y,r-width/2));
    private static Geometry Without(Geometry a,Geometry b)=>Geometry.Combine(a,b,GeometryCombineMode.Exclude,null,.01,ToleranceType.Absolute);
    private static Geometry Join(params Geometry[] parts)=>parts.Aggregate((a,b)=>Geometry.Combine(a,b,GeometryCombineMode.Union,null,.01,ToleranceType.Absolute));
    private static Geometry Moved(Geometry g,double x,double y,double turn=0,double scale=1)
    {
        var t=new TransformGroup();t.Children.Add(new ScaleTransform(scale,scale));t.Children.Add(new RotateTransform(turn));t.Children.Add(new TranslateTransform(x,y));return Geometry.Combine(g,Geometry.Empty,GeometryCombineMode.Union,t,.01,ToleranceType.Absolute);
    }
    private static Geometry Turned(Geometry g,double turn)=>turn==0?g:Geometry.Combine(g,Geometry.Empty,GeometryCombineMode.Union,new RotateTransform(turn,32,32),.01,ToleranceType.Absolute);
    private static Geometry Around(Geometry g)=>Join(g,Turned(g,90),Turned(g,180),Turned(g,270));
    private static void Flat(DrawingContext dc,string rim,double edge,params (Geometry Shape,string Colour)[] parts)
    {
        foreach(var p in parts)dc.DrawGeometry(B(rim),P(rim,edge*2),p.Shape);foreach(var p in parts)dc.DrawGeometry(B(p.Colour),null,p.Shape);
    }
    private const string Hook="M43,17 C43,7 58,7 58,17 C58,25 50.5,25 50.5,33";
    private static readonly Geometry Ask=Join(Line(Hook,5.4),Disc(50.5,43,3.6));
    // Directions an arrow-like role points in; null for every other role.
    private static double[]? Towards(string role)=>role switch{"Move"=>[0,90,180,270],"Horizontal"=>[90,270],"Vertical"=>[0,180],"DiagonalNWSE"=>[-45,135],"DiagonalNESW"=>[45,225],_=>null};

    private static void DrawCurio(DrawingContext dc,string family,string role,double t)
    {
        Action<DrawingContext,string,double> draw=family switch{"scissors"=>Scissors,"fan"=>Fan,"nib"=>Nib,"fishbone"=>Fishbone,"breton"=>Breton,"rings"=>Rings,"finder"=>Finder,"metro"=>Metro,"key"=>Key,"slab"=>Slab,"code"=>Code,"term"=>Term,"neuron"=>Neuron,"chat"=>Chat,"chip"=>Chip,"bug"=>Bug,"plane"=>Plane,"arrow"=>Archery,"compass"=>Compass,"divider"=>Divider,"boomerang"=>Boomerang,"leaf"=>Foliage,"flag"=>Flag,"drop"=>Drop,"stamp"=>Stamp,"meccano"=>Meccano,"rocket"=>Rocket,"match"=>Match,"bauhaus"=>Bauhaus,"papercut"=>Papercut,"stitch"=>Stitch,"blueprint"=>Blueprint,"sketch"=>Sketch,"stained"=>Stained,"knit"=>Knit,"tape"=>Tape,"bamboo"=>Bamboo,"polka"=>Polka,"bolt"=>Bolt,"snowflake"=>Snowflake,"feather"=>Feather,"neko"=>Neko,"wand"=>Wand,"cupid"=>Cupid,"slime"=>Slime,"onigiri"=>Onigiri,"manga"=>Manga,"kira"=>Kira,"ghost"=>Ghost,"sakura"=>Sakura,"devil"=>Devil,"angel"=>Angel,"paw"=>Paw,_=>throw new ArgumentException("Unknown family: "+family)};
        if((role is "Working" or "Help")&&family!="chat")
        {
            var hot=HotSpot(family,"Normal");const double small=.7,beside=.5;At(dc,hot.X*(1-small),hot.Y*(1-small),0,small,()=>draw(dc,"Normal",0));
            if(role=="Help")draw(dc,"Help",0);else At(dc,47-32*beside,47-32*beside,0,beside,()=>draw(dc,"Busy",t));
        }
        else draw(dc,role,t);
    }

    // ---- scissors: the pivot is the origin, the blades point up
    private static readonly Geometry HalfBlade=Shape("M0.4,-29 C3.6,-20 3.8,-8 2.6,2 L-2.4,4 C-3,-8 -1.2,-20 0.4,-29 Z");
    private static readonly Geometry HalfGrip=Join(Line("M0,1 L-5,11",4.6),Ring(-7.4,18,5.6,4));
    private static void Scissors(DrawingContext dc,string role,double t)
    {
        const string steel="#DDE0E4",grip="#E8683A",rim="#25272B";
        void Pair(double x,double y,double turn,double scale,double open)=>At(dc,x,y,turn,scale,()=>
        {
            // Each half is one piece: the blade on one side of the pivot, its ring on the other.
            foreach(var side in new[]{1,-1}){dc.PushTransform(new ScaleTransform(side,1));dc.PushTransform(new RotateTransform(open));Flat(dc,rim,1.3/scale,(HalfGrip,grip),(HalfBlade,steel));dc.Pop();dc.Pop();}
            dc.DrawEllipse(B(rim),null,new(0,0),1.7,1.7);
        });
        Geometry Dashes(params double[] at)=>Join(at.Select(y=>Box(30.2,y,3.6,6,.6)).ToArray());
        switch(role)
        {
            case "Normal":Pair(28.5,27.5,-45,1,3);break;
            case "Link":Pair(24.4,23.4,-57,.8,12);break;
            case "Help":Flat(dc,rim,1.3,(Ask,grip));break;
            case "Busy":Pair(32,36,0,1.05,3+21*Math.Pow(Math.Sin(t*2*Math.PI),2));break;
            case "Text":Flat(dc,"#FFFFFF",1.3,(Dashes(8,18,28,38,48),rim));break;
            case "Precision":Flat(dc,"#FFFFFF",1.3,(Around(Dashes(5,15)),rim));break;
            case "Unavailable":Pair(32,30,0,1.05,42);break;
            case "Handwriting":
                At(dc,8,56,45,1,()=>Flat(dc,rim,1.3,(Shape("M0,0 L5,-9 L5,-22 L-4,-22 Z"),steel),(Shape("M-5,-22 L6,-22 L6,-54 Q6,-57 3,-57 L-2,-57 Q-5,-57 -5,-54 Z"),grip)));break;
            case "Alternate":Pair(32,34.5,0,1,3);break;
            default:foreach(var a in Towards(role)!)Flat(dc,rim,1.3,(Turned(Join(Shape("M32,4 L40.5,15.5 L23.5,15.5 Z"),Box(30,18.5,4,7)),a),grip));break;
        }
    }

    // ---- fan: a fan of so many degrees, opening away from its pivot
    private static void Fan(DrawingContext dc,string role,double t)
    {
        const string paper="#7A2E48",fold="#5B1F35",stick="#EBDCC0",white="#FFFFFF";
        void Open(double x,double y,double way,double spread,double r)
        {
            double inner=r*.45,from=way-spread/2;int n=Math.Max(2,(int)Math.Round(spread/13));Point On(double a,double d)=>Polar(a,d,x,y);
            // The rim of the paper is zigzag, as folded paper is.
            var rimPoints=Enumerable.Range(0,n*2+1).Select(i=>On(from+spread*i/(n*2),i%2==0?r:r*.965)).ToArray();
            dc.DrawGeometry(B(white),P(white,4.2),Poly([new(x,y),..rimPoints]));
            for(int i=0;i<=n;i++)dc.DrawLine(P(fold,2.6),new(x,y),On(from+spread*i/n,inner+1));for(int i=0;i<=n;i++)dc.DrawLine(P(stick,1.5),new(x,y),On(from+spread*i/n,inner+1));
            for(int i=0;i<n*2;i++)dc.DrawGeometry(B(i%2==0?paper:fold),null,Poly(On(from+spread*i/(n*2),inner),rimPoints[i],rimPoints[i+1],On(from+spread*(i+1)/(n*2),inner)));
            dc.DrawEllipse(B(fold),null,new(x,y),1.5,1.5);
        }
        void Shut(double x,double y,double turn,double length)=>At(dc,x,y,turn,1,()=>Flat(dc,white,1.4,(Poly(new(-1.4,0),new(1.4,0),new(2.6,-length*.45),new(-2.6,-length*.45)),fold),(Poly(new(-2.6,-length*.45),new(2.6,-length*.45),new(3.4,-length),new(-3.4,-length)),paper)));
        switch(role)
        {
            case "Normal":Open(8,7,137,34,50);break;
            case "Link":Open(8,7,135,82,46);break;
            case "Help":Flat(dc,white,1.4,(Ask,paper));break;
            case "Busy":Open(32,47,0,20+150*(.5-.5*Math.Cos(t*2*Math.PI)),29);break;
            case "Text":Shut(32,58,0,52);break;
            case "Precision":foreach(var a in new[]{0,90,180,270}){var p=Polar(a,6);Open(p.X,p.Y,a,24,22);}break;
            case "Unavailable":Shut(14,55,38,58);Shut(50,55,-38,58);break;
            case "Handwriting":Shut(8,56,45,62);break;
            case "Alternate":Open(32,6,180,36,51);break;
            default:var ways=Towards(role)!;foreach(var a in ways){var p=Polar(a,28);Open(p.X,p.Y,a+180,ways.Length>2?58:66,ways.Length>2?19:24);}break;
        }
    }

    // ---- nib, pointing up from its tip
    private static readonly Geometry NibBody=Shape("M0,0 C2.6,9 12,17 12,29 C12,35 9,39 7.5,44 L-7.5,44 C-9,39 -12,35 -12,29 C-12,17 -2.6,9 0,0 Z"),NibShade=Shape("M0,0 C2.6,9 12,17 12,29 C12,35 9,39 7.5,44 L0,44 Z"),NibHold=Shape("M-8,44 L8,44 L7,55 L-7,55 Z");
    private static void Nib(DrawingContext dc,string role,double t)
    {
        const string gold="#DDB765",shade="#B88C3C",ink="#2447A8",dark="#1C1D22",white="#FFFFFF";
        void Tip(double x,double y,double turn,double scale,bool hold=true)=>At(dc,x,y,turn,scale,()=>
        {
            if(hold)Flat(dc,white,1.5/scale,(NibBody,gold),(NibHold,dark));else Flat(dc,white,1.5/scale,(NibBody,gold));
            dc.DrawGeometry(B(shade),null,NibShade);dc.DrawLine(P(dark,1.5),new(0,4),new(0,24));dc.DrawEllipse(B(dark),null,new(0,25),2.8,2.8);
        });
        void Ink(params Geometry[] strokes)=>Flat(dc,white,1.4,strokes.Select(s=>(s,ink)).ToArray());
        switch(role)
        {
            case "Normal":Tip(8,7,-45,.98);break;
            case "Link":Ink(Disc(11,10,8.5));Tip(8,7,-45,.98);break;
            case "Help":Ink(Ask);break;
            case "Busy":
                // Writes a circle, lifts, and starts again.
                double part=Math.Min(1,t/.75),sweep=Math.Max(6,352*part*part*(3-2*part)),lift=t<.75?0:(t-.75)/.25;
                Ink(Line("M"+string.Join(" L",Enumerable.Range(0,61).Select(i=>{var p=Polar(sweep*i/60,17,26,35);return FormattableString.Invariant($"{p.X:F2},{p.Y:F2}");})),5.5));
                var at=Polar(sweep,17,26,35);double up=4*Math.Sin(lift*Math.PI);Tip(at.X+up,at.Y-up,225,.4,false);break;
            case "Text":Ink(Shape("M25,8 L39,6.5 L38.5,9.5 L34.4,11 L34.4,52 L39,54 L39,57 L25,57 L25,54 L29.4,52 L29.4,12 L25,11 Z"));break;
            case "Precision":Ink(Around(Line("M32,6 L32,23",4)),Disc(32,32,2.4));break;
            case "Unavailable":Ink(Shape("M12,10 C24,24 38,40 55,50 L50,56 C34,46 20,30 9,14 Z"),Shape("M51,8 L56,13 C46,30 30,46 11,57 L9,54 C26,42 40,26 51,8 Z"));break;
            case "Handwriting":Flat(dc,white,1.4,(Moved(Shape("M-5.4,-40 L5.4,-40 L4.4,-63 Q0,-67 -4.4,-63 Z"),8,56,45),dark));Tip(8,56,225,.82);break;
            case "Alternate":Tip(32,5,0,.96);break;
            default:var ways=Towards(role)!;if(ways.Length==2)Ink(Turned(Line("M32,20 L32,44",5),ways[0]));foreach(var a in ways){var p=Polar(a,28.5);Tip(p.X,p.Y,a,.5,false);}break;
        }
    }

    // ---- fish, swimming upwards
    private static readonly Geometry FishHead=Shape("M0,0 C7,4 11,10 9.6,17.5 L-9.6,17.5 C-11,10 -7,4 0,0 Z"),FishTail=Shape("M0,42 L9,54 L0,50.5 L-9,54 Z"),FishFlesh=Shape("M0,0 C9,5 13,15 11.5,24 C10,34 4.5,40 2.6,44 L9,54 L0,50.5 L-9,54 L-2.6,44 C-4.5,40 -10,34 -11.5,24 C-13,15 -9,5 0,0 Z");
    private static readonly Geometry FishSpine=Join(Line("M0,16 L0,46",3.6),Line("M-9,27.5 L0,23 L9,27.5",3.2),Line("M-7.6,35 L0,30.5 L7.6,35",3.2),Line("M-5.4,42 L0,38 L5.4,42",3));
    private static void Fishbone(DrawingContext dc,string role,double t)
    {
        const string bone="#F4EEDF",flesh="#5E7F9E",rim="#23262B";
        void Bones(double x,double y,double turn,double scale)=>At(dc,x,y,turn,scale,()=>{Flat(dc,rim,1.5/scale,(FishSpine,bone),(FishHead,bone),(FishTail,bone));dc.DrawEllipse(B(rim),null,new(4,10.5),2,2);});
        void Whole(double x,double y,double turn,double scale)=>At(dc,x,y,turn,scale,()=>
        {
            Flat(dc,rim,1.5/scale,(FishFlesh,flesh));dc.DrawEllipse(B(bone),null,new(4.4,11),2.2,2.2);dc.DrawEllipse(B(rim),null,new(4.4,11),1.1,1.1);dc.DrawGeometry(null,P(bone,1.6),Geometry.Parse("M-9.6,17 C-4,20 4,20 9.6,17"));
        });
        void Bar(double turn)=>Flat(dc,rim,1.4,(Turned(Join(Line("M32,12 L32,52",4),Disc(29,10,3.6),Disc(35,10,3.6),Disc(29,54,3.6),Disc(35,54,3.6)),turn),bone));
        switch(role)
        {
            case "Normal":Bones(8,7,-45,1);break;
            case "Link":Whole(8,7,-45,1);break;
            case "Help":Flat(dc,rim,1.4,(Ask,bone));break;
            case "Busy":
                // Eaten from the tail up, then a new one is served.
                double left=t>.94?64:.1+63.9*(1-Math.Clamp((t-.12)/.6,0,1));if(left<64){dc.PushClip(new RectangleGeometry(new Rect(0,left,64,64-left)));Bones(32,4.5,0,1);dc.Pop();}dc.PushClip(new RectangleGeometry(new Rect(0,0,64,left)));Whole(32,4.5,0,1);dc.Pop();break;
            case "Text":Bar(0);break;
            case "Precision":Flat(dc,rim,1.4,(Around(Join(Line("M32,9 L32,23",3.6),Line("M27,7 L32,11 L37,7",3.2))),bone),(Disc(32,32,2.2),bone));break;
            case "Unavailable":Bar(45);Bar(-45);break;
            case "Handwriting":At(dc,8,56,45,1,()=>Flat(dc,rim,1.4,(Join(Shape("M0,0 L3.4,-14 L2.6,-52 L-2.6,-52 L-3.4,-14 Z"),Disc(-3.2,-54,4.2),Disc(3.2,-54,4.2)),bone)));break;
            case "Alternate":Bones(32,5,0,.98);break;
            default:
                var ways=Towards(role)!;var spine=Join(ways.Select(a=>Turned(Line("M32,18 L32,32",4),a)).ToArray());if(ways.Length==2)spine=Join(spine,Turned(Line("M23,32 L41,32",3.2),ways[0]));Flat(dc,rim,1.4,(spine,bone));
                foreach(var a in ways){var p=Polar(a,28.5);At(dc,p.X,p.Y,a,ways.Length>2?.72:.82,()=>{Flat(dc,rim,1.9,(FishHead,bone));dc.DrawEllipse(B(rim),null,new(4,10.5),2.2,2.2);});}
                break;
        }
    }

    // ---- plain shapes for the families that are a way of cutting
    private static Geometry Plain(string role)
    {
        if(Towards(role) is {} ways){double reach=role=="Move"?10:12.5,foot=4+reach*1.15;var one=Join(Poly(new(32,3.5),new(32+reach,foot),new(32-reach,foot)),Box(28,14,8,18.5));return Join(ways.Select(a=>Turned(one,a)).ToArray());}
        return role switch
        {
            "Help"=>Ask,
            "Text"=>Shape("M22,7 L42,7 L42,13 L35.5,13 L35.5,51 L42,51 L42,57 L22,57 L22,51 L28.5,51 L28.5,13 L22,13 Z"),
            "Precision"=>Around(Box(28.6,5,6.8,17.5)),
            "Unavailable"=>Join(Ring(32,32,22.5,8),Turned(Box(28,10,8,44),-45)),
            "Handwriting"=>Moved(Shape("M0,0 L7,-14 L7,-57 L-7,-57 L-7,-14 Z"),8,56,45),
            "Alternate"=>Shape("M32,5 L51,30 L39,30 L39,57 L25,57 L25,30 L13,30 Z"),
            _=>throw new ArgumentException("Unknown cursor role: "+role)
        };
    }

    // ---- breton: navy bands on white, always on the same lines, so every state is cut from one cloth
    private static readonly Geometry Sail=Shape("M8,7 L8,57 L21,45.5 L46,45.5 Z");
    private static void Breton(DrawingContext dc,string role,double t)
    {
        const string navy="#16305C",white="#FFFFFF";
        void Cloth(Geometry shape,bool upright=false,double slide=0)
        {
            dc.DrawGeometry(B(white),P(white,6),shape);dc.DrawGeometry(B(navy),P(navy,3.4),shape);dc.DrawGeometry(B(white),null,shape);
            dc.PushClip(shape);for(int i=-2;i<10;i++){double at=i*8+slide*8+1;dc.DrawRectangle(B(navy),null,upright?new Rect(at,0,4.6,64):new Rect(0,at,64,4.6));}dc.Pop();
        }
        switch(role)
        {
            case "Normal":Cloth(Sail);break;
            case "Link":Cloth(Sail,true);break;
            case "Busy":Cloth(Disc(32,32,24),false,t*3);break;
            default:Cloth(Plain(role),role=="Horizontal");break;
        }
    }

    // ---- rings: the shape drawn again and again towards its heart
    private static readonly Geometry Log=Shape("M8,7 C22,10 47,19 50,33 C52,44 43,55 31,53 C17,50 10,25 8,7 Z"),Leaf=Shape("M0,0 C9,7 15,18 15,28 C15,38 8,44 0,44 C-8,44 -15,38 -15,28 C-15,18 -9,7 0,0 Z");
    private static void Rings(DrawingContext dc,string role,double t)
    {
        const string wood="#F0D9AE",ring="#7A4A26";
        void Wood(Geometry shape){dc.DrawGeometry(B(ring),P(ring,4.4),shape);dc.DrawGeometry(B(wood),null,shape);}
        void Grain(Geometry shape,double x,double y,params double[] sizes)
        {
            Wood(shape);foreach(var s in sizes)dc.DrawGeometry(null,P(ring,2.1),Moved(shape,x*(1-s),y*(1-s),0,s));dc.DrawEllipse(B(ring),null,new(x,y),1.9,1.9);
        }
        // Long shapes are planks: the grain runs along them.
        void Plank(Geometry shape,params Geometry[] grain){Wood(shape);foreach(var g in grain)dc.DrawGeometry(null,P(ring,1.9),g);}
        switch(role)
        {
            case "Normal":Grain(Log,33,36,.74,.48,.24);break;
            case "Link":Grain(Log,33,36,.8);dc.DrawEllipse(B(ring),null,new(33,36),9,9);break;
            case "Help":Plank(Ask);break;
            case "Busy":
                Wood(Disc(32,32,23.4));for(int i=0;i<4;i++){double s=(i+t*2)%4/4*23.4;if(s>.5)dc.DrawEllipse(null,P(ring,2.3),new(32,32),s,s);}dc.DrawEllipse(B(ring),null,new(32,32),1.9,1.9);break;
            case "Text":Plank(Box(28,7,8,50,2),Geometry.Parse("M32,11 L32,53"));break;
            case "Precision":Plank(Around(Box(28.8,5,6.4,18,1.5)));dc.DrawEllipse(B(ring),null,new(32,32),2.4,2.4);break;
            case "Unavailable":Plank(Ring(32,32,22.5,9),Disc(32,32,22.5));Plank(Turned(Box(28.4,11,7.2,42),-45));break;
            case "Handwriting":Plank(Moved(Shape("M0,0 L7,-14 L7,-54 Q0,-60 -7,-54 L-7,-14 Z"),9,55,45),Moved(Line("M-2.4,-16 L-2.4,-52",.1),9,55,45),Moved(Line("M2.6,-16 L2.6,-52",.1),9,55,45));break;
            case "Alternate":Grain(Moved(Leaf,32,6,0,1.1),32,37,.7,.4);break;
            default:
                var ways=Towards(role)!;foreach(var a in ways){double s=ways.Length>2?.42:.56;var p=Polar(a,28.5);Wood(Moved(Leaf,p.X,p.Y,a,s));var inner=Polar(a,28.5-11*s);dc.DrawLine(P(ring,2.3),inner,Polar(a,28.5-34*s));}break;
        }
    }

    // ---- finder: the corners of a camera frame
    private static void Finder(DrawingContext dc,string role,double t)
    {
        const string white="#FFFFFF",red="#E0301E",rim="#17181B";
        void Frame(params Geometry[] parts)=>Flat(dc,rim,1.5,parts.Select(p=>(p,white)).ToArray());
        void Dot(double x,double y,double r)=>Flat(dc,rim,1.5,(Disc(x,y,r),red));
        Geometry Corners(double half,double arm)=>Around(Line(FormattableString.Invariant($"M{32-half},{32-half+arm} L{32-half},{32-half} L{32-half+arm},{32-half}"),4.6,false));
        Geometry Chevron(double a,double reach,double arm)=>Turned(Line(FormattableString.Invariant($"M{32-arm},{32-reach+arm} L32,{32-reach} L{32+arm},{32-reach+arm}"),4.6,false),a);
        switch(role)
        {
            case "Normal":Frame(Line("M10,40 L10,9 L41,9",4.8,false));Dot(23.5,22.5,5);break;
            case "Link":Frame(Line("M10,24 L10,9 L25,9",4.8,false),Line("M34,9 L49,9 L49,24",4.8,false),Line("M49,33 L49,48 L34,48",4.8,false),Line("M25,48 L10,48 L10,33",4.8,false));Dot(29.5,28.5,8.5);break;
            case "Help":Frame(Ask);break;
            case "Busy":Frame(Corners(25-9*(.5-.5*Math.Cos(t*4*Math.PI)),10));Dot(32,32,t<.5?6:3.4);break;
            case "Text":Frame(Line("M24,8.5 L40,8.5 M32,8.5 L32,55.5 M24,55.5 L40,55.5",4.4,false));break;
            case "Precision":Frame(Corners(23,11),Around(Line("M32,22 L32,28",2.6,false)));dc.DrawEllipse(B(red),P(rim,1),new(32,32),1.8,1.8);break;
            case "Unavailable":Frame(Corners(23,13));Flat(dc,rim,1.5,(Join(Line("M22,22 L42,42",5.4,false),Line("M42,22 L22,42",5.4,false)),red));break;
            case "Handwriting":Frame(Line("M10,36 L10,54 L28,54",4.8,false),Line("M18,46 L46,18",4.8,false));Dot(51,13,5);break;
            case "Alternate":Frame(Chevron(0,24,16),Line("M32,20 L32,42",4.6,false));Dot(32,52,5);break;
            default:var ways=Towards(role)!;Frame(ways.Select(a=>Chevron(a,25,ways.Length>2?9:12)).ToArray());Dot(32,32,5);break;
        }
    }

    // ---- metro: lines, bends of 45 degrees, an interchange where the click lands
    private static void Metro(DrawingContext dc,string role,double t)
    {
        const string pink="#C2257B",green="#1F9D55",blue="#2B6CC4",white="#FFFFFF",black="#1B1C1F";
        void Track(string colour,string path,double turn=0)=>Flat(dc,white,1.3,(Turned(Line(path,5.8),turn),colour));
        void Station(double x,double y,double r=5.4){dc.DrawEllipse(B(white),null,new(x,y),r+2.6,r+2.6);dc.DrawEllipse(B(white),P(black,2.8),new(x,y),r,r);}
        void Stop(double x,double y)=>dc.DrawEllipse(B(white),null,new(x,y),1.6,1.6);
        void Hub(){Track(blue,"M10,10 L10,47");Track(green,"M10,10 L47,10");Track(pink,"M10,10 L41,41");}
        switch(role)
        {
            case "Normal":Hub();Station(10,10);break;
            case "Link":Hub();Stop(10,33);Stop(10,46);Stop(33,10);Stop(46,10);Stop(29,29);Stop(40,40);Station(10,10,7);break;
            case "Help":Flat(dc,white,1.3,(Line(Hook,5.4),pink));Station(50.5,43,2.8);break;
            case "Busy":
                Flat(dc,white,1.4,(Ring(32,32,21,6.4),green));foreach(var a in new[]{0,90,180,270}){var p=Polar(a,21);Stop(p.X,p.Y);}
                var train=Polar(t*360,21);At(dc,train.X,train.Y,t*360,1,()=>{Flat(dc,white,1.4,(Box(-9,-5,18,10,3.6),black));dc.DrawRectangle(B(white),null,new Rect(-5.5,-2,4,4));dc.DrawRectangle(B(white),null,new Rect(1.5,-2,4,4));});break;
            case "Text":Track(blue,"M25,9 L39,9 M32,9 L32,55 M25,55 L39,55");break;
            case "Precision":Track(blue,"M32,7 L32,21 M32,43 L32,57");Track(green,"M7,32 L21,32 M43,32 L57,32");dc.DrawEllipse(B(white),P(black,1.8),new(32,32),2.6,2.6);break;
            case "Unavailable":Flat(dc,white,1.4,(Join(Ring(32,32,21,6.4),Line("M17,17 L47,47",6.4)),pink));break;
            case "Handwriting":Track(pink,"M10,54 L38,26 L38,20 L50,8");Stop(50,8);Stop(30,34);Station(10,54);break;
            case "Alternate":Track(blue,"M32,9 L14,27 L14,36");Track(green,"M32,9 L50,27 L50,36");Track(pink,"M32,9 L32,56");Station(32,9);break;
            default:
                var ways=Towards(role)!;for(int i=0;i<ways.Length;i++)Track(role=="Move"?(i%2==0?blue:green):role=="Horizontal"?green:role=="Vertical"?blue:pink,ways.Length>2?"M32,32 L32,7 M25,14 L32,7 L39,14":"M32,32 L32,7 M23.5,15.5 L32,7 L40.5,15.5",ways[i]);Station(32,32,5);break;
        }
    }

    // ---- key, pointing up from its tip. side says how far the bit is turned towards the viewer
    private static Geometry KeyBit(double side)=>Poly(new(0,4.5),new(10*side,4.5),new(10*side,9),new(6.5*side,9),new(6.5*side,12),new(10*side,12),new(10*side,18),new(0,18));
    private static readonly Geometry KeyShaft=Join(Shape("M0,0 L2.8,4.5 L2.8,36 L-2.8,36 L-2.8,4.5 Z"),Box(-5,29,10,3.6));
    private static void Key(DrawingContext dc,string role,double t)
    {
        const string bronze="#4C9A86",rim="#12352D",light="#FFFFFF";
        void Draw(double x,double y,double turn,double scale,Geometry shape)=>At(dc,x,y,turn,scale,()=>{dc.DrawGeometry(B(light),P(light,5/scale),shape);dc.DrawGeometry(B(rim),P(rim,2.6/scale),shape);dc.DrawGeometry(B(bronze),null,shape);});
        Geometry Whole(double side)
        {
            double wide=Math.Max(.2,Math.Abs(side)),hole=10.5*wide-4.6;Geometry bow=new EllipseGeometry(new Point(0,44),10.5*wide,10);if(hole>.6)bow=Without(bow,new EllipseGeometry(new Point(0,44),hole,5.4));
            return Math.Abs(side)<.12?Join(KeyShaft,bow):Join(KeyShaft,KeyBit(side),bow);
        }
        switch(role)
        {
            case "Normal":Draw(8,7,-45,.92,Whole(1));break;
            case "Link":Draw(8,7,-45,.92,Join(KeyShaft,KeyBit(1),KeyBit(-1),Ring(-6,40,4.6,4),Ring(6,40,4.6,4),Ring(0,48.5,4.6,4)));break;
            case "Help":Draw(0,0,0,1,Ask);break;
            case "Busy":Draw(32,4.5,0,1,Whole(Math.Cos(t*2*Math.PI)));break;
            case "Text":Draw(0,0,0,1,Join(Box(29.8,7,4.4,50),Box(25,7,14,4.6),Box(25,52.4,14,4.6)));break;
            case "Precision":Draw(0,0,0,1,Join(Around(Join(Box(30,6,4,17),Box(27.5,6,9,4))),Disc(32,32,2.2)));break;
            case "Unavailable":Draw(16,12,-45,.96,Whole(-1));Draw(48,12,45,.96,Whole(1));break;
            case "Handwriting":Draw(8,56,225,1,Whole(1));break;
            case "Alternate":Draw(32,5,0,.98,Whole(1));break;
            default:
                var ways=Towards(role)!;var one=Join(Shape("M32,3.5 L35,8 L35,26 L29,26 L29,8 Z"),ways.Length>2?Box(25.5,8,13,5.5):Box(24,7.5,16,7.5));
                Draw(0,0,0,1,Join([..ways.Select(a=>Turned(one,a)),Ring(32,32,7.6,4.6)]));break;
        }
    }

    // ---- slab: a thick piece cut straight down, pressed when it can be clicked
    private static readonly Geometry Slice=Shape("M8,7 L8,46 L18,37.5 L25,50 L33.5,45.5 L27,33.5 L40,33.5 Z");
    private static void Slab(DrawingContext dc,string role,double t)
    {
        const string top="#F6CB45",side="#B67E1C",rim="#33240A";
        void Thick(Geometry g,double height,double lift=0)
        {
            var layers=Enumerable.Range(0,(int)Math.Ceiling(height*2)+1).Select(i=>Moved(g,0,Math.Min(height,i*.5)-lift)).ToArray();foreach(var l in layers)dc.DrawGeometry(B(rim),P(rim,3),l);foreach(var l in layers)dc.DrawGeometry(B(side),null,l);dc.DrawGeometry(B(top),P(rim,1),layers[0]);
        }
        switch(role)
        {
            case "Normal":Thick(Slice,9);break;
            case "Link":Thick(Slice,3);break;
            case "Busy":
                for(int i=0;i<3;i++){double up=Math.Pow(Math.Max(0,Math.Sin((t-i*.17)*2*Math.PI)),2)*13;Thick(Box(7+i*18,33,14,12),8+up,up);}break;
            case "Help":Thick(Moved(Ask,0,-2),5);break;
            case "Text":Thick(Moved(Plain("Text"),0,-3),5);break;
            case "Handwriting":Thick(Moved(Shape("M0,0 L7,-14 L7,-50 L-7,-50 L-7,-14 Z"),8,56,45),5);break;
            case "Alternate":Thick(Moved(Plain("Alternate"),3.2,.5,0,.9),7);break;
            default:Thick(Moved(Plain(role),2.6,0,0,.92),6);break;
        }
    }
}
