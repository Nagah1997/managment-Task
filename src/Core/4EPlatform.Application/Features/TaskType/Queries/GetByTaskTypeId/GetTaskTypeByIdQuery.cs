namespace _4EPlatform.Application.Features.TaskType.Queries.GetTaskTypeById
{
    public class GetTaskTypeByIdQuery : IRequest<Result<GetAllTaskTypesDto>>
    {
        public Guid Id { get; set; }

        public GetTaskTypeByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}