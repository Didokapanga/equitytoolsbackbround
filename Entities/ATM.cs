using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class ATM
    {
        [Key]
        public int ATMId { get; set; }

        [Required]
        public string TerminalId { get; set; }

        [Required]
        public string AccountNumber { get; set; }

        [Required]
        public string Currency { get; set; }

        public string? BranchName { get; set; }

        public string? MinThreshold { get; set; }
    }
}
