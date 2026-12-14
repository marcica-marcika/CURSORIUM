using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Frost.Core;

namespace Frost.App.Glass;

// Pictures of the glass window in fixed states, stepped by hand. A rehearsal: Windows is never changed.
internal static class GlassVerification
{
    private const double Beat=1/60d;
    public static async Task Run(App app,StudioService studio,string[] args)
    {
        string output=Path.GetFullPath(args[Array.IndexOf(args,"--glass-review")+1]);Directory.CreateDirectory(output);int code=1;GlassWindow? window=null;
        var before=System.Text.Json.JsonSerializer.Serialize(new ThemeService().Snapshot().Cursors);int size=Native.CursorSize();var notes=new Dictionary<string,object>();
        GlassScene stage=null!;
        void Check(bool value,string name){notes[name]=value;if(!value)throw new InvalidOperationException(name);}
        void Pass(double seconds){for(double t=0;t<seconds;t+=Beat)window!.Frame(Beat);}
        void Mouse(double x,double y){stage.MouseX=x;stage.MouseY=y;stage.Inside=true;}
        async Task Shot(string name){await Task.Delay(450);window!.Frame(0);window.UpdateLayout();Save(window,Path.Combine(output,name+".png"));}
        void Open(string? more){window?.Close();window=new(studio,true,more){ShowActivated=false,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.Manual,Left=-4000,Top=0,Sharpness=2};window.Show();stage=window.Stage;stage.Still=false;}
        try
        {
            Open(null);window!.SetDark(true);window.PickFamily(0);Mouse(560,118);Pass(4);await Shot("dark-hand-klein");
            window.SetDark(false);Pass(1);await Shot("light-hand-klein");
            window.PickFamily(1);window.PickColour(2);Mouse(300,150);Pass(2);await Shot("light-fold-cinnabar");
            window.SetDark(true);window.PickFamily(2);window.PickColour(3);Pass(2);await Shot("dark-float-turquoise");
            window.PickFamily(3);window.PickColour(1);Pass(2);await Shot("dark-eclipse-mono");
            window.PickFamily(4);window.PickColour(4);Pass(2);await Shot("dark-edge-champagne");
            window.PickFamily(5);Mouse(560,118);Pass(2);await Wait(stage);Pass(1);await Shot("dark-song");Check(window.Dots==2&&window.Wanted().CursorThemeId=="song-ink","Song comes in ink and white");window.PickColour(1);Pass(2);await Shot("dark-song-white");Check(window.Wanted().CursorThemeId=="song-white","white Song applies its own theme");
            window.ShowRole(3);Pass(1);await Shot("dark-song-state-busy");window.ShowRole(0);window.SetDark(false);Pass(1);await Shot("light-song");window.SetDark(true);
            foreach(var (at,theme,dots) in new[]{(6,"wire-steel",0),(7,"pin-red",0),(8,"bit-bw",0),(9,"tangram-wood",0),(10,"swallow-ink",2),(11,"scissors-coral",0),(12,"fan-plum",0),(13,"nib-gold",0),(14,"fishbone-bone",0),(15,"breton-navy",0),(16,"rings-oak",0),(17,"finder-white",0),(18,"metro-lines",0),(19,"key-patina",0),(20,"slab-butter",0),(21,"code-bright",0),(22,"term-green",0),(23,"neuron-orange",0),(24,"chat-blue",0),(25,"chip-gold",0),(26,"bug-lime",0)})
            {
                window.PickFamily(at);window.PickColour(0);Mouse(560,118);Pass(2.5);await Shot("dark-"+theme);Check(window.Dots==dots&&window.Wanted().CursorThemeId==theme,theme+" applies its own theme");studio.Validate(window.Wanted());
                window.SetDark(false);Pass(1);await Shot("light-"+theme);window.SetDark(true);window.ShowRole(3);Pass(1);await Shot("busy-"+theme);window.ShowRole(0);Pass(.5);
            }
            window.PickFamily(4);Pass(3);
            window.ShowRole(1);Mouse(188,548);Pass(1);await Shot("dark-edge-state-link");
            window.ShowRole(3);Pass(1);await Shot("dark-edge-state-busy");window.ShowRole(0);Pass(.6);
            window.PickColour(0);Pass(.28);await Shot("dark-wave");Pass(1);
            Mouse(560,108);stage.Grab(560,108);for(int i=0;i<=24;i++){double x=560-232*i/24d,y=108+146*i/24d;Mouse(x,y);stage.Drag(x,y);window.Frame(Beat);}await Shot("dark-drag");
            window.PickFamily(stage.Release(328,254));Pass(2);Check(stage.Family==11,"the glass lands where it is let go");
            Check(stage.Skins.Count==27&&stage.Furthest==0&&stage.InView().Count()==27,"all twenty-seven skins are in view without scrolling");
            await window.Restore();Pass(2);await Shot("dark-restored");
            window.PickFamily(0);window.SetDark(false);Pass(2);stage.Still=true;Pass(.1);await Shot("light-still");stage.Still=false;
            studio.Validate(window.Wanted());

            // More skins than fit, made up for this check: one with a single colour, one with two, drawn from pictures alone.
            var more=Path.Combine(output,"skins");MakeSkins(more);Open(more);window.SetDark(true);window.PickFamily(0);window.PickColour(3);await Wait(stage);Mouse(700,120);Pass(3);await Shot("rail-start");
            Check(stage.Skins.Count==31&&stage.Furthest==146,"thirty-one skins take a fourth shelf");
            stage.Turn(1);Pass(.12);await Shot("rail-moving");Pass(2);await Shot("rail-scrolled-past-the-glass");
            window.PickFamily(27);Mouse(420,130);Pass(2);await Shot("rail-single-colour");Check(window.Dots==0&&window.Wanted().CursorThemeId=="obsidian","a skin with one colour shows no dots and applies its own theme");
            window.ShowRole(3);Pass(.6);await Shot("rail-single-colour-busy");window.ShowRole(0);Pass(.5);
            window.SetDark(false);Pass(1);await Shot("rail-single-colour-light");window.SetDark(true);
            window.PickFamily(28);Pass(2);await Shot("rail-two-colours");Check(window.Dots==2,"a skin with two colours shows two dots");
            window.PickFamily(2);Pass(2);Check(window.Dots==6&&stage.Wish=="turquoise"&&window.Wanted().CursorThemeId=="float-turquoise","the colour chosen earlier is kept for the others");
            var grip=stage.Place(2);Mouse(grip.X,110);stage.Grab(grip.X,110);for(double y=110;y<515;y+=14){double x=grip.X+(y-110)*.3;Mouse(x,y);stage.Drag(x,y);window.Frame(Beat);}Pass(4);await Shot("rail-drag-at-the-end");
            window.PickFamily(stage.Release(stage.MouseX,stage.MouseY));Pass(2);Check(stage.Family==30,"dragging to the bottom reaches the last shelf");await Shot("rail-end");
            Check(stage.PanStart(600,200),"the shelves can be pulled");for(double y=200;y<420;y+=20){Mouse(600,y);stage.Drag(600,y);window.Frame(Beat);}Check(stage.Release(600,420)==-1&&stage.Family==30,"pulling the shelves does not choose anything");Pass(2);await Shot("rail-pulled");

            window.SetDark(false);window.PickFamily(0);Pass(2);GlassWindow.ShortSleeps(true);var watch=Stopwatch.StartNew();for(int i=0;i<120;i++)window.Frame(Beat);notes["frameMilliseconds"]=Math.Round(watch.Elapsed.TotalMilliseconds/120,2);notes["pixels"]="2240x1440";
            watch.Restart();window.PickFamily(3);window.PickColour(5);window.Frame(Beat);notes["newColourMilliseconds"]=Math.Round(watch.Elapsed.TotalMilliseconds,1);
            double worst=0;window.ShowRole(3);for(int i=0;i<120;i++){watch.Restart();window.Frame(Beat);worst=Math.Max(worst,watch.Elapsed.TotalMilliseconds);}notes["worstBusyFrameMilliseconds"]=Math.Round(worst,1);
            worst=0;window.ShowRole(0);stage.Turn(1);for(int i=0;i<120;i++){watch.Restart();window.Frame(Beat);worst=Math.Max(worst,watch.Elapsed.TotalMilliseconds);}notes["worstRailFrameMilliseconds"]=Math.Round(worst,1);
            GlassWindow.ShortSleeps(false);Check(before==System.Text.Json.JsonSerializer.Serialize(new ThemeService().Snapshot().Cursors)&&size==Native.CursorSize(),"windowsUntouched");notes["passed"]=true;code=0;
        }
        catch(Exception ex){notes["passed"]=false;notes["error"]=ex.ToString();}
        Storage.Write(Path.Combine(output,"glass-review.json"),notes);window?.Close();app.ExitApp(code);
    }
    private static async Task Wait(GlassScene stage){for(int i=0;i<200&&stage.Skins.Any(s=>!s.Ready);i++)await Task.Delay(25);if(stage.Skins.Any(s=>!s.Ready))throw new TimeoutException("Skin pictures");}
    private static void Save(GlassWindow window,string path)
    {
        var table=(FrameworkElement)window.FindName("Table");var image=new RenderTargetBitmap((int)Math.Round(table.ActualWidth*2),(int)Math.Round(table.ActualHeight*2),192,192,PixelFormats.Pbgra32);image.Render(table);Write(image,path);
    }
    private static void Write(BitmapSource image,string path){Directory.CreateDirectory(Path.GetDirectoryName(path)!);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));using var file=File.Create(path);encoder.Save(file);}

    private static void MakeSkins(string root)
    {
        if(Directory.Exists(root))Directory.Delete(root,true);
        // A lacquer drop: round-shouldered, one red, with a fold of light painted on.
        void Drop(DrawingContext dc,string light,string dark,double turn=0)
        {
            var body=Geometry.Parse("M12,8 C30,14 50,24 50,40 C50,50 42,56 33,56 C18,56 13,30 12,8 Z");var brush=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(light),(Color)ColorConverter.ConvertFromString(dark),55);
            dc.PushTransform(new RotateTransform(turn,32,32));dc.DrawGeometry(brush,null,body);dc.DrawGeometry(null,new Pen(new SolidColorBrush(Color.FromArgb(150,255,255,255)),1.4){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},Geometry.Parse("M17,18 C19,32 24,44 31,50"));dc.Pop();
        }
        void Picture(string path,int edge,int frames,Action<DrawingContext,int> draw)
        {
            var visual=new DrawingVisual();using(var dc=visual.RenderOpen())for(int i=0;i<frames;i++){dc.PushTransform(new TranslateTransform(0,i*edge));dc.PushTransform(new ScaleTransform(edge/64d,edge/64d));draw(dc,i);dc.Pop();dc.Pop();}
            var image=new RenderTargetBitmap(edge,edge*frames,96,96,PixelFormats.Pbgra32);image.Render(visual);Write(image,path);
        }
        void Sheet(string id,string name,string note,double order,params SkinColour[] colours)
        {
            var folder=Path.Combine(root,id);foreach(var colour in colours)
            {
                Picture(Path.Combine(folder,colour.Id,"Object.png"),512,1,(dc,_)=>Drop(dc,colour.Light,colour.Dark));
                foreach(var role in GlassScene.Roles)Picture(Path.Combine(folder,colour.Id,"States",role+".png"),256,role=="Busy"?24:1,(dc,i)=>Drop(dc,colour.Light,colour.Dark,role=="Busy"?i*15:0));
            }
            Storage.Write(Path.Combine(folder,"skin.json"),new Skin{Id=id,Name=name,Note=note,Click="水纹",Order=order,Shape="sheet",Hotspot=[12,8],Colours=colours.ToList()});
        }
        Sheet("test-drop","漆滴","只有这一种红",960,new SkinColour{Id="red",Name="漆红",Theme="obsidian",Light="#FF5A3C",Dark="#7A0A10"});
        Sheet("test-pair","双色","只有两种颜色",970,new SkinColour{Id="jade",Name="玉",Theme="float-turquoise",Light="#D9F5E4",Dark="#2F8F6B"},new SkinColour{Id="ink",Name="墨",Theme="float-mono",Light="#9AA0AA",Dark="#15171C"});
        Sheet("test-gold","旧金","只有这一种金",980,new SkinColour{Id="gold",Name="旧金",Theme="edge-champagne",Light="#FFE7A8",Dark="#8A5A14"});
        Storage.Write(Path.Combine(root,"test-last","skin.json"),new Skin{Id="test-last",Name="末尾",Note="沿用画好的造型",Click="折角",Order=990,Shape="fold",Colours=[new SkinColour{Id="klein",Name="克莱因蓝",Theme="fold-klein",Light="#EEF2FF",Dark="#1F3FE0"}]});
    }
}
