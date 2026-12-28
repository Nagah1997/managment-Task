using _4EPlatform.Application.Features.Tasks.Query.Taskstsics;
using _4EPlatForm.Infrastrucure.Casching;

public class GetAllTaskStaticsHandler :
    IRequestHandler<GetTaskStaticsQuery, Result<GetTaskStaticsDto>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly Guid _loggedInUser;
    private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
    private readonly ICacheService _cacheService;

    public GetAllTaskStaticsHandler(
        IUnitOfWork unitOfWork,
        IHttpContextAccessor httpContextAccessor,
        IStringLocalizer<SharedResource> sharedLocalizer,
        ICacheService cacheService)
    {
        _unitOfWork = unitOfWork;
        _loggedInUser =
            LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);

        _sharedLocalizer = sharedLocalizer;
        _cacheService = cacheService;
    }

    public async Task<Result<GetTaskStaticsDto>> Handle(
        GetTaskStaticsQuery request,
        CancellationToken cancellationToken)
    {
        var cacheKey = $"tasks:statistics:{_loggedInUser}";

        // 1. Check Redis
        var cachedStatistics =
            await _cacheService.GetAsync<GetTaskStaticsDto>(
                cacheKey,
                cancellationToken);

        if (cachedStatistics is not null)
        {
            return Result<GetTaskStaticsDto>.Success(
                cachedStatistics,
                _sharedLocalizer["RetrievedSuccessfully"]);
        }

        // 2. Get statistics from SQL Server
        var now = DateTime.Now;

        var query = _unitOfWork
            .Repository<_4EPlatform.Domain.Models.Task>()
            .GetAllAsTracking(x => true);

        var statistics = await query
            .GroupBy(x => 1)
            .Select(g => new GetTaskStaticsDto
            {
                TotalTasks = g.Count(),

                Incoming = g.Sum(x =>
                    x.Status == taskStatus.Incoming ? 1 : 0),

                InProgress = g.Sum(x =>
                    x.Status == taskStatus.InProgress ? 1 : 0),

                UnderReview = g.Sum(x =>
                    x.Status == taskStatus.UnderReview ? 1 : 0),

                Returned = g.Sum(x =>
                    x.Status == taskStatus.Returned ? 1 : 0),

                Archived = g.Sum(x =>
                    x.Status == taskStatus.Archived ? 1 : 0),

                Draft = g.Sum(x =>
                    x.Status == taskStatus.Draft ? 1 : 0),

                Overdue = g.Sum(x =>
                    x.DueDate.HasValue &&
                    x.DueDate.Value < now ? 1 : 0)
            })
            .FirstOrDefaultAsync(cancellationToken)
            ?? new GetTaskStaticsDto();

        // 3. Save in Redis
        await _cacheService.SetAsync(
            cacheKey,
            statistics,
            TimeSpan.FromMinutes(1),
            cancellationToken);

        return Result<GetTaskStaticsDto>.Success(
            statistics,
            _sharedLocalizer["RetrievedSuccessfully"]);
    }
}