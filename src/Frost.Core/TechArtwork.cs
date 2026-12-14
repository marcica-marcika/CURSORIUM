using System.Windows;
using System.Windows.Media;

namespace Frost.Core;

// Six flat families about computers: code, a terminal, a small network, a chat, a chip and a bug. Drawn with the helpers in CurioArtwork.
public static partial class NicheArtwork
{
    private static readonly Family[] Techs=
    [
        new("code","代码","一行一行拼出来的箭头","带高亮的代码行拼成各种形状，等待时一行行敲出来。","方角",220,"minimal","corners",34,3,30,[new("bright","高亮","#5BA7F7","#1E1F26","#B58BE8","#F28C38")]),
        new("term","终端","黑底绿字的提示符","每个状态都是一小块终端，等待时进度条往前走。","光标块",230,"minimal","corners",34,3,24,[new("green","绿字","#3DDC84","#14171A","#3DDC84","#3DDC84")]),
        new("neuron","神经网","信号一层层传过去","小圆点和连线组成的网络，等待时信号从左传到右。","激活",240,"needle","press",32,3,36,[new("orange","橙","#FFFFFF","#FF7A2F","#8A8D93","#FF7A2F")]),
        new("chat","对话","对方正在输入","一个聊天气泡，尖角就是点击位置，等待时三个点在跳。","已读",250,"ribbon","press",34,3,30,[new("blue","蓝","#FFFFFF","#2E6BE6","#7FA3EE","#2E6BE6")]),
        new("chip","芯片","引脚一个个亮起来","一块带金色引脚的芯片，等待时引脚轮流亮。","触点",260,"needle","corners",32,3,32,[new("gold","黑金","#D9A441","#1D2422","#A9803A","#D9A441")]),
        new("bug","Bug","它还在爬","一只虫子，能点时张开翅膀，等待时原地爬。","踩一下",270,"minimal","press",34,3,24,[new("lime","青柠","#B7D433","#23262B","#93AB2A","#B7D433")])
    ];

    // ---- code: any outline, rebuilt from lines of code
    private static void Code(DrawingContext dc,string role,double t)
    {
        const string plate="#1E1F26";string[] hues=["#F28C38","#5BA7F7","#E9EAEE","#B58BE8","#7CC36A"];const double pitch=6.4,high=4.4;
        void Bars(IEnumerable<(double X,double Y,double Width,string Colour)> bars)=>Flat(dc,plate,1.9,bars.Select(b=>(Box(b.X,b.Y-high/2,b.Width,high,1.5),b.Colour)).ToArray());
        IEnumerable<(double,double,double,string)> Lines(Geometry shape,double first,string? only=null)
        {
            int line=0;for(double y=first;y<62;y+=pitch)
            {
                // Find the stretches of this line that lie inside the outline.
                double? from=null;bool any=false;for(double x=0;x<=64;x+=.25)
                {
                    bool inside=x<64&&shape.FillContains(new Point(x,y));if(inside&&from==null)from=x;if(inside||from is not {} start)continue;
                    from=null;any=true;double width=Math.Max(4.4,x-start);
                    if(width<15||only!=null)yield return (start,y,width,only??hues[line%hues.Length]);
                    else{double cut=Math.Round(width*(line%2==0?.36:.6));yield return (start,y,cut-1.6,hues[line%hues.Length]);yield return (start+cut+1.6,y,width-cut-1.6,hues[(line+2)%hues.Length]);}
                }
                if(any)line++;
            }
        }
        var arrow=Poly(new(8,5),new(8,56),new(20,43.5),new(46,43.5));
        switch(role)
        {
            case "Normal":Bars(Lines(arrow,9.6));break;
            case "Link":Bars(Lines(arrow,9.6,"#5BA7F7"));break;
            case "Busy":
                // Types six lines, shows them for a moment, and starts over.
                (int Row,double X,double Width,int Hue)[] text=[(0,8,14,3),(0,25,22,1),(1,15,12,0),(1,30,24,2),(2,15,30,4),(3,22,12,0),(3,37,16,1),(4,15,18,2),(5,8,10,3)];
                double left=text.Sum(p=>p.Width)*Math.Min(1,.3+.7*t/.8);var typed=new List<(double,double,double,string)>();double endX=8,endY=0;
                foreach(var p in text){if(left<=0)break;double width=Math.Min(left,p.Width);left-=width;double y=32+(p.Row-2.5)*7.6;if(width>2.5)typed.Add((p.X,y,width,hues[p.Hue]));endX=p.X+width;endY=y;}
                Bars(typed);if(endX<55)Flat(dc,plate,1.9,(Box(endX+3,endY-3.2,3.4,6.4),"#E9EAEE"));break;
            case "Precision":Bars([(5,32,17,hues[0]),(42,32,17,hues[1]),..new[]{6.4,12.8,19.2}.SelectMany((y,i)=>new[]{(29.4,y,5.2,hues[i+2]),(29.4,64-y,5.2,hues[i])})]);break;
            case "Text":Bars(new[]{0,1,2,3,4,5,6,7}.Select(i=>(i is 0 or 7?23d:29.4,9.6+i*pitch,i is 0 or 7?18d:5.2,hues[i%hues.Length])));break;
            case "Help":Flat(dc,plate,1.9,(Ask,hues[0]));break;
            case "Handwriting" or "Unavailable" or "Alternate":Bars(Lines(Plain(role),role=="Alternate"?9.6:32-4*pitch));break;
            default:
                var ways=Towards(role)!;var head=ways.Length>2?Poly(new(32,4),new(44.5,16.5),new(19.5,16.5)):role.StartsWith("Diagonal")?Poly(new(32,3),new(46,17),new(18,17)):Poly(new(32,4),new(50,23),new(14,23));
                Bars(Lines(Join(ways.Select(a=>Turned(Join(head,Box(28.4,14,7.2,18.5)),a)).ToArray()),32-4*pitch));break;
        }
    }

