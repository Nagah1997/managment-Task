namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record AddTaskResultDTO
    {
        public Guid TaskId { get; init; }

        [PreventInjection]
        public string? Description { get; init; }

        public virtual ICollection<AddTaskResultAttachmentDto> Attachments { get; init; } = new HashSet<AddTaskResultAttachmentDto>();

    }
}
