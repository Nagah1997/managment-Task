namespace _4EPlatform.Application.Features.Tasks.Dto
{
    public record GetAllTasksDto
    {
        public Guid Id { get; init; }
        public int TaskNumber { get; set; }
        public string NameAr { get; init; } = string.Empty;
        public int? Weight { get; init; }
        public Guid CreatedBy { get; init; }
        public string? Description { get; init; }
        public DateTime? DueDate { get; init; }
        public DateTime? CreatedOn { get; init; }
        public TimeSpan? Time { get; init; }
        public taskStatus Status { get; init; }
        public DateTime? ReceivedDate { get; init; }   // createby
        public string TaskTypeNameAr { get; init; } = string.Empty;
        public string TaskTypeNameEn { get; init; } = string.Empty;
        public Guid? TaskTypeId { get; set; }
        public bool IsInvocation { get; set; }
        public bool IsOwner { get; set; }
        public List<TaskAssignmentDto> AssignmentDtos { get; init; } = new List<TaskAssignmentDto>();
        // Populated from DB then used to call Cases gRPC
        public List<Guid> TaskCaseIds { get; set; } = new List<Guid>();
        // Populated from Cases gRPC response
        public List<TaskCaseDto> RelatedCases { get; set; } = new List<TaskCaseDto>();

    }

    public class TaskCaseDto
    {
        public string? CaseName { get; set; }
        public string? Code { get; set; }
    }
}
