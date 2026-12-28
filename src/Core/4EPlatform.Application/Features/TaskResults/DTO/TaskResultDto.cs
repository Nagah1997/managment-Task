namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public class TaskResultDto
    {
        public Guid Id { get; init; }
        public string? Description { get; init; }
        public Guid createdByid { get; init; }
        public required string createdByName { get; init; }
        public DateTime createdAt { get; init; }

        public virtual ICollection<TaskResultAttachmentDto> Attachments { get; init; } = new HashSet<TaskResultAttachmentDto>();

    }
}
