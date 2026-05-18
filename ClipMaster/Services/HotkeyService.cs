using System;
using System.Windows.Interop;

namespace ClipMaster.Services
{
    public class HotkeyService : IDisposable
    {
        private readonly HwndSource _hwndSource;
        private readonly int _hotkeyId;
        private bool _registered;

        public event Action HotkeyPressed;

        public HotkeyService(HwndSource hwndSource, int hotkeyId)
        {
            _hwndSource = hwndSource;
            _hotkeyId = hotkeyId;
            _hwndSource.AddHook(WndProc);
        }

        public void Register(uint modifiers, uint key)
        {
            if (_registered)
                Unregister();

            if (!NativeMethods.RegisterHotKey(_hwndSource.Handle, _hotkeyId, modifiers, key))
                throw new InvalidOperationException(
                    $"Failed to register hotkey. Error: {System.Runtime.InteropServices.Marshal.GetLastWin32Error()}");

            _registered = true;
        }

        public void Unregister()
        {
            if (_registered)
            {
                NativeMethods.UnregisterHotKey(_hwndSource.Handle, _hotkeyId);
                _registered = false;
            }
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_HOTKEY && wParam.ToInt32() == _hotkeyId)
            {
                HotkeyPressed?.Invoke();
                handled = true;
            }
            return IntPtr.Zero;
        }

        public void Dispose()
        {
            Unregister();
            _hwndSource.RemoveHook(WndProc);
        }
    }
}
