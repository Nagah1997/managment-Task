namespace _4EPlatform.Application.Features.TaskAssignments.Command.InsertTaskAssignment
{
    public class InsertTaskAssignmentCommand : IRequest<Result<InsertTaskAssignmentResponse>>
    {
        public InsertTaskAssignmentCommand(InsertTaskAssignmentRequest Dto)
        {

            Request = Dto;

        }
        public InsertTaskAssignmentRequest Request { get; set; }
    }
}

