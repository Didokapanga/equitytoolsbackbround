using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class ATMBalance
    {
        [Key]
        public int ATMBalanceId { get; set; }

        [Required]
        public double Value { get; set; }

        [Required]
        public DateTime CreatedWhen { get; set; } = DateTime.UtcNow;
    }
}
