namespace _4EPlatform.Application.Features.Tasks.Query.GetAll
{
    public class GetAllTasksQuery : IRequest<Result<GetAllTasksResponse>>
    {
        public GetAllTasksRequest Request { get; set; }

        public GetAllTasksQuery(GetAllTasksRequest request)
        {
            Request = request;
        }

    }
}
