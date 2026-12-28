namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReturnTask
{
    public record ReturnTaskRequest
    {

        [PreventInjection]
        public required string Description { get; init; }
        [PreventInjection]
        public string? actionUrl { get; set; }
        public Guid TaskId { get; init; }
        public Guid UserId { get; init; }
    }
}
