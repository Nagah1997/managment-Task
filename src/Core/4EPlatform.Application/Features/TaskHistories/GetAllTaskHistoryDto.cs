namespace _4EPlatform.Application.Features.TaskHistories
{
    public class GetAllTaskHistoryDto
    {
        public Guid Id { get; init; }
        public Guid? TaskId { get; init; }
        public string? Note { get; init; }
        public string? TableName { get; init; }
        public HistoryAction? Action { get; init; }

        public DateTime CreateOn { get; init; }
        public Guid? RecordId { get; init; }
        public taskStatus? TaskStatus { get; init; }

        public Guid? CreatedBy { get; init; }
        public Guid? OwnerId { get; init; }
        public Guid? TaskMemberId { get; set; }
        public string? CreatedName { get; set; }
        public string? CreatedImage { get; set; }
        public string? OwnerName { get; set; }
        public string? OwnerImage { get; set; }
        public string? TaskMemberName { get; set; }
        public string? TaskMemberImage { get; set; }
        public string? OldValue { get; init; }
        public string? NewValue { get; init; }


        public List<TaskAssignmentDto> AssignmentDtos { get; init; } = new List<TaskAssignmentDto>();
    }
}
