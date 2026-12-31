using _4EPlatform.Domain.Models;
using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.ResponseDTO;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using OpenAI.Chat;


using System.Text.Json;


namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class TaskAgent : IAgentService
    {
        private readonly ChatClient _client;
        private readonly IUnitOfWork _unitOfWork;
  
        public TaskAgent(ChatClient client ,IUnitOfWork unitOfWork)
        {
            _client = client;
            _unitOfWork = unitOfWork;
        }
        public async Task<TaskStatisticsDto> GetTasksStatistics()
        {
            var now = DateTime.Now;

            var query = _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => true);


            var statistics = new TaskStatisticsDto
            {
                TotalTasks = await query.CountAsync(),

                Incoming = await query.CountAsync(
                    x => x.Status == taskStatus.Incoming),

                InProgress = await query.CountAsync(
                    x => x.Status == taskStatus.InProgress),

                UnderReview = await query.CountAsync(
                    x => x.Status == taskStatus.UnderReview),

                Returned = await query.CountAsync(
                    x => x.Status == taskStatus.Returned),

                Archived = await query.CountAsync(
                    x => x.Status == taskStatus.Archived),

                Draft = await query.CountAsync(
                    x => x.Status == taskStatus.Draft),

                Overdue = await query.CountAsync(
                    x => x.DueDate.HasValue &&
                         x.DueDate.Value < now)
            };

            return statistics;
        }
        public async Task<List<TaskAgentResponse>> GetTasksByUser(Guid userId)
        {
            var tasks = await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => x.OwnerId == userId)
                .Select(x => new TaskAgentResponse
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Status = x.Status.ToString(),
                    DueDate = x.DueDate
                })
                .ToListAsync();

            return tasks;
        }
        public async Task<List<TaskAgentResponse>> GetTasksByStatus(
            string status)
        {
            if (!Enum.TryParse<taskStatus>(
                status,
                true,
                out var statusValue) ||
                !Enum.IsDefined(typeof(taskStatus), statusValue))
            {
                throw new ArgumentException(
                    $"Invalid task status: {status}");
            }

            var tasks = await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => x.Status == statusValue)
                .Select(x => new TaskAgentResponse
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Status = x.Status.ToString(),
                    DueDate = x.DueDate
                })
                .ToListAsync();

            return tasks;
        }
        public async Task<List<GetAllTaskDtolate>> GetOverdueTasks()
        {

            var list = await _unitOfWork.Repository<_4EPlatform.Domain.Models.Task>().GetAllAsTracking( x =>
            x.DueDate<=DateTime.Now
          
        
       )

                .Select(x => new GetAllTaskDtolate()
                {
                    Id = x.Id,
                    NameAr = x.NameAr,


                })
                .ToListAsync();
            return list;
        }
        public async Task<string> AskAsync(string question)
        {
            List<ChatMessage> messages =
            [
                new SystemChatMessage(
            "You are an AI assistant for a software development team. " +
            "Use available tools when necessary."
             ),
             new UserChatMessage(question)
             ];

            ChatTool overdueTool = ChatTool.CreateFunctionTool(
                functionName: "GetOverdueTasks",
                functionDescription: "Gets overdue tasks from the database."
            );
            ChatTool statusTool = ChatTool.CreateFunctionTool(
           functionName: "GetTasksByStatus",

           functionDescription:
               "Gets tasks by their status.",

           functionParameters: BinaryData.FromString("""
    {
        "type": "object",
        "properties": {
            "status": {
                "type": "string",
                "enum": [
                    "Incoming",
                    "InProgress",
                    "UnderReview",
                    "Returned",
                    "Archived",
                    "Draft"
                ],
                "description": "The status of the task."
            }
        },
        "required": ["status"],
        "additionalProperties": false
    }
    """)
       );
            ChatTool userTool = ChatTool.CreateFunctionTool(
    functionName: "GetTasksByUser",

    functionDescription:
        "Gets all tasks owned by a specific user using OwnerId.",

    functionParameters: BinaryData.FromString("""
    {
        "type": "object",
        "properties": {
            "userId": {
                "type": "string",
                "format": "uuid",
                "description": "The GUID of the task owner."
            }
        },
        "required": ["userId"],
        "additionalProperties": false
    }
    """)
);
            ChatTool statisticsTool = ChatTool.CreateFunctionTool(
    functionName: "GetTasksStatistics",
    functionDescription:
        "Gets overall statistics about tasks in the system, including total tasks, counts by status, and overdue tasks."
);
            ChatCompletionOptions options = new()
            {
                Tools = { overdueTool, statusTool, userTool, statisticsTool }
            };

            int maxIterations = 5;

            for (int i = 0; i < maxIterations; i++)
            {
                ChatCompletion completion =
                    await _client.CompleteChatAsync(messages, options);

                if (completion.FinishReason == ChatFinishReason.Stop)
                {
                    return completion.Content[0].Text;
                }

                if (completion.FinishReason == ChatFinishReason.ToolCalls)
                {
                    messages.Add(new AssistantChatMessage(completion));

                    foreach (var toolCall in completion.ToolCalls)
                    {
                        string result = string.Empty;

                        switch (toolCall.FunctionName)
                        {
                            case "GetOverdueTasks":

                                var tasks = await GetOverdueTasks();

                                result = JsonSerializer.Serialize(tasks);

                                break;

                            case "GetTasksByStatus":

                                var arguments =
                                    JsonSerializer.Deserialize<GetTasksByStatusArguments>(
                                        toolCall.FunctionArguments.ToString()
                                    );

                                if (arguments is null || string.IsNullOrWhiteSpace(arguments.Status))
                                    throw new ArgumentException("Status is required.");

                                var statusTasks = await GetTasksByStatus(arguments.Status);

                                result = JsonSerializer.Serialize(statusTasks);

                                break;
                            case "GetTasksByUser":

                                var userArguments =
                                    JsonSerializer.Deserialize<GetTasksByUserArguments>(
                                        toolCall.FunctionArguments.ToString()
                                    );

                                if (userArguments is null ||
                                    userArguments.UserId == Guid.Empty)
                                {
                                    throw new ArgumentException("Invalid UserId.");
                                }

                                var userTasks = await GetTasksByUser(
                                    userArguments.UserId
                                );

                                result = JsonSerializer.Serialize(userTasks);

                                break;
                            case "GetTasksStatistics":

                                var statistics = await GetTasksStatistics();

                                result = JsonSerializer.Serialize(statistics);

                                break;
                            default:
                                throw new InvalidOperationException(
                                    "Unknown tool."
                                );
                        }

                        messages.Add(
                            new ToolChatMessage(toolCall.Id, result)
                        );
                    }
                }
            }

            throw new Exception("Maximum agent iterations reached.");
        }
    }
    public class GetAllTaskDtolate
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string? NameEn { get; set; }
    }
    public class GetTasksByStatusArguments
    {
        public string Status { get; set; } = string.Empty;
    }
    public class TaskAgentResponse
    {
        public Guid Id { get; set; }

        public string NameAr { get; set; } = string.Empty;

        public string NameEn { get; set; } = string.Empty;

        public string Status { get; set; } = string.Empty;

        public DateTime? DueDate { get; set; }
    }
    public class GetTasksByUserArguments
    {
        public Guid UserId { get; set; }
    }
    public class TaskStatisticsDto
    {
        public int TotalTasks { get; set; }

        public int Incoming { get; set; }
        public int InProgress { get; set; }
        public int UnderReview { get; set; }
        public int Returned { get; set; }
        public int Archived { get; set; }
        public int Draft { get; set; }

        public int Overdue { get; set; }
    }

}
