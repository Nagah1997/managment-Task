using CustomValidationInjection;

namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record AddTaskResultAttachmentDto
    {
        public IFormFile File { get; init; }
        [PreventInjection]
        public string? Name { get; init; }

        [PreventInjection]
        public string? Description { get; init; }
        [PreventInjection]
        public string? Note { get; init; }

        public Guid? LkSecretLevelId { get; init; }
    }
}
