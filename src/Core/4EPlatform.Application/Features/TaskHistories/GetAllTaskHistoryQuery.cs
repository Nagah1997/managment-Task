namespace _4EPlatform.Application.Features.TaskHistories
{
    public class GetAllTaskHistoryQuery : IRequest<Result<GetAllTaskHistoryResponse>>
    {
        public GetAllTaskHistoryRequest Request { get; set; }

        public GetAllTaskHistoryQuery(GetAllTaskHistoryRequest request)
        {
            Request = request;
        }
    }

}

