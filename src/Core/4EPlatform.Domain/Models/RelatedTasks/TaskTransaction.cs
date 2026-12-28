

using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Domain.Models.RelatedTasks
{
    public class TaskTransaction : AuditEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }

        public Guid TransactionId { get; set; }
    }
}
