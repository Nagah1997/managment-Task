using _4EPlatform.Domain.Models.BaseEntities;
using _4EPlatform.Domain.Models.RelatedTasks;
using Domain.Enums;

namespace _4EPlatform.Domain.Models
{
    public class Task : AuditEntity<Guid>
    {
        // المهام
        public string NameAr { get; set; } = string.Empty;
        public string NameEn { get; set; } = string.Empty;

        public int? Weight { get; set; }
        public string? Description { get; set; }
        public  DateTime?  DueDate { get; set; }
        public TimeSpan? Time { get; set; }
        public taskStatus Status { get; set; }
        public int TaskNumber { get; private set; }
        // نوع المهمه
        public virtual TaskType TaskType { get; set; }
        public Guid? TaskTypeId { get; set; }
        public Guid? TransactionId { get; set; }
        public Guid? OwnerId { get; set; }

        public bool IsInvocation { get; set; }
        public AddType AddType { get; set; } = AddType.Save;//نوع الاضافة

        public TaskFinishType? taskFinishType { get; set; }

        // Navigation
        // الاسناد
        public virtual ICollection<TaskAssignment> Assignments { get; set; } = new HashSet<TaskAssignment>();
        // الملفات
        public virtual ICollection<TaskAttachment> Attachments { get; set; } = new HashSet<TaskAttachment>();
        // نتائج المهمه
        public virtual ICollection<TaskResult> Results { get; set; } = new HashSet<TaskResult>();


        // سجل الاحداث
        public virtual ICollection<TaskHistory> Histories { get; set; } = new HashSet<TaskHistory>();

        // Relations
        public virtual ICollection<TaskTransaction> TaskTransactions { get; set; } = new HashSet<TaskTransaction>();
        public virtual ICollection<TaskCase> TaskCases { get; set; } = new HashSet<TaskCase>();
        public virtual ICollection<TaskStudy> TaskStudies { get; set; } = new HashSet<TaskStudy>();

        // Self relation
        public virtual ICollection<TaskRelation> RelatedTasks { get; set; } = new HashSet<TaskRelation>();
        public virtual ICollection<TaskOrg> TaskOrgs { get; set; } = new HashSet<TaskOrg>();
        public virtual ICollection<TransactionAttachmentNote> TransactionAttachmentNotes { get; set; } = new HashSet<TransactionAttachmentNote>();



    }
}
