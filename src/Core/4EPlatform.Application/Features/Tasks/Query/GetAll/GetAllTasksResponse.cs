namespace _4EPlatform.Application.Features.Tasks.Query.GetAll
{
    public class GetAllTasksResponse : ResponsePagination
    {
        public List<GetAllTaskDto> Tasks { get; set; } = new List<GetAllTaskDto>();
    }
}
