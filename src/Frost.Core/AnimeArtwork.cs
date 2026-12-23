using System.Windows;
using System.Windows.Media;

namespace Frost.Core;

// Twelve families in a cute, anime-like manner: soft colours, a warm dark outline and small faces. All the characters are made up for this app.
public static partial class NicheArtwork
{
    private static readonly Family[] Animes=
    [
        new("neko","猫耳","箭头长了猫耳朵","一个长着猫耳和小脸的箭头，等待时小猫头晃来晃去。","喵",530,"ribbon","press",34,3,36,[new("pink","樱粉","#FFC4D6","#3A2E39","#FF8FB1","#FF8FB1")]),
        new("wand","魔法棒","星星就是点击处","一根顶着星星的魔法棒，等待时画出一圈星光。","星光",540,"wake","ticks",34,3,36,[new("lilac","丁香紫","#B79CFF","#3A2E39","#FFD54A","#B79CFF")]),
        new("cupid","心动","心形箭头","箭头是一颗心，等待时心在怦怦跳。","爱心",550,"ribbon","press",34,3,24,[new("rose","玫红","#FF6F9C","#3A2E39","#FFB3C7","#FF6F9C")]),
        new("slime","史莱姆","软乎乎的一团","一团带小脸的史莱姆，尖头是点击位置，等待时一蹦一蹦。","弹",560,"wake","press",36,3,36,[new("mint","薄荷","#7FD8BE","#3A2E39","#B6EBDB","#7FD8BE")]),
        new("onigiri","饭团","三角饭团的尖","一个三角饭团，尖角是点击位置，等待时滚一圈。","海苔",570,"minimal","corners",34,3,36,[new("rice","白米","#FFFFFF","#2B3A2F","#E7E2D3","#2B3A2F")]),
        new("manga","漫画","网点纸和粗墨线","漫画格子里的画法：粗黑线，灰网点，等待时冒出一个感叹号。","集中线",580,"minimal","corners",34,3,24,[new("ink","黑白","#FFFFFF","#111111","#9A9A9A","#111111")]),
        new("kira","闪亮","一闪一闪","一颗四角星，尖头是点击位置，等待时几颗星轮流闪。","闪",590,"needle","ticks",34,3,36,[new("gold","星黄","#FFE27A","#3A2E39","#FFF2B8","#FFB800")]),
        new("ghost","幽灵","飘来飘去的小鬼","一只小幽灵，尾巴尖是点击位置，等待时上下飘。","飘",600,"wake","press",34,3,36,[new("white","白","#FFFFFF","#3A2E39","#D9D3E8","#B79CFF")]),
        new("sakura","樱花","一片花瓣","一片樱花瓣，等待时五瓣花慢慢转。","花瓣",610,"ribbon","press",34,3,36,[new("pink","樱粉","#FFB3C7","#3A2E39","#FFD6E2","#FF8FB1")]),
        new("devil","小恶魔","尾巴尖是黑桃","小恶魔的尾巴，黑桃尖是点击位置，等待时小恶魔晃脑袋。","尾巴",620,"needle","press",34,3,36,[new("purple","葡萄紫","#9B6BFF","#3A2E39","#C7AEFF","#FF6F9C")]),
        new("angel","天使","带翅膀的箭头","一个长着小翅膀的白箭头，等待时头顶光环在转。","光环",630,"wake","arc",34,3,36,[new("white","白金","#FFFFFF","#3A2E39","#FFE7A3","#F2C14E")]),
        new("paw","肉球","猫爪上的粉肉球","一只猫爪，最上面的肉球是点击位置，等待时一路踩出脚印。","踩",640,"minimal","press",34,3,36,[new("peach","奶桃","#FFE9D6","#3A2E39","#FF9EB5","#FF9EB5")])
    ];

