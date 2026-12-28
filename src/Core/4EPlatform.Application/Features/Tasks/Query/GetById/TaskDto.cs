using _4EPlatform.Application.Features.TransactionTask.Query.GetById;
using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskByIdResponseDto
    {
        public List<Guid> processedTasks { get; set; } = new List<Guid>();
        public TaskDto? task { get; set; } = null;
    }

    public class TaskDto : PublicInformaitonUsersDto
    {
        public Guid Id { get; set; }
        public int TaskNumber { get; set; }
        public Guid? TransactionId { get; set; }
        public string? NameAr { get; set; } = string.Empty;
        public string? NameEn { get; set; } = string.Empty;
        public List<Guid> RelatedTaskIds { get; set; } = new List<Guid>();
        public List<string> RelatedStudiesIds { get; set; } = new List<string>();
        public List<string> RelatedCaseIds { get; set; } = new List<string>();
        public int? Weight { get; set; }
        public string? Description { get; set; }
        public DateTime? DueDate { get; set; }
        public TimeSpan? Time { get; set; }
        public taskStatus Status { get; set; }
        public DateTime? ReceivedDate { get; set; }   // createby


        public Guid? TaskTypeId { get; set; }
        public string? TaskTypeName { get; set; } = string.Empty;
        public bool IsInvocation { get; set; }

        public List<TaskAttachmentDto>? AttachmentDtos { get; set; } = new List<TaskAttachmentDto>();
        public List<TaskOrgsDto>? TaskOrgsDtos { get; set; } = new List<TaskOrgsDto>();
        public RealtedTransactionDTO? realtedTransactionDTO { get; set; }
        public List<RelatedTaskDto>? RelatedTaskDto { get; set; } = new List<RelatedTaskDto>();
        public List<RelatedCaseDto>? RelatedCaseDtos { get; set; } = new List<RelatedCaseDto>();
        public List<RelatedStudydto>? RelatedStudyDtos { get; set; } = new List<RelatedStudydto>();

    }
    public class RelatedTaskDto: PublicInformaitonUsersDto
    {
        public Guid Id { get; set; }
        public int TaskNumber { get; set; }
        public string? NameAr { get; set; } = string.Empty;
        public string? NameEn { get; set; } = string.Empty;
    
    }
    public class RelatedStudydto:PublicInformaitonUsersDto
    {
        public string? Code { get; set; }
        public string? StudyDescription { get; set; }


    }
    public class RelatedCaseDto:PublicInformaitonUsersDto
    {
        public string? CaseName { get; set; }
         public string? LawsuitDescription { get; set; }
         public string? Code { get; set; }

    }
    public class RealtedTransactionDTO:PublicInformaitonUsersDto
    {
        public string? TransactionNumber { get; set; }
        public int VersionNumber { get; set; }
        public string ?Subject { get; set; }
        public string? Content { get; set; }
    }
}
