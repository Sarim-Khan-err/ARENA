using System.ComponentModel.DataAnnotations;

namespace Arena.Data.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }
        [Required]
        public string Username { get; set; } = string.Empty;
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        public string FullName { get; set; } = string.Empty;
        public string Profession { get; set; } = string.Empty;

        public int Age { get; set; }

        public int CurrentStreak { get; set; } = 0;
        public DateTime LastSessionDate { get; set; }

        public int? CurrentArchetypeId { get; set; }
        public Archetype? CurrentArchetype { get; set; }

        public List<SessionHistory> Sessions { get; set; } = new();
    }
}