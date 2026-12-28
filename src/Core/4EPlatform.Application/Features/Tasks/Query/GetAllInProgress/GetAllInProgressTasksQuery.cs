using _4EPlatform.Application.Features.Tasks.Dto;
using Ardalis.Result;
using MediatR;

namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInProgress
{
    public class GetAllInProgressTasksQuery : IRequest<Result<GetAllInProgressTasksResponse>>
    {
        public GetAllFilterRequest Request { get; set; }

        public GetAllInProgressTasksQuery(GetAllFilterRequest request)
        {
            Request = request;
        }
    }
}
