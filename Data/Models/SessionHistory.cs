using System.ComponentModel.DataAnnotations;

namespace Arena.Data.Models
{
    public class SessionHistory
    {
        [Key]
        public int Id { get; set; }

        // Links to the User
        public int UserId { get; set; }
        public User? User { get; set; }

        // Links to the Scenario they just played
        public int ScenarioId { get; set; }
        public Scenario? Scenario { get; set; }

        // The AI Evaluator Scores
        public int ClarityScore { get; set; }
        public int ConfidenceScore { get; set; }
        public int EmotionalControlScore { get; set; }

        // Stores the chat history and the AI's feedback
        public string ConversationLog { get; set; } = string.Empty;

        public DateTime DatePlayed { get; set; }
    }
}