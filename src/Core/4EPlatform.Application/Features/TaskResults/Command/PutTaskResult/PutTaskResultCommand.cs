

namespace Application.Features.TaskResults.Command
{
    public class PutTaskResultCommand : IRequest<Result<PutTaskResultResponse>>
    {
        public PutTaskResultDto PutTaskResultDto { get; set; }
        public PutTaskResultCommand(PutTaskResultDto taskResultDto)
        {
            PutTaskResultDto = taskResultDto;
        }
    }
}
