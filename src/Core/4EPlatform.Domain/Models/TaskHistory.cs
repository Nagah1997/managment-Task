using _4EPlatform.Domain.Models.BaseEntities;
using Domain.Enums;

namespace _4EPlatform.Domain.Models
{
    public class TaskHistory : AuditEntity<Guid>
    {
        public virtual Task? Task { get; set; }
        public Guid? TaskId { get; set; }
        public Guid? TaskMemberId { get; set; }
        public taskStatus? Status { get; set; }
        public string? Note { get; set; }
        public string? TableName { get; set; }
        public HistoryAction? HistoryAction { get; set; }
        public string? OldValue { get; set; }
        public string? NewValue { get; set; }
        public Guid? RecordId { get; set; }

    }
}
