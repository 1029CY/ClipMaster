using System;
using System.Drawing;
using System.Windows;
using System.Windows.Input;
using WinForms = System.Windows.Forms;
using ClipMaster.Models;
using ClipMaster.ViewModels;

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

            double left = pt.X + 50;
            double top = pt.Y + 30;

            if (left + Width > workingArea.Right)
                left = workingArea.Right - Width;
            if (top + Height > workingArea.Bottom)
                top = pt.Y - Height - 10;

            Left = left;
            Top = top;
        }

        public new void Show()
        {
            PositionAtCursor();
            base.Show();
        }

        public void Refresh()
        {
            Dispatcher.Invoke(() => _viewModel.Refresh());
        }

        private void Window_Deactivated(object sender, EventArgs e)
        {
            Hide();
        }

        private void Window_Loaded(object sender, RoutedEventArgs e)
        {
            SearchBox.Focus();
        }

        private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Escape)
            {
                Hide();
                e.Handled = true;
            }
        }

        private void ItemsList_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (ItemsList.SelectedItem is ClipboardItem item)
            {
                _viewModel.PasteCommand.Execute(item);
            }
        }

        private void OnPasteRequested(ClipboardItem item)
        {
            Dispatcher.Invoke(async () =>
            {
                await System.Threading.Tasks.Task.Delay(200);
                Hide();
            });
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