    // ---- term: black pieces with a green prompt on them
    private static void Term(DrawingContext dc,string role,double t)
    {
        const string black="#14171A",green="#3DDC84",white="#FFFFFF",red="#FF5F57";
        void Tile(Geometry g,string colour=black)=>Flat(dc,white,1.5,(g,colour));
        void Ink(string path,double width=3.6,string colour=green,double turn=0)=>dc.DrawGeometry(B(colour),null,Turned(Line(path,width,false),turn));
        var body=Shape("M8,7 L8,55 L20,44.5 L47,44.5 Z");const string prompt="M12.5,24.5 L19,30.5 L12.5,36.5 M21,38.5 L31,38.5";
        switch(role)
        {
            case "Normal":Tile(body);Ink(prompt,3.4);break;
            case "Link":Flat(dc,black,1.8,(body,green));Ink(prompt,3.4,black);break;
            case "Help":Tile(Box(39,6,23,40,5));dc.PushTransform(new TranslateTransform(0,1.2));dc.PushTransform(new ScaleTransform(.78,.78,50.5,25));dc.DrawGeometry(B(green),null,Ask);dc.Pop();dc.Pop();break;
            case "Busy":
                Tile(Box(5,11,54,42,5));foreach(var (x,c) in new[]{(11.5,red),(17.5,"#F6C344"),(23.5,green)})dc.DrawEllipse(B(c),null,new(x,17),1.9,1.9);
                Ink("M11,25 L17,30.5 L11,36",3.4);if(t%.5<.28)dc.DrawRectangle(B(green),null,new Rect(21,27,6,9));
                for(int i=0;i<7;i++)dc.DrawRectangle(B(i<(int)(t*8)?green:"#3A4046"),null,new Rect(10.5+i*6.3,41.5,4.6,5.6));break;
            case "Text":Tile(Box(26.5,6,11,52,2.5));dc.DrawRectangle(B(green),null,new Rect(30,10,4,44));break;
            case "Precision":Tile(Around(Box(28,4,8,19,2)));foreach(var a in new[]{0,90,180,270})Ink("M32,7.5 L32,19.5",3,green,a);dc.DrawEllipse(B(green),P(black,1.2),new(32,32),2,2);break;
            case "Unavailable":Tile(Box(8,8,48,48,6));Ink("M19,19 L45,45 M45,19 L19,45",6.4,red);break;
            case "Handwriting":Tile(Plain("Handwriting"));dc.DrawGeometry(B(green),null,Moved(Join(Shape("M0,-3 L3.4,-10.5 L-3.4,-10.5 Z"),Box(-1.7,-50,3.4,32)),8,56,45));break;
            case "Alternate":Tile(Shape("M32,5 L53,31 L41,31 L41,57 L23,57 L23,31 L11,31 Z"));Ink("M24.5,27 L32,18 L39.5,27",3.8);Ink("M27,49 L37,49",3.6);break;
            default:
                var ways=Towards(role)!;var bar=Box(22.5,4.5,19,55,4);Tile(Join(ways.Where(a=>a<90&&a>-90||a==90).Select(a=>Turned(bar,a)).ToArray()));
                foreach(var a in ways)Ink("M25.8,18.5 L32,10.5 L38.2,18.5",4,green,a);dc.DrawRectangle(B(green),null,new Rect(29,30,6,4));break;
        }
    }

