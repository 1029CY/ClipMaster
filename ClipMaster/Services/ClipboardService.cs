using System;
using System.Drawing;
using System.Windows.Media.Imaging;
using System.Runtime.InteropServices;

namespace ClipMaster.Services
{
    public class ClipboardService : IClipboardService
    {
        public uint GetSequenceNumber()
        {
            return NativeMethods.GetClipboardSequenceNumber();
        }

        public string GetText()
        {
            if (System.Windows.Clipboard.ContainsText())
                return System.Windows.Clipboard.GetText();
            return null;
        }

        public Image GetImage()
        {
            if (!System.Windows.Clipboard.ContainsImage())
                return null;
            var source = System.Windows.Clipboard.GetImage();
            return BitmapSourceToImage(source);
        }

        public bool ContainsText()
        {
            try { return System.Windows.Clipboard.ContainsText(); }
            catch { return false; }
        }

        public bool ContainsImage()
        {
            try { return System.Windows.Clipboard.ContainsImage(); }
            catch { return false; }
        }

        public void SetText(string text)
        {
            for (int i = 0; i < 5; i++)
            {
                try
                {
                    System.Windows.Clipboard.SetText(text, System.Windows.TextDataFormat.UnicodeText);
                    return;
                }
                catch (ExternalException) { System.Threading.Thread.Sleep(50); }
            }
        }

        public void SetImage(Image image)
        {
            var bmp = new BitmapImage();
            using (var ms = new System.IO.MemoryStream())
            {
                image.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                ms.Seek(0, System.IO.SeekOrigin.Begin);
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.StreamSource = ms;
                bmp.EndInit();
                bmp.Freeze();
            }

            for (int i = 0; i < 5; i++)
            {
                try
                {
                    System.Windows.Clipboard.SetImage(bmp);
                    return;
                }
                catch (ExternalException) { System.Threading.Thread.Sleep(50); }
            }
        }

        private Image BitmapSourceToImage(BitmapSource source)
        {
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(source));
            using (var ms = new System.IO.MemoryStream())
            {
                encoder.Save(ms);
                ms.Seek(0, System.IO.SeekOrigin.Begin);
                return Image.FromStream(ms);
            }
        }
    }
}
