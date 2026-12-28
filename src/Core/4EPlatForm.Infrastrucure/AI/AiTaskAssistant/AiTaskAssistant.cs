
using Microsoft.Extensions.AI;

namespace _4EPlatForm.Infrastrucure.AI.AiTaskAssistant
{
    // Infrastructure/AI/AiTaskAssistant.cs
 

    public class AiTaskAssistant(IChatClient chatClient) : ITaskAssistant
    {
        private const string SystemPrompt = """
        You are a task management assistant.
        Given a rough idea, produce a clear, actionable task.
        - Title: max 80 chars, starts with a verb.
        - Description: 2-4 sentences, include acceptance criteria.
        - Priority: one of Low, Medium, High.
        Reply in the same language as the user's input.
        """;

        public async Task<TaskSuggestion> SuggestAsync(string userInput, CancellationToken ct)
        {
            var messages = new List<ChatMessage>
        {
            new(ChatRole.System, SystemPrompt),
            new(ChatRole.User, userInput)
        };

            // Structured output: بيرجّع object جاهز بدل ما تـ parse نص
            var response = await chatClient.GetResponseAsync<TaskSuggestion>(messages, cancellationToken: ct);

            return response.Result;
        }
    }
}