    // ---- neuron: dots and the lines between them
    private static void Neuron(DrawingContext dc,string role,double t)
    {
        const string dark="#25272C",white="#FFFFFF",hot="#FF7A2F";
        void Net((double X,double Y)[] dots,(int,int)[] links,Func<int,bool> lit,double r=4.2,double wire=2.6)
        {
            var lines=Join(links.Select(l=>Line(FormattableString.Invariant($"M{dots[l.Item1].X:F2},{dots[l.Item1].Y:F2} L{dots[l.Item2].X:F2},{dots[l.Item2].Y:F2}"),wire)).ToArray());
            dc.DrawGeometry(B(white),P(white,2.6),lines);foreach(var d in dots)dc.DrawEllipse(B(white),null,new(d.X,d.Y),r+2.5,r+2.5);
            dc.DrawGeometry(B(dark),null,lines);for(int i=0;i<dots.Length;i++)dc.DrawEllipse(B(lit(i)?hot:white),P(dark,2.4),new(dots[i].X,dots[i].Y),r,r);
        }
        (double,double) From(double x,double y,double way,double far){var p=Polar(way,far,x,y);return (p.X,p.Y);}
        (double,double)[] Wedge(double x,double y,double way)=>[(x,y),From(x,y,way-25,23),From(x,y,way+25,23),From(x,y,way-27,40),From(x,y,way,40),From(x,y,way+27,40)];
        (int,int)[] wedge=[(0,1),(0,2),(1,3),(1,4),(2,4),(2,5),(1,2)];
        switch(role)
        {
            case "Normal":Net(Wedge(9,9,135),wedge,i=>i==0);break;
            case "Link":Net(Wedge(9,9,135),wedge,i=>true);break;
            case "Alternate":Net(Wedge(32,9,180),wedge,i=>i==0);break;
            case "Help":Flat(dc,white,1.3,(Join(Line(Hook,4.2)),dark));dc.DrawEllipse(B(white),null,new(50.5,43),6.4,6.4);dc.DrawEllipse(B(hot),P(dark,2.4),new(50.5,43),4,4);break;
            case "Busy":
                // The signal sits on a layer, then runs along the lines to the next one.
                (double X,double Y)[] dots=[(10,19),(10,45),(32,10),(32,32),(32,54),(54,32)];(int,int)[] links=[..from a in new[]{0,1} from b in new[]{2,3,4} select (a,b),..from a in new[]{2,3,4} from b in new[]{5} select (a,b)];
                double at=t*3;int step=(int)at;double run=Math.Clamp((at-step-.3)/.7,0,1);Net(dots,links,i=>run<.15&&(i<2?0:i<5?1:2)==step,5);
                if(run>0&&step<2)foreach(var (a,b) in links.Where(l=>(l.Item1<2?0:1)==step))dc.DrawEllipse(B(hot),P(dark,1.4),new(dots[a].X+(dots[b].X-dots[a].X)*run,dots[a].Y+(dots[b].Y-dots[a].Y)*run),2.7,2.7);
                break;
            case "Text":Net([(24,9),(40,9),(32,17),(32,47),(24,55),(40,55)],[(0,2),(1,2),(2,3),(3,4),(3,5)],i=>i is 2 or 3,3.4);break;
            case "Precision":Net([(32,8),(32,22),(56,32),(42,32),(32,56),(32,42),(8,32),(22,32)],[(0,1),(2,3),(4,5),(6,7)],i=>i%2==1,3);dc.DrawEllipse(B(dark),P(white,1),new(32,32),1.8,1.8);break;
            case "Unavailable":Net([(12,12),(52,12),(52,52),(12,52),(32,32)],[(0,4),(1,4),(2,4),(3,4)],i=>i==4,5.4,4);break;
            case "Handwriting":Net([(8,56),(12,40),(24,52),(41,11),(53,23)],[(0,1),(0,2),(1,2),(1,3),(2,4),(3,4)],i=>i==0,3.8);break;
            case "Move":Net([(32,8),(56,32),(32,56),(8,32),(32,32)],[(0,4),(1,4),(2,4),(3,4),(0,1),(1,2),(2,3),(3,0)],i=>i<4,4.4);break;
            default:double turn=Towards(role)![0];Net(new[]{(0d,26d),(-13d,12d),(13d,12d),(-13d,-12d),(13d,-12d),(0d,-26d)}.Select(p=>{var q=new RotateTransform(turn,32,32).Transform(new Point(32+p.Item1,32-p.Item2));return (q.X,q.Y);}).ToArray(),[(0,1),(0,2),(5,3),(5,4),(0,5),(1,2),(3,4)],i=>i is 0 or 5);break;
        }
    }

