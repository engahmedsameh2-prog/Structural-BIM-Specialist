using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;
using Autodesk.Revit.UI.Events;

namespace ShopDrawingTool
{
    /// <summary>
    /// File-based bridge so Claude can drive the add-in while Revit is open.
    /// Claude drops a job in %USERPROFILE%\ClaudeBridge\jobs\&lt;name&gt;.json; on Revit's Idling event
    /// the job runs (one at a time) and the answer is written to results\&lt;name&gt;.json.
    /// Off by default: the user switches it on from the ribbon or the Claude panel.
    /// </summary>
    public class ClaudeBridge
    {
        public bool Enabled;
        public static readonly string Root =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "ClaudeBridge");
        static string Jobs => Path.Combine(Root, "jobs");
        static string Results => Path.Combine(Root, "results");
        static string Done => Path.Combine(Root, "done");
        DateTime _last = DateTime.MinValue;
        static readonly JsonSerializerOptions JsonOut = new JsonSerializerOptions { WriteIndented = true };

        ExternalEvent _event;
        System.Windows.Threading.DispatcherTimer _timer;

        /// <summary>Called from OnStartup: a 1-second UI timer raises an ExternalEvent when a job is waiting,
        /// so jobs run even when nobody is touching Revit (Idling alone stops firing when Revit is idle).</summary>
        public void Start()
        {
            _event = ExternalEvent.Create(new Handler());
            _timer = new System.Windows.Threading.DispatcherTimer { Interval = TimeSpan.FromSeconds(1) };
            _timer.Tick += (s, e) =>
            {
                try
                {
                    if (Enabled && Directory.Exists(Jobs) && Directory.GetFiles(Jobs, "*.json").Length > 0) _event.Raise();
                }
                catch { }
            };
            _timer.Start();
        }

        class Handler : IExternalEventHandler
        {
            public string GetName() => "Claude Bridge";
            public void Execute(UIApplication uiapp)
            {
                if (!App.Bridge.Enabled) return;
                try
                {
                    string next = Directory.GetFiles(Jobs, "*.json").OrderBy(f => f).FirstOrDefault();
                    if (next != null) Process(uiapp, next);
                }
                catch (Exception ex) { ClaudePane.Instance?.Log("bridge error: " + ex.Message, true); }
            }
        }

        public void OnIdling(object sender, IdlingEventArgs e)
        {
            if (!Enabled || (DateTime.Now - _last).TotalMilliseconds < 1000) return;
            _last = DateTime.Now;
            if (!(sender is UIApplication uiapp)) return;
            try
            {
                Directory.CreateDirectory(Jobs);
                string next = Directory.GetFiles(Jobs, "*.json").OrderBy(f => f).FirstOrDefault();
                if (next != null) Process(uiapp, next);
            }
            catch (Exception ex) { ClaudePane.Instance?.Log("bridge error: " + ex.Message, true); }
        }

        static void Process(UIApplication uiapp, string path)
        {
            string text;
            try { text = File.ReadAllText(path); }
            catch (IOException) { return; }                  // still being written; try next tick

            string name = Path.GetFileNameWithoutExtension(path);
            var result = new Dictionary<string, object> { ["job"] = name, ["started"] = DateTime.Now.ToString("s") };
            string action = "?";
            try
            {
                Document doc = uiapp.ActiveUIDocument?.Document
                               ?? throw new InvalidOperationException("No active document in Revit.");
                result["document"] = doc.Title;
                using (JsonDocument json = JsonDocument.Parse(text))
                {
                    action = json.RootElement.GetProperty("action").GetString();
                    result["action"] = action;
                    string note = json.RootElement.TryGetProperty("note", out JsonElement n) ? n.GetString() : null;
                    ClaudePane.Instance?.Log("▶ " + action + (note != null ? " — " + note : ""));
                    JsonElement root = json.RootElement;
                    if (action == "run_csharp") result["data"] = ScriptJobs.RunCSharp(uiapp, doc, root);
                    else if (action == "build_model") result["data"] = ScriptJobs.BuildModel(doc, root);
                    else if (action.StartsWith("build_") || action == "delete_built")
                        result["data"] = FoundationJobs.Run(doc, action, root);
                    else result["data"] = RebarJobs.Run(doc, action, root);
                }
                result["ok"] = true;
                ClaudePane.Instance?.Log("✔ " + action + " done");
            }
            catch (Exception ex)
            {
                result["ok"] = false;
                result["error"] = ex.Message;
                result["detail"] = ex.ToString();
                ClaudePane.Instance?.Log("✖ " + action + ": " + ex.Message, true);
            }
            result["finished"] = DateTime.Now.ToString("s");

            Directory.CreateDirectory(Results);
            Directory.CreateDirectory(Done);
            File.WriteAllText(Path.Combine(Results, name + ".json"), JsonSerializer.Serialize(result, JsonOut));
            File.Move(path, Path.Combine(Done, name + "_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + ".json"), true);
        }
    }

    /// <summary>Ribbon toggle for the bridge.</summary>
    [Transaction(TransactionMode.Manual)]
    public class ToggleBridgeCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            App.SetBridge(!App.Bridge.Enabled);
            data.Application.GetDockablePane(ClaudePane.Id)?.Show();
            return Result.Succeeded;
        }
    }
}
