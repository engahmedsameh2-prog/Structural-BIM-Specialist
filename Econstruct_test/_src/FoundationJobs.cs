using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Autodesk.Revit.DB;
using Autodesk.Revit.DB.Structure;

namespace ShopDrawingTool
{
    /// <summary>
    /// build_foundations: levels, rectangular isolated footings (real Structural Foundation family
    /// instances, so they host rebar) and slab-type foundations (plain-concrete pads, rafts) as
    /// foundation slabs. All JSON lengths in mm, plan coordinates in project (internal) X/Y.
    /// Every element made here gets Comments = "CLAUDE_BUILD|&lt;name&gt;".
    /// </summary>
    public static class FoundationJobs
    {
        public const string Tag = "CLAUDE_BUILD";
        static double Ft(double mm) => mm / 304.8;

        public static object Run(Document doc, string action, JsonElement job)
        {
            switch (action)
            {
                case "build_foundations": return BuildFoundations(doc, job);
                case "delete_built": return Delete(doc);
                default: throw new ArgumentException("Unknown action: " + action);
            }
        }

        static object BuildFoundations(Document doc, JsonElement job)
        {
            var log = new List<string>();

            // 1. one family per footing size, made from the foundation template and loaded
            //    (must happen outside a project transaction)
            string template = job.GetProperty("family_template").GetString();
            var symbols = new Dictionary<string, FamilySymbol>();
            if (job.TryGetProperty("footings", out JsonElement fts))
                foreach (JsonElement f in fts.EnumerateArray())
                {
                    double L = Num(f, "length_x_mm"), B = Num(f, "width_y_mm"), T = Num(f, "thickness_mm");
                    string fam = $"CB_Footing {L:0}x{B:0}x{T:0}";
                    if (!symbols.ContainsKey(fam)) symbols[fam] = EnsureFootingFamily(doc, template, fam, L, B, T, log);
                }

            // 2. place everything in one transaction
            int nF = 0, nS = 0;
            using (var t = new Transaction(doc, "Claude: build foundations"))
            {
                t.Start();
                var levels = new Dictionary<string, Level>();
                foreach (JsonElement l in job.GetProperty("levels").EnumerateArray())
                {
                    string name = l.GetProperty("name").GetString();
                    double z = Ft(Num(l, "elevation_mm"));
                    Level lv = new FilteredElementCollector(doc).OfClass(typeof(Level)).Cast<Level>()
                        .FirstOrDefault(x => x.Name == name) ?? Level.Create(doc, z);
                    if (lv.Name != name) try { lv.Name = name; } catch { }
                    if (Math.Abs(lv.Elevation - z) > 1e-6) lv.Elevation = z;
                    levels[name] = lv;
                }

                if (job.TryGetProperty("footings", out fts))
                    foreach (JsonElement f in fts.EnumerateArray())
                    {
                        double L = Num(f, "length_x_mm"), B = Num(f, "width_y_mm"), T = Num(f, "thickness_mm");
                        FamilySymbol sym = symbols[$"CB_Footing {L:0}x{B:0}x{T:0}"];
                        string mark = f.GetProperty("mark").GetString();
                        FamilySymbol typed = TypeFor(sym, mark);
                        if (!typed.IsActive) typed.Activate();
                        Level lv = levels[f.GetProperty("level").GetString()];
                        double top = Ft(Num(f, "top_mm"));
                        var p = new XYZ(Ft(Num(f, "x_mm")), Ft(Num(f, "y_mm")), top);
                        FamilyInstance fi = doc.Create.NewFamilyInstance(p, typed, lv, StructuralType.Footing);
                        fi.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(top - lv.Elevation);
                        double rot = Num(f, "rotation_deg", 0);
                        if (Math.Abs(rot) > 1e-6)
                            ElementTransformUtils.RotateElement(doc, fi.Id,
                                Line.CreateBound(p, p + XYZ.BasisZ), rot * Math.PI / 180);
                        fi.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(mark);
                        fi.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(Tag + "|" + mark);
                        nF++;
                    }

                if (job.TryGetProperty("slabs", out JsonElement sls))
                    foreach (JsonElement s in sls.EnumerateArray())
                    {
                        Level lv = levels[s.GetProperty("level").GetString()];
                        double top = Ft(Num(s, "top_mm"));
                        FloorType ft = SlabType(doc, s.GetProperty("type").GetString(), Ft(Num(s, "thickness_mm")));
                        var loop = new CurveLoop();
                        var pts = s.GetProperty("outline_mm").EnumerateArray()
                                   .Select(q => new XYZ(Ft(q[0].GetDouble()), Ft(q[1].GetDouble()), lv.Elevation)).ToList();
                        for (int i = 0; i < pts.Count; i++) loop.Append(Line.CreateBound(pts[i], pts[(i + 1) % pts.Count]));
                        Floor fl = Floor.Create(doc, new List<CurveLoop> { loop }, ft.Id, lv.Id, true, null, 0);
                        fl.get_Parameter(BuiltInParameter.FLOOR_HEIGHTABOVELEVEL_PARAM)?.Set(top - lv.Elevation);
                        string name = s.TryGetProperty("name", out JsonElement nm) ? nm.GetString() : ft.Name;
                        fl.get_Parameter(BuiltInParameter.ALL_MODEL_MARK)?.Set(name);
                        fl.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.Set(Tag + "|" + name);
                        nS++;
                    }
                t.Commit();
            }
            return new { footings = nF, slabs = nS, families = symbols.Keys.ToList(), log };
        }

