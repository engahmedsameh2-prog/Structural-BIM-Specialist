using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Autodesk.Revit.Attributes;
using Autodesk.Revit.DB;
using Autodesk.Revit.UI;

namespace ShopDrawingTool
{
    /// <summary>Dockable "Claude" pane: bridge on/off and a live log of every job Claude runs.</summary>
    public class ClaudePane : IDockablePaneProvider
    {
        public static readonly DockablePaneId Id = new DockablePaneId(new Guid("8B1D2C3A-6E4F-4C1B-9A77-2F5D3E1C0A41"));
        public static ClaudePane Instance;
        readonly Grid _root = new Grid { Margin = new Thickness(6) };
        readonly ListBox _list = new ListBox { FontFamily = new FontFamily("Consolas"), FontSize = 11 };
        readonly Button _toggle = new Button { Padding = new Thickness(8, 4, 8, 4), Margin = new Thickness(0, 0, 0, 6) };
        readonly TextBlock _status = new TextBlock { Margin = new Thickness(0, 0, 0, 6), TextWrapping = TextWrapping.Wrap };

        public ClaudePane()
        {
            Instance = this;
            _root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _root.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            _root.RowDefinitions.Add(new RowDefinition { Height = new GridLength(1, GridUnitType.Star) });
            Grid.SetRow(_toggle, 0); Grid.SetRow(_status, 1); Grid.SetRow(_list, 2);
            _root.Children.Add(_toggle); _root.Children.Add(_status); _root.Children.Add(_list);
            _toggle.Click += (s, e) => { App.SetBridge(!App.Bridge.Enabled); };
            Refresh();
        }

        public void SetupDockablePane(DockablePaneProviderData data)
        {
            data.FrameworkElement = _root;
            data.InitialState = new DockablePaneState { DockPosition = DockPosition.Right };
        }

        public void Refresh()
        {
            bool on = App.Bridge.Enabled;
            _toggle.Content = on ? "Claude Bridge: ON  (click to stop)" : "Claude Bridge: OFF  (click to allow)";
            _toggle.Background = on ? Brushes.LightGreen : Brushes.LightGray;
            _status.Text = on ? "Claude can run jobs in the active model. Every change is one undoable step (Ctrl+Z)."
                              : "No jobs will run.";
        }

        public void Log(string line, bool error = false)
        {
            var item = new ListBoxItem
            {
                Content = DateTime.Now.ToString("HH:mm:ss") + "  " + line,
                Foreground = error ? Brushes.DarkRed : Brushes.Black
            };
            _list.Items.Insert(0, item);
            while (_list.Items.Count > 300) _list.Items.RemoveAt(_list.Items.Count - 1);
        }
    }

    [Transaction(TransactionMode.Manual)]
    public class ShowPaneCommand : IExternalCommand
    {
        public Result Execute(ExternalCommandData data, ref string message, ElementSet elements)
        {
            data.Application.GetDockablePane(ClaudePane.Id)?.Show();
            return Result.Succeeded;
        }
    }
}
