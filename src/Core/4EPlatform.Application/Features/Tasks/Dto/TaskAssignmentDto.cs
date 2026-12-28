namespace _4EPlatform.Application.Features.Tasks.Dto
{
    public class TaskAssignmentDto
    {
        public Guid Id { get; set; }
        public Guid? UserId { get; set; }
        public Guid? CreatedBy { get; set; }
        public string? UserName { get; set; }
        public string? FullName { get; set; }
        public string? FullNameAdmin { get; set; }
        public string? UserIamge { get; set; }
        public string? AdminImage { get; set; }
        //  حالة الإسناد
        public AssignmentStatus Status { get; set; }



    }
}
