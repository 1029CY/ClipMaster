using System;
using System.Drawing;
using System.Windows.Forms;

namespace ClipMaster
{
    public class TrayManager : IDisposable
    {
        private readonly NotifyIcon _icon;

        public event Action ShowPopupRequested;
        public event Action ExitRequested;
        public event Action PauseRequested;
        public event Action ClearHistoryRequested;
        public event Action SettingsRequested;

        public TrayManager()
        {
            _icon = new NotifyIcon
            {
                Text = "ClipMaster",
                Icon = SystemIcons.Application,
                Visible = true
            };

            _icon.DoubleClick += (s, e) => ShowPopupRequested?.Invoke();

            var menu = new ContextMenuStrip();
            menu.Items.Add("Open ClipMaster", null, (s, e) => ShowPopupRequested?.Invoke());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Pause Monitoring", null, (s, e) => PauseRequested?.Invoke());
            menu.Items.Add("Settings", null, (s, e) => SettingsRequested?.Invoke());
            menu.Items.Add("Clear History", null, (s, e) => ClearHistoryRequested?.Invoke());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add("Exit", null, (s, e) => ExitRequested?.Invoke());

            _icon.ContextMenuStrip = menu;
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
