using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class PHOLog
    {
        [Required]
        public int PHOLogId { get; set; }

        public int? BrokerPHOLogId { get; set; }

        public string? Process { get; set; }

        public string? Request { get; set; }

        public string? Response { get; set; }

        public string? CreatedBy { get; set; }

        public DateTime? CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }

        [Required]
        public DateTime UploadedWhen { get; set; } = DateTime.UtcNow;
    }
}
