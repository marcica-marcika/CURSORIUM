using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Frost.App.Glass;

// One Direct3D 11 pixel shader drawn into a texture that WPF shows through D3DImage.
// Only Windows' own d3d11 and d3d9 are used, called through their COM tables, so nothing has to be shipped or installed.
internal sealed unsafe class GlassDevice:IDisposable
{
    [DllImport("d3d11.dll")] private static extern int D3D11CreateDevice(void* adapter,int driver,IntPtr software,uint flags,uint* levels,uint count,uint sdk,out IntPtr device,out uint level,out IntPtr context);
    [DllImport("d3d9.dll")] private static extern int Direct3DCreate9Ex(uint sdk,out IntPtr direct3d);
    [DllImport("user32.dll")] private static extern IntPtr GetDesktopWindow();
    [StructLayout(LayoutKind.Sequential)] private struct TextureDesc{public uint Width,Height,Mips,Array,Format,Samples,Quality,Usage,Bind,Cpu,Misc;}
    [StructLayout(LayoutKind.Sequential)] private struct BufferDesc{public uint Size,Usage,Bind,Cpu,Misc,Stride;}
    [StructLayout(LayoutKind.Sequential)] private struct SamplerDesc{public uint Filter,U,V,W;public float Bias;public uint Anisotropy,Comparison;public fixed float Border[4];public float Min,Max;}
    [StructLayout(LayoutKind.Sequential)] private struct Viewport{public float X,Y,Width,Height,Near,Far;}
    [StructLayout(LayoutKind.Sequential)] private struct Box{public uint Left,Top,Front,Right,Bottom,Back;}
    [StructLayout(LayoutKind.Sequential)] private struct PresentParameters{public uint Width,Height,Format,Count,Samples,Quality,Swap;public IntPtr Window;public int Windowed,DepthStencil;public uint DepthFormat,Flags,Refresh,Interval;}
    [StructLayout(LayoutKind.Sequential)] private struct QueryDesc{public uint Kind,Misc;}

    private const uint Bgra=87;
    private IntPtr device,context,vertex,pixel,constants,sampler,query,target,targetView,art,artView,atlas,atlasView,objects,objectsView,d3d9,device9,texture9,surface9;
    private uint artSize,atlasWidth,atlasHeight;
    public int Width{get;private set;}
    public int Height{get;private set;}
    public D3DImage Image{get;}=new();

    private static void* Slot(IntPtr com,int index)=>(*(void***)com)[index];
    private static void Check(int result,string what){if(result<0)throw new COMException("Glass renderer: "+what,result);}
    private static void Drop(ref IntPtr com){if(com!=IntPtr.Zero)Marshal.Release(com);com=IntPtr.Zero;}

    public GlassDevice(byte[] vertexCode,byte[] pixelCode,int constantBytes)
    {
        try
        {
            uint* levels=stackalloc uint[]{0xb000};
            Check(D3D11CreateDevice(null,1,IntPtr.Zero,0x20,levels,1,7,out device,out _,out context),"create device");
            IntPtr result;
            fixed(byte* code=vertexCode)Check(((delegate* unmanaged<IntPtr,void*,nuint,IntPtr,IntPtr*,int>)Slot(device,12))(device,code,(nuint)vertexCode.Length,IntPtr.Zero,&result),"vertex shader");vertex=result;
            fixed(byte* code=pixelCode)Check(((delegate* unmanaged<IntPtr,void*,nuint,IntPtr,IntPtr*,int>)Slot(device,15))(device,code,(nuint)pixelCode.Length,IntPtr.Zero,&result),"pixel shader");pixel=result;
            var buffer=new BufferDesc{Size=(uint)constantBytes,Bind=4};
            Check(((delegate* unmanaged<IntPtr,BufferDesc*,void*,IntPtr*,int>)Slot(device,3))(device,&buffer,null,&result),"constants");constants=result;
            var sampling=new SamplerDesc{Filter=0x15,U=3,V=3,W=3,Anisotropy=1,Comparison=1,Max=float.MaxValue};
            Check(((delegate* unmanaged<IntPtr,SamplerDesc*,IntPtr*,int>)Slot(device,23))(device,&sampling,&result),"sampler");sampler=result;
            var wait=new QueryDesc();Check(((delegate* unmanaged<IntPtr,QueryDesc*,IntPtr*,int>)Slot(device,24))(device,&wait,&result),"query");query=result;

            Check(Direct3DCreate9Ex(32,out d3d9),"create Direct3D 9");
            var present=new PresentParameters{Width=1,Height=1,Windowed=1,Swap=1,Window=GetDesktopWindow(),Interval=0x80000000};
            Check(((delegate* unmanaged<IntPtr,uint,uint,IntPtr,uint,PresentParameters*,void*,IntPtr*,int>)Slot(d3d9,20))(d3d9,0,1,present.Window,0x40|0x4|0x2,&present,null,&result),"create Direct3D 9 device");device9=result;
        }
        catch{Dispose();throw;}
    }

