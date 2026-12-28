namespace _4EPlatform.Application.Features.Tasks.Query.GetByDate
{
    public class GetTaskByDateHandler : IRequestHandler<GetTaskByDateQuery, Result<GetAllTasksResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetTaskByDateHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _sharedLocalizer = sharedLocalizer;
        }

        public async Task<Result<GetAllTasksResponse>> Handle(
            GetTaskByDateQuery request,
            CancellationToken cancellationToken)
        {
            var date = request.Date.Date;
            var nextDate = date.AddDays(1);

            var tasks = await _unitOfWork.Repository<Domain.Models.Task>()
                .GetAllAsNoTracking(x =>
                    x.DueDate >= date &&
                    x.DueDate < nextDate &&
                    x.Status != taskStatus.Archived &&
                    x.Status != taskStatus.Draft &&
                    (x.CreatedBy == _loggedInUser ||
                     x.OwnerId == _loggedInUser ||
                     x.Assignments.Any(assignment =>
                         assignment.UserId == _loggedInUser &&
                         assignment.Status != AssignmentStatus.Cancelled &&
                         assignment.Status != AssignmentStatus.Replace)))
                .OrderBy(x => x.DueDate)
                .ThenBy(x => x.CreatedOn)
                .Select(x => new GetAllTaskDto
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn
                })
                .ToListAsync(cancellationToken);

            return Result<GetAllTasksResponse>.Success(
                new GetAllTasksResponse
                {
                    Tasks = tasks,
                    PageIndex = 1,
                    PageSize = tasks.Count,
                    TotalItems = tasks.Count,
                    TotalPages = tasks.Count == 0 ? 0 : 1
                },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
