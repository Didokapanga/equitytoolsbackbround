using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class AFB120StatementDetail
    {

        [Key]
        public int StatementDetailId { get; set; }

        [Required]
        public int StatementId { get; set; }

        public AFB120Statement Statement { get; set; }

        [Required]
        public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;
    }
}
