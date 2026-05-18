using System.ComponentModel.DataAnnotations;

namespace Arena.Data.Models
{
    public class Scenario
    {
        [Key]
        public int Id { get; set; }

        [Required]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [Required]
        public string SystemPrompt { get; set; } = string.Empty;

        // If null, it's a general scenario for everyone. If populated, it matches the user's profession.
        public string? TargetProfession { get; set; }

        public string DifficultyBadge { get; set; } = "MEDIUM";

        // For custom user-created scenarios
        public bool IsCustom { get; set; } = false;
        public int? CreatedByUserId { get; set; }
        public User? CreatedByUser { get; set; }
    }
}