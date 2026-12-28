using _4EPlatForm.Infrastrucure.RAG;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json.Serialization;

public class GeminiEmbeddingService : IEmbeddingService
{
    private readonly HttpClient _httpClient;
    private readonly IConfiguration _configuration;

    public GeminiEmbeddingService(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;
        _configuration = configuration;
    }
    public Task<float[]> GenerateAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        return GenerateEmbeddingAsync(
            text, "RETRIEVAL_QUERY", cancellationToken);
    }

    public Task<float[]> GenerateDocumentAsync(
        string text,
        CancellationToken cancellationToken = default)
    {
        return GenerateEmbeddingAsync(
            text, "RETRIEVAL_DOCUMENT", cancellationToken);
    }



    private async Task<float[]> GenerateEmbeddingAsync(
    string text,
    string taskType,
    CancellationToken cancellationToken)
    {
        var apiKey = _configuration["AI:ApiKey"];

        var model = _configuration["AI:EmbeddingModel"]
                    ?? "gemini-embedding-001";

        var url =
            $"https://generativelanguage.googleapis.com/v1beta/models/{model}:embedContent";  


        var request = new
        {
            content = new
            {
                parts = new[] { new { text } }
            },
            task_type = taskType
        };

        // أكمل إرسال الطلب وقراءة embedding.values
        using var message = new HttpRequestMessage(
          HttpMethod.Post, url);

        message.Headers.Add("x-goog-api-key", apiKey);

        message.Content = JsonContent.Create(request);

        var response = await _httpClient.SendAsync(
            message, cancellationToken);

        response.EnsureSuccessStatusCode();

        var result = await response.Content
            .ReadFromJsonAsync<EmbeddingResponse>(
                cancellationToken: cancellationToken);

        return result?.Embedding?.Values?.ToArray()
            ?? throw new Exception("Embedding generation failed");
    }   

    private class EmbeddingResponse
    {
        [JsonPropertyName("embedding")]
        public EmbeddingData? Embedding { get; set; }
    }

    private class EmbeddingData
    {
        [JsonPropertyName("values")]
        public List<float>? Values { get; set; }
    }
}