using _4EPlatform.Application.Features.AI.RAG.GenratetASKbyRag;
using _4EPlatForm.Infrastrucure.RAG;
using MediatR;
using System.Text.Json;

public class GenerateTaskHandler
    : IRequestHandler<GenerateTaskCommand, GeneratedTaskDto>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IEmbeddingService _embeddingService;
    private readonly IVectorStore _vectorStore;
    private readonly IAIService _aiService;

    public GenerateTaskHandler(
        IUnitOfWork unitOfWork,
        IEmbeddingService embeddingService,
        IVectorStore vectorStore,
        IAIService aiService)
    {
        _unitOfWork = unitOfWork;
        _embeddingService = embeddingService;
        _vectorStore = vectorStore;
        _aiService = aiService;
    }

    public async Task<GeneratedTaskDto> Handle(
        GenerateTaskCommand request,
        CancellationToken cancellationToken)
    {
        // 1. Get Role constraints from SQL Server
        var role = await _unitOfWork.Repository<TaskRole>()
               .GetAllAsTracking(x => x.Id == request.RoleId).FirstOrDefaultAsync();
        if (role == null)
            throw new Exception("Task Role not found.");

        // 2. Convert user problem to Vector
        var queryVector = await _embeddingService.GenerateAsync(
            request.Problem,
            cancellationToken);

        // 3. Retrieve relevant guidelines from Qdrant
        var guidelines = await _vectorStore.SearchAsync(
            queryVector,
            role?.RoleName,
            limit: 3);

        var context = string.Join("\n\n", guidelines);

        // 4. Build the Prompt
        // 4. Build the Prompt
        var prompt = $$"""
    You are an expert task management assistant.

    User Problem:
    {{request.Problem}}

    User Role:
    {{role?.RoleName}}

    Maximum Title Length:
    {{role?.MaxTitleLength}}

    Maximum Description Length:
    {{role?.MaxDescriptionLength}}

    Retrieved Guidelines:
    {{context}}

    Instructions:
    - Follow the retrieved guidelines.
    - Respect the maximum title length.
    - Respect the maximum description length.
    - Do not invent technical facts.
    - Return valid JSON only.

    Required JSON:
    {
        "title": "",
        "description": "",
        "priority": ""
    }
    """;
        // 5. Generate Task using Gemini
        var result = await _aiService.GenerateAsync(
            prompt, cancellationToken);

        // 6. Deserialize JSON
        var task = JsonSerializer.Deserialize<GeneratedTaskDto>(
            result,
            new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true
            });

        if (task == null)
            throw new Exception("AI returned invalid task data.");

        // 7. Validate constraints
        if (task.Title.Length > role.MaxTitleLength)
            throw new Exception("Generated title exceeds maximum length.");

        if (task.Description.Length > role.MaxDescriptionLength)
            throw new Exception(
                "Generated description exceeds maximum length.");

        return task;
    }
}