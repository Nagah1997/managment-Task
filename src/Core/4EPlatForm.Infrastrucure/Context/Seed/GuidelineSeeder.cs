using _4EPlatForm.Infrastrucure.RAG;

public class GuidelineSeeder
{
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;

    public GuidelineSeeder(
        IEmbeddingService embeddingService,
        IVectorStore vectorStore)
    {
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
    }

    public async Task SeedAsync()
    {
        foreach (var guideline in TaskGuidelines.GetAll())
        {
            var vector = await _embeddingService.GenerateDocumentAsync(
                guideline.Content);

            await _vectorStore.AddAsync(
                Guid.NewGuid(),
                vector,
                guideline.Role,
                guideline.Content,
                guideline.Title);
        }
    }
}