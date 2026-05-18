using Xunit;
using ClipMaster.Services;

namespace ClipMaster.Tests.Services
{
    public class ClipboardServiceTests
    {
        [StaFact]
        public void SetText_And_GetText_RoundTrip()
        {
            var service = new ClipboardService();
            service.SetText("test content");
            Assert.True(service.ContainsText());
            Assert.Equal("test content", service.GetText());
        }

        [StaFact]
        public void GetSequenceNumber_ReturnsPositiveValue()
        {
            var service = new ClipboardService();
            uint seq = service.GetSequenceNumber();
            Assert.True(seq > 0);
        }

        [StaFact]
        public void SequenceNumber_IncrementsAfterClipboardChange()
        {
            var service = new ClipboardService();
            uint before = service.GetSequenceNumber();
            service.SetText("change test");
            uint after = service.GetSequenceNumber();
            Assert.True(after > before);
        }

        [StaFact]
        public void ContainsText_ReturnsBool_WhenCalled()
        {
            var service = new ClipboardService();
            Assert.IsType<bool>(service.ContainsText());
        }
    }
}
