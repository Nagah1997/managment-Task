namespace _4EPlatform.Application.Features.TaskResults.Command.AddTaskResult
{
    public class AddTaskResultCommand : IRequest<Result<AddTaskResultResponse>>
    {
        public AddTaskResultDTO addTaskResultDTO { get; set; }

        public AddTaskResultCommand(AddTaskResultDTO dto)
        {
            addTaskResultDTO = dto;
        }
    }

}
