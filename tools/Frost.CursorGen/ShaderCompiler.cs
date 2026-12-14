using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

// Compiles the window's shader with the compiler that ships with Windows, so the app can load finished bytecode.
internal static class ShaderCompiler
{
    [ComImport,Guid("8BA5FB08-5195-40e2-AC58-0D989C3A0102"),InterfaceType(ComInterfaceType.InterfaceIsIUnknown)] private interface IBlob{[PreserveSig]IntPtr Pointer();[PreserveSig]nuint Size();}
    [DllImport("d3dcompiler_47.dll")] private static extern int D3DCompile(byte[] source,nuint length,[MarshalAs(UnmanagedType.LPStr)]string name,IntPtr defines,IntPtr include,[MarshalAs(UnmanagedType.LPStr)]string entry,[MarshalAs(UnmanagedType.LPStr)]string target,uint flags,uint effect,out IBlob? code,out IBlob? errors);
    private static byte[] Bytes(IBlob blob){var result=new byte[(int)blob.Size()];Marshal.Copy(blob.Pointer(),result,0,result.Length);return result;}
    public static void Compile(string path)
    {
        var source=File.ReadAllBytes(path);
        foreach(var (entry,target,suffix) in new[]{("full","vs_5_0",".vs.cso"),("main","ps_5_0",".ps.cso")})
        {
            var timer=Stopwatch.StartNew();int result=D3DCompile(source,(nuint)source.Length,Path.GetFileName(path),IntPtr.Zero,IntPtr.Zero,entry,target,1<<15,0,out var code,out var errors);
            if(errors!=null)Console.WriteLine(Encoding.UTF8.GetString(Bytes(errors)));
            if(result<0||code==null)throw new InvalidDataException("Shader did not compile: "+entry);
            var output=Path.ChangeExtension(path,null)+suffix;File.WriteAllBytes(output,Bytes(code));Console.WriteLine($"{Path.GetFileName(output)}: {Bytes(code).Length} bytes in {timer.ElapsedMilliseconds} ms");
        }
    }
}
