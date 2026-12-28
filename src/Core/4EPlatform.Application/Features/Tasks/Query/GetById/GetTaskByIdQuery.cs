

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskByIdQuery : IRequest<Result<GetTaskByIdResponseDto>>
    {
        public Guid Id { get; set; }

        public GetTaskByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
