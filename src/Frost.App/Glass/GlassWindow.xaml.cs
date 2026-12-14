using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shell;
using System.Windows.Threading;
using Microsoft.Win32;
using Frost.Core;

namespace Frost.App.Glass;

// The words either side of a slider's number, and how far its line is drawn.
public sealed class Amount(string name,string unit):INotifyPropertyChanged
{
    private double filled;
    public string Name=>name;
    public string Unit=>unit;
    public double Filled{get=>filled;set{filled=value;PropertyChanged?.Invoke(this,new(nameof(Filled)));}}
    public event PropertyChangedEventHandler? PropertyChanged;
}

// The one window: pick a style by moving the glass, a colour by its dot. Every choice goes to Windows at once.
public partial class GlassWindow:Window
{
    [DllImport("dwmapi.dll")] private static extern int DwmSetWindowAttribute(IntPtr window,int attribute,ref int value,int size);
    // One-millisecond sleeps while drawing, so waiting for the graphics card does not keep a processor core busy.
    [DllImport("winmm.dll")] private static extern uint timeBeginPeriod(uint milliseconds);
    [DllImport("winmm.dll")] private static extern uint timeEndPeriod(uint milliseconds);
    private const int Lens=512,LensArt=390;
    private static readonly int[] Sizes=[48,64,96];
    private readonly StudioService studio;
    private readonly bool rehearsal;
    private readonly GlassArt art=new();
    private readonly List<RadioButton> families=new(),colours=new();
    private readonly List<Button> states=new();
    private readonly DispatcherTimer commit,quiet;
    private readonly GlassScene scene;
    private readonly List<Skin> skins;
    private GlassDevice? device;
    private bool loading,closed,attached,startsWithWindows,applying,again,skip,marking,asleep;
    private int clickMode,cell,hovered=-1;
    private (Skin?,int,int) stripKey;
    private (Skin?,int,int,int) lensKey;
    private readonly (Skin?,int,int)[] slotKeys=new (Skin?,int,int)[GlassScene.Slots];
    private Skin? dotsOf;
    private readonly int[] liveFrames=[-1,-1];
    private double quality=1,slow,counted;
    private TimeSpan last=TimeSpan.MinValue;
    private DateTime awake=DateTime.UtcNow;
    internal GlassScene Stage=>scene;
    internal int Dots=>scene.Strip.Colours.Count>1?colours.Count:0;
    internal double Sharpness{get;set;}=1;
    public event Action<Exception>? Failed;

