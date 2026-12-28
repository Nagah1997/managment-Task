using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Domain.Models
{
    public class TaskResult : AuditEntity<Guid>
    {
        // النتائج
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }

        public Guid? TaskAssignmentId { get; set; }
        public virtual TaskAssignment? TaskAssignment { get; set; }


        public string? Description { get; set; }

        // Navigation
        public virtual ICollection<TaskResultAttachment> Attachments { get; set; } = new HashSet<TaskResultAttachment>();
    }


}

