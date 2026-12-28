using _4EPlatform.Domain.Models.BaseEntities;
using Domain.Enums;

namespace _4EPlatform.Domain.Models
{
    public class TaskAssignment : AuditEntity<Guid>
    {
        // الاسناد
        public Guid TaskId { get; set; }
        public virtual Task Task { get; set; }

        public Guid? UserId { get; set; }

        //  public Guid LKTeamMemberTypeId { get; set; }

        //  حالة الإسناد
        public AssignmentStatus Status { get; set; }

        //  سبب / ملاحظة الإلغاء
        public string? CancellationNote { get; set; }

        // ملاحظة الاستبدال
        public string? ReplacementNote { get; set; }

        // ملاحظات الاحاله
        public virtual ICollection<TaskReferral> Referrals { get; set; } = new HashSet<TaskReferral>();

    }
}
