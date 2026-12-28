using _4EPlatform.Application.Features.Tasks.Dto;

namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInProgress
{
    public class GetAllInProgressTasksResponse : ResponsePagination
    {
        public List<GetAllTasksDto> Tasks { get; set; } = new List<GetAllTasksDto>();
    }
}
