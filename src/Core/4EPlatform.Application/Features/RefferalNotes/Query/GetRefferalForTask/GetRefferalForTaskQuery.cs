using _4EPlatform.Application.Features.RefferalNotes.DTO;

namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetRefferalForTask
{
    public class GetRefferalForTaskQuery : IRequest<Result<GetRefferalForTaskResponse>>
    {
        public GetRefferalForTaskRequest DTO { get; set; }

        public GetRefferalForTaskQuery(GetRefferalForTaskRequest taskId)
        {
            DTO = taskId;
        }
    }
}
