namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record TaskResultAttachmentDto
    {
        public Guid Id { get; init; }
        public string? FileName { get; init; }
        public string? Name { get; init; }
        public required string FileUrl { get; init; }

        public string? Description { get; init; }
        public string? Note { get; init; }

        public Guid? LkSecretLevelId { get; init; }
        public string? LkSecretLevelNameAr { get; set; }
        public string? LkSecretLevelNameEn { get; set; }
    }
}
