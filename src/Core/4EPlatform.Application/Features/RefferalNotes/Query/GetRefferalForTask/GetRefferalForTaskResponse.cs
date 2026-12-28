using _4EPlatform.Application.Features.RefferalNotes.DTO;

namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetRefferalForTask
{
    public class GetRefferalForTaskResponse
    {
        public List<RefferalForTaskDTO> ReferralsListRes { get; set; } = new();
        public ResponsePagination? PaginationRes { get; set; }
    }
}
