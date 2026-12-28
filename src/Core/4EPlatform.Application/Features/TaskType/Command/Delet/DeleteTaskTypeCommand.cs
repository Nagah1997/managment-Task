namespace _4EPlatform.Application.Features.TaskType.Commands.DeleteTaskType
{
    public class DeleteTaskTypeCommand : IRequest<Result<DeleteTaskTypeResponse>>
    {
        public Guid Id { get; set; }

        public DeleteTaskTypeCommand(Guid id)
        {
            Id = id;
        }
    }
}