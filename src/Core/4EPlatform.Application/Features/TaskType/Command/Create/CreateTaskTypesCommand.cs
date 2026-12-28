
namespace _4EPlatform.Application.Features.TaskTypes.Commands.CreateTaskTypes
{
    public class CreateTaskTypesCommand : IRequest<Result<GetAllTaskTypesDto>>
    {
        public UpdateTaskTypeRequest Request { get; set; }

        public CreateTaskTypesCommand(UpdateTaskTypeRequest request)
        {
            Request = request;
        }
    }
}
