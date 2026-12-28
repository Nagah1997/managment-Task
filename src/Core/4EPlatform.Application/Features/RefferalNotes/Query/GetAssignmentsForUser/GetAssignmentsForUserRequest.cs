namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetAssignmentsForUser
{
    public record GetAssignmentsForUserRequest
    {
        public Guid taskId { get; init; }
    }
}