        /// <summary>Fixed-size rectangular footing: top face at the insertion point, extruded downwards.</summary>
        static FamilySymbol EnsureFootingFamily(Document doc, string template, string name, double L, double B, double T, List<string> log)
        {
            Family existing = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>()
                .FirstOrDefault(f => f.Name == name);
            if (existing == null)
            {
                Document fd = doc.Application.NewFamilyDocument(template);
                using (var t = new Transaction(fd, "geometry"))
                {
                    t.Start();
                    double l = Ft(L), b = Ft(B), h = Ft(T);
                    var z = -h;
                    XYZ[] c = { new XYZ(-l / 2, -b / 2, z), new XYZ(l / 2, -b / 2, z), new XYZ(l / 2, b / 2, z), new XYZ(-l / 2, b / 2, z) };
                    var arr = new CurveArray();
                    for (int i = 0; i < 4; i++) arr.Append(Line.CreateBound(c[i], c[(i + 1) % 4]));
                    var prof = new CurveArrArray(); prof.Append(arr);
                    SketchPlane sp = SketchPlane.Create(fd, Plane.CreateByNormalAndOrigin(XYZ.BasisZ, new XYZ(0, 0, z)));
                    fd.FamilyCreate.NewExtrusion(true, prof, sp, h);
                    t.Commit();
                }
                string dir = Path.Combine(ClaudeBridge.Root, "families");
                Directory.CreateDirectory(dir);
                string path = Path.Combine(dir, name + ".rfa");
                fd.SaveAs(path, new SaveAsOptions { OverwriteExistingFile = true });
                fd.Close(false);
                using (var t = new Transaction(doc, "load " + name))
                {
                    t.Start();
                    doc.LoadFamily(path, out existing);
                    t.Commit();
                }
                log.Add("created family " + name);
                if (existing == null)
                    existing = new FilteredElementCollector(doc).OfClass(typeof(Family)).Cast<Family>().First(f => f.Name == name);
            }
            return (FamilySymbol)doc.GetElement(existing.GetFamilySymbolIds().First());
        }

        static FamilySymbol TypeFor(FamilySymbol baseSym, string mark)
        {
            Document doc = baseSym.Document;
            foreach (ElementId id in baseSym.Family.GetFamilySymbolIds())
                if (doc.GetElement(id) is FamilySymbol s && s.Name == mark) return s;
            return (FamilySymbol)baseSym.Duplicate(mark);
        }

        static FloorType SlabType(Document doc, string name, double thickness)
        {
            var all = new FilteredElementCollector(doc).OfClass(typeof(FloorType)).Cast<FloorType>().ToList();
            FloorType ft = all.FirstOrDefault(x => x.Name == name);
            if (ft != null) return ft;
            FloorType baseType = all.FirstOrDefault(x => x.IsFoundationSlab) ?? all.First();
            ft = (FloorType)baseType.Duplicate(name);
            ElementId mat = baseType.GetCompoundStructure()?.GetLayers().FirstOrDefault()?.MaterialId ?? ElementId.InvalidElementId;
            ft.SetCompoundStructure(CompoundStructure.CreateSingleLayerCompoundStructure(MaterialFunctionAssignment.Structure, thickness, mat));
            return ft;
        }

        static object Delete(Document doc)
        {
            var ids = new FilteredElementCollector(doc).WhereElementIsNotElementType()
                .Where(e => (e.get_Parameter(BuiltInParameter.ALL_MODEL_INSTANCE_COMMENTS)?.AsString() ?? "").StartsWith(Tag))
                .Select(e => e.Id).ToList();
            using (var t = new Transaction(doc, "Claude: delete built"))
            {
                t.Start();
                if (ids.Count > 0) doc.Delete(ids);
                t.Commit();
            }
            return new { deleted = ids.Count };
        }

        static double Num(JsonElement e, string name, double? dflt = null)
        {
            if (e.TryGetProperty(name, out JsonElement v) && v.ValueKind == JsonValueKind.Number) return v.GetDouble();
            if (dflt.HasValue) return dflt.Value;
            throw new ArgumentException("Missing number: " + name);
        }
    }
}
