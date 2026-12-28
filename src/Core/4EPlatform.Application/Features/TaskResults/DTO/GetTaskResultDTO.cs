namespace _4EPlatform.Application.Features.TaskResults.DTO
{
    public record GetTaskResultDTO
    {
        public Guid TaskId { get; init; }

        public int PageSize { get; set; } = 10;

        public int PageIndex { get; set; } = 1;
    }
}
