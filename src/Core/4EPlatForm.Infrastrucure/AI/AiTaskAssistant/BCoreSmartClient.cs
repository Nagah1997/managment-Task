
using Microsoft.Extensions.Configuration;
using Microsoft.Identity.Client;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using UglyToad.PdfPig;

namespace _4EPlatForm.Infrastrucure.AI.AiTaskAssistant
{
    public class BCoreSmartClient : IBCoreSmartClient
    {
        private readonly HttpClient _httpClient;
        private readonly IConfiguration _configuration;

        public BCoreSmartClient(
            HttpClient httpClient,
            IConfiguration configuration)
        {
            _httpClient = httpClient;
            _configuration = configuration;
        }

        public  async Task<string> ExtractTextAsync(IFormFile file, CancellationToken cancellationToken = default)
        {

     
            if (file == null || file.Length == 0)
                throw new ArgumentException("PDF file is required.");

            if (!Path.GetExtension(file.FileName)
                .Equals(".pdf", StringComparison.OrdinalIgnoreCase))
            {
                throw new ArgumentException("Only PDF files are supported.");
            }

            var apiKey = _configuration["AI:ApiKey"]
                ?? throw new InvalidOperationException("AI:ApiKey is missing.");

            var model = _configuration["AI:Model"]
                ?? throw new InvalidOperationException("AI:Model is missing.");

            // Step 1: Extract text locally from PDF
            string extractedText;

            await using (var stream = file.OpenReadStream())
            using (var pdf = PdfDocument.Open(stream))
            {
                extractedText = string.Join(
                    "\n\n",
                    pdf.GetPages().Select((page, index) =>
                        $"--- Page {index + 1} ---\n{page.Text}"));
            }

            if (string.IsNullOrWhiteSpace(extractedText))
            {
                throw new InvalidOperationException(
                    "No readable text found. This PDF may contain scanned images.");
            }

            // Step 2: Send extracted text to Gemini
            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "chat/completions");

            request.Headers.Authorization =
                new AuthenticationHeaderValue("Bearer", apiKey);

            request.Content = JsonContent.Create(new
            {
                model,
                messages = new[]
                {
            new
            {
                role = "system",
                content = """
                    You are a document text extraction assistant.

                    Preserve the original language.
                    Preserve headings, paragraphs and page structure.
                    Do not summarize.
                    Do not invent or remove information.
                    Return the extracted document text only.
                    """
            },
            new
            {
                role = "user",
                content = extractedText
            }
        }
            });

            using var response = await _httpClient.SendAsync(
                request,
                cancellationToken);

            var json = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Gemini processing failed: {(int)response.StatusCode} - {json}");
            }

            // Step 3: Read Gemini response
            using var document = JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }





        public async Task<string> GenerateResponseAsync(
            string prompt,
            CancellationToken cancellationToken = default)
        {
            var apiKey = _configuration["AI:ApiKey"]
                ?? throw new InvalidOperationException(
                    "AI:ApiKey is missing.");

            var model = _configuration["AI:Model"]
                ?? throw new InvalidOperationException(
                    "AI:Model is missing.");

            using var request = new HttpRequestMessage(
                HttpMethod.Post,
                "chat/completions");

            request.Headers.Authorization =
                new System.Net.Http.Headers.AuthenticationHeaderValue(
                    "Bearer", apiKey);

            request.Content = JsonContent.Create(new
            {
                model,
                messages = new[]
                {
            new
            {
                role = "user",
                content = prompt
            }
        }
            });

            using var response = await _httpClient.SendAsync(
                request, cancellationToken);

            var json = await response.Content.ReadAsStringAsync(
                cancellationToken);

            if (!response.IsSuccessStatusCode)
            {
                throw new HttpRequestException(
                    $"Gemini failed: {(int)response.StatusCode} - {json}");
            }

            using var document = JsonDocument.Parse(json);

            return document.RootElement
                .GetProperty("choices")[0]
                .GetProperty("message")
                .GetProperty("content")
                .GetString() ?? string.Empty;
        }         


}
}
