using System;
using System.Security.Cryptography;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using ClipMaster.Models;
using ClipMaster.Services;
using ClipMaster.Data;

namespace ClipMaster
{
    public partial class App : Application
    {
        private DatabaseManager _db;
        private IStorageService _storage;
        private IClipboardService _clipboard;
        private HotkeyService _hotkey;
        private HwndSource _hwndSource;
        private uint _lastSeq;
        private string _lastHash;
        private Views.PopupWindow _popup;
        private Views.SettingsWindow _settings;
        private TrayManager _tray;

        private readonly string _dbPath = System.IO.Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
            "ClipMaster", "clipmaster.db");

        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Load language setting
            var settingsPath = System.IO.Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ClipMaster", "settings.json");
            try
            {
                if (System.IO.File.Exists(settingsPath))
                {
                    var json = System.IO.File.ReadAllText(settingsPath);
                    var settings = Newtonsoft.Json.JsonConvert.DeserializeObject<AppSettings>(json);
                    if (settings?.Language == "English")
                        LocalizationService.Instance.CurrentLanguage = "en-US";
                }
            }
            catch { /* default zh-CN */ }

            var loc = LocalizationService.Instance;

            if (!SingleInstance.TryStart())
            {
                MessageBox.Show(loc["AlreadyRunning"], loc["AppTitle"],
                    MessageBoxButton.OK, MessageBoxImage.Information);
                Shutdown();
                return;
            }

            _db = new DatabaseManager(_dbPath);
            _db.EnsureCreated();
            _storage = new StorageService(_db);
            _clipboard = new ClipboardService();

            var parameters = new HwndSourceParameters("ClipMaster_Hidden")
            {
                WindowStyle = 0,
                Width = 0,
                Height = 0
            };
            _hwndSource = new HwndSource(parameters);
            _hwndSource.AddHook(WndProc);

            if (!NativeMethods.AddClipboardFormatListener(_hwndSource.Handle))
                System.Diagnostics.Debug.WriteLine("Failed to register clipboard listener");

            _hotkey = new HotkeyService(_hwndSource, 1);
            _hotkey.HotkeyPressed += OnHotkeyPressed;
            try
            {
                _hotkey.Register(NativeMethods.MOD_ALT, 0x43); // Alt+C
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Hotkey registration failed: {ex.Message}");
            }

            _tray = new TrayManager();
            _tray.ShowPopupRequested += OnShowPopup;
            _tray.ExitRequested += OnExit;
            _tray.SettingsRequested += OnShowSettings;
            _tray.ClearHistoryRequested += OnClearHistory;

            _lastSeq = _clipboard.GetSequenceNumber();
        }

        private IntPtr WndProc(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam, ref bool handled)
        {
            if (msg == NativeMethods.WM_CLIPBOARDUPDATE)
            {
                OnClipboardChanged();
                handled = true;
            }
            return IntPtr.Zero;
        }

        private void OnClipboardChanged()
        {
            uint currentSeq = _clipboard.GetSequenceNumber();
            if (currentSeq == _lastSeq)
                return;
            _lastSeq = currentSeq;

            try
            {
                if (_clipboard.ContainsText())
                {
                    string text = _clipboard.GetText();
                    if (string.IsNullOrEmpty(text))
                        return;

                    string hash = ComputeHash(text);
                    if (hash == _lastHash)
                        return;
                    _lastHash = hash;

                    var item = new ClipboardItem
                    {
                        ContentType = ContentType.Text,
                        ContentText = text,
                        ContentHash = hash,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _storage.Insert(item);
                    Dispatcher.Invoke(() => _popup?.Refresh());
                }
                else if (_clipboard.ContainsImage())
                {
                    var image = _clipboard.GetImage();
                    if (image == null)
                        return;

                    string imagesDir = System.IO.Path.Combine(
                        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                        "ClipMaster", "images");
                    System.IO.Directory.CreateDirectory(imagesDir);

                    string fileName = $"{DateTime.UtcNow:yyyyMMddHHmmssfff}.png";
                    string filePath = System.IO.Path.Combine(imagesDir, fileName);
                    image.Save(filePath, System.Drawing.Imaging.ImageFormat.Png);

                    string hash = ComputeHash(System.IO.File.ReadAllBytes(filePath));
                    if (hash == _lastHash)
                    {
                        System.IO.File.Delete(filePath);
                        return;
                    }
                    _lastHash = hash;

                    var item = new ClipboardItem
                    {
                        ContentType = ContentType.Image,
                        ContentPath = filePath,
                        ContentHash = hash,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    _storage.Insert(item);
                    Dispatcher.Invoke(() => _popup?.Refresh());
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Clipboard error: {ex.Message}");
            }
        }

        private void OnHotkeyPressed()
        {
            Dispatcher.Invoke(() => OnShowPopup());
        }

        private void OnShowPopup()
        {
            if (_popup == null)
            {
                _popup = new Views.PopupWindow(new ViewModels.MainViewModel(_storage, _clipboard));
                _popup.Closed += (s, e) => _popup = null;
                _popup.Show();
            }
            else if (_popup.IsVisible)
            {
                _popup.Hide();
            }
            else
            {
                _popup.PositionAtCursor();
                _popup.Show();
                _popup.Activate();
            }
        }

        private void OnShowSettings()
        {
            if (_settings == null)
            {
                _settings = new Views.SettingsWindow();
                _settings.Closed += (s, e) => _settings = null;
                _settings.Show();
            }
            else
            {
                _settings.Activate();
            }
        }

        private void OnExit()
        {
            _hotkey?.Dispose();
            if (_hwndSource != null)
                NativeMethods.RemoveClipboardFormatListener(_hwndSource.Handle);
            _tray?.Dispose();
            Shutdown();
        }

        private void OnClearHistory()
        {
            var loc2 = LocalizationService.Instance;
var result = MessageBox.Show(loc2["ClearHistoryConfirm"], loc2["ClearHistoryTitle"],
                MessageBoxButton.YesNo, MessageBoxImage.Warning);
            if (result == MessageBoxResult.Yes)
            {
                _storage.Cleanup(0);
                _popup?.Refresh();
            }
        }

        private static string ComputeHash(string input)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(input));
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }

        private static string ComputeHash(byte[] data)
        {
            using (var sha = SHA256.Create())
            {
                byte[] bytes = sha.ComputeHash(data);
                return BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant();
            }
        }
    }
}