    // A rehearsal shows and moves everything but never touches Windows; the visual checks use it.
    public GlassWindow(StudioService studio,bool rehearsal=false,string? moreSkins=null)
    {
        this.studio=studio;this.rehearsal=rehearsal;InitializeComponent();
        skins=Skin.Load(new[]{Path.Combine(AppContext.BaseDirectory,"Catalog","skins"),moreSkins??""}.Where(p=>p.Length>0),id=>studio.Catalog.Themes.Any(t=>t.Id==id));
        var (family,colour)=Current();scene=new(skins,family,colour??RememberedColour(),SystemIsDark()){Still=!SystemParameters.ClientAreaAnimation};
        for(int i=0;i<skins.Count;i++)
        {
            int index=i;var item=new RadioButton{Style=(Style)FindResource("Family"),Content=skins[i].Name,Tag=skins[i].Note,GroupName="family",RenderTransform=new TranslateTransform()};
            AutomationProperties.SetName(item,skins[i].Name+"，"+skins[i].Note);Canvas.SetLeft(item,-GlassScene.Pitch/2);Canvas.SetTop(item,-24);item.MouseEnter+=(_,_)=>{hovered=index;Describe();};item.MouseLeave+=(_,_)=>{if(hovered==index)hovered=-1;Describe();};item.Checked+=(_,_)=>{if(!marking)PickFamily(index);};families.Add(item);FamilyRow.Children.Add(item);
        }
        for(int i=0;i<15;i++)
        {
            int index=i;var state=new Button{Style=(Style)FindResource("Plain"),Width=62,Height=72,IsTabStop=i==0};AutomationProperties.SetName(state,GlassScene.RoleNames[i]);Canvas.SetLeft(state,95+62*i);Canvas.SetTop(state,512);
            state.MouseEnter+=(_,_)=>ShowRole(index);state.MouseLeave+=(_,_)=>ShowRole(0);
            state.GotKeyboardFocus+=(_,_)=>{if(InputManager.Current.MostRecentInputDevice is KeyboardDevice)ShowRole(index);};state.LostKeyboardFocus+=(_,_)=>ShowRole(0);states.Add(state);StateRow.Children.Add(state);
        }
        Roving(FamilyRow,()=>families.Cast<Control>().ToList(),PickFamily,GlassScene.Columns);Roving(ColourRow,()=>colours.Cast<Control>().ToList(),PickColour);Roving(StateRow,()=>states.Cast<Control>().ToList(),_=>{});
        LengthSlider.Tag=new Amount("拖尾","像素");DurationSlider.Tag=new Amount("停留","毫秒");
        commit=new(){Interval=TimeSpan.FromMilliseconds(180)};commit.Tick+=(_,_)=>{commit.Stop();_=Commit();};
        quiet=new(){Interval=TimeSpan.FromSeconds(6)};quiet.Tick+=(_,_)=>{quiet.Stop();Message.Text="";};
        foreach(var slider in new[]{LengthSlider,DurationSlider}){slider.ValueChanged+=AmountChanged;slider.SizeChanged+=(_,_)=>Measure(slider);Scrub(slider);}
        Refresh();
        _=Task.Run(()=>{foreach(var skin in skins.OrderBy(s=>Math.Abs(skins.IndexOf(s)-Math.Max(0,family))))try{skin.Prepare();}catch(Exception ex){Storage.Log("Skin picture: "+skin.Id+": "+ex.Message);}});

        Table.PreviewMouseMove+=(_,e)=>{var p=e.GetPosition(Table);scene.MouseX=p.X;scene.MouseY=p.Y;scene.Inside=true;scene.Drag(p.X,p.Y);Wake();};PreviewKeyDown+=(_,_)=>Wake();
        Table.MouseLeave+=(_,_)=>{if(!Table.IsMouseCaptured)scene.Inside=false;};
        Table.PreviewMouseLeftButtonDown+=(_,e)=>{var p=e.GetPosition(Table);bool glass=scene.OverGlass(p.X,p.Y);if(!glass&&!scene.PanStart(p.X,p.Y))return;if(!Table.CaptureMouse()){scene.Cancel();return;}if(glass)scene.Grab(p.X,p.Y);e.Handled=true;};
        Table.PreviewMouseWheel+=(_,e)=>{Wake();if(scene.Furthest>0&&e.GetPosition(Table).Y<505){scene.Turn(-Math.Sign(e.Delta));e.Handled=true;}};
        Table.PreviewMouseLeftButtonUp+=(_,e)=>{if(!Table.IsMouseCaptured)return;var p=e.GetPosition(Table);int chosen=scene.Release(p.X,p.Y);Table.ReleaseMouseCapture();if(chosen>=0)PickFamily(chosen);e.Handled=true;};
        Table.LostMouseCapture+=(_,e)=>{if(e.OriginalSource!=Table)return;scene.Cancel();scene.Inside=Table.IsMouseOver;};
        Table.MouseLeftButtonDown+=(_,e)=>{if(e.ButtonState==MouseButtonState.Pressed)DragMove();};

        SourceInitialized+=(_,_)=>Dress();DpiChanged+=(_,_)=>Fit();IsVisibleChanged+=(_,_)=>Run();StateChanged+=(_,_)=>Run();Activated+=(_,_)=>{Wake();if(!applying&&!commit.IsEnabled&&!rehearsal)Refresh();};
        Closing+=(_,e)=>{if(!rehearsal&&System.Windows.Application.Current is App{Exiting:false}){e.Cancel=true;Hide();}};Closed+=(_,_)=>Release();
        SystemEvents.UserPreferenceChanged+=PreferenceChanged;
    }

