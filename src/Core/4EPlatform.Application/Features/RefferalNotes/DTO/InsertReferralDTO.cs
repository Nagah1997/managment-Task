using _4EPlatform.Application.Features.Tasks.Command.Insert;

namespace _4EPlatform.Application.Features.RefferalNotes.DTO
{
    public class InsertReferralDTO
    {
        public Guid TaskId { get; init; }
        [PreventInjection]
        public required string ReferralNote { get; init; }
        public List<Guid> UserIds { get; init; } = new List<Guid>();

        public List<TaskAssignmentDTO> Assignments { get; set; } = new List<TaskAssignmentDTO>();
    }
}
