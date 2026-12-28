namespace _4EPlatform.Application.Features.TaskAssignments.Query.GetAssignmentsForUserForAllTask
{
    public class GetAssignmentsForUserForAllTaskDTO
    {
        public Guid UserId { get; set; }
        public required string UserName { get; set; }
        public string? UserImage { get; set; }


    }
}
