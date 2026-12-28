namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record PutTaskResultAttachmentDto
    {
        public Guid FileId { get; init; }

        public Guid TaskResultAttachmentId { get; init; }

        public required IFormFile File { get; init; }
        [PreventInjection]
        public string? Name { get; init; }

        [PreventInjection]
        public string? Description { get; init; }
        [PreventInjection]
        public string? Note { get; init; }

        public Guid? LkSecretLevelId { get; init; }
    }
}
