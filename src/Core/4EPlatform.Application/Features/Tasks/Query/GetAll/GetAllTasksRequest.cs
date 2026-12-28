namespace _4EPlatform.Application.Features.Tasks.Query.GetAll
{
    public class GetAllTasksRequest
    {
        [PreventInjection]
        public string? search { get; set; }


        public int PageSize { get; set; } = 10;
        public int PageIndex { get; set; } = 1;
    }
}