    // ---- what Windows is using now
    private (int Family,string? Colour) Current()
    {
        var id=studio.State.Applied.CursorThemeId;int at=skins.FindIndex(s=>s.Colours.Any(c=>c.Theme==id));if(at<0)return(-1,null);
        // A skin with a single colour says nothing about the colour wanted for the others.
        return(at,skins[at].Colours.Count>1?skins[at].Colours.First(c=>c.Theme==id).Id:null);
    }
    private static string ColourFile=>Path.Combine(Storage.Root,"glass-colour.json");
    private static string RememberedColour(){try{return File.Exists(ColourFile)?System.Text.Json.JsonSerializer.Deserialize<string>(File.ReadAllText(ColourFile))??"klein":"klein";}catch(Exception ex){Storage.Log("Colour: "+ex.Message);return "klein";}}
    public void Refresh()
    {
        loading=true;
        try
        {
            var (family,colour)=Current();if(family!=scene.Family)scene.Pick(family);if(colour!=null&&colour!=scene.Wish)scene.Tint(colour,560,30);
            var effects=studio.State.Applied.Effects;
            if(family>=0){LengthSlider.Value=effects.TrailEnabled?effects.Length:0;DurationSlider.Value=effects.Duration;clickMode=effects.ClickEffect=="off"||!effects.ClickHalo?2:effects.ClickEffect=="ring"?1:0;}
            else if(studio.State.Applied.CursorThemeId!="system")Say("现在用的是另一套指针，挑一款就会换过来");
            startsWithWindows=StartupRegistration.Starts(Environment.ProcessPath!);Mark();
        }
        finally{loading=false;}
    }
    private void Mark()
    {
        Wake();        marking=true;
        ShowDots();for(int i=0;i<skins.Count;i++){families[i].IsChecked=i==scene.Family;families[i].IsTabStop=i==Math.Max(0,scene.Family);}
        for(int i=0;i<colours.Count;i++){colours[i].IsChecked=i==scene.Colour;colours[i].IsTabStop=i==scene.Colour;}
        marking=false;Describe();foreach(var control in new Control[]{LengthSlider,DurationSlider,ClickButton}){control.IsEnabled=scene.Family>=0;control.Opacity=scene.Family>=0?1:.35;}
        ColourName.Text=scene.Strip.Colours[scene.Colour].Name;
        Phrase(ClickButton,"点击",clickMode switch{1=>"圆环",2=>"关",_=>scene.Strip.Click});Phrase(SizeButton,"大小",Native.CursorSize().ToString());Phrase(StartupButton,"开机启动",startsWithWindows?"开":"关");
        RestoreButton.IsEnabled=scene.Family>=0||studio.State.Applied.CursorThemeId!="system";RestoreButton.Content=RestoreButton.IsEnabled?"还原 Windows 指针":"正在用原来的指针";
    }
    // The dots belong to the skin: as many as it has colours, and none at all for a skin with one.
    private void ShowDots()
    {
        var skin=scene.Strip;if(skin==dotsOf)return;bool same=dotsOf!=null&&dotsOf.Colours.Select(c=>(c.Id,c.Light,c.Dark,c.Name)).SequenceEqual(skin.Colours.Select(c=>(c.Id,c.Light,c.Dark,c.Name)));dotsOf=skin;if(same)return;
        colours.Clear();ColourRow.Children.Clear();
        for(int i=0;i<skin.Colours.Count;i++)
        {
            int index=i;var ink=skin.Colours[i];var face=new LinearGradientBrush{StartPoint=new(0,.27),EndPoint=new(1,.73)};
            foreach(var (hex,at) in new[]{(ink.Light,0d),(ink.Light,.5),(ink.Dark,.5),(ink.Dark,1d)})face.GradientStops.Add(new((Color)ColorConverter.ConvertFromString(hex),at));
            var dot=new RadioButton{Style=(Style)FindResource("Colour"),Background=face,GroupName="colour"};AutomationProperties.SetName(dot,ink.Name);dot.Checked+=(_,_)=>{if(!marking)PickColour(index);};colours.Add(dot);ColourRow.Children.Add(dot);
        }
        var row=(UIElement)ColourRow.Parent;bool shown=skin.Colours.Count>1;row.IsEnabled=shown;row.IsHitTestVisible=shown;row.BeginAnimation(OpacityProperty,new DoubleAnimation(shown?0:row.Opacity,shown?1:0,TimeSpan.FromMilliseconds(scene.Still?0:260)));
    }
    private static void Phrase(Button button,string label,string value)
    {
        var text=new TextBlock();text.Inlines.Add(new Run(label+"  "));var strong=new Run(value){FontWeight=FontWeights.Medium};strong.SetResourceReference(TextElement.ForegroundProperty,"Ink");text.Inlines.Add(strong);
        button.Content=text;AutomationProperties.SetName(button,label+"，"+value);
    }
    // One line for the style under the mouse, or else the one in use.
    private void Describe(){int at=hovered>=0?hovered:scene.Family;Note.Text=at<0?"":skins[at].Name+"　"+skins[at].Note;}
    private void Say(string text,bool stay=false){Message.Text=text;quiet.Stop();if(!stay)quiet.Start();}

