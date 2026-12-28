namespace _4EPlatform.Application.Features.Tasks.Query.GetByDate
{
    public class GetTaskByDateQuery : IRequest<Result<GetAllTasksResponse>>
    {
        public DateTime Date { get; }

        public GetTaskByDateQuery(DateTime date)
        {
            Date = date.Date;
        }
    }
}
