namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReplaceTaskAssignment
{
    public class ReplaceTaskAssignmentCommand : IRequest<Result<ReplaceTaskAssignmentResponse>>
    {
        public ReplaceTaskAssignmentCommand(ReplaceTaskAssignmentRequest Dto)
        {

            Request = Dto;

        }
        public ReplaceTaskAssignmentRequest Request { get; set; }
    }


}
