namespace _4EPlatform.Application.Features.Tasks.Dto
{
    public class GetAllFilterRequest
    {
        [PreventInjection]
        public string? search { get; set; }
        public DateTime? DueDateFrom { get; set; }
        public DateTime? DueDateTo { get; set; }
        public DateTime? ReceivedDateFrom { get; set; }
        public DateTime? ReceivedDateTo { get; set; }

        public taskStatus? Status { get; set; }
        public Guid? TaskAssignmentId { get; set; }
        public List<Guid>? TaskTypes { get; set; }
        public List<Guid>? CaseIds { get; set; }

        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 1;

    }
}