    // ---- chat: a bubble whose tail touches the click point
    private static readonly Geometry Bubble=Join(Box(13,16,44,33,11),Shape("M8,7 L34,18 L14,33 Z")),BubbleUp=Join(Box(-19,11,38,27,9.5),Shape("M0,0 L10,14 L-10,14 Z"));
    private static void Chat(DrawingContext dc,string role,double t)
    {
        const string blue="#2E6BE6",white="#FFFFFF";
        void Say(Geometry g)=>Flat(dc,white,1.7,(g,blue));void Mark(string path,double width=3.8,string colour=white)=>dc.DrawGeometry(B(colour),null,Line(path,width));
        void Dots(double x,double y,double gap,double r){for(int i=0;i<3;i++){double up=Math.Max(0,Math.Sin((t*2-i*.16)*2*Math.PI))*r*1.3;dc.DrawEllipse(B(white),null,new(x+(i-1)*gap,y-up),r,r);}}
        const string words="M23,28 L47,28 M23,37.5 L38,37.5";
        switch(role)
        {
            case "Normal":Say(Bubble);Mark(words);break;
            case "Link":Flat(dc,blue,2.4,(Bubble,white));Mark(words,3.8,blue);break;
            case "Help":Say(Bubble);At(dc,35,32.5,0,.66,()=>dc.DrawGeometry(B(white),null,Moved(Ask,-50.5,-27)));break;
            case "Working":Say(Bubble);Dots(35,34,10.5,3.3);break;
            case "Busy":Say(Join(Box(6,11,52,36,13),Shape("M12,58 L14,36 L32,46 Z")));Dots(32,31,13,4.2);break;
            case "Unavailable":Say(Join(Box(6,9,52,38,13),Shape("M12,58 L14,36 L32,46 Z")));Mark("M24,20 L40,36 M40,20 L24,36",5.4);break;
            case "Handwriting":Say(Plain("Handwriting"));dc.DrawGeometry(B(white),null,Moved(Line("M0,-18 L0,-48",3.4),8,56,45));break;
            case "Alternate":At(dc,32,5,0,1.2,()=>{Flat(dc,white,1.5,(BubbleUp,blue));Mark("M-10,21 L10,21 M-10,29 L3,29",3.4);});break;
            case "Text" or "Precision":Say(Plain(role));break;
            default:var ways=Towards(role)!;foreach(var a in ways){var p=Polar(a,28);At(dc,p.X,p.Y,a,ways.Length>2?.48:.66,()=>{Flat(dc,white,ways.Length>2?3:2.4,(BubbleUp,blue));Mark("M-8,24.5 L8,24.5",4.4);});}break;
        }
    }

