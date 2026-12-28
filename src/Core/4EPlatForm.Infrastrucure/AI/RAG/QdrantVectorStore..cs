using _4EPlatForm.Infrastrucure.RAG;
using Microsoft.Extensions.Configuration;
using System.Net.Http.Json;
using System.Text.Json;

public class QdrantVectorStore : IVectorStore
{
    private readonly HttpClient _httpClient;
    private readonly string _collectionName;

    public QdrantVectorStore(
        HttpClient httpClient,
        IConfiguration configuration)
    {
        _httpClient = httpClient;

        _collectionName =
            configuration["Qdrant:CollectionName"]
            ?? "task-guidelines";
    }
    public async Task AddAsync(
    Guid id,
    float[] vector,
    string role,
    string content,
    string title)
    {
        var request = new
        {
            points = new[]
            {
            new
            {
                id = id.ToString(),

                vector = new Dictionary<string, float[]>
                {
                    ["v1"] = vector
                },

                payload = new
                {
                    role,
                    content,
                    title
                }
            }
        }
        };

        var response = await _httpClient.PutAsJsonAsync(
            $"/collections/{_collectionName}/points?wait=true",
            request);

        var responseContent =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Qdrant Error: {responseContent}");
        }
    }
    public async Task<List<string>> SearchAsync(
    float[] vector,
    string role,
    int limit = 3)
    {
        var request = new
        {
            vector = new
            {
                name = "v1",
                vector = vector
            },

            limit,

            with_payload = true,

            filter = new
            {
                must = new[]
                {
                new
                {
                    key = "role",
                    match = new { value = role }
                }
            }
            }
        };

        var response = await _httpClient.PostAsJsonAsync(
            $"/collections/{_collectionName}/points/search",
            request);

        var responseContent =
            await response.Content.ReadAsStringAsync();

        if (!response.IsSuccessStatusCode)
        {
            throw new Exception(
                $"Qdrant Search Error: {responseContent}");
        }

        using var document = JsonDocument.Parse(responseContent);

        var points = document.RootElement
            .GetProperty("result");

        var results = new List<string>();

        foreach (var point in points.EnumerateArray())
        {
            var content = point
                .GetProperty("payload")
                .GetProperty("content")
                .GetString();

            if (!string.IsNullOrWhiteSpace(content))
                results.Add(content);
        }

        return results;
    }


}