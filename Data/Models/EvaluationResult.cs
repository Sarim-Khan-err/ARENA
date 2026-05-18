namespace Arena.Data.Models
{
    public class EvaluationResult
    {
        public int ClarityScore { get; set; }
        public int ConfidenceScore { get; set; }
        public int EmotionalControlScore { get; set; }
        public string Feedback { get; set; } = string.Empty;
    }
}