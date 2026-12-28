namespace _4EPlatform.Application.Features.Tasks.Command.Insert
{
    public class InsertTaskDTO
    {



        [PreventInjection]
        public string NameAr { get; set; } = string.Empty;
        [PreventInjection]
        public string? NameEn { get; set; } = string.Empty;

        public int Weight { get; set; }
        [PreventInjection]
        public string? Description { get; set; }
        public required DateTime DueDate { get; set; }
        public TimeSpan? Time { get; set; }
        public required Guid TaskTypeId { get; set; }
        public bool IsInvocation { get; set; }
        public Guid? TransactionId { get; set; }
        public Guid? TaskId { get; set; }

        public required List<TaskAssignmentDTO> Assignments { get; set; } = new List<TaskAssignmentDTO>();

        public List<AttachmentsDTO> Attachments { get; set; } = new List<AttachmentsDTO>();

        public List<Guid> Transactions { get; set; } = new List<Guid>();
        public List<Guid> Cases { get; set; } = new List<Guid>();
        public List<Guid> Studies { get; set; } = new List<Guid>();
        public List<Guid> Tasks { get; set; } = new List<Guid>();
        public required List<TaskOrgType> TaskOrgs { get; set; } = new List<TaskOrgType>();
        [PreventInjection]
        public string? actionUrl { get; set; }
        public AddType AddType { get; set; } //نوع الاضافة


    }


    public class TaskAssignmentDTO
    {

        public Guid? UserId { get; set; }

        public string? Email { get; set; }
        public AssignmentStatus Status { get; set; }

    }
    public class AttachmentsDTO
    {

        public Guid? Id { get; set; }
        public IFormFile File { get; set; }

        public string? Name { get; set; }

        public Guid? LkAttachmentTypeId { get; set; }
        [PreventInjection]
        public string? Description { get; set; }
        [PreventInjection]
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public TaskAttachmentType taskAttachmentType { get; set; }
        public bool IsAttachmentMain { get; set; }
        public bool IsDifferentPass { get; set; }

    }

}

