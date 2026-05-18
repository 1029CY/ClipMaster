namespace ClipMaster.Models
{
    public class AppSettings
    {
        public bool AutoStart { get; set; } = false;
        public int MaxItems { get; set; } = 500;
        public int MaxDays { get; set; } = 30;
        public bool RecordText { get; set; } = true;
        public bool RecordImage { get; set; } = true;
        public bool EnableDedup { get; set; } = true;
        public bool DoubleClickPaste { get; set; } = false;
        public string HotkeyModifiers { get; set; } = "Control";
        public string HotkeyKey { get; set; } = "Oem3";
        public string Theme { get; set; } = "System";
    public string Language { get; set; } = "zh-CN";
    }
}
