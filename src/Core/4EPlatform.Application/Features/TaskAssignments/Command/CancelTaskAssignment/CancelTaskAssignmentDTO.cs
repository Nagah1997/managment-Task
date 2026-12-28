namespace _4EPlatform.Application.Features.TaskAssignments.Command.CancelTaskAssignment
{
    public record CancelTaskAssignmentDTO
    {
        public Guid TaskId { get; init; }


        public Guid? UserId { get; init; }
        public string? Email { get; set; }


        [PreventInjection]
        public string? CancellationNote { get; init; }
    }
}