    private IntPtr Texture(uint width,uint height,uint bind,uint misc,uint layers=1)
    {
        var desc=new TextureDesc{Width=width,Height=height,Mips=1,Array=layers,Format=Bgra,Samples=1,Bind=bind,Misc=misc};IntPtr result;
        Check(((delegate* unmanaged<IntPtr,TextureDesc*,void*,IntPtr*,int>)Slot(device,5))(device,&desc,null,&result),"texture");return result;
    }
    private IntPtr View(IntPtr texture,int slot)
    {
        IntPtr result;Check(((delegate* unmanaged<IntPtr,IntPtr,void*,IntPtr*,int>)Slot(device,slot))(device,texture,null,&result),"view");return result;
    }

    public void Resize(int width,int height)
    {
        if(width==Width&&height==Height)return;
        Image.Lock();Image.SetBackBuffer(D3DResourceType.IDirect3DSurface9,IntPtr.Zero);Image.Unlock();
        Drop(ref surface9);Drop(ref texture9);Drop(ref targetView);Drop(ref target);
        target=Texture((uint)width,(uint)height,0x20|0x8,0x2);targetView=View(target,9);
        var id=new Guid("035f3ab4-482e-4e50-b41f-8a7f8bd8960b");Check(Marshal.QueryInterface(target,in id,out var resource),"shared resource");
        IntPtr shared,result;try{Check(((delegate* unmanaged<IntPtr,IntPtr*,int>)Slot(resource,8))(resource,&shared),"shared handle");}finally{Marshal.Release(resource);}
        Check(((delegate* unmanaged<IntPtr,uint,uint,uint,uint,uint,uint,IntPtr*,IntPtr*,int>)Slot(device9,23))(device9,(uint)width,(uint)height,1,1,21,0,&result,&shared),"shared texture");texture9=result;
        Check(((delegate* unmanaged<IntPtr,uint,IntPtr*,int>)Slot(texture9,18))(texture9,0,&result),"surface");surface9=result;
        Width=width;Height=height;Attach();
    }
    public void Attach()
    {
        Image.Lock();Image.SetBackBuffer(D3DResourceType.IDirect3DSurface9,surface9);Image.Unlock();
    }

    // Premultiplied BGRA, the same layout WPF bitmaps use.
    public void SizeArt(int size)
    {
        if(artSize==size)return;Drop(ref artView);Drop(ref art);art=Texture((uint)size,(uint)size,0x8,0);artView=View(art,7);artSize=(uint)size;Upload(art,new byte[size*size*4],size,0,0,size);
    }
    // Drawn in the middle; the border stays clear so the lens can look past the edge.
    public void UploadArt(byte[] pixels,int size){int edge=((int)artSize-size)/2;Upload(art,pixels,size,edge,edge,size);}
    public void SizeAtlas(int cell)
    {
        uint width=(uint)cell*15,height=(uint)cell*2;if(width==atlasWidth&&height==atlasHeight)return;
        Drop(ref atlasView);Drop(ref atlas);atlas=Texture(width,height,0x8,0);atlasView=View(atlas,7);atlasWidth=width;atlasHeight=height;
    }
    public void UploadCell(byte[] pixels,int cell,int column,int row)=>Upload(atlas,pixels,cell,column*cell,row*cell,cell);
    // Three pictures for each skin in view: the drawing in the colour before, in the colour now, and its relief.
    public void SizeObjects(int size,int layers){if(objects!=IntPtr.Zero)return;objects=Texture((uint)size,(uint)size,0x8,0,(uint)layers);objectsView=View(objects,7);}
    public void UploadObject(byte[] pixels,int size,int layer)=>Upload(objects,pixels,size,0,0,size,(uint)layer);
    private void Upload(IntPtr texture,byte[] pixels,int stride,int x,int y,int size,uint layer=0)
    {
        var box=new Box{Left=(uint)x,Top=(uint)y,Right=(uint)(x+size),Bottom=(uint)(y+size),Back=1};
        fixed(byte* data=pixels)((delegate* unmanaged<IntPtr,IntPtr,uint,Box*,void*,uint,uint,void>)Slot(context,48))(context,texture,layer,&box,data,(uint)stride*4,0);
    }

