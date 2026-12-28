

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskRoleByIdQuery : IRequest<Result<GetTaskRoleByIdResponseDto>>
    {
        public Guid Id { get; set; }

        public GetTaskRoleByIdQuery(Guid id)
        {
            Id = id;
        }
    }
}
