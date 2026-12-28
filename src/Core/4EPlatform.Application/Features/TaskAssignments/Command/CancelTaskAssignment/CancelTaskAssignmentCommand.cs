namespace _4EPlatform.Application.Features.TaskAssignments.Command.CancelTaskAssignment
{
    public class CancelTaskAssignmentCommand : IRequest<Result<CancelTaskAssignmentResponse>>
    {
        public CancelTaskAssignmentCommand(CancelTaskAssignmentRequest Dto)
        {

            Request = Dto;

        }
        public CancelTaskAssignmentRequest Request { get; set; }
    }
}

