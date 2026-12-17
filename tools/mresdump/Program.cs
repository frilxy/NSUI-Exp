using System.Reflection.Metadata;
using System.Reflection.PortableExecutable;
var pe = new PEReader(File.OpenRead(args[0]));
var md = pe.GetMetadataReader();
var dir = pe.PEHeaders.CorHeader!.ResourcesDirectory;
var start = pe.PEHeaders.TryGetDirectoryOffset(dir, out int off) ? off : throw new Exception("no res");
var bytes = File.ReadAllBytes(args[0]);
foreach (var h in md.ManifestResources) {
  var r = md.GetManifestResource(h);
  var name = md.GetString(r.Name);
  int o = start + (int)r.Offset;
  int len = BitConverter.ToInt32(bytes, o);
  File.WriteAllBytes(Path.Combine(args[1], name), bytes.AsSpan(o + 4, len).ToArray());
  Console.WriteLine($"{len,12} {name} {(r.Attributes)}");
}
var asm = md.GetAssemblyDefinition();
Console.WriteLine($"Assembly: {md.GetString(asm.Name)} {asm.Version} culture='{md.GetString(asm.Culture)}' pubkey={(asm.PublicKey.IsNil?"none":"yes")}");