    public bool Lost=>((delegate* unmanaged<IntPtr,int>)Slot(device,39))(device)<0;
    public void Draw(float[] values)
    {
        fixed(float* data=values)((delegate* unmanaged<IntPtr,IntPtr,uint,Box*,void*,uint,uint,void>)Slot(context,48))(context,constants,0,null,data,0,0);
        var view=new Viewport{Width=Width,Height=Height,Far=1};IntPtr targets=targetView,buffer=constants,state=sampler;IntPtr* views=stackalloc IntPtr[]{artView,atlasView,objectsView};
        ((delegate* unmanaged<IntPtr,uint,IntPtr*,IntPtr,void>)Slot(context,33))(context,1,&targets,IntPtr.Zero);
        ((delegate* unmanaged<IntPtr,uint,Viewport*,void>)Slot(context,44))(context,1,&view);
        ((delegate* unmanaged<IntPtr,uint,void>)Slot(context,24))(context,4);
        ((delegate* unmanaged<IntPtr,IntPtr,void*,uint,void>)Slot(context,11))(context,vertex,null,0);
        ((delegate* unmanaged<IntPtr,IntPtr,void*,uint,void>)Slot(context,9))(context,pixel,null,0);
        ((delegate* unmanaged<IntPtr,uint,uint,IntPtr*,void>)Slot(context,16))(context,0,1,&buffer);
        ((delegate* unmanaged<IntPtr,uint,uint,IntPtr*,void>)Slot(context,8))(context,0,3,views);
        ((delegate* unmanaged<IntPtr,uint,uint,IntPtr*,void>)Slot(context,10))(context,0,1,&state);
        ((delegate* unmanaged<IntPtr,uint,uint,void>)Slot(context,13))(context,3,0);
        // The surface is shared with WPF's own device, so it may only be shown once the GPU has finished it.
        ((delegate* unmanaged<IntPtr,IntPtr,void>)Slot(context,28))(context,query);((delegate* unmanaged<IntPtr,void>)Slot(context,111))(context);
        int done=0,turns=0;long limit=Environment.TickCount64+250;
        while(((delegate* unmanaged<IntPtr,IntPtr,void*,uint,uint,int>)Slot(context,29))(context,query,&done,4,0)==1&&Environment.TickCount64<limit){if(++turns<8)Thread.SpinWait(40);else Thread.Sleep(1);}
        if(!Image.IsFrontBufferAvailable)return;
        Image.Lock();Image.AddDirtyRect(new Int32Rect(0,0,Width,Height));Image.Unlock();
    }

    public void Dispose()
    {
        if(surface9!=IntPtr.Zero){Image.Lock();Image.SetBackBuffer(D3DResourceType.IDirect3DSurface9,IntPtr.Zero);Image.Unlock();}
        Drop(ref surface9);Drop(ref texture9);Drop(ref device9);Drop(ref d3d9);Drop(ref objectsView);Drop(ref objects);Drop(ref atlasView);Drop(ref atlas);Drop(ref artView);Drop(ref art);Drop(ref targetView);Drop(ref target);
        Drop(ref query);Drop(ref sampler);Drop(ref constants);Drop(ref pixel);Drop(ref vertex);Drop(ref context);Drop(ref device);Width=Height=0;artSize=atlasWidth=atlasHeight=0;
    }
}