    private const string Warm="#3A2E39",Blush="#FF9EB5";
    // A small face drawn around x,y: two shiny eyes (or two happy arcs), a cat mouth and pink cheeks.
    private static void Face(DrawingContext dc,double x,double y,double s,bool happy=false,bool cheeks=true)=>At(dc,x,y,0,s,()=>
    {
        if(happy)dc.DrawGeometry(null,P(Warm,1.5),Geometry.Parse("M-6.2,.8 Q-4.5,-2.4 -2.8,.8 M2.8,.8 Q4.5,-2.4 6.2,.8"));
        else foreach(var sx in new[]{-4.5,4.5}){dc.DrawEllipse(B(Warm),null,new(sx,0),1.7,2.3);dc.DrawEllipse(B("#FFFFFF"),null,new(sx-.5,-.9),.65,.65);}
        dc.DrawGeometry(null,P(Warm,1.1),Geometry.Parse("M-2,2.8 Q-1,4 0,2.8 Q1,4 2,2.8"));
        if(cheeks)foreach(var sx in new[]{-7.6,7.6})dc.DrawEllipse(B(Blush),null,new(sx,2.6),2.1,1.15);
    });
    private static Geometry Sparkle(double x,double y,double r)=>Moved(Shape("M0,-10 Q1.6,-1.6 10,0 Q1.6,1.6 0,10 Q-1.6,1.6 -10,0 Q-1.6,-1.6 0,-10 Z"),x,y,0,r/10);
    private static Geometry Heart(double x,double y,double s)=>Moved(Shape("M0,9 C-6,4 -10,1 -10,-3 C-10,-7 -6,-9 -3,-8 C-1.5,-7.5 -.5,-6.5 0,-5 C.5,-6.5 1.5,-7.5 3,-8 C6,-9 10,-7 10,-3 C10,1 6,4 0,9 Z"),x,y,0,s);

    // ---- neko: an arrow with cat ears and a face
    private static void Neko(DrawingContext dc,string role,double t)
    {
        const string pink="#FFC4D6",inner="#FF8FB1";
        // Ears stand on the long edge of the arrow, pointing away from it.
        Geometry Ear(double along){var p=new Point(8+38*along,7+37.5*along);return Moved(Poly(new(-6,0),new(0,-10),new(6,0)),p.X+1.2,p.Y-1.2,44.6);}
        Geometry EarIn(double along){var p=new Point(8+38*along,7+37.5*along);return Moved(Poly(new(-3,-.6),new(0,-6.4),new(3,-.6)),p.X+1.2,p.Y-1.2,44.6);}
        void Cat(bool happy){Duo(dc,Warm,1.2,(Ear(.38),pink),(Ear(.72),pink),(Arrowhead,pink));dc.DrawGeometry(B(inner),null,Join(EarIn(.38),EarIn(.72)));Face(dc,20,36,.82,happy);}
        void Head(double x,double y,double s,double tilt)=>At(dc,x,y,tilt,s,()=>
        {
            Duo(dc,Warm,1.2,(Poly(new(-15,-6),new(-12,-21),new(-3,-12)),pink),(Poly(new(15,-6),new(12,-21),new(3,-12)),pink),(new EllipseGeometry(new Point(0,0),17,14),pink));
            dc.DrawGeometry(B(inner),null,Join(Poly(new(-12.5,-9),new(-11,-17),new(-6,-12)),Poly(new(12.5,-9),new(11,-17),new(6,-12))));Face(dc,0,1,1.05);
        });
        switch(role)
        {
            case "Normal":Cat(false);break;
            case "Link":Cat(true);break;
            case "Busy":Head(32,35,1.15,14*Math.Sin(t*2*Math.PI));break;
            case "Help":Duo(dc,Warm,1.2,(Ask,pink));break;
            default:Duo(dc,Warm,1.2,(Plain(role),pink));break;
        }
    }

