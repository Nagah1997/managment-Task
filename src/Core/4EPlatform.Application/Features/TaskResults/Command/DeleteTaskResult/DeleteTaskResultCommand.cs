namespace _4EPlatform.Application.Features.TaskResults.Command.DeleteTaskResult
{
    public class DeleteTaskResultCommand : IRequest<Result<DeleteTaskResultResponse>>
    {
        public DeleteTaskResultDto DeleteDto { get; set; }
        public DeleteTaskResultCommand(DeleteTaskResultDto Dto)
        {
            DeleteDto = Dto;
        }



    }
}
