using _4EPlatform.Domain.Models.BaseEntities;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models
{
    // ( Completed - Follow Uo ) Note
    public class TransactionAttachmentNote : AuditEntity<Guid>
    {
        public string? Note { get; set; }
        public Guid? TaskId { get; set; }
        public virtual Task? Task { get; set; }
        public TaskAttachmentType? taskAttachmentType { get; set; }

        public virtual ICollection<TaskAttachment> TaskAttachments { get; set; } = new HashSet<TaskAttachment>();

    }
}
