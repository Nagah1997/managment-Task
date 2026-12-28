namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInArchive
{
    public class GetAllInArchiveTasksResponse : ResponsePagination
    {
        public List<GetAllTasksDto> Tasks { get; set; } = new List<GetAllTasksDto>();
    }
}
