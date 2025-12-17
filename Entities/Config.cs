using System.ComponentModel.DataAnnotations;

namespace EquityToolsBackground.Entities
{
    public class Config
    {
        [Required]
        [Key]
        public string Name { get; set; }

        public string? Description { get; set; }

        public string? Value { get; set; }

        public string? Value2 { get; set; }

        public string? ValueType { get; set; }

        public bool IsConfigurable { get; set; } = false;

        [Required]
        public DateTime When { get; set; } = DateTime.UtcNow;
    }
}
