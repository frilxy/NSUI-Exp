using System;
using System.IO;
using System.Reflection.PortableExecutable;
using ICSharpCode.Decompiler.CSharp;
using ICSharpCode.Decompiler;
using ICSharpCode.Decompiler.CSharp.ProjectDecompiler;
using ICSharpCode.Decompiler.Metadata;

class Program {
  static int Main(string[] a) {
    // a[0]=assembly, a[1]=output dir, a[2..]=extra reference search dirs
    var file = new PEFile(a[0], new FileStream(a[0], FileMode.Open, FileAccess.Read), PEStreamOptions.PrefetchEntireImage);
    var resolver = new UniversalAssemblyResolver(a[0], false, file.DetectTargetFrameworkId());
    for (int i = 2; i < a.Length; i++) resolver.AddSearchDirectory(a[i]);
    var settings = new DecompilerSettings(LanguageVersion.CSharp7_3) { ThrowOnAssemblyResolveErrors = false };
    var pdb = Path.ChangeExtension(a[0], ".pdb");
    var dec = new WholeProjectDecompiler(settings, resolver, resolver, null);
    Directory.CreateDirectory(a[1]);
    dec.DecompileProject(file, a[1]);
    Console.WriteLine("OK");
    return 0;
  }
}
