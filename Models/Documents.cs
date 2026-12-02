using System;

namespace PartnerPortal.Models
{
    public class Document
    {
        public int Id { get; set; }
        public int PartnerId { get; set; }
        public string Title { get; set; } = null!;
        public string FilePath { get; set; } = null!;
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

        public Partner Partner { get; set; } = null!;
    }
}