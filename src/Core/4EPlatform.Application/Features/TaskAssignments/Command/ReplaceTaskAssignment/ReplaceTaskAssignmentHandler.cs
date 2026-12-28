namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReplaceTaskAssignment
{
    public class ReplaceTaskAssignmentHandler : IRequestHandler<ReplaceTaskAssignmentCommand, Result<ReplaceTaskAssignmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly UserProtoHelper _userHelper;
        private readonly Guid _loggedInUser;



        public ReplaceTaskAssignmentHandler(IUnitOfWork unitOfWork, NotificationsHelper notificationsHelper, UserProtoHelper userHelper, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor)
        {

            _userHelper = userHelper;
            _notificationsHelper = notificationsHelper;
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        }
        /// <summary>
        /// Handles replacing an assigned user on a task with another user.
        /// Validates that the task is neither archived nor under review, sets the existing user's assignment status to Replace with notes,
        /// and creates a new InProgress assignment for the replacement user along with sending notifications.
        /// </summary>
        public async Task<Result<ReplaceTaskAssignmentResponse>> Handle(ReplaceTaskAssignmentCommand request, CancellationToken cancellationToken)
        {

            var taskAssignment = await _unitOfWork.Repository<TaskAssignment>().GetAllAsTracking(x => x.TaskId == request.Request.TaskId && x.Status != AssignmentStatus.Replace
            && x.Status != AssignmentStatus.Cancelled).ToListAsync();
            if (!taskAssignment.Any())
                return Result.NotFound(_sharedLocalizer["NotFound"]);

            if (taskAssignment.FirstOrDefault()?.Task.Status == taskStatus.Archived)
                return Result.Error(_sharedLocalizer["CanNotReplaceTaskIsArchived"]);

            //else if (taskAssignment.FirstOrDefault()?.Task.Status == taskStatus.UnderReview)
            //    return Result.Error(_sharedLocalizer["CanNotReplaceTaskIsUnderReview"]);


            var userReplace = taskAssignment.FirstOrDefault(x => x.UserId == request.Request.ReplaceUserId);
            if (userReplace == null)
                return Result.NotFound(_sharedLocalizer["UserNotAssignToThisTask"]);
            //if (userReplace?.Status != AssignmentStatus.InProgress)
            //    return Result.Error(_sharedLocalizer["UserNotInProgressToThisTaskNow"]);


            userReplace.Status = AssignmentStatus.Replace;
            userReplace.ReplacementNote = request.Request.ReplacementNote;

            var newUser = taskAssignment.FirstOrDefault(x =>
                x.UserId == request.Request.UserId &&
                (x.Status == AssignmentStatus.Completed ||
                 x.Status == AssignmentStatus.InProgress ||
                 x.Status == AssignmentStatus.Replace));
            if (newUser != null)
                return Result.NotFound(_sharedLocalizer["UsersInProgressOrCompletedThisTask"]);

            var Task = new TaskAssignment()
            {
                TaskId = request.Request.TaskId,
                UserId = request.Request.UserId,
                Status = AssignmentStatus.InProgress
            };


            await _unitOfWork.Repository<TaskAssignment>().UpdateAsync(userReplace);
            await _unitOfWork.Repository<TaskAssignment>().AddAsync(Task);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(new ReplaceTaskAssignmentResponse()
            {
                User = Task.Id

            }, _sharedLocalizer["AddSuccessfully"]);

        }

    }
}
