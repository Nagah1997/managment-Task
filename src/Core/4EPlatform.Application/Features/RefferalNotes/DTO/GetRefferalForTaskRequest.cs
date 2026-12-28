namespace _4EPlatform.Application.Features.RefferalNotes.DTO
{
    public class GetRefferalForTaskRequest
    {
        public Guid taskId { get; set; }

        public int PageNumber { get; set; }
        public int PageSize { get; set; }
    }
}
