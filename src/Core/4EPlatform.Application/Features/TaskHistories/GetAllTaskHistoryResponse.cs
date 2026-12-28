namespace _4EPlatform.Application.Features.TaskHistories
{
    public class GetAllTaskHistoryResponse : ResponsePagination
    {
        public List<GetAllTaskHistoryDto> Tasks { get; set; } = new List<GetAllTaskHistoryDto>();
    }
}
