using System.Drawing;

namespace ClipMaster.Services
{
    public interface IClipboardService
    {
        uint GetSequenceNumber();
        string GetText();
        Image GetImage();
        bool ContainsText();
        bool ContainsImage();
        void SetText(string text);
        void SetImage(Image image);
    }
}
