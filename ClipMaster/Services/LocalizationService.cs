using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using Newtonsoft.Json;

namespace ClipMaster.Services
{
    public class LocalizationService : INotifyPropertyChanged
    {
        private static readonly Lazy<LocalizationService> _instance =
            new Lazy<LocalizationService>(() => new LocalizationService());

        public static LocalizationService Instance => _instance.Value;

        private Dictionary<string, string> _strings = new Dictionary<string, string>();
        private string _currentLang = "zh-CN";

        public event PropertyChangedEventHandler PropertyChanged;

        public string this[string key]
        {
            get
            {
                if (_strings.TryGetValue(key, out var value))
                    return value;
                return $"[{key}]";
            }
        }

        public string CurrentLanguage
        {
            get => _currentLang;
            set
            {
                if (_currentLang != value)
                {
                    _currentLang = value;
                    LoadStrings();
                    OnPropertyChanged(null); // Refresh all bindings
                }
            }
        }

        private LocalizationService()
        {
            LoadStrings();
        }

        private void LoadStrings()
        {
            try
            {
                string langDir = Path.Combine(
                    AppDomain.CurrentDomain.BaseDirectory, "lang");
                string filePath = Path.Combine(langDir, $"{_currentLang}.json");

                if (!File.Exists(filePath))
                    filePath = Path.Combine(langDir, "en-US.json");

                if (File.Exists(filePath))
                {
                    string json = File.ReadAllText(filePath);
                    _strings = JsonConvert.DeserializeObject<Dictionary<string, string>>(json)
                               ?? new Dictionary<string, string>();
                }
            }
            catch
            {
                _strings = new Dictionary<string, string>();
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
