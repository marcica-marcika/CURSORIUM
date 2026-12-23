namespace Frost.App.Glass;

// What the window is showing: the lamp, the shelves of skins, the drop of glass and the springs that move them. No drawing and no Windows calls.
// Skins stand side by side on shelves. The window decides how many fit on one; see Arrange. Only when they would get too small do the shelves scroll.
// Skins and the glass live in shelf coordinates; subtracting the rail's position from y gives window coordinates. The lamp is always in window coordinates.
internal sealed class GlassScene
{
    public const double Unit=1.4,Glass=59,Least=.6,Most=1.6;
    // The closest the skins may stand, and what the window needs around them: both sides together, above the first line and below the last shelf.
    private const double Near=116,Deep=146,Sides=192,Above=80,Below=202;
    // How many pictures the shader can hold; a power of two, as a skin's place is its number within it.
    public const int Slots=128;
    // The size everything is laid out in. The window shows it Zoom times as large.
    public double Width{get;private set;}=1120;
    public double Height{get;private set;}=720;
    public double Zoom{get;private set;}=1;
    public double Line{get;private set;}
    public double Shelf{get;private set;}
    public double Pitch{get;private set;}
    public double First{get;private set;}
    public double StateLine{get;private set;}
    public double StatePitch{get;private set;}
    public int Columns{get;private set;}
    public int Visible{get;private set;}
    public double Bottom=>Line+Shelf*Visible;
    public double StateAt(int role)=>Width/2+StatePitch*(role-7);
    public static readonly string[] Roles=["Normal","Link","Text","Busy","Working","Help","Precision","Move","Unavailable","Vertical","Horizontal","DiagonalNWSE","DiagonalNESW","Handwriting","Alternate"];
    public static readonly string[] RoleNames=["正常","链接","文本","忙","后台忙","帮助","精确选择","移动","不可用","上下调整","左右调整","斜向调整","反斜调整","手写","候选"];
    // The six house colours of the drawn shapes: light, light2, dark, dark2, main, plate, glow, hand dark, fold dark
    private static readonly string[] House=["klein","mono","cinnabar","turquoise","champagne","violet"];
    private static readonly string[][] Inks=
    [
        ["#EEF2FF","#B9C8FF","#1F3FE0","#0D1F8F","#2145F0","#0A1138","#82A5FF","#1F3FE0","#2145F0"],
        ["#FFFFFF","#F1F0ED","#A9A9AB","#24262A","#FFFFFF","#131315","#FFDCAC","#4A4C52","#CFCFD0"],
        ["#FFE9E1","#FFBFAE","#D22A1A","#8A120C","#E8402C","#2B0806","#FF8264","#D22A1A","#E8402C"],
        ["#F3E3C3","#D4AE72","#0F6B56","#063A30","#128A6E","#04221C","#6EEBBE","#0F6B56","#128A6E"],
        ["#FFF6DF","#E9CD93","#A9803A","#5E4314","#D3A955","#231A0A","#FFDC96","#A9803A","#D3A955"],
        ["#F4ECFF","#CDB5F5","#6B43C4","#3A1F7D","#8A63E6","#160C2E","#C3A0FF","#6B43C4","#8A63E6"]
    ];
    private static readonly float[][] Palettes=Inks.Select(ink=>ink.SelectMany(hex=>new[]{Channel(hex,1),Channel(hex,3),Channel(hex,5),1f}).ToArray()).ToArray();
    private static float Channel(string hex,int at)=>Convert.ToInt32(hex.Substring(at,2),16)/255f;
    public double Rest(int index)=>First+Pitch*(index%Columns);
    public double Top(int index)=>Line+Shelf*(index/Columns);

    private struct Spring
    {
        public double At,Speed;
        public void Pull(double to,double stiffness,double damping,double dt){Speed+=((to-At)*stiffness-Speed*damping)*dt;At+=Speed*dt;}
        public void Put(double to){At=to;Speed=0;}
    }
    private Spring lampX=new(){At=120},lampY=new(){At=60},headX,headY,radius,squash,tailX,tailY,rail;
    private readonly Spring[] places;
    private readonly double[] lift=new double[15];
    private const double Nudge=7;
    private double lampPower,mix,wave=-9,dark,railTo;
    private int lens;

