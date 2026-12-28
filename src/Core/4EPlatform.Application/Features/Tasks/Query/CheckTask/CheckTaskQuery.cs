namespace _4EPlatform.Application.Features.Tasks.Query.CheckTask
{
    public class CheckTaskQuery : IRequest<Result<CheckTaskResponse>>
    {
        public CheckTaskQuery(CheckTaskRequest Dto)
        {

            Request = Dto;

        }
        public CheckTaskRequest Request { get; set; }
    }

}

