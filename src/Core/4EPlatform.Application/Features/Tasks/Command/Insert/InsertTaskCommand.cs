namespace _4EPlatform.Application.Features.Tasks.Command.Insert
{
    public class InsertTaskCommand : IRequest<Result<InsertTaskResponse>>
    {
        public InsertTaskCommand(InsertTaskRequest Dto)
        {

            Request = Dto;

        }
        public InsertTaskRequest Request { get; set; }
    }
}
