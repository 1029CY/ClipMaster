using System;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Animation;
using ClipMaster.Models;
using ClipMaster.ViewModels;
using WinForms = System.Windows.Forms;

namespace ClipMaster.Views
{
    public partial class PopupWindow : Window
    {
        private readonly MainViewModel _viewModel;

        public PopupWindow(MainViewModel viewModel)
        {
            InitializeComponent();
            _viewModel = viewModel;
            DataContext = viewModel;
            viewModel.PasteRequested += OnPasteRequested;
        }

        public void PositionAtCursor()
        {
            NativeMethods.GetCursorPos(out NativeMethods.POINT pt);

            var screen = WinForms.Screen.FromPoint(new System.Drawing.Point(pt.X, pt.Y));
            var workingArea = screen.WorkingArea;

            double left = pt.X + 30;
            double top = pt.Y + 24;

            if (left + Width > workingArea.Right)
                left = workingArea.Right - Width - 8;
            if (top + Height > workingArea.Bottom)
                top = pt.Y - Height - 12;
            if (left < 0) left = 4;
            if (top < 0) top = 4;

            Left = left;
            Top = top;
        }

        public new void Show()
        {
            PositionAtCursor();
            Opacity = 0;
            base.Show();
            AnimateIn();
        }

        public void Refresh()
        {
            Dispatcher.Invoke(() => _viewModel.Refresh());
        }

        private void AnimateIn()
        {
            var fade = new DoubleAnimation(0, 1, TimeSpan.FromMilliseconds(180))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };
            var slide = new DoubleAnimation(Top + 16, Top, TimeSpan.FromMilliseconds(220))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut }
            };

            BeginAnimation(Window.OpacityProperty, fade);
            BeginAnimation(Window.TopProperty, slide);
        }

        private void AnimateOut()
        {
            var fade = new DoubleAnimation(Opacity, 0, TimeSpan.FromMilliseconds(120))
            {
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseIn }
            };

            fade.Completed += (s, e) =>
            {
                Opacity = 1;
                base.Hide();
            };

            BeginAnimation(Window.OpacityProperty, fade);
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            AnimateOut();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SearchBox.Focus();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                AnimateOut();
                e.Handled = true;
            }
            else if (e.Key == Key.Down && ItemsList.Items.Count > 0)
            {
                if (ItemsList.SelectedIndex < ItemsList.Items.Count - 1)
                    ItemsList.SelectedIndex++;
                ItemsList.ScrollIntoView(ItemsList.SelectedItem);
                e.Handled = true;
            }
            else if (e.Key == Key.Up && ItemsList.Items.Count > 0)
            {
                if (ItemsList.SelectedIndex > 0)
                    ItemsList.SelectedIndex--;
                ItemsList.ScrollIntoView(ItemsList.SelectedItem);
                e.Handled = true;
            }
            else if (e.Key == Key.Enter && ItemsList.SelectedItem is ClipboardItem item)
            {
                _viewModel.PasteCommand.Execute(item);
                e.Handled = true;
            }
        }

        private void ItemsList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ItemsList.SelectedItem is ClipboardItem item)
                _viewModel.PasteCommand.Execute(item);
        }

        private void OnPasteRequested(ClipboardItem item)
        {
            Dispatcher.Invoke(async () =>
            {
                await System.Threading.Tasks.Task.Delay(120);
                AnimateOut();
            });
        }

        private void FavoritesButton_Click(object sender, RoutedEventArgs e)
        {
            _viewModel.ShowFavoritesOnly = !_viewModel.ShowFavoritesOnly;
        }

        private void SettingsButton_Click(object sender, RoutedEventArgs e)
        {
            var settingsWin = new SettingsWindow();
            settingsWin.ShowDialog();
        }

        private void MenuItem_Copy(object sender, RoutedEventArgs e)
        {
            if (ItemsList.SelectedItem is ClipboardItem item)
                _viewModel.CopyCommand.Execute(item);
        }

        private void MenuItem_Delete(object sender, RoutedEventArgs e)
        {
            if (ItemsList.SelectedItem is ClipboardItem item)
                _viewModel.DeleteCommand.Execute(item);
        }

        private void MenuItem_ToggleFavorite(object sender, RoutedEventArgs e)
        {
            if (ItemsList.SelectedItem is ClipboardItem item)
                _viewModel.ToggleFavoriteCommand.Execute(item);
        }
    }
}
