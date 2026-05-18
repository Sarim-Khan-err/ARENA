using Arena.Data.Models;
using Arena.RealTime;

namespace Arena.Services
{
    public interface IGeminiService
    {
        Task<string> GetSparringResponseAsync(string systemPrompt, string userMessage);

        Task<EvaluationResult> EvaluateSessionAsync(string transcript);

        Task<Arena.Data.Models.CrisisCampaign?> GenerateCrisisAsync(string userProfession);
        Task<Arena.Data.Models.CrisisResult?> ResolveCrisisAsync(string situation, List<string> userAnswers);

        Task<string> EvaluateGroupSessionAsync(string scenarioTitle, List<RoomMessage> transcript);

        Task<Arena.RealTime.GeneratedScenario?> GenerateGroupScenarioAsync(List<string> professions);
    }
}