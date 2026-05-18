using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ClipMaster.Models;
using Newtonsoft.Json;

namespace ClipMaster.ViewModels
{
    public class SettingsViewModel : INotifyPropertyChanged
    {
        private readonly string _settingsPath;
        private AppSettings _settings;

        public SettingsViewModel()
        {
            _settingsPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "ClipMaster", "settings.json");
            Load();
            SaveCommand = new RelayCommand(_ => Save());
        }

        public event PropertyChangedEventHandler PropertyChanged;

        public bool AutoStart { get => _settings.AutoStart; set { _settings.AutoStart = value; OnPropertyChanged(); } }
        public int MaxItems { get => _settings.MaxItems; set { _settings.MaxItems = value; OnPropertyChanged(); } }
        public int MaxDays { get => _settings.MaxDays; set { _settings.MaxDays = value; OnPropertyChanged(); } }
        public bool RecordText { get => _settings.RecordText; set { _settings.RecordText = value; OnPropertyChanged(); } }
        public bool RecordImage { get => _settings.RecordImage; set { _settings.RecordImage = value; OnPropertyChanged(); } }
        public bool EnableDedup { get => _settings.EnableDedup; set { _settings.EnableDedup = value; OnPropertyChanged(); } }
        public bool DoubleClickPaste { get => _settings.DoubleClickPaste; set { _settings.DoubleClickPaste = value; OnPropertyChanged(); } }
        public string Theme { get => _settings.Theme; set { _settings.Theme = value; OnPropertyChanged(); } }
        public string Language { get => _settings.Language; set { _settings.Language = value; OnPropertyChanged(); } }

        public ICommand SaveCommand { get; }

        private void Load()
        {
            try
            {
                string dir = Path.GetDirectoryName(_settingsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                if (File.Exists(_settingsPath))
                {
                    string json = File.ReadAllText(_settingsPath);
                    _settings = JsonConvert.DeserializeObject<AppSettings>(json) ?? new AppSettings();
                }
                else
                {
                    _settings = new AppSettings();
                }
            }
            catch
            {
                _settings = new AppSettings();
            }
        }

        private void Save()
        {
            try
            {
                string dir = Path.GetDirectoryName(_settingsPath);
                if (!Directory.Exists(dir))
                    Directory.CreateDirectory(dir);

                string json = JsonConvert.SerializeObject(_settings, Formatting.Indented);
                File.WriteAllText(_settingsPath, json);

                // Apply language change immediately
                Services.LocalizationService.Instance.CurrentLanguage = _settings.Language == "中文" ? "zh-CN" : "en-US";

                var loc = Services.LocalizationService.Instance;
                System.Windows.MessageBox.Show(loc["SettingsSaved"], loc["AppTitle"],
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Information);
            }
            catch (Exception ex)
            {
                System.Windows.MessageBox.Show($"Failed to save settings: {ex.Message}", "ClipMaster",
                    System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