    // ---- wand: a star on a stick
    private static void Wand(DrawingContext dc,string role,double t)
    {
        const string star="#FFD54A",stick="#B79CFF",ribbon="#FF8FB1";
        var points=Enumerable.Range(0,10).Select(i=>{double a=i*36*Math.PI/180,r=i%2==0?8:3.6;return new Point(r*Math.Sin(a),8-r*Math.Cos(a));}).ToArray();var Star=Poly(points);
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>
        {
            Duo(dc,Warm,1.1,(Box(-1.8,15,3.6,38,1.8),stick),(Poly(new(0,19),new(-7,15),new(-7,23)),ribbon),(Poly(new(0,19),new(7,15),new(7,23)),ribbon),(Star,star));
            foreach(var y0 in new[]{28d,36,44})dc.DrawRectangle(B("#FFFFFF"),null,new Rect(-1.8,y0,3.6,2));
        });
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,stick)),
            ()=>{Draw(8,7,-45,.94);Duo(dc,Warm,.9,(Sparkle(26,9,4.6),star),(Sparkle(33,18,3.2),star));},
            ()=>
            {
                for(int i=0;i<8;i++){double a=i*45,on=(t*8-i+8)%8;if(on>5)continue;double r=on<1?on:on>4?5-on:1;var p=Polar(a,21);Duo(dc,Warm,.8,(Sparkle(p.X,p.Y,2+3.2*r),i%2==0?star:ribbon));}
                Draw(32+5*Math.Sin(t*2*Math.PI),30-5*Math.Cos(t*2*Math.PI),-32,.6);
            });
    }

    // ---- cupid: an arrow whose head is a heart
    private static void Cupid(DrawingContext dc,string role,double t)
    {
        const string rose="#FF6F9C",pale="#FFD6E2",shaft="#FFFFFF";
        var head=Shape("M0,0 C-4,4 -12,8 -12,14.5 C-12,19.5 -7,21.5 -3,19 L0,17 L3,19 C7,21.5 12,19.5 12,14.5 C12,8 4,4 0,0 Z");
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Warm,1.1,(Box(-1.5,16,3,36,1.5),shaft),(Heart(-4.6,47,.55),pale),(Heart(4.6,47,.55),pale),(head,rose)));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,rose)),
            ()=>{Draw(8,7,-45,.94);Duo(dc,Warm,.9,(Heart(44,15,.6),rose));},
            ()=>
            {
                double beat=1+.12*Math.Max(0,Math.Sin(t*4*Math.PI))*(t%.5<.25?1:.6);Duo(dc,Warm,1.4/beat,(Heart(32,34,1.9*beat),rose));
                for(int i=0;i<3;i++){double up=(t+i/3d)%1;dc.PushOpacity(1-up);Duo(dc,Warm,.9,(Heart(14+i*18,22-up*16,.5),pale));dc.Pop();}
            });
    }

    // ---- slime: a soft drop with a face
    private static void Slime(DrawingContext dc,string role,double t)
    {
        const string mint="#7FD8BE",shine="#E6FBF4";
        var drop=Shape("M0,0 C7,10 17,20 17,32 C17,42 9,47 0,47 C-9,47 -17,42 -17,32 C-17,20 -7,10 0,0 Z");
        void Body(bool happy){Duo(dc,Warm,1.2,(drop,mint));dc.DrawGeometry(B(shine),null,new EllipseGeometry(new Point(-8.5,26),2.4,4.2));Face(dc,0,35,.95,happy);}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Body(false));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,mint)),
            ()=>At(dc,8,7,-45,.94,()=>Body(true)),
            ()=>
            {
                double hop=Math.Abs(Math.Sin(t*2*Math.PI)),squash=hop<.25?1+(.25-hop)*1.4:1;
                dc.PushOpacity(.18);dc.DrawEllipse(B("#000000"),null,new(32,58),13-hop*5,2.2);dc.Pop();
                dc.PushTransform(new TranslateTransform(32,57-hop*14));dc.PushTransform(new ScaleTransform(squash*.82,.82/squash));
                Duo(dc,Warm,1.4,(Shape("M-17,0 C-18,-16 -9,-27 0,-27 C9,-27 18,-16 17,0 C17,3 12,4 0,4 C-12,4 -17,3 -17,0 Z"),mint));dc.DrawGeometry(B(shine),null,new EllipseGeometry(new Point(-9,-15),2.4,4.2));Face(dc,0,-9,1.05,hop>.7);
                dc.Pop();dc.Pop();
            });
    }

    // ---- onigiri: a rice triangle, nori at the bottom
    private static void Onigiri(DrawingContext dc,string role,double t)
    {
        const string rice="#FFFFFF",nori="#2B3A2F";
        var ball=Shape("M0,0 C5,1 23,30 23,38.5 C23,45 18,47 0,47 C-18,47 -23,45 -23,38.5 C-23,30 -5,1 0,0 Z");
        void Ball(bool happy){Duo(dc,Warm,1.2,(ball,rice));Inside(dc,ball,()=>dc.DrawRectangle(B(nori),null,new Rect(-10,35,20,14)));Face(dc,0,25.5,.9,happy);}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Ball(false));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,rice)),
            ()=>At(dc,8,7,-45,.94,()=>Ball(true)),
            ()=>At(dc,32,35,t*360,.95,()=>At(dc,0,-30,0,1,()=>Ball(false))));
    }

    // ---- manga: thick ink and a dotted screen tone
    private static readonly Geometry Tone=Pattern((r,c)=>(c*3.2+(r%2)*1.6,r*2.8),(x,y)=>Disc(x,y,.75),2.8);
    private static void Manga(DrawingContext dc,string role,double t)
    {
        const string ink="#111111",grey="#8A8A8A";
        void Paint(Geometry g){Halo(dc,g,5.6);dc.DrawGeometry(B("#FFFFFF"),null,g);var inner=Shrunk(g,2.6);if(!inner.IsEmpty())Inside(dc,inner,()=>dc.DrawGeometry(B(grey),null,Tone));dc.DrawGeometry(null,P(ink,2.6),g);}
        Skin(dc,role,Paint,()=>
        {
            double pop=t<.2?t/.2:1,s=.55+.45*pop+.06*Math.Sin(t*6*Math.PI);
            dc.PushOpacity(.9);for(int i=0;i<16;i++){double a=i*22.5+(i%2)*6;dc.DrawLine(P(ink,1.2),Polar(a,25),Polar(a,29.5));}dc.Pop();
            var burst=Poly([..Enumerable.Range(0,20).Select(i=>Polar(i*18,i%2==0?22*s:15*s))]);Halo(dc,burst,5);dc.DrawGeometry(B("#FFFFFF"),P(ink,2.4),burst);
            At(dc,32,32,0,s,()=>{dc.DrawGeometry(B(ink),null,Shape("M-3,-12 L3,-12 L1.8,4 L-1.8,4 Z"));dc.DrawEllipse(B(ink),null,new(0,9),2.6,2.6);});
        },3);
    }

    // ---- kira: a four-pointed star
    private static readonly Geometry Twinkle=Shape("M0,0 Q2.8,19.5 11,22.5 Q2.8,25.5 0,45 Q-2.8,25.5 -11,22.5 Q-2.8,19.5 0,0 Z");
    private static void Kira(DrawingContext dc,string role,double t)
    {
        const string gold="#FFE27A",white="#FFF8DC";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>{Duo(dc,Warm,1.1,(Twinkle,gold));dc.DrawGeometry(B(white),null,Moved(Twinkle,0,15,0,.33));});
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,gold)),
            ()=>{Draw(8,7,-45,.94);Duo(dc,Warm,.8,(Sparkle(42,13,4.4),gold),(Sparkle(50,24,2.8),gold));},
            ()=>
            {
                foreach(var (x,y,r,phase) in new[]{(24d,26d,13d,0d),(44,20,8,.33),(40,44,10,.66)})
                {
                    double k=Math.Max(0,Math.Sin((t+phase)*2*Math.PI));if(k<.05)continue;Duo(dc,Warm,1,(Sparkle(x,y,r*(.35+.65*k)),gold));
                }
            });
    }

    // ---- ghost: a little ghost, its tail is the tip
    private static void Ghost(DrawingContext dc,string role,double t)
    {
        const string white="#FFFFFF",shade="#E6E0F2";
        var body=Shape("M0,0 C3,6 9,8 9,14 C14,18 16,24 16,33 C16,42 9,48 0,48 C-9,48 -16,42 -16,33 C-16,22 -10,17 -6,13 C-9,10 -4,5 0,0 Z");
        void Spook(bool happy){Duo(dc,Warm,1.2,(body,white));dc.DrawGeometry(B(shade),null,new EllipseGeometry(new Point(7,41),5,3));Face(dc,0,34,.95,happy);}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Spook(false));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,white)),
            ()=>At(dc,8,7,-45,.94,()=>Spook(true)),
            ()=>
            {
                double up=3.5*Math.Sin(t*2*Math.PI),sway=8*Math.Sin(t*2*Math.PI+1);
                At(dc,32,30+up,180+sway,.92,()=>At(dc,0,-24,0,1,()=>{Duo(dc,Warm,1.2,(body,white));At(dc,0,34,180,1,()=>Face(dc,0,0,.95));}));
            });
    }

    // ---- sakura: one petal, five when waiting
    private static readonly Geometry Petal=Shape("M0,0 C10,9 15,22 13.5,36 L7,43 L0,38.5 L-7,43 L-13.5,36 C-15,22 -10,9 0,0 Z");
    private static void Sakura(DrawingContext dc,string role,double t)
    {
        const string pink="#FFB3C7",deep="#FF8FB1",core="#FFD54A";
        void One(double s){Duo(dc,Warm,1.1/s,(Petal,pink));dc.DrawGeometry(B(deep),null,Line("M0,4 L0,22 M0,14 L-4,24 M0,14 L4,24",1.4));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>One(1));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,pink)),
            ()=>{Draw(8,7,-45,.94);At(dc,47,12,40,.4,()=>One(.4));},
            ()=>
            {
                for(int i=0;i<5;i++)At(dc,32,32,i*72+t*72,.62,()=>At(dc,0,-43,0,1,()=>One(.62)));
                foreach(var a in new[]{0,72,144,216,288}){var p=Polar(a+t*72,4.6);dc.DrawEllipse(B(core),P(Warm,.6),p,1.4,1.4);}
            });
    }

    // ---- devil: a tail with a spade tip
    private static void Devil(DrawingContext dc,string role,double t)
    {
        const string purple="#9B6BFF",dark="#6A3FD1";
        var spade=Shape("M0,0 C5,5 11,9 11,14.5 C11,19 6,20 2.5,17.5 L0,15.5 L-2.5,17.5 C-6,20 -11,19 -11,14.5 C-11,9 -5,5 0,0 Z");const string tail="M0,16 C7,27 -9,35 -2,52";
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Duo(dc,Warm,1.1,(Line(tail,3.6),dark),(spade,purple)));
        void Imp(double x,double y,double s,double tilt)=>At(dc,x,y,tilt,s,()=>
        {
            Duo(dc,Warm,1.2,(Shape("M-11,-8 C-14,-15 -13,-20 -9,-23 C-9,-17 -6,-13 -3,-12 Z"),dark),(Shape("M11,-8 C14,-15 13,-20 9,-23 C9,-17 6,-13 3,-12 Z"),dark),(new EllipseGeometry(new Point(0,0),16,14),purple));
            Face(dc,0,0,1.05);dc.DrawGeometry(B("#FFFFFF"),P(Warm,.6),Poly(new(2.4,3.8),new(4,3.4),new(3.3,6)));
        });
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,purple)),
            ()=>{Draw(8,7,-45,.94);Duo(dc,Warm,.9,(Heart(43,15,.6),"#FF6F9C"));},
            ()=>
            {
                double wag=Math.Sin(t*2*Math.PI);var tailPath=FormattableString.Invariant($"M36,44 C46,48 {50+6*wag:F2},40 {52+8*wag:F2},28");dc.DrawGeometry(B("#FFFFFF"),P("#FFFFFF",2.4),Line(tailPath,3.6));dc.DrawGeometry(B(dark),P(Warm,1),Line(tailPath,3.6));
                At(dc,52+8*wag,28,20*wag,.62,()=>At(dc,0,-14,0,1,()=>Duo(dc,Warm,1.6,(spade,purple))));Imp(28,34,1.1,10*Math.Sin(t*2*Math.PI+1.4));
            });
    }

    // ---- angel: a white arrow with small wings and a halo
    private static void Angel(DrawingContext dc,string role,double t)
    {
        const string white="#FFFFFF",feather="#EEF0F7",gold="#F2C14E";
        var wing=Shape("M0,0 C-6,-4 -15,-4 -20,1 C-17,2 -15,3 -14,5 C-17,6 -18,8 -18,10 C-14,9 -11,10 -10,12 C-6,10 -2,6 0,0 Z");
        void Arrow(bool happy)
        {
            Duo(dc,Warm,1.1,(Moved(wing,28.5,27.5,135,1.05),feather));Duo(dc,Warm,1.2,(Arrowhead,white));
            if(happy)Face(dc,19,36,.7,true);
        }
        void Halo2(double x,double y,double rx,double turn){At(dc,x,y,turn,1,()=>{dc.DrawEllipse(null,P("#FFFFFF",5.2),new(0,0),rx,rx*.34);dc.DrawEllipse(null,P(Warm,3.6),new(0,0),rx,rx*.34);dc.DrawEllipse(null,P(gold,2),new(0,0),rx,rx*.34);});}
        switch(role)
        {
            case "Normal":Arrow(false);break;
            case "Link":Arrow(true);break;
            case "Busy":
                double flap=8*Math.Sin(t*4*Math.PI);
                foreach(var side in new[]{1,-1}){dc.PushTransform(new ScaleTransform(side,1,32,0));Duo(dc,Warm,1.1,(Moved(wing,26,40,flap,1.15),feather));dc.Pop();}
                dc.DrawEllipse(B(white),P(Warm,1.2),new(32,40),8.5,8.5);Face(dc,32,41,.55,false,false);
                double spin=Math.Cos(t*2*Math.PI);At(dc,32,22,0,1,()=>{dc.PushTransform(new ScaleTransform(Math.Max(.18,Math.Abs(spin)),1));Halo2(0,0,11,0);dc.Pop();});break;
            case "Help":Duo(dc,Warm,1.2,(Ask,white));break;
            default:Duo(dc,Warm,1.2,(Plain(role),white));break;
        }
    }

    // ---- paw: four toe beans and a pad; the top bean is the tip
    private static void Paw(DrawingContext dc,string role,double t)
    {
        const string fur="#FFE9D6",bean="#FF9EB5";
        Geometry Fur()=>Join(Disc(0,14,10),Disc(0,6,6.6),Disc(-11,12,6.4),Disc(11,12,6.4),Shape("M-16,28 C-16,18 -8,15 0,15 C8,15 16,18 16,28 C16,38 9,42 0,42 C-9,42 -16,38 -16,28 Z"));
        void Print(double s){Duo(dc,Warm,1.2/s,(Fur(),fur));dc.DrawGeometry(B(bean),null,Join(Disc(0,6.4,3.4),Disc(-10.4,12.6,3.2),Disc(10.4,12.6,3.2),Shape("M-9,30 C-9,24 -4,21 0,21 C4,21 9,24 9,30 C9,35 4,36 0,34 C-4,36 -9,35 -9,30 Z")));}
        void Draw(double x,double y,double turn,double s)=>At(dc,x,y,turn,s,()=>Print(s));
        Kit(dc,role,Draw,g=>Duo(dc,Warm,1.2,(g,fur)),
            ()=>{Draw(8,7,-45,.94);Duo(dc,Warm,.9,(Heart(45,15,.6),bean));},
            ()=>
            {
                (double X,double Y,double Turn)[] steps=[(18,52,20),(36,44,20),(24,30,20),(42,22,20)];int shown=Math.Min(4,(int)(t*5)+1);
                for(int i=0;i<steps.Length;i++)if(i<shown){double fade=t>=.8?1-(t-.8)*5:1;dc.PushOpacity(Math.Max(0,fade));At(dc,steps[i].X,steps[i].Y,steps[i].Turn,.42,()=>At(dc,0,-24,0,1,()=>Print(.42)));dc.Pop();}
            });
    }
}