    // ---- chip: a dark package, gold legs, and the die in the middle
    private static void Chip(DrawingContext dc,string role,double t)
    {
        const string body="#1D2422",gold="#D9A441",lit="#FFE08A",white="#FFFFFF",red="#E5482F";
        void Package(Geometry g,Geometry legs){dc.DrawGeometry(B(white),P(white,5.4),g);dc.DrawGeometry(B(white),P(white,2.8),legs);dc.DrawGeometry(B(gold),null,legs);dc.DrawGeometry(B(body),P(body,2.6),g);}
        void Die(double x,double y,double half,bool on=false){if(on)dc.DrawRectangle(B(lit),null,new Rect(x-half,y-half,half*2,half*2));dc.DrawRectangle(null,P(gold,2.4),new Rect(x-half,y-half,half*2,half*2));}
        Geometry Legs(params (double X,double Y,bool Flat)[] at)=>Join(at.Select(p=>p.Flat?Box(p.X-4.5,p.Y-1.9,9,3.8):Box(p.X-1.9,p.Y-4.5,3.8,9)).ToArray());
        var kite=Shape("M9,8 L44,20 L44,44 L21,44 Z");
        switch(role)
        {
            case "Normal" or "Link":Package(kite,Legs((48.5,24,true),(48.5,31.8,true),(48.5,39.6,true),(24,48.5,false),(31.8,48.5,false),(39.6,48.5,false)));Die(32,32,6.2,role=="Link");break;
            case "Help":Flat(dc,white,1.4,(Line(Hook,5.4),body),(Box(46.7,39.2,7.6,7.6),gold));break;
            case "Busy":
                var spots=new List<(double,double,bool)>();foreach(var v in new[]{20d,28,36,44})spots.Add((v,11.5,false));foreach(var v in new[]{20d,28,36,44})spots.Add((52.5,v,true));foreach(var v in new[]{44d,36,28,20})spots.Add((v,52.5,false));foreach(var v in new[]{44d,36,28,20})spots.Add((11.5,v,true));
                Package(Box(16,16,32,32,1),Legs([..spots]));
                for(int i=0;i<16;i++){double behind=(t*16-i+16)%16;if(behind<4){var g=Legs(spots[i]);dc.PushOpacity(1);dc.DrawGeometry(B(behind<2?red:"#E8823A"),null,Without(g,Box(14.7,14.7,34.6,34.6)));dc.Pop();}}
                Die(32,32,7.4,t%.5<.25);break;
            case "Text":Package(Box(29.5,9,5,46),Legs((26,13,true),(38,13,true),(26,51,true),(38,51,true)));break;
            case "Precision":Flat(dc,white,1.3,(Around(Box(29.6,5,4.8,18)),body),(Around(Box(29.6,5,4.8,6)),gold));dc.DrawRectangle(B(gold),P(body,1.2),new Rect(30,30,4,4));break;
            case "Unavailable":Package(Box(15,15,34,34,1),Legs([..new[]{21d,32,43}.SelectMany(v=>new[]{(v,10.5,false),(v,53.5,false),(10.5,v,true),(53.5,v,true)})]));dc.DrawGeometry(B(red),null,Line("M23,23 L41,41 M41,23 L23,41",5.4,false));break;
            case "Handwriting":At(dc,8,56,45,1,()=>{Flat(dc,white,1.5,(Join(Box(-10,-25,20,3.8),Box(-10,-34,20,3.8),Box(-10,-43,20,3.8)),gold),(Shape("M-6,-13 L6,-13 L6,-55 L-6,-55 Z"),body),(Shape("M0,0 L6,-13 L-6,-13 Z"),gold));});break;
            case "Alternate":Package(Shape("M32,6.5 L47,25 L47,49 L17,49 L17,25 Z"),Legs((23,53,false),(32,53,false),(41,53,false)));Die(32,34,6.6);break;
            case "Move":Package(Plain("Move"),Geometry.Empty);Die(32,32,4.4);break;
            default:
                var long1=Shape("M32,5 L42,18 L42,46 L32,59 L22,46 L22,18 Z");double turn=Towards(role)![0];dc.PushTransform(new RotateTransform(turn,32,32));Package(long1,Legs((18,22,true),(18,32,true),(18,42,true),(46,22,true),(46,32,true),(46,42,true)));Die(32,32,4.6);dc.Pop();break;
        }
    }

