namespace _4EPlatform.Application.Features.TaskHistories
{
    public class GetAllTaskHistoryRequest
    {
        public int PageSize { get; set; }
        public int PageIndex { get; set; }
        [PreventInjection]
        public string? search { get; set; }
        public DateTime? DateFrom { get; set; }
        public DateTime? DateTo { get; set; }
        public Guid taskId { get; set; }

        public HistoryAction? Action { get; set; }

    }
}
