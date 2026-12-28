
using _4EPlatform.Application.IClientGrpc.NotificationClient;

namespace _4EPlatform.Application.Features.TaskAssignments.Command.InsertTaskAssignment
{
    public class InsertTaskAssignmentHandler
        : IRequestHandler<InsertTaskAssignmentCommand,
            Result<InsertTaskAssignmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly UserProtoHelper _userHelper;
        private readonly INotificationClient _notificationClient;

        public InsertTaskAssignmentHandler(
            IUnitOfWork unitOfWork,
            NotificationsHelper notificationsHelper,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserProtoHelper userHelper,
            IHttpContextAccessor httpContextAccessor,
            INotificationClient notificationClient)
        {
            _userHelper = userHelper;
            _notificationsHelper = notificationsHelper;
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;

            _loggedInUser =
                LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _notificationClient = notificationClient;
        }

        /// <summary>
        /// Handles assigning users to an existing task.
        /// Checks task state, verifies that target users are not already actively assigned or completed,
        /// creates new assignments with InProgress status, and triggers assignment notifications.
        /// </summary>
        public async Task<Result<InsertTaskAssignmentResponse>> Handle(InsertTaskAssignmentCommand request, CancellationToken cancellationToken)
        {
            var task = _unitOfWork.Repository<Task>()
                .GetAllAsTracking(x =>
                    x.Id == request.Request.DTO.TaskId)
                .FirstOrDefault();

            if (task == null)
                return Result.NotFound(_sharedLocalizer["NotFound"]);

            if (task.CreatedBy != _loggedInUser)
            {
                if (task.Status == taskStatus.Archived)
                {
                    return Result.Error(
                        _sharedLocalizer["CanNotAssignTaskIsArchived"]);
                }
            }

            var requestUserIds = request.Request.DTO.UserId
                .Distinct()
                .ToList();

            // Get existing assignments for the requested users
            var existingAssignments = _unitOfWork
                .Repository<TaskAssignment>()
                .GetAllAsTracking(x =>
                    x.TaskId == task.Id &&
                    x.UserId.HasValue &&
                    requestUserIds.Contains(x.UserId.Value) &&
                    (x.Status == AssignmentStatus.InProgress ||
                     x.Status == AssignmentStatus.Completed || 
                     x.Status == AssignmentStatus.penning))
                .ToList();

            // 1. If any user is already InProgress, return an error
            var usersInProgress = existingAssignments
                .Where(x => x.Status == AssignmentStatus.InProgress || x.Status == AssignmentStatus.penning)
                .Select(x => x.UserId!.Value)
                .Distinct()
                .ToList();

            if (usersInProgress.Any())
            {
                return Result.Error(
                    _sharedLocalizer["UsersInProgressOrCompletedThisTask"]);
            }

            // 2. Change Completed assignments to InProgress
            var completedAssignments = existingAssignments
                .Where(x => x.Status == AssignmentStatus.Completed)
                .ToList();

            foreach (var assignment in completedAssignments)
            {
                assignment.Status = AssignmentStatus.InProgress;
            }

            // 3. Add assignments for users not previously assigned
            var existingUserIds = existingAssignments
                .Select(x => x.UserId!.Value)
                .Distinct()
                .ToHashSet();

            var newAssignments = requestUserIds
                .Where(userId => !existingUserIds.Contains(userId))
                .Select(userId => new TaskAssignment
                {
                    TaskId = task.Id,
                    UserId = userId,
                    Status = AssignmentStatus.InProgress
                })
                .ToList();

            if (newAssignments.Any())
            {
                existingAssignments
                   .AddRange(newAssignments);
            }
            await _unitOfWork.Repository<TaskAssignment>().UpdateRangeAsync(existingAssignments);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // Include both updated and newly created assignments
            var assignmentsToNotify = completedAssignments
                .Concat(newAssignments)
                .ToList();

            var receiversIds = assignmentsToNotify
    .Where(x => x.UserId.HasValue)
    .Select(x => x.UserId!.Value.ToString())
    .Distinct()
    .ToList();

            if (receiversIds.Count > 0)
            {
                await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
                {
                    CardType = 4,
                    ActionType = (int)ActionType.AddNewTask,
                    ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                    ReceiversIds = receiversIds,
                    Date = DateTime.Now,
                    ReportTitle = string.Empty,
                    DynamicFields = new List<DynamicNotificationField> 
        {
            new() { FieldTitle = "رقم المهمة",  FieldValue = task.TaskNumber.ToString() ?? "" },
            new() { FieldTitle = "اسم المهمة",  FieldValue = task.NameAr ?? "" },
            new() { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
            new() { FieldTitle = "وقت الحدث",  FieldValue = DateTime.Now.ToString("HH:mm") }
        }
                });
            }
            return Result.Success(
                new InsertTaskAssignmentResponse
                {
                    Users = assignmentsToNotify
                        .Select(x => x.Id)
                        .ToList()
                },
                _sharedLocalizer["AddSuccessfully"]);
        }
    }
}
