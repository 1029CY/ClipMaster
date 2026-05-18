using System;
using System.Drawing;
using System.Windows.Forms;
using ClipMaster.Services;

namespace ClipMaster
{
    public class TrayManager : IDisposable
    {
        private readonly NotifyIcon _icon;
        private readonly LocalizationService _loc = LocalizationService.Instance;

        public event Action ShowPopupRequested;
        public event Action ExitRequested;
        public event Action PauseRequested;
        public event Action ClearHistoryRequested;
        public event Action SettingsRequested;

        public TrayManager()
        {
            _icon = new NotifyIcon
            {
                Text = _loc["TrayTooltip"],
                Icon = SystemIcons.Application,
                Visible = true
            };

            _icon.DoubleClick += (s, e) => ShowPopupRequested?.Invoke();

            var menu = new ContextMenuStrip();
            menu.Items.Add(_loc["TrayOpen"], null, (s, e) => ShowPopupRequested?.Invoke());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_loc["TrayPause"], null, (s, e) => PauseRequested?.Invoke());
            menu.Items.Add(_loc["TraySettings"], null, (s, e) => SettingsRequested?.Invoke());
            menu.Items.Add(_loc["TrayClearHistory"], null, (s, e) => ClearHistoryRequested?.Invoke());
            menu.Items.Add(new ToolStripSeparator());
            menu.Items.Add(_loc["TrayExit"], null, (s, e) => ExitRequested?.Invoke());

            _icon.ContextMenuStrip = menu;
        }

        public void Dispose()
        {
            _icon.Visible = false;
            _icon.Dispose();
        }
    }
}
