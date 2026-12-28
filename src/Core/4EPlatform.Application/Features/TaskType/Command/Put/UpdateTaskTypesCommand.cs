using MediatR;

namespace _4EPlatform.Application.Features.TaskType.Commands.UpdateTaskType
{
    public class UpdateTaskTypeCommand : IRequest<Result<UpdateTaskTypeResponse>>
    {
        public Guid Id { get; set; } // أو Guid حسب نوع الـ ID عندك في الـ TaskType
        public UpdateTaskTypeRequest Request { get; set; }

        public UpdateTaskTypeCommand(UpdateTaskTypeRequest request, Guid id)
        {
            Request = request;
            Id = id;
        }
    }
}