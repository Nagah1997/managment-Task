using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Domain.Models
{
    public class TaskResultAttachment : AuditEntity<Guid>
    {
        public Guid TaskResultId { get; set; }
        public virtual TaskResult TaskResult { get; set; }

        public string? FileName { get; set; }
        public string? Name { get; set; }
        public string FileUrl { get; set; }

        public string? Description { get; set; }
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
    }

}

