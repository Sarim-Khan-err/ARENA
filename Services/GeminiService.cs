using Arena.Data.Models;
using Arena.RealTime;
using System.Text;
using System.Text.Json;

namespace Arena.Services
{
    public class GeminiService : IGeminiService
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        // We use IConfiguration to securely read the key from appsettings.json
        public GeminiService(HttpClient httpClient, IConfiguration config)
        {
            _httpClient = httpClient;
            _apiKey = config["Gemini:ApiKey"] ?? throw new ArgumentNullException("Gemini API Key is missing!");
        }

        public async Task<string> GetSparringResponseAsync(string systemPrompt, string userMessage)
        {
            // The exact URL for the Gemini 1.5 Flash model
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash-lite:generateContent?key={_apiKey}";

            // We structure the JSON payload exactly how Google's API expects it
            var payload = new
            {
                system_instruction = new { parts = new[] { new { text = systemPrompt } } },
                contents = new[]
                {
                    new { role = "user", parts = new[] { new { text = userMessage } } }
                }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            // Send the request to Google
            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                var error = await response.Content.ReadAsStringAsync();
                throw new HttpRequestException($"Gemini API Error: {response.StatusCode} - {error}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            // Parse the response to extract just the AI's text
            using var document = JsonDocument.Parse(responseJson);
            var root = document.RootElement;

            var aiText = root.GetProperty("candidates")[0]
                             .GetProperty("content")
                             .GetProperty("parts")[0]
                             .GetProperty("text").GetString();

            return aiText ?? "Error: Could not parse AI response.";
        }

        // Add this method inside your GeminiService class

        public async Task<EvaluationResult> EvaluateSessionAsync(string transcript)
        {
            string url = $"https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key={_apiKey}";

            // The strict instructions forcing the AI to output parseable data
            string systemPrompt = @"You are an expert behavioral psychologist and executive coach. 
    Read the following transcript of a negotiation scenario.
    You MUST respond with ONLY a valid JSON object matching this exact structure, with no markdown formatting or extra text:
    {
        ""ClarityScore"": 85,
        ""ConfidenceScore"": 70,
        ""EmotionalControlScore"": 90,
        ""Feedback"": ""Your personalized feedback paragraph here explaining why they got these scores and how to improve.""
    }
    Scores must be integers between 0 and 100. Do not include markdown code blocks like ```json.";

            var payload = new
            {
                system_instruction = new { parts = new[] { new { text = systemPrompt } } },
                contents = new[]
                {
            new { role = "user", parts = new[] { new { text = transcript } } }
        }
            };

            var jsonPayload = JsonSerializer.Serialize(payload);
            var content = new StringContent(jsonPayload, Encoding.UTF8, "application/json");

            var response = await _httpClient.PostAsync(url, content);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException($"Evaluation Failed: {response.StatusCode}");
            }

            var responseJson = await response.Content.ReadAsStringAsync();

            using var document = JsonDocument.Parse(responseJson);
            var aiText = document.RootElement.GetProperty("candidates")[0]
                             .GetProperty("content")
                             .GetProperty("parts")[0]
                             .GetProperty("text").GetString();

            if (string.IsNullOrWhiteSpace(aiText))
            {
                throw new Exception("AI returned empty evaluation.");
            }

            // Safety net: Sometimes the AI ignores the rule and wraps the JSON in markdown anyway.
            // This cleans it up so C# doesn't crash when trying to read it.
            string cleanJson = aiText.Replace("```json", "").Replace("```", "").Trim();

            try
            {
                // Convert the JSON string directly into our C# Object!
                var result = JsonSerializer.Deserialize<EvaluationResult>(cleanJson);
                return result ?? new EvaluationResult();
            }
            catch
            {
                // Fallback just in case the AI messes up the format
                return new EvaluationResult
                {
                    ClarityScore = 50,
                    ConfidenceScore = 50,
                    EmotionalControlScore = 50,
                    Feedback = "Evaluation parsing failed, but the session was recorded."
                };
            }
        }

        public async Task<CrisisCampaign?> GenerateCrisisAsync(string userProfession)
        {
            string prompt = $@"
        You are a high-stakes scenario simulator. The user is a: '{userProfession}'.
        Generate a sudden, intense crisis SPECIFIC TO THEIR EXACT STAGE OF LIFE OR PROFESSION.
        - If they are a High School or University Student, it MUST be an academic, social, or campus crisis.
        - If they are an Early Career Professional or Founder, it MUST be a workplace or business crisis.
        
        First, provide a highly detailed Context that explains the ENTIRE scenario upfront so the user knows exactly what is happening.
        Then, create exactly 5 rapid-fire follow-up questions as the event unfolds.
        
        CRITICAL FORMATTING RULES FOR RAPID-FIRE:
        - The 'QuestionText' MUST be a single, short sentence (max 12 words) describing the immediate problem.
        - Options A, B, and C MUST be extremely short (max 5 words each). Do not write full sentences. (A is safe, B is aggressive, C is creative).
        
        Return ONLY valid JSON. Use this exact schema:
        {{
            ""Context"": ""(Detailed overarching briefing, max 5 sentences)"",
            ""Questions"": [
                {{
                    ""QuestionText"": ""(Max 12 words)"",
                    ""OptionA"": ""(Max 5 words)"",
                    ""OptionB"": ""(Max 5 words)"",
                    ""OptionC"": ""(Max 5 words)""
                }}
            ]
        }}";

            try
            {
                var rawJson = await GetSparringResponseAsync("You are a JSON generator.", prompt);
                rawJson = rawJson.Replace("```json", string.Empty).Replace("```", string.Empty).Trim();
                return JsonSerializer.Deserialize<CrisisCampaign>(rawJson);
            }
            catch
            {
                return null;
            }
        }

        public async Task<CrisisResult?> ResolveCrisisAsync(string situation, List<string> userAnswers)
        {
            string prompt = $@"
        The user faced this overarching crisis: '{situation}'
        As the crisis unfolded, they made these 5 rapid-fire decisions:
        1. {userAnswers[0]}
        2. {userAnswers[1]}
        3. {userAnswers[2]}
        4. {userAnswers[3]}
        5. {userAnswers[4]}
        
        Generate the final consequence of their combined actions. Then, score their overall performance out of 100 for Clarity, Confidence, and Emotional Control.
        
        Return ONLY valid JSON. Use this exact schema:
        {{
            ""Consequence"": ""(The final result of their actions, max 4 sentences)"",
            ""ClarityScore"": (integer 0-100),
            ""ConfidenceScore"": (integer 0-100),
            ""EmotionalControlScore"": (integer 0-100)
        }}";

            try
            {
                var rawJson = await GetSparringResponseAsync("You are a JSON evaluator.", prompt);
                rawJson = rawJson.Replace("```json", string.Empty).Replace("```", string.Empty).Trim();
                return JsonSerializer.Deserialize<CrisisResult>(rawJson);
            }
            catch
            {
                return null;
            }
        }

        // Add this inside your GeminiService class:
        public async Task<string> EvaluateGroupSessionAsync(string scenarioTitle, List<RoomMessage> transcript)
        {
            // Compile the transcript
            var chatLog = $"Scenario: {scenarioTitle}\n\nTranscript:\n";
            foreach (var msg in transcript)
            {
                chatLog += $"[{msg.Role} - {msg.Username}]: {msg.Text}\n";
            }

            string prompt = $@"
        You are an expert corporate communications evaluator. Analyze this real-time multiplayer roleplay transcript.
        
        {chatLog}
        
        Provide a comprehensive evaluation. Structure your response EXACTLY like this using markdown:
        ### Group Dynamics
        (Evaluate how the team functioned as a unit. Did they resolve the crisis? Did they communicate well?)
        
        ### Individual Feedback
        (Provide a bulleted list analyzing each specific role/player. Highlight one strength and one area for improvement for each person.)
        
        ### Final Verdict
        (A one-sentence summary of the outcome.)";

            try
            {
                return await GetSparringResponseAsync("You are a strict but fair corporate evaluator.", prompt);
            }
            catch
            {
                return "The evaluation engine encountered an error. Transcript could not be processed.";
            }
        }

        public async Task<Arena.RealTime.GeneratedScenario?> GenerateGroupScenarioAsync(List<string> professions)
        {
            string profs = string.Join(", ", professions);
            int playerCount = professions.Count;

            string prompt = $@"
        You are a crisis simulator. A group of {playerCount} people with the following real-world professions have entered a room together: {profs}.
        Generate a highly specific, intense professional crisis for them to roleplay together.
        
        Return ONLY valid JSON. Use this exact schema:
        {{
            ""Title"": ""(1-sentence title, max 8 words)"",
            ""Description"": ""(Provide a 3-4 sentence detailed briefing of the crisis, explaining exactly what went wrong and what this group needs to resolve)"",
            ""Roles"": [
                ""(Role 1 - e.g., Lead Engineer)"",
                ""(Role 2 - e.g., Angry Client)""
            ] 
        }}
        CRITICAL: The 'Roles' array MUST contain EXACTLY {playerCount} specific roles tailored to this crisis.";

            try
            {
                var rawJson = await GetSparringResponseAsync("You are a JSON generator.", prompt);
                rawJson = rawJson.Replace("```json", string.Empty).Replace("```", string.Empty).Trim();
                return System.Text.Json.JsonSerializer.Deserialize<Arena.RealTime.GeneratedScenario>(rawJson);
            }
            catch
            {
                return null;
            }
        }
    }


}