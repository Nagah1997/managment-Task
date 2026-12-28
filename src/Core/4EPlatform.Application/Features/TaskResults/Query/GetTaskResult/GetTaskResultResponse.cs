using _4EPlatform.Application.Features.TaskResults.DTO;

namespace _4EPlatform.Application.Features.TaskResults.Query.GetTaskResult
{
    public class GetTaskResultResponse : ResponsePagination
    {
        public List<TaskResultDto> TaskResults { get; set; } = new List<TaskResultDto>();
        public ResponsePagination Pagination { get; set; }

    }
}
