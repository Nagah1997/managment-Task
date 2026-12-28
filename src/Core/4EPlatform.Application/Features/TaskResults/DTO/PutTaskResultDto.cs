namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record PutTaskResultDto
    {
        public Guid TaskResultId { get; init; }

        public Guid TaskId { get; init; }

        public Guid? TaskAssignmentId { get; init; }

        [PreventInjection]
        public string? Description { get; init; }

        public virtual ICollection<PutTaskResultAttachmentDto> Attachments { get; init; } = new HashSet<PutTaskResultAttachmentDto>();

    }
}
