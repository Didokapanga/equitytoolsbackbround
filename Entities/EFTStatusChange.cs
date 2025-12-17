using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class EFTStatusChange
    {
        [Key]
        public int EFTStatusChangeId { get; set; }

        public EFTStatus? OldStatus { get; set; }

        [Required]
        public EFTStatus NewStatus { get; set; }

        [Required]
        public int EFTFileId { get; set; }
        public EFTFile EFTFile { get; set; }

        [Required]
        public int UserId { get; set; }
        public User User { get; set; }
        
        [Required]
        public DateTime DoneWhen { get; set; } = DateTime.UtcNow;
    }
}