    // ---- bug, crawling upwards from the tip of its head
    private static readonly Geometry BugHead=Shape("M0,0 C5,2 8,6 8,12 L-8,12 C-8,6 -5,2 0,0 Z"),BugHalf=Shape("M0,12 C9,12 13.5,20 13.5,29 C13.5,39 8,46 0,47 Z");
    private static void Bug(DrawingContext dc,string role,double t)
    {
        const string lime="#B7D433",dark="#23262B",wing="#EEF3D2",red="#E0301E";
        void Whole(double x,double y,double turn,double scale,double open=0,double step=0)=>At(dc,x,y,turn,scale,()=>
        {
            Geometry Leg(double side,double from,double bend,double to,double swing)=>Line(FormattableString.Invariant($"M{side*9},{from} L{side*17},{bend+swing} L{side*20.5},{to+swing}"),2.6);
            double a=2.6*Math.Sin(step*2*Math.PI);var legs=Join(Leg(1,21,18,15.5,a),Leg(-1,21,18,15.5,-a),Leg(1,29,29,32,-a),Leg(-1,29,29,32,a),Leg(1,37,41,47,a),Leg(-1,37,41,47,-a),Line("M4,4 C6,2 7.5,1.8 8.5,3.6",2),Line("M-4,4 C-6,2 -7.5,1.8 -8.5,3.6",2));
            dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",2.4/scale),legs);dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",5/scale),open>0?BugHead:Join(BugHead,new EllipseGeometry(new Point(0,29.5),13.5,17.5)));dc.DrawGeometry(B(dark),null,legs);
            if(open>0)foreach(var side in new[]{1,-1}){dc.PushTransform(new ScaleTransform(side,1));dc.PushTransform(new RotateTransform(-open,2,13));dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",5.4/scale),BugHalf);dc.Pop();dc.Pop();}
            if(open>0){foreach(var side in new[]{1,-1}){dc.PushTransform(new ScaleTransform(side,1));Flat(dc,dark,1.5/scale,(Moved(Shape("M0,0 C9,8 11,22 5,33 C0,30 -3,14 0,0 Z"),1,14,-open*.45),wing));dc.Pop();}Flat(dc,dark,1.5/scale,(Shape("M-4,12 L4,12 L3,40 L0,45 L-3,40 Z"),dark));}
            foreach(var side in new[]{1,-1}){dc.PushTransform(new ScaleTransform(side,1));dc.PushTransform(new RotateTransform(-open,2,13));Flat(dc,dark,1.6/scale,(BugHalf,lime));dc.Pop();dc.Pop();}
            Flat(dc,dark,1.2/scale,(BugHead,dark));foreach(var side in new[]{1,-1})dc.DrawEllipse(B(lime),null,new(side*3.6,7),1.5,1.5);
        });
        void Cut(Geometry g){dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",5.2),g);dc.DrawGeometry(B(dark),P(dark,3.2),g);dc.DrawGeometry(B(lime),null,g);}
        switch(role)
        {
            case "Normal":Whole(8,7,-45,.96);break;
            case "Link":Whole(8,7,-45,.94,24);break;
            case "Help":Cut(Ask);break;
            case "Busy":Whole(32,6+.8*Math.Sin(t*8*Math.PI),0,1.05,0,t*3);break;
            case "Unavailable":Whole(32,11,0,.86);Flat(dc,"#FFFFFF",1.4,(Join(Ring(32,32,24,5.6),Line("M15.5,15.5 L48.5,48.5",5.6,false)),red));break;
            case "Handwriting":Cut(Plain("Handwriting"));dc.DrawGeometry(B(dark),null,Moved(Join(Shape("M0,0 L7,-14 L-7,-14 Z"),Box(-.9,-57,1.8,44)),8,56,45));break;
            case "Alternate":Whole(32,5,0,1.04);break;
            case "Text" or "Precision":Cut(Plain(role));break;
            default:
                // One shell with a head at every end.
                var ways=Towards(role)!;bool four=ways.Length>2;void Heads(){foreach(var a in ways){var p=Polar(a,28.5);At(dc,p.X,p.Y,a,four?.95:1,()=>{Flat(dc,dark,1.2,(Join(BugHead,Box(-6,11,12,4)),dark));foreach(var side in new[]{1,-1})dc.DrawEllipse(B(lime),null,new(side*3.6,7),1.5,1.5);});}}
                Geometry shell=four?Disc(32,32,15.5):Turned(new EllipseGeometry(new Point(32,32),11.5,17),ways[0]);var feet=four?Join(new[]{45,135,225,315}.Select(a=>Turned(Line("M32,20 L32,10",2.8),a)).ToArray()):Join(new[]{0,180}.Select(a=>Turned(Join(Line("M41,32 L52,32",2.6),Line("M40,25 L48,21 L50,17",2.6),Line("M40,39 L48,43 L50,47",2.6)),ways[0]+a)).ToArray());
                dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",2.4),feet);dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",5.6),Join([shell,..ways.Select(a=>{var p=Polar(a,28.5);return Moved(BugHead,p.X,p.Y,a,four?.95:1);})]));dc.DrawGeometry(B(dark),null,feet);Heads();Flat(dc,dark,1.6,(shell,lime));
                if(four)dc.DrawGeometry(B(dark),null,Join(Line("M21.5,21.5 L42.5,42.5",1.8),Line("M42.5,21.5 L21.5,42.5",1.8)));else dc.DrawGeometry(B(dark),null,Turned(Line("M32,16 L32,48",2),ways[0]));break;
        }
    }
}
