using _4EPlatForm.Infrastrucure.RAG;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

public class GeminiAIService : IAIService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiAIService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }

    public async Task<string> GenerateAsync(
        string prompt,
        CancellationToken cancellationToken = default)
    {
        var model = _configuration["AI:Model"]
                    ?? throw new Exception("AI Model is missing.");

        var request = new
        {
            model,

            messages = new[]
            {
            new
            {
                role = "user",
                content = prompt
            }
        },

            temperature = 0.2
        };

        using var response = await _httpClient.PostAsJsonAsync(
            "chat/completions",
            request,
            cancellationToken);

        var responseContent = await response.Content.ReadAsStringAsync(
            cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Gemini API Error: {(int)response.StatusCode}\n" +
                $"Details: {responseContent}");
        }

        using var document = JsonDocument.Parse(responseContent);

        var content = document.RootElement
            .GetProperty("choices")[0]
            .GetProperty("message")
            .GetProperty("content")
            .GetString();

        return content
            ?? throw new Exception("Empty Gemini response.");
    }

}