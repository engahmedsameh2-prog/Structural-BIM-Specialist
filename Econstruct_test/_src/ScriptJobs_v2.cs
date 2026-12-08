using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Reflection.PortableExecutable;
using System.Runtime.Loader;
using System.Text.Json;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace ShopDrawingTool
{
    /// <summary>
    /// run_csharp: compiles and runs a C# snippet inside Revit, so new tools don't need a Revit restart.
    /// The code must define:  public static class Script { public static object Run(UIApplication uiapp, Document doc) { ... } }
    /// The script opens its own Transaction(s). Only reachable through the user-enabled bridge.
    /// build_model: runs the existing ModelBuilder on an elements.json-style payload.
    /// </summary>
    public static class ScriptJobs
    {
        static List<MetadataReference> _refs;

        static List<MetadataReference> Refs()
        {
            if (_refs != null) return _refs;
            var paths = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            if (AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES") is string tpa)
                foreach (string p in tpa.Split(Path.PathSeparator)) paths.Add(p);
            foreach (Assembly a in AppDomain.CurrentDomain.GetAssemblies())
            {
                try { if (!a.IsDynamic && !string.IsNullOrEmpty(a.Location)) paths.Add(a.Location); } catch { }
            }
            var refs = new List<MetadataReference>();
            var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);   // CS1704: one assembly per simple name
            foreach (string p in paths)
            {
                try
                {
                    if (!File.Exists(p) || !names.Add(Path.GetFileNameWithoutExtension(p))) continue;
                    using (var fs = File.OpenRead(p))
                    using (var pe = new PEReader(fs))
                        if (!pe.HasMetadata) continue;
                    refs.Add(MetadataReference.CreateFromFile(p));
                }
                catch { }
            }
            return _refs = refs;
        }

        public static object RunCSharp(UIApplication uiapp, Document doc, JsonElement job)
        {
            string code = job.GetProperty("code").GetString();
            var tree = CSharpSyntaxTree.ParseText(code);
            var comp = CSharpCompilation.Create("ClaudeScript_" + Guid.NewGuid().ToString("N"), new[] { tree }, Refs(),
                new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary,
                                             optimizationLevel: OptimizationLevel.Release, platform: Platform.X64));
            using (var ms = new MemoryStream())
            {
                var emit = comp.Emit(ms);
                if (!emit.Success)
                    throw new InvalidOperationException("Compile errors:\n" + string.Join("\n",
                        emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error).Take(25)));
                ms.Position = 0;
                var ctx = AssemblyLoadContext.GetLoadContext(typeof(ScriptJobs).Assembly) ?? AssemblyLoadContext.Default;
                Assembly asm = ctx.LoadFromStream(ms);
                MethodInfo run = asm.GetType("Script")?.GetMethod("Run", BindingFlags.Public | BindingFlags.Static)
                                 ?? throw new InvalidOperationException("Script.Run(UIApplication, Document) not found");
                try { return run.Invoke(null, new object[] { uiapp, doc }); }
                catch (TargetInvocationException ex) { throw ex.InnerException ?? ex; }
            }
        }

        public static object BuildModel(Document doc, JsonElement job)
        {
            var builder = new ModelBuilder(doc);
            builder.Build(job.GetProperty("model"));
            return new { summary = builder.Report.Summary(), log = builder.Report.ToText() };
        }
    }
}
