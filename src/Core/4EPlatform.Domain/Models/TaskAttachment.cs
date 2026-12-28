using _4EPlatform.Domain.Models.BaseEntities;
using Domain.Enums;

namespace _4EPlatform.Domain.Models
{
    public class TaskAttachment : AuditEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }

        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }
        public Guid? LkAttachmentTypeId { get; set; }
        public string? Description { get; set; }
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public TaskAttachmentType taskAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; }
     
        public UrlType UrlType { get; set; }
        public virtual TransactionAttachmentNote? TransactionAttachmentNote { get; set; }
        public Guid? TransactionAttachmentNoteId { get; set; }

    }
}
