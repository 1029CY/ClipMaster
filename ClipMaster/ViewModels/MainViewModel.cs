using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ClipMaster.Models;
using ClipMaster.Services;

namespace ClipMaster.ViewModels
{
    public class MainViewModel : INotifyPropertyChanged
    {
        private readonly IStorageService _storage;
        private readonly IClipboardService _clipboard;
        private List<ClipboardItem> _allItems;
        private string _searchText = string.Empty;
        private ContentType? _filterType = null;
        private bool _showFavoritesOnly;
        private ClipboardItem _selectedItem;

        public event PropertyChangedEventHandler PropertyChanged;
        public event Action<ClipboardItem> PasteRequested;

        public MainViewModel(IStorageService storage, IClipboardService clipboard)
        {
            _storage = storage;
            _clipboard = clipboard;
            _allItems = _storage.GetRecent(500);
            FilteredItems = new ObservableCollection<ClipboardItem>(_allItems);

            SearchCommand = new RelayCommand(_ => ApplyFilters());
            PasteCommand = new RelayCommand(p => OnPaste(p as ClipboardItem));
            DeleteCommand = new RelayCommand(p => OnDelete(p as ClipboardItem));
            ToggleFavoriteCommand = new RelayCommand(p => OnToggleFavorite(p as ClipboardItem));
            CopyCommand = new RelayCommand(p => OnCopy(p as ClipboardItem));
            ClearSearchCommand = new RelayCommand(_ => { SearchText = string.Empty; ApplyFilters(); });
            FilterAllCommand = new RelayCommand(_ => { FilterType = null; ShowFavoritesOnly = false; });
            FilterTextCommand = new RelayCommand(_ => { FilterType = ContentType.Text; ShowFavoritesOnly = false; });
            FilterImageCommand = new RelayCommand(_ => { FilterType = ContentType.Image; ShowFavoritesOnly = false; });
            FilterFavCommand = new RelayCommand(_ => { FilterType = null; ShowFavoritesOnly = true; });
        }

        public ObservableCollection<ClipboardItem> FilteredItems { get; }

        public ClipboardItem SelectedItem
        {
            get => _selectedItem;
            set { _selectedItem = value; OnPropertyChanged(); }
        }

        public string SearchText
        {
            get => _searchText;
            set { _searchText = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ContentType? FilterType
        {
            get => _filterType;
            set { _filterType = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public bool ShowFavoritesOnly
        {
            get => _showFavoritesOnly;
            set { _showFavoritesOnly = value; OnPropertyChanged(); ApplyFilters(); }
        }

        public ICommand SearchCommand { get; }
        public ICommand PasteCommand { get; }
        public ICommand DeleteCommand { get; }
        public ICommand ToggleFavoriteCommand { get; }
        public ICommand CopyCommand { get; }
        public ICommand ClearSearchCommand { get; }
        public ICommand FilterAllCommand { get; }
        public ICommand FilterTextCommand { get; }
        public ICommand FilterImageCommand { get; }
        public ICommand FilterFavCommand { get; }

        public void Refresh()
        {
            _allItems = _storage.GetRecent(500);
            ApplyFilters();
        }

        private void ApplyFilters()
        {
            FilteredItems.Clear();

            List<ClipboardItem> source;
            if (!string.IsNullOrWhiteSpace(_searchText))
                source = _storage.Search(_searchText);
            else
                source = _storage.GetRecent(500);

            foreach (var item in source)
            {
                if (_filterType.HasValue && item.ContentType != _filterType.Value)
                    continue;
                if (_showFavoritesOnly && !item.IsFavorite)
                    continue;
                FilteredItems.Add(item);
            }

            _allItems = source;
        }

        private void OnPaste(ClipboardItem item)
        {
            if (item == null) return;
            if (item.ContentType == ContentType.Text && item.ContentText != null)
                _clipboard.SetText(item.ContentText);
            else if (item.ContentType == ContentType.Image && item.ContentPath != null)
            {
                try
                {
                    var image = System.Drawing.Image.FromFile(item.ContentPath);
                    _clipboard.SetImage(image);
                }
                catch { }
            }
            PasteRequested?.Invoke(item);
        }

        private void OnDelete(ClipboardItem item)
        {
            if (item == null) return;
            _storage.Delete(item.Id);
            FilteredItems.Remove(item);
            _allItems.Remove(item);
        }

        private void OnToggleFavorite(ClipboardItem item)
        {
            if (item == null) return;
            _storage.ToggleFavorite(item.Id);
            item.IsFavorite = !item.IsFavorite;
            int idx = FilteredItems.IndexOf(item);
            if (idx >= 0)
            {
                FilteredItems.RemoveAt(idx);
                if (!_showFavoritesOnly)
                    FilteredItems.Insert(idx, item);
            }
        }

        private void OnCopy(ClipboardItem item)
        {
            if (item == null) return;
            if (item.ContentType == ContentType.Text && item.ContentText != null)
                _clipboard.SetText(item.ContentText);
            else if (item.ContentType == ContentType.Image && item.ContentPath != null)
            {
                var image = System.Drawing.Image.FromFile(item.ContentPath);
                _clipboard.SetImage(image);
            }
        }

        protected void OnPropertyChanged([CallerMemberName] string name = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
        }
    }
}
