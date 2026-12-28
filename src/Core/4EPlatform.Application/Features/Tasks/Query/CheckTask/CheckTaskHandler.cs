namespace _4EPlatform.Application.Features.Tasks.Query.CheckTask
{
    public class CheckTaskHandler : IRequestHandler<CheckTaskQuery, Result<CheckTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        private readonly Guid _loggedInUser;

        public CheckTaskHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, IMapper mapper)

        {

            _unitOfWork = unitOfWork;

            _sharedLocalizer = sharedLocalizer;

            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        /// <summary>
        /// Handles checking user permissions and status for a given task.
        /// Returns status code: 2 if the task is archived, 1 if the user has access (owner, creator, or active assignee), and 0 otherwise.
        /// </summary>
        public async Task<Result<CheckTaskResponse>> Handle(CheckTaskQuery request, CancellationToken cancellationToken)
        {
            int status;

            var task = await _unitOfWork.Repository<Task>().GetAllAsTracking(x => x.Id == request.Request.TaskId).FirstOrDefaultAsync(cancellationToken);


            if (task?.Status == taskStatus.Archived)
                status = 2;

            else
                if (task?.OwnerId == _loggedInUser
                    || task?.CreatedBy == _loggedInUser
                    || (task?.Assignments?.Any(s =>
                        s.UserId == _loggedInUser &&
                        s.Status != AssignmentStatus.Completed) ?? false))
                {
                    status = 1;
                }


                else
                    status = 0;

            return Result.Success(new CheckTaskResponse()
            {
                status = status,
            }, _sharedLocalizer["RetrievedSuccessfully"]);



        }




    }

}

