using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class DataSync
    {
        [Key]
        public int DataSyncId { get; set; }

        [Required]
        public DataSyncType Type { get; set; }
        
        [Required]
        public DateTime When { get; set; } = DateTime.UtcNow;

        public DateTime? LastRowDate { get; set; }

        public int? LastRowId { get; set; }

        public int Count { get; set; } = 0;
    }
}
