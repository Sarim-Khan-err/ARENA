namespace Arena.Data.Models
{
    public class CrisisCampaign
    {
        public string Context { get; set; } = string.Empty;
        public List<CrisisQuestion> Questions { get; set; } = new();
    }

    public class CrisisQuestion
    {
        public string QuestionText { get; set; } = string.Empty;
        public string OptionA { get; set; } = string.Empty;
        public string OptionB { get; set; } = string.Empty;
        public string OptionC { get; set; } = string.Empty;
    }

    public class CrisisResult
    {
        public string Consequence { get; set; } = string.Empty;
        public int ClarityScore { get; set; }
        public int ConfidenceScore { get; set; }
        public int EmotionalControlScore { get; set; }
    }
}