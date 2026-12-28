using _4EPlatform.Application.Features.TransactionTask.Query.GetById;
using _4EPlatform.Domain.Models.BaseEntities;

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskRoleByIdResponseDto
    {
        public string? RoleName { get; set; }

        public int MaxTitleLength { get; set; }

        public int MaxDescriptionLength { get; set; }
    }
}
