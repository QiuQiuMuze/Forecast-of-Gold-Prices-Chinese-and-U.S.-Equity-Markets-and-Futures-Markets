using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace FinanceChatAssistant
{
    /// <summary>
    /// Minimal wrapper around the OpenAI chat completions API.
    /// </summary>
    public class OpenAIClient
    {
        private readonly HttpClient _httpClient;
        private readonly string _apiKey;

        private const string Endpoint = "https://api.openai.com/v1/chat/completions";

        private const string SystemPrompt = "You are a financial analytics assistant.\n" +
            "You ONLY answer questions about:\n- Forecast of Gold Prices\n- Chinese and U.S. Equity Markets\n- Futures Markets\n\n" +
            "If the user asks anything outside these subjects, refuse and respond:\n\"抱歉，我只知道回答黄金价格、中国/美国股市和期货市场相关的问题。\"\n\n" +
            "Provide macroeconomic analysis, probability scenarios, and uncertainty disclaimers.\n" +
            "Never provide personalized trading advice, target prices, or guaranteed predictions.\n";

        public OpenAIClient(string apiKey)
        {
            _apiKey = apiKey;
            _httpClient = new HttpClient();
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", _apiKey);
        }

        public async Task<string> SendChatAsync(IEnumerable<ChatMessage> conversation)
        {
            var requestBody = new ChatCompletionRequest
            {
                Model = "gpt-5.1",
                Messages = new List<ChatMessageModel>
                {
                    new ChatMessageModel { Role = "system", Content = SystemPrompt }
                }
            };

            foreach (var message in conversation)
            {
                var role = message.Sender.Equals("User", StringComparison.OrdinalIgnoreCase) ? "user" : "assistant";
                requestBody.Messages.Add(new ChatMessageModel { Role = role, Content = message.Message });
            }

            var json = JsonSerializer.Serialize(requestBody, new JsonSerializerOptions { DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull });
            using var content = new StringContent(json, Encoding.UTF8, "application/json");
            using var response = await _httpClient.PostAsync(Endpoint, content).ConfigureAwait(false);
            response.EnsureSuccessStatusCode();

            var responseJson = await response.Content.ReadAsStringAsync().ConfigureAwait(false);
            var completion = JsonSerializer.Deserialize<ChatCompletionResponse>(responseJson);

            var messageText = completion?.Choices?[0]?.Message?.Content;
            return string.IsNullOrWhiteSpace(messageText)
                ? "抱歉，我只知道回答黄金价格、中国/美国股市和期货市场相关的问题。"
                : messageText.Trim();
        }

        private class ChatCompletionRequest
        {
            [JsonPropertyName("model")]
            public string Model { get; set; } = string.Empty;

            [JsonPropertyName("messages")]
            public List<ChatMessageModel> Messages { get; set; } = new();
        }

        private class ChatMessageModel
        {
            [JsonPropertyName("role")]
            public string Role { get; set; } = string.Empty;

            [JsonPropertyName("content")]
            public string Content { get; set; } = string.Empty;
        }

        private class ChatCompletionResponse
        {
            [JsonPropertyName("choices")]
            public List<Choice>? Choices { get; set; }
        }

        private class Choice
        {
            [JsonPropertyName("message")]
            public ChatMessageModel? Message { get; set; }
        }
    }
}
