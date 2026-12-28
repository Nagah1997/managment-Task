namespace _4EPlatform.Application.Features.TaskTypes.Queries.GetAllTaskTypes
{
    public class GetAllTaskTypesResponse : ResponsePagination
    {
        
        public List<GetAllTaskTypesDto> TaskTypes { get; set; } = new List<GetAllTaskTypesDto>();
    }
}