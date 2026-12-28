namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReturnTask
{
    public class ReturnTaskCommand : IRequest<Result<ReturnTaskResponse>>
    {
        public ReturnTaskRequest Request { get; set; }

        public ReturnTaskCommand(ReturnTaskRequest request)
        {
            Request = request;
        }

    }
}