    public IReadOnlyList<Skin> Skins{get;}
    // -1 while Windows' own pointers are in use: the glass withdraws.
    public int Family{get;private set;}=-1;
    // The colour asked for last. A skin that does not come in it simply keeps its own.
    public string Wish{get;private set;}
    public string OldWish{get;private set;}
    public int Role{get;set;}
    public int Shown{get;private set;}
    public bool Dark{get;set;}
    public bool Still{get;set;}
    public bool Inside{get;set;}
    public double MouseX{get;set;}
    public double MouseY{get;set;}
    public double Clock{get;private set;}
    public double Mix=>mix;
    public Skin Strip=>Skins[lens];
    public int Colour=>Strip.Find(Wish);
    public int OldColour=>Strip.Find(OldWish);
    public int Shelves=>(Skins.Count+Columns-1)/Columns;
    public double Furthest=>Shelf*Math.Max(0,Shelves-Visible);
    public double Scrolled=>rail.At;
    public (double X,double Y) Place(int index)=>(places[index].At,Top(index)-rail.At);
    // One for the shelves in view, fading to nothing before a shelf reaches the colours above or the states below.
    public double Presence(double y)=>Math.Clamp((Math.Min(y-Line,Line+Shelf*(Visible-1)-y)+110)/90,0,1);
    private (double X,double Y) origin;
    private (bool Held,double OffsetX,double OffsetY,double StartX,double StartY,bool Moved) drag;
    private (bool Held,double Start,double From,bool Moved) pan;
    public bool Dragging=>drag.Held&&drag.Moved;
    public bool Panning=>pan.Held&&pan.Moved;
    public bool WaveRunning=>wave>=0&&Clock-wave<1.2;

    public GlassScene(IReadOnlyList<Skin> skins,int family,string wish,bool isDark)
    {
        if(skins.Count==0)throw new InvalidDataException("No skins are installed.");
        Skins=skins;places=new Spring[skins.Count];Family=family;lens=Math.Max(0,family);Wish=OldWish=wish;Dark=isDark;dark=isDark?1:0;
        Arrange(Width,Height);
    }
    // Takes the columns that let the skins be largest with every one of them in view. Below Least the size holds and the shelves scroll instead.
    public void Arrange(double width,double height)
    {
        double best=0;int count=Skins.Count;Columns=1;
        for(int n=1;n<=count;n++){double fits=Math.Min(width/(Sides+Near*(n-1)),height/(Above+Below+Deep*((count+n-1)/n)));if(fits>=best-1e-9){best=fits;Columns=n;}}
        Zoom=Math.Clamp(best,Least,Most);Width=width/Zoom;Height=height/Zoom;if(best<Least)Columns=Math.Clamp((int)((Width-Sides)/Near+1e-6)+1,1,Math.Min(count,Slots/2));
        double room=Height-Above-Below;Visible=Math.Clamp((int)(room/Deep+1e-6),1,Shelves);if(Columns*(Visible+1)>Slots&&count>Slots)Visible=Math.Max(1,Slots/Columns-1);
        // What is left over first loosens the shelves, then goes above, between and below.
        Shelf=Math.Clamp(room/Visible,Deep,176);double spare=Math.Max(0,room-Shelf*Visible);Line=Above+spare*.3;StateLine=Height-172-spare*.35;
        Pitch=Math.Clamp((Width-Sides)/Math.Max(1,Columns-1),Math.Min(Near,Width/Columns),156);First=(Width-Pitch*(Columns-1))/2;StatePitch=Math.Clamp((Width-100)/14,30,62);
        for(int i=0;i<places.Length;i++)places[i].Put(Rest(i));
        railTo=Math.Clamp(Shelf*(lens/Columns-Visible/2),0,Furthest);rail.Put(railTo);Land(lens);if(!Inside){lampX.Put(Width/2);lampY.Put(Height*.32);}Cancel();
    }
    private static int Palette(Skin skin,string colour)=>Math.Max(0,Array.IndexOf(House,skin.Colours[skin.Find(colour)].Id));
    // The moon hangs from the line like the others, instead of sitting across it.
    private double Middle(int index)=>Top(index)+(Skins[index].Kind==3?28:Math.Clamp(Skins[index].MiddleY*Unit,20,36));
    private void Land(int index){headX.Put(Rest(index));tailX.Put(Rest(index));headY.Put(Middle(index));tailY.Put(Middle(index));}
    private int At(double x,double y)=>Math.Min(Skins.Count-1,(int)Math.Clamp(Math.Round((x-First)/Pitch),0,Columns-1)+Columns*(int)Math.Clamp(Math.Floor((y-Line+24)/Shelf),0,Shelves-1));
    public void Pick(int family)
    {
        Family=family;if(family<0)return;if(radius.At<2)Land(family);lens=family;
        int first=(int)Math.Round(railTo/Shelf),row=family/Columns;if(row<first)first=row;else if(row>first+Visible-1)first=row-Visible+1;railTo=Math.Clamp(first*Shelf,0,Furthest);
    }
    public void Tint(string colour,double x,double y){if(colour==Wish)return;OldWish=Wish;Wish=colour;wave=Clock;origin=(x,y);}
    public int Nearest(double x,double y)=>At(x,y+rail.At);
    // Scrolled out of view, the glass goes with its shelf.
    private double Seen=>Presence(headY.At-rail.At-30);
    public bool OverGlass(double x,double y)=>Family>=0&&Math.Sqrt(Math.Pow(x-headX.At,2)+Math.Pow(y+rail.At-headY.At,2))<radius.At*Seen;
    public void Grab(double x,double y){squash.Speed-=1.6;drag=(true,headX.At-x,headY.At-y-rail.At,x,y,false);}
    // With more shelves than fit, they can be pulled up and down.
    public bool PanStart(double x,double y){if(Furthest==0||y<50||y>Bottom-13)return false;pan=(true,y,rail.At,false);return true;}
    public void Drag(double x,double y)
    {
        if(drag.Held&&Math.Abs(x-drag.StartX)+Math.Abs(y-drag.StartY)>5)drag.Moved=true;if(!pan.Held)return;if(Math.Abs(y-pan.Start)>5)pan.Moved=true;
        if(pan.Moved){double to=pan.From+pan.Start-y;railTo=to<0?to*.3:to>Furthest?Furthest+(to-Furthest)*.3:to;}
    }
    public void Turn(int steps)=>railTo=Math.Clamp((Math.Round(railTo/Shelf)+steps)*Shelf,0,Furthest);
    // The skin the glass is being held over, or -1.
    public int Over(double x,double y)=>drag.Moved?Nearest(x+drag.OffsetX,y+drag.OffsetY):-1;
    // The skin the glass was let go over, or the one that was clicked; -1 when the shelves were only moved.
    public int Release(double x,double y)
    {
        int result=drag.Moved?Nearest(x+drag.OffsetX,y+drag.OffsetY):pan.Moved?-1:Nearest(x,y);if(pan.Moved)railTo+=rail.Speed*.16;if(pan.Moved||drag.Moved)Turn(0);drag=default;pan=default;return result;
    }
    public void Cancel(){if(drag.Held||pan.Held)Turn(0);drag=default;pan=default;}

