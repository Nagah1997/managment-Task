using _4EPlatform.Application.Features.Tasks.Dto;

namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInComing
{
    public class GetAllInComingTasksResponse : ResponsePagination
    {
        public List<GetAllTasksDto> Tasks { get; set; } = new List<GetAllTasksDto>();
    }
}
