using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EquityToolsBackground.Models
{
    [NotMapped]
    public class AppLogin
    {
        [Required]
        public string Name { get; set; }

        [Required]
        public string Password { get; set; }

        [Required]
        public string PublicKey { get; set; }
    }
}
