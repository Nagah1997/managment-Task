

using _4EPlatform.Domain.Models.BaseEntities;
using System.ComponentModel.DataAnnotations.Schema;

namespace _4EPlatform.Domain.Models.RelatedTasks
{
    public class TaskRelation : AuditEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }

        public Guid RelatedTaskId { get; set; }
    }
}
