using System.Linq;
using System;
using System.IO;
using Frost.Core;
internal static class Program
{
    [STAThread] static void Main(string[] args)
    {
        if(args.Length>1&&args[0]=="--shader"){ShaderCompiler.Compile(Path.GetFullPath(args[1]));return;}
        if(args.Length>1&&args[0]=="--watch-hand")
        {
            foreach(var palette in WatchHandArtwork.Palettes)
            {
                var folder=Path.Combine(Path.GetFullPath(args[1]),palette.Id);WatchHandArtwork.Generate(folder,palette);
                var manifest=Path.Combine(folder,"theme.json");File.WriteAllText(manifest,File.ReadAllText(manifest).ReplaceLineEndings("\n"));
                var theme=ThemeCatalog.ReadTheme(manifest);Console.WriteLine($"{theme.Id}: {theme.Roles.Count} roles, {theme.AnimatedRoleCount} animated");
            }
            return;
        }
        if(args.Length>2&&args[0]=="--song")
        {
            foreach(var white in new[]{false,true})
            {
                var manifest=SongArtwork.Generate(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),white);File.WriteAllText(manifest,File.ReadAllText(manifest).ReplaceLineEndings("\n"));
                var theme=ThemeCatalog.ReadTheme(manifest);Console.WriteLine($"{theme.Id}: {theme.Roles.Count} roles, {theme.AnimatedRoleCount} animated");
            }
            return;
        }
        if(args.Length>2&&args[0]=="--niche")
        {
            foreach(var family in NicheArtwork.Families.Where(f=>args.Length<4||args[3..].Contains(f.Id)))foreach(var manifest in NicheArtwork.Generate(Path.GetFullPath(args[1]),Path.GetFullPath(args[2]),family))
            {
                var theme=ThemeCatalog.ReadTheme(manifest);Console.WriteLine($"{theme.Id}: {theme.Roles.Count} roles, {theme.AnimatedRoleCount} animated");
            }
            return;
        }
        if(args.Length>1&&args[0]=="--minimal")
        {
            foreach(var family in MinimalArtwork.Families)foreach(var palette in WatchHandArtwork.Palettes)
            {
                var root=Path.GetFullPath(args[1]);var manifest=Path.Combine(root,MinimalArtwork.Generate(root,family,palette).Id,"theme.json");
                File.WriteAllText(manifest,File.ReadAllText(manifest).ReplaceLineEndings("\n"));
                var theme=ThemeCatalog.ReadTheme(manifest);Console.WriteLine($"{theme.Id}: {theme.Roles.Count} roles, {theme.AnimatedRoleCount} animated");
            }
            return;
        }
        var output = Path.GetFullPath(args.Length > 0 ? args[0] : "assets/cursors");
        CursorArtwork.Generate(output,Array.IndexOf(args,"--obsidian")>=0);
        // Match .gitattributes: .NET's indented JSON uses platform line endings.
        // Keep generated metadata reproducible without touching cursor/image bytes.
        foreach(var name in new[]{"manifest.json","theme.json"})
        {
            var path=Path.Combine(output,name);
            File.WriteAllText(path,File.ReadAllText(path).ReplaceLineEndings("\n"));
        }
        Console.WriteLine($"Generated {CursorRoles.All.Length} roles, four sizes, two 24-frame animations: {output}");
    }
}
