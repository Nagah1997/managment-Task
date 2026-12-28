namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetAssignmentsForUser
{
    public class GetAssignmentsForUserQuery : IRequest<Result<GetAssignmentsForUserResponse>>
    {
        public GetAssignmentsForUserRequest DTO { get; set; }

        public GetAssignmentsForUserQuery(GetAssignmentsForUserRequest taskId)
        {
            DTO = taskId;
        }

    }
}