    // ---- choices
    internal void PickFamily(int family)
    {
        if(family==scene.Family){Mark();return;}
        scene.Pick(family);var motion=studio.Catalog.Find(scene.Strip.Colours[scene.Colour].Theme).Motion;
        loading=true;LengthSlider.Value=motion?.Length??150;DurationSlider.Value=motion?.Duration??300;clickMode=0;loading=false;Mark();Later();
    }
    internal void PickColour(int colour)
    {
        if(colour==scene.Colour){Mark();return;}
        var at=colours[colour].TranslatePoint(new Point(14,14),Table);scene.Tint(scene.Strip.Colours[colour].Id,at.X,at.Y);if(!rehearsal)Storage.Write(ColourFile,scene.Wish);Mark();if(scene.Family>=0)Later();
    }
    internal void ShowRole(int role)
    {
        if(scene.Dragging)return;scene.Role=role;if(role>0){StateName.Text=GlassScene.RoleNames[role];((TranslateTransform)StateName.RenderTransform).X=66+62*role;}
        StateName.BeginAnimation(OpacityProperty,new DoubleAnimation(role>0?1:0,TimeSpan.FromMilliseconds(scene.Still?0:150)));
    }
    private void AmountChanged(object sender,RoutedPropertyChangedEventArgs<double> e){Measure((Slider)sender);if(!loading&&scene.Family>=0)Later();}
    private static void Measure(Slider slider){if(slider.Tag is Amount amount)amount.Filled=slider.ActualWidth*(slider.Value-slider.Minimum)/(slider.Maximum-slider.Minimum);}
    private void ClickCycled(object sender,RoutedEventArgs e){clickMode=(clickMode+1)%3;Mark();Later();}
    private static string SizeBefore=>Path.Combine(Storage.Root,"cursor-size-before.json");
    private void SizeCycled(object sender,RoutedEventArgs e)
    {
        int now=Native.CursorSize(),next=Sizes.FirstOrDefault(s=>s>now,Sizes[0]);
        try{if(!rehearsal){if(!File.Exists(SizeBefore))Storage.Write(SizeBefore,now);Native.SetCursorSize(next);}Mark();}catch(Exception ex){Fail("没能改大小",ex);}
    }
    private void StartupToggled(object sender,RoutedEventArgs e)
    {
        try
        {
            if(rehearsal)startsWithWindows=!startsWithWindows;else{StartupRegistration.Set(!startsWithWindows,Environment.ProcessPath!);startsWithWindows=StartupRegistration.Starts(Environment.ProcessPath!);}
            Mark();
        }
        catch(Exception ex){Fail("没能改开机启动",ex);}
    }
    private async void RestoreClicked(object sender,RoutedEventArgs e)=>await Restore();
    internal async Task Restore()
    {
        commit.Stop();again=false;while(applying)await Task.Delay(30);
        applying=true;
        try
        {
            if(rehearsal){scene.Pick(-1);Mark();}else
            {
                // Windows' own pointers come back whole: the size from before and no trail behind them.
                await Task.Run(()=>{studio.RestoreOriginal();studio.SetEffectsEnabled(false);if(File.Exists(SizeBefore)){Native.SetCursorSize(int.Parse(File.ReadAllText(SizeBefore)));File.Delete(SizeBefore);}});
                ((App)System.Windows.Application.Current).RefreshTray();Refresh();
            }
            Say("已经换回你原来的指针，挑一款就能再换上");
        }
        catch(Exception ex){Refresh();Fail("没能还原",ex);}
        finally{applying=false;}
    }
    private void Fail(string what,Exception ex){Storage.Log(ex.ToString());Say(what+"："+ex.Message,true);}

