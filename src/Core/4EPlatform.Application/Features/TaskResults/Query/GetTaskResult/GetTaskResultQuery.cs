using _4EPlatform.Application.Features.TaskResults.DTO;

namespace _4EPlatform.Application.Features.TaskResults.Query.GetTaskResult
{
    public class GetTaskResultQuery : IRequest<Result<GetTaskResultResponse>>
    {
        public GetTaskResultDTO DTO { get; set; }
        public GetTaskResultQuery(GetTaskResultDTO dto)
        {
            DTO = dto;
        }
    }
}
