namespace _4EPlatform.Application.Features.TaskAssignments.Command.InsertTaskAssignment
{
    public record InsertTaskAssignmentDTO
    {
        public Guid TaskId { get; init; }
        public required List<Guid> UserId { get; init; }
        [PreventInjection]
        public string? actionUrl { get; set; }

    }
}
