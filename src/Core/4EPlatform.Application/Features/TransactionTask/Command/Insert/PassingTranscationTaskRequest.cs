using _4EPlatform.Application.Features.Tasks.Command.Insert;

namespace _4EPlatform.Application.Features.TransactionTask.Command.Insert
{
    public class PassingTranscationTaskRequest
    {
        public Guid? Id { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string NameAr { get; set; } = string.Empty;
        public string? NameEn { get; set; } = string.Empty;

        public int? Weight { get; set; }
        [PreventInjection(allowNewLines: true)]
        public string? Description { get; set; }
        public required DateTime DueDate { get; set; }
        public TimeSpan? Time { get; set; }
        public Guid? TaskTypeId { get; set; }
        public Guid? TransactionId { get; set; }

        public List<TaskAssignmentDTO> Assignments { get; set; } = new List<TaskAssignmentDTO>();
        public List<TransactionAttachmentsDTO> Attachments { get; set; } = new List<TransactionAttachmentsDTO>();
        public List<TaskOrgType> TaskOrgTypes { get; set; } = new List<TaskOrgType>();
        [PreventInjection(allowNewLines: true)]
        public string? Note { get; set; }


    }

    public class TransactionAttachmentsDTO
    {
        public Guid? Id { get; set; }
        public IFormFile? File { get; set; }
        [PreventInjection]
        public string? Name { get; set; }

        public Guid? LkAttachmentTypeId { get; set; }
        [PreventInjection]
        public string? Description { get; set; }
        [PreventInjection]
        public string? Note { get; set; }

        public Guid? LkSecretLevelId { get; set; }
        public bool? IsDeleted { get; set; }

    }

}
