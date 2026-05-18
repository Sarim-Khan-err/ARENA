using System.ComponentModel.DataAnnotations;

namespace Arena.Data.Models
{
    public class Archetype
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        public string BadgeColor { get; set; } = "bg-secondary";
    }
}