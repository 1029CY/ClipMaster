using System;

namespace ClipMaster.Models
{
    public class ClipboardItem
    {
        public int Id { get; set; }
        public ContentType ContentType { get; set; }
        public string ContentText { get; set; }
        public string ContentPath { get; set; }
        public string ThumbnailPath { get; set; }
        public string ContentHash { get; set; }
        public string SourceApp { get; set; }
        public bool IsFavorite { get; set; }
        public bool IsDeleted { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
    }
}
