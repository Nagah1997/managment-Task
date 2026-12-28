

namespace _4EPlatform.Application.Features.TransactionTask.Query.GetById
{
    public class TransactionTaskDto
    {
        public Guid Id { get; set; }
        public int TaskNumber { get; set; }
        public Guid? TransactionId { get; set; }
        public string NameAr { get; set; } = string.Empty;
        public string? NameEn { get; set; } = string.Empty;
        public int? Weight { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public TimeSpan? Time { get; set; }
        public taskStatus Status { get; set; }
        public DateTime? ReceivedDate { get; set; }   // createby
        public Guid? CreatedBy { get; set; }
        public string? CreatedByName { get; set; }
        public string? CreatedByImage { get; set; }
        public Guid? TaskTypeId { get; set; }
        public bool IsInvocation { get; set; }
        public List<TaskAssignmentDto>? AssignmentDtos { get; set; } = new List<TaskAssignmentDto>();
        public List<TaskAttachmentDto>? AttachmentDtos { get; set; } = new List<TaskAttachmentDto>();
        public List<TaskOrgsDto>? TaskOrgsDtos { get; set; } = new List<TaskOrgsDto>();
        public UrlType UrlType { get; set; }

    }
}
