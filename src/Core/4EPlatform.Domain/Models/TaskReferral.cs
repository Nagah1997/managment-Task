using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Domain.Models
{
    public class TaskReferral : AuditEntity<Guid>

    {
        public Guid ?TaskAssignmentId { get; set; }
        public virtual TaskAssignment ?TaskAssignment { get; set; }
        public string Note { get; set; } = string.Empty;
        public Guid? DirectedToUserId { get; set; }

    }
}