    public void Step(double seconds)
    {
        double dt=Math.Min(.034,seconds);Clock+=dt;double t=Clock;
        double goalX=Inside?MouseX:Width*(.5+Math.Sin(t*.42-1.15)*.357),goalY=Inside?MouseY:Height*(.32+Math.Cos(t*.61)*.18),s=Inside?120:9,d=Inside?21:6;
        // Holding the glass near the top or bottom walks the shelves along under it.
        if(Dragging&&Furthest>0){double low=Bottom-48,high=Line+10,push=MouseY>low?(MouseY-low)/50:MouseY<high?(MouseY-high)/50:0;railTo=Math.Clamp(railTo+Math.Clamp(push,-1,1)*760*dt,0,Furthest);}
        double target=Rest(lens),height=Middle(lens),size=Family>=0&&t>.5?Glass+(drag.Held?3:0):0;double Across()=>Math.Clamp(MouseX+drag.OffsetX,Rest(0),Rest(Columns-1));double Down()=>Math.Clamp(MouseY+drag.OffsetY+rail.At,Line+20,Line+Shelf*(Shelves-1)+36);
        for(int n=0;n<4;n++)
        {
            double h=dt/4;lampX.Pull(goalX,s,d,h);lampY.Pull(goalY,s,d,h);lampPower+=(1-lampPower)*Math.Min(1,h*3.2);
            double before=rail.At;if(Panning)rail.Pull(railTo,900,60,h);else rail.Pull(railTo,130,21,h);
            if(Dragging){headY.At+=rail.At-before;tailY.At+=rail.At-before;target=Across();height=Down();}
            headX.Pull(target,150,19,h);headY.Pull(height,150,19,h);tailX.Pull(headX.At,62,13,h);tailY.Pull(headY.At,62,13,h);
            radius.Pull(size,120,14,h);squash.Pull(Math.Clamp((Math.Abs(headX.Speed)-Math.Abs(headY.Speed))*.0002,-.13,.13),260,11,h);
            for(int i=0;i<places.Length;i++){double dx=Rest(i)-headX.At,dy=Top(i)+28-headY.At,push=Math.Abs(dx)<36?0:Math.Sign(dx)*Nudge*Math.Exp(-Math.Pow((Math.Abs(dx)-Pitch)/60,2)-dy*dy/3600)*Math.Clamp(radius.At/Glass,0,1);places[i].Pull(Rest(i)+push,120,17,h);}
            for(int i=0;i<15;i++)lift[i]+=((Role>0&&Role==i?1:0)-lift[i])*Math.Min(1,h*16);
            mix+=((Role>0?1:0)-mix)*Math.Min(1,h*15);dark+=((Dark?1:0)-dark)*Math.Min(1,h*7);
        }
        if(Still)
        {
            rail.Put(railTo);if(Dragging){target=Across();height=Down();}
            lampX.Put(Inside?MouseX:Width/2);lampY.Put(Inside?MouseY:Height*.32);lampPower=1;headX.Put(target);tailX.Put(target);headY.Put(height);tailY.Put(height);radius.Put(Family>=0?Glass:0);squash.Put(0);mix=Role>0?1:0;dark=Dark?1:0;
            for(int i=0;i<places.Length;i++)places[i].Put(Rest(i)+(Family>=0&&i/Columns==lens/Columns&&Math.Abs(i-lens)==1?Nudge*(i-lens):0));
        }
        if(Role>0)Shown=Role;
    }

