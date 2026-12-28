using _4EPlatform.Domain.Models.BaseEntities;
using Domain.Enums;


namespace _4EPlatform.Domain.Models
{
    public  class TaskOrg : AuditEntity<Guid>
    {
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }
        public TaskOrgType taskOrgType { get; set; } 
    }
}