    private void Later(){commit.Stop();commit.Start();}
    internal StudioConfiguration Wanted()
    {
        var next=studio.State.Applied.Clone();next.CursorThemeId=scene.Strip.Colours[scene.Colour].Theme;next.CursorPackageSha256=null;var s=next.Effects;if(Current().Family<0)s.Enabled=true;
        studio.Catalog.Find(next.CursorThemeId).Motion?.Apply(s);s.TrailEnabled=LengthSlider.Value>=1;s.Length=Math.Max(10,Math.Round(LengthSlider.Value));s.Duration=Math.Round(DurationSlider.Value);
        if(clickMode==1){s.ClickEffect="ring";s.ClickRadius=26;}else if(clickMode==2){s.ClickEffect="off";s.ClickHalo=false;}
        return next;
    }
    // Checking and registering fifteen files takes long enough to be felt, so it runs beside the animation, one at a time.
    private async Task Commit()
    {
        if(scene.Family<0||rehearsal)return;if(applying){again=true;return;}
        applying=true;
        try{do{again=false;var next=Wanted();await Task.Run(()=>studio.Apply(next));}while(again&&scene.Family>=0);Message.Text="";((App)System.Windows.Application.Current).RefreshTray();Mark();}
        catch(Exception ex){Refresh();Fail("没能换上",ex);}
        finally{applying=false;}
    }

    // ---- keyboard and sliders
    private static void Roving(Panel owner,Func<List<Control>> all,Action<int> chosen,int columns=1)=>owner.PreviewKeyDown+=(_,e)=>
    {
        var items=all();int step=e.Key switch{Key.Right=>1,Key.Left=>-1,Key.Down=>columns,Key.Up=>-columns,_=>0},at=items.FindIndex(i=>i.IsKeyboardFocusWithin);if(step==0||at<0)return;
        int next=at+step;if(columns>1&&Math.Abs(step)>1){if(next<0||next>=items.Count&&at/columns==(items.Count-1)/columns){e.Handled=true;return;}next=Math.Min(next,items.Count-1);}next=(next+items.Count)%items.Count;for(int i=0;i<items.Count;i++)items[i].IsTabStop=i==next;chosen(next);items[next].Focus();e.Handled=true;
    };
    private static void Scrub(Slider slider)
    {
        void Move(MouseEventArgs e){double raw=slider.Minimum+Math.Clamp(e.GetPosition(slider).X/slider.ActualWidth,0,1)*(slider.Maximum-slider.Minimum);slider.Value=Math.Round(raw/10)*10;}
        slider.PreviewMouseLeftButtonDown+=(_,e)=>{slider.Focus();slider.CaptureMouse();Move(e);e.Handled=true;};
        slider.PreviewMouseMove+=(_,e)=>{if(slider.IsMouseCaptured)Move(e);};
        slider.PreviewMouseLeftButtonUp+=(_,e)=>{if(slider.IsMouseCaptured){slider.ReleaseMouseCapture();e.Handled=true;}};
        slider.PreviewMouseWheel+=(_,e)=>{slider.Value+=Math.Sign(e.Delta)*slider.SmallChange;e.Handled=true;};
    }

