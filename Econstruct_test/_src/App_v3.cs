using System;
using System.Reflection;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.UI;

namespace ShopDrawingTool
{
    /// <summary>Adds the "Shop Drawing" ribbon tab when Revit starts.</summary>
    public class App : IExternalApplication
    {
        public const string TabName = "Shop Drawing";
        public static ClaudeBridge Bridge = new ClaudeBridge();
        public static PushButton BridgeButton;

        public Result OnStartup(UIControlledApplication app)
        {
            try { app.CreateRibbonTab(TabName); } catch { /* tab already exists */ }
            string dll = Assembly.GetExecutingAssembly().Location;

            RibbonPanel panel = app.CreateRibbonPanel(TabName, "IFC");
            var build = new PushButtonData("BuildFromJson", "Build Model\nfrom IFC data",
                                           dll, typeof(BuildFromJsonCommand).FullName)
            {
                ToolTip = "Builds native Revit structural elements (columns, beams, walls, " +
                          "floors, foundations) from elements.json produced by the IFC reader."
            };
            panel.AddItem(build);

            RibbonPanel claude = app.CreateRibbonPanel(TabName, "Claude");
            var toggle = new PushButtonData("ClaudeBridgeToggle", "Claude Bridge\nOFF",
                                            dll, typeof(ToggleBridgeCommand).FullName)
            {
                ToolTip = "Lets Claude run jobs (read model, build, place rebar) in the active model. " +
                          "Jobs folder: %USERPROFILE%\\ClaudeBridge\\jobs"
            };
            BridgeButton = claude.AddItem(toggle) as PushButton;
            claude.AddItem(new PushButtonData("ClaudePaneShow", "Claude\nPanel", dll, typeof(ShowPaneCommand).FullName)
            {
                ToolTip = "Shows the Claude panel: bridge on/off and a live log of what Claude is doing."
            });

            app.RegisterDockablePane(ClaudePane.Id, "Claude", new ClaudePane());
            app.Idling += Bridge.OnIdling;
            Bridge.Start();
            return Result.Succeeded;
        }

        public static void SetBridge(bool on)
        {
            Bridge.Enabled = on;
            if (BridgeButton != null) BridgeButton.ItemText = "Claude Bridge\n" + (on ? "ON" : "OFF");
            ClaudePane.Instance?.Refresh();
            ClaudePane.Instance?.Log(on ? "Bridge switched ON" : "Bridge switched OFF");
        }

        public Result OnShutdown(UIControlledApplication app)
        {
            app.Idling -= Bridge.OnIdling;
            return Result.Succeeded;
        }
    }
}
