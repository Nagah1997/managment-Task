using _4EPlatform.Application.Features.Tasks.Query.GetById;


namespace _4EPlatform.Application.Features.TransactionTask.Query.GetById
{
    public class GetTranscationTaskByIdQuery : IRequest<Result<TransactionTaskDto>>
    {
        public Guid Id { get; set; }

        public GetTranscationTaskByIdQuery(Guid id)
        {
            Id = id;
        }
    
    }
}
