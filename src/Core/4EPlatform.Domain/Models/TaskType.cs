

using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Domain.Models
{
    public class TaskType : AuditEntity<Guid>
    {
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public bool IsInvocation { get; set; }

        public virtual ICollection<Task> Tasks { get; set; } = new HashSet<Task>();

    }
}