    // Which skins can be seen, each keeping one place in the picture array for as long as it stays in view.
    public IEnumerable<(int Skin,int Slot)> InView()
    {
        int first=FirstShelf*Columns;for(int i=first;i<Math.Min(first+Columns*(Visible+1),Skins.Count);i++)yield return(i,i%Slots);
    }
    private int FirstShelf=>Math.Max(0,(int)Math.Floor(rail.At/Shelf+.001));
    public const int Floats=(10+2*Slots+54+15)*4;
    private readonly float[] values=new float[Floats];
    // The layout of cbuffer Scene in Scene.hlsl.
    public float[] Constants(double scale,int cell)
    {
        var v=values;double t=Still?0:Clock,gap=Math.Sqrt(Math.Pow(headX.At-tailX.At,2)+Math.Pow(headY.At-tailY.At,2)),r=Math.Max(0,radius.At*Seen);
        void Put(int row,double a,double b,double c,double d){v[row*4]=(float)a;v[row*4+1]=(float)b;v[row*4+2]=(float)c;v[row*4+3]=(float)d;}
        Put(0,Width,Height,scale,dark);Put(1,t,Line-rail.At,1.4,mix);Put(2,30+(Still?0:9*Math.Sin(t*1.5)),wave<0||Still?1e5:(Clock-wave)*1500,cell,StateLine);
        Put(3,lampX.At,lampY.At,lampPower,Skins.Count);Put(4,headX.At,headY.At-rail.At,r,squash.At);Put(5,tailX.At,tailY.At-rail.At,gap<4?0:r*Math.Clamp(.8-gap/420,.16,.8),0);Put(6,origin.X,origin.Y,FirstShelf,Shelves);Put(7,Pitch,First,Shelf,Line);Put(8,Columns,Visible,StateAt(0),StatePitch);
        for(int i=0;i<Slots;i++)Put(9+i,-9999,-1,0,0);
        foreach(var (index,slot) in InView())
        {
            var skin=Skins[index];if(!skin.Ready)continue;bool sheet=skin.Kind==Skin.Sheet;var (x,y)=Place(index);
            Put(9+slot,x,skin.Kind,sheet?slot*3:Palette(skin,OldWish)*8+Palette(skin,Wish),Presence(y));Put(9+Slots+slot,skin.MiddleX,skin.MiddleY,sheet?skin.Hotspot[0]:0,sheet?skin.Hotspot[1]:0);
        }
        if(Strip.Kind==Skin.Sheet){var light=Strip.Colours[Colour].Light;Put(9+2*Slots,Channel(light,1),Channel(light,3),Channel(light,5),0);}else{var main=Palettes[Palette(Strip,Wish)];Put(9+2*Slots,main[16],main[17],main[18],0);}
        for(int i=0;i<6;i++)Palettes[i].CopyTo(v,(10+2*Slots)*4+36*i);
        for(int i=0;i<15;i++)
        {
            double x=StateAt(i),appear=Still?1:1-Math.Pow(1-Math.Clamp((Clock-.55-i*.028)/.5,0,1),3);bool reached=wave<0||Still||Math.Sqrt(Math.Pow(x-origin.X,2)+Math.Pow(StateLine-origin.Y,2))<(Clock-wave)*1500;
            Put(10+2*Slots+54+i,lift[i],appear,reached?1:0,x);
        }
        return v;
    }
}
