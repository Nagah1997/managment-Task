namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInArchive
{
    public class GetAllInArchiveTasksQuery : IRequest<Result<GetAllInArchiveTasksResponse>>
    {
        public GetAllFilterRequest Request { get; set; }

        public GetAllInArchiveTasksQuery(GetAllFilterRequest request)
        {
            Request = request;
        }

    }
}
