namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInComing
{
    public class GetAllInComingTasksQuery : IRequest<Result<GetAllInComingTasksResponse>>
    {
        public GetAllFilterRequest Request { get; set; }

        public GetAllInComingTasksQuery(GetAllFilterRequest request)
        {
            Request = request;
        }
    }
}
