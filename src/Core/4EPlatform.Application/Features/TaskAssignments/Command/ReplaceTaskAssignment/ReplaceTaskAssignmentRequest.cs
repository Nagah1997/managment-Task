namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReplaceTaskAssignment
{
    public record ReplaceTaskAssignmentRequest
    {
        public Guid TaskId { get; init; }
        public Guid? ReplaceUserId { get; init; }
        public Guid UserId { get; init; }

        // ملاحظة الاستبدال
        [PreventInjection]
        public string? ReplacementNote { get; set; }
        [PreventInjection]
        public string? actionUrl { get; set; }
    }
}
