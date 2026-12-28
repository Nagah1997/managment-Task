

namespace _4EPlatform.Application.Features.Tasks.Dto
{
    public class TaskAttachmentDto
    {
        public Guid Id { get; set; }
        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }

        public string? Description { get; set; }
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? LkSecretLevelNameAr { get; set; }
        public string? LkSecretLevelNameEn { get; set; }
        public TaskAttachmentType taskAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; }
        public bool IsDifferentPass { get; set; }
        public UrlType UrlType { get; set; }
    }
}
