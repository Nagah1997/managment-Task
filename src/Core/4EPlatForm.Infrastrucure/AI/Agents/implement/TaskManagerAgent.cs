using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using OpenAI.Chat;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class TaskManagerAgent : IManagmentAgentService
    {
        private readonly ChatClient _client;

        private readonly IStatisticsAgent _statisticsAgent;
        private readonly IOverdueAgent _overdueAgent;
        private readonly IStatusAgent _statusAgent;
        private readonly IUserTasksAgent _userTasksAgent;

        private readonly JsonSerializerOptions _jsonOptions =
            new()
            {
                PropertyNameCaseInsensitive = true
            };

        public TaskManagerAgent(
            ChatClient client,
            IStatisticsAgent statisticsAgent,
            IOverdueAgent overdueAgent,
            IStatusAgent statusAgent,
            IUserTasksAgent userTasksAgent)
        {
            _client = client;
            _statisticsAgent = statisticsAgent;
            _overdueAgent = overdueAgent;
            _statusAgent = statusAgent;
            _userTasksAgent = userTasksAgent;
        }

        public async Task<string> AskAsync(string question)
        {
            List<ChatMessage> messages =
            [
                new SystemChatMessage("""
                You are the Manager Agent of a task management system.

                You coordinate multiple specialized AI agents.

                Available agents:

                1. StatisticsAgent:
                   Gets total tasks and task statistics.

                2. OverdueAgent:
                   Gets all overdue tasks.

                3. StatusAgent:
                   Gets tasks by status.

                4. UserTasksAgent:
                   Gets tasks belonging to a specific user.

                Rules:
                - Understand the user's question first.
                - Select the appropriate agent or agents.
                - You can call multiple agents if necessary.
                - Never invent database information.
                - Use agent results to answer the user.
                - You are responsible for combining results.
                - Answer in the same language as the user.
                - If a user ID is missing, ask for it.
                """),

            new UserChatMessage(question)
            ];

            ChatTool statisticsTool = ChatTool.CreateFunctionTool(
                functionName: "StatisticsAgent",
                functionDescription:
                    "Delegates to StatisticsAgent to get overall task statistics.",
                functionParameters: BinaryData.FromString("""
            {
                "type": "object",
                "properties": {},
                "additionalProperties": false
            }
            """)
            );

            ChatTool overdueTool = ChatTool.CreateFunctionTool(
                functionName: "OverdueAgent",
                functionDescription:
                    "Delegates to OverdueAgent to retrieve overdue tasks.",
                functionParameters: BinaryData.FromString("""
            {
                "type": "object",
                "properties": {},
                "additionalProperties": false
            }
            """)
            );

            ChatTool statusTool = ChatTool.CreateFunctionTool(
                functionName: "StatusAgent",
                functionDescription:
                    "Delegates to StatusAgent to retrieve tasks by status.",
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
                        ]
                    }
                },
                "required": ["status"],
                "additionalProperties": false
            }
            """)
            );

            ChatTool userTasksTool = ChatTool.CreateFunctionTool(
                functionName: "UserTasksAgent",
                functionDescription:
                    "Delegates to UserTasksAgent to get tasks for a specific user.",
                functionParameters: BinaryData.FromString("""
            {
                "type": "object",
                "properties": {
                    "userId": {
                        "type": "string",
                        "format": "uuid"
                    }
                },
                "required": ["userId"],
                "additionalProperties": false
            }
            """)
            );

            ChatCompletionOptions options = new()
            {
                Tools =
            {
                statisticsTool,
                overdueTool,
                statusTool,
                userTasksTool
            }
            };

            const int maxIterations = 10;

            for (int i = 0; i < maxIterations; i++)
            {
                ChatCompletion completion =
                    await _client.CompleteChatAsync(messages, options);

                if (completion.FinishReason == ChatFinishReason.Stop)
                {
                    return string.Join(
                        "\n",
                        completion.Content.Select(x => x.Text));
                }

                if (completion.FinishReason != ChatFinishReason.ToolCalls)
                {
                    throw new InvalidOperationException(
                        $"Unexpected completion reason: {completion.FinishReason}");
                }

                messages.Add(new AssistantChatMessage(completion));

                foreach (var toolCall in completion.ToolCalls)
                {
                    string result;

                    try
                    {
                        switch (toolCall.FunctionName)
                        {
                            case "StatisticsAgent":
                                {
                                    var data =
                                        await _statisticsAgent.ExecuteAsync();

                                    result = JsonSerializer.Serialize(data);
                                    break;
                                }

                            case "OverdueAgent":
                                {
                                    var data =
                                        await _overdueAgent.ExecuteAsync();

                                    result = JsonSerializer.Serialize(data);
                                    break;
                                }

                            case "StatusAgent":
                                {
                                    var args =
                                        JsonSerializer.Deserialize<StatusArguments>(
                                            toolCall.FunctionArguments.ToString(),
                                            _jsonOptions);

                                    if (args == null ||
                                        string.IsNullOrWhiteSpace(args.Status))
                                    {
                                        throw new ArgumentException(
                                            "Status is required.");
                                    }

                                    var data =
                                        await _statusAgent.ExecuteAsync(args.Status);

                                    result = JsonSerializer.Serialize(data);
                                    break;
                                }

                            case "UserTasksAgent":
                                {
                                    var args =
                                        JsonSerializer.Deserialize<UserTasksArguments>(
                                            toolCall.FunctionArguments.ToString(),
                                            _jsonOptions);

                                    if (args == null ||
                                        !Guid.TryParse(args.UserId, out var userId) ||
                                        userId == Guid.Empty)
                                    {
                                        throw new ArgumentException(
                                            "Valid UserId is required.");
                                    }

                                    var data =
                                        await _userTasksAgent.ExecuteAsync(userId);

                                    result = JsonSerializer.Serialize(data);
                                    break;
                                }

                            default:
                                throw new InvalidOperationException(
                                    $"Unknown agent: {toolCall.FunctionName}");
                        }
                    }
                    catch (Exception ex)
                    {
                        result = JsonSerializer.Serialize(new
                        {
                            success = false,
                            error = ex.Message
                        });
                    }

                    messages.Add(
                        new ToolChatMessage(toolCall.Id, result));
                }
            }

            throw new Exception(
                "Manager Agent reached maximum iterations.");
        }
    }

    public class StatusArguments
    {
        public string Status { get; set; } = string.Empty;
    }

    public class UserTasksArguments
    {
        public string UserId { get; set; } = string.Empty;
    }
    
    }

