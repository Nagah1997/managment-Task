namespace _4EPlatform.Application.Features.TaskResults.Command.DeleteTaskResult
{
    public record DeleteTaskResultRequest
    {
        public Guid TaskResultId { get; init; }

        public Guid TaskId { get; init; }
    }
}