    // ---- window
    private void MinimizeClicked(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
    private void CloseClicked(object sender,RoutedEventArgs e)=>Close();
    private void Dress()
    {
        WindowChrome.SetWindowChrome(this,new WindowChrome{CaptionHeight=0,ResizeBorderThickness=new(0),GlassFrameThickness=new(0,0,0,1),UseAeroCaptionButtons=false,CornerRadius=new(0)});
        int corner=2;DwmSetWindowAttribute(new WindowInteropHelper(this).Handle,33,ref corner,4);Fit();Paint(false);
    }
    private static bool SystemIsDark(){using var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Themes\Personalize");return key?.GetValue("AppsUseLightTheme") is int light&&light==0;}
    private void PreferenceChanged(object sender,UserPreferenceChangedEventArgs e)=>Dispatcher.BeginInvoke(()=>{if(closed||rehearsal)return;scene.Still=!SystemParameters.ClientAreaAnimation;bool dark=SystemIsDark();if(dark!=scene.Dark)SetDark(dark);});
    internal void SetDark(bool dark){Wake();scene.Dark=dark;Paint(!scene.Still&&!rehearsal);}
    private void Paint(bool smooth)
    {
        foreach(var (key,light,dark) in new[]{("Ink","#16171A","#ECEAE6"),("Soft","#5D6066","#8E9094"),("Ground","#D6D7D9","#111214")})
        {
            var to=(Color)ColorConverter.ConvertFromString(scene.Dark?dark:light);var brush=new SolidColorBrush(smooth?((SolidColorBrush)Resources[key]).Color:to);
            if(smooth)brush.BeginAnimation(SolidColorBrush.ColorProperty,new ColorAnimation(to,TimeSpan.FromMilliseconds(420)));Resources[key]=brush;
        }
        var handle=new WindowInteropHelper(this).Handle;if(handle!=IntPtr.Zero){int flag=scene.Dark?1:0;DwmSetWindowAttribute(handle,20,ref flag,4);}
    }
    // Smaller screens get the whole window smaller rather than a cut one.
    private void Fit()
    {
        double scale=1;var info=new Native.MonitorInfo{Size=Marshal.SizeOf<Native.MonitorInfo>(),Device=""};
        if(Native.GetMonitorInfo(Native.MonitorFromWindow(new WindowInteropHelper(this).Handle,2),ref info)){double dpi=VisualTreeHelper.GetDpi(this).DpiScaleX;scale=Math.Min(1,Math.Min(info.Work.Width/dpi/1140,info.Work.Height/dpi/740));}
        Table.LayoutTransform=scale<1?new ScaleTransform(scale,scale):Transform.Identity;Width=GlassScene.Width*scale;Height=GlassScene.Height*scale;
    }

    // ---- drawing
    private void Run()
    {
        bool wanted=IsVisible&&WindowState!=WindowState.Minimized&&!closed&&!rehearsal&&!asleep;if(wanted==attached)return;attached=wanted;last=TimeSpan.MinValue;
        if(wanted){awake=DateTime.UtcNow;timeBeginPeriod(1);CompositionTarget.Rendering+=Tick;}else{CompositionTarget.Rendering-=Tick;timeEndPeriod(1);}
    }
    internal static void ShortSleeps(bool on){if(on)timeBeginPeriod(1);else timeEndPeriod(1);}
    private void Wake(){awake=DateTime.UtcNow;if(asleep){asleep=false;Run();}}
    private void Tick(object? sender,EventArgs e)
    {
        var now=((RenderingEventArgs)e).RenderingTime;if(now==last)return;
        // Left alone, the picture runs at half rate and after a minute holds still until the mouse, a key or a change wakes it.
        double idle=(DateTime.UtcNow-awake).TotalSeconds;if(idle>60){asleep=true;Run();return;}
        bool resting=!scene.Inside&&idle>3;if(resting&&(skip=!skip))return;
        double passed=last==TimeSpan.MinValue?.016:(now-last).TotalSeconds;last=now;
        try{Frame(passed);}
        catch(Exception ex){Storage.Log("Glass window: "+ex);Picture.Source=null;device?.Dispose();device=null;asleep=true;Run();Failed?.Invoke(ex);return;}
        if(passed>.2||resting)return;counted++;if(passed>.024)slow++;if(counted>=60){if(slow>30&&quality>.5)quality=Math.Max(.5,quality*.8);counted=slow=0;}
    }
    internal void Frame(double seconds)
    {
        scene.Step(seconds);for(int i=0;i<skins.Count;i++){var (x,y)=scene.Place(i);var move=(TranslateTransform)families[i].RenderTransform;move.X=x;move.Y=y;double seen=GlassScene.Presence(y);families[i].Opacity=seen;families[i].IsHitTestVisible=seen>.5;}
        if(scene.Furthest>0){double all=Bar.ActualHeight,part=all*GlassScene.Visible*GlassScene.Shelf/(GlassScene.Visible*GlassScene.Shelf+scene.Furthest);Thumb.Height=part;((TranslateTransform)Thumb.RenderTransform).Y=(all-part)*Math.Clamp(scene.Scrolled/scene.Furthest,0,1);Bar.Opacity=1;}
        if(device?.Lost==true){Picture.Source=null;device.Dispose();device=null;}
        if(device==null)
        {
            var made=device=new(Embedded("Scene.vs"),Embedded("Scene.ps"),GlassScene.Floats*4);made.Image.IsFrontBufferAvailableChanged+=(_,_)=>{if(made==device&&made.Image.IsFrontBufferAvailable)made.Attach();};
            made.SizeArt(Lens);made.SizeObjects(Skin.Kept,GlassScene.Slots*3);Picture.Source=made.Image;stripKey=default;lensKey=default;Array.Clear(slotKeys);cell=0;
        }
        double full=VisualTreeHelper.GetDpi(this).DpiScaleX*(Table.LayoutTransform is ScaleTransform fit?fit.ScaleX:1),scale=Math.Max(.5,(rehearsal?Math.Max(full,Sharpness):full)*quality);
        device.Resize((int)Math.Round(GlassScene.Width*scale),(int)Math.Round(GlassScene.Height*scale));
        int wanted=2*(int)Math.Round(46*scale);if(wanted!=cell){cell=wanted;device.SizeAtlas(cell);stripKey=default;}
        Objects();Strip();Magnified();device.Draw(scene.Constants(scale,cell));
    }
    // Skins drawn from pictures take a place in the array while they are in view.
    private void Objects()
    {
        foreach(var (index,slot) in scene.InView())
        {
            var skin=skins[index];if(skin.Kind!=Skin.Sheet||skin.Pictures is not {} pictures)continue;int now=skin.Find(scene.Wish),before=scene.WaveRunning?skin.Find(scene.OldWish):now;var key=(skin,now,before);if(slotKeys[slot]==key)continue;slotKeys[slot]=key;
            device!.UploadObject(pictures[before*2],Skin.Kept,slot*3);device.UploadObject(pictures[now*2],Skin.Kept,slot*3+1);device.UploadObject(pictures[now*2+1],Skin.Kept,slot*3+2);
        }
    }
    private void Strip()
    {
        var key=(scene.Strip,scene.OldColour,scene.Colour);double now=scene.Still?0:scene.Clock;bool all=key!=stripKey;stripKey=key;
        for(int i=0;i<15;i++)
        {
            bool moves=GlassArt.Moves(i);int frame=moves?art.Frame(scene.Strip,i,now):0;if(!all&&(!moves||liveFrames[i-3]==frame))continue;if(moves)liveFrames[i-3]=frame;
            device!.UploadCell(art.Pixels(scene.Strip,i,scene.Colour,cell,frame),cell,i,1);if(all||scene.WaveRunning)device.UploadCell(art.Pixels(scene.Strip,i,scene.OldColour,cell,frame),cell,i,0);
        }
    }
    private void Magnified()
    {
        if(scene.Mix<.004)return;int frame=GlassArt.Moves(scene.Shown)?art.Frame(scene.Strip,scene.Shown,scene.Still?0:scene.Clock):0;var key=(scene.Strip,scene.Shown,scene.Colour,frame);if(key==lensKey)return;lensKey=key;
        device!.UploadArt(art.Pixels(scene.Strip,scene.Shown,scene.Colour,LensArt,frame),LensArt);
    }
    private static byte[] Embedded(string name){using var stream=typeof(GlassWindow).Assembly.GetManifestResourceStream(name)??throw new FileNotFoundException(name);var bytes=new byte[stream.Length];stream.ReadExactly(bytes);return bytes;}
    private void Release()
    {
        if(closed)return;closed=true;commit.Stop();quiet.Stop();Run();SystemEvents.UserPreferenceChanged-=PreferenceChanged;Picture.Source=null;device?.Dispose();device=null;art.Clear();
    }
    public void DisposeResources()=>Release();
}
