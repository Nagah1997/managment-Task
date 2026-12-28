using _4EPlatform.Application.IClientGrpc.NotificationClient;

namespace _4EPlatform.Application.Features.TaskAssignments.Command.ReturnTask
{
    public class ReturnTaskHandler : IRequestHandler<ReturnTaskCommand, Result<ReturnTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;


        public ReturnTaskHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, INotificationClient notificationClient, IHttpContextAccessor _httpContextAccessor)
        {

            _notificationClient = notificationClient;
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        }

        /// <summary>
        /// Handles returning a task for revisions or review.
        /// Verifies the task is in UnderReview or Returned status, adds referral notes for returned adjustments,
        /// creates an audit history entry with Returned action, and sends return notifications to the user.
        /// </summary>
        public async Task<Result<ReturnTaskResponse>> Handle(ReturnTaskCommand request, CancellationToken cancellationToken)

        {
            var task = _unitOfWork.Repository<Task>().GetAllAsTracking(x => x.Id == request.Request.TaskId).FirstOrDefault();
            if (task == null)
                return Result.NotFound(_sharedLocalizer["NotFound"]);


            if (task.Status != taskStatus.UnderReview && task.Status != taskStatus.Returned)
                return Result<ReturnTaskResponse>.Error(_sharedLocalizer["TaskStatusNotUnderReviewOrNotReturned"]);


            var taskAssignUser = task.Assignments.FirstOrDefault(x => x.TaskId == request.Request.TaskId && x.UserId == request.Request.UserId);
            if (taskAssignUser == null)
                return Result.Error(_sharedLocalizer["UserNotAssignToThisTask"]);
            if (taskAssignUser.Status != AssignmentStatus.InProgress)
                return Result.Error(_sharedLocalizer["UserNotInProgressToThisTaskNow"]);

            var entityMapping = new TaskReferral
            {
                Note = request.Request.Description ?? "",
                TaskAssignmentId = taskAssignUser.Id,

            };
            task.Status = taskStatus.Returned;
            var history = new TaskHistory
            {
                TableName = "TaskReferrals",
                TaskMemberId = request.Request.UserId,
                HistoryAction = HistoryAction.Returned,
                Status = taskStatus.Returned,
                Note = request.Request.Description,
            };

            task.Histories.Add(history);
            taskAssignUser.Referrals.Add(entityMapping);
            await _unitOfWork.Repository<Task>().UpdateAsync(task);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
            {
                CardType = 4,
                ActionType = (int)ActionType.ReturnTaskForEdit,
                ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                ReceiversIds = new List<string> { request.Request.UserId.ToString() },
                Date = DateTime.Now,
                ReportTitle = string.Empty,
                DynamicFields = new List<DynamicNotificationField>
                {
                    new() { FieldTitle = "رقم المهمة",  FieldValue = task.TaskNumber.ToString() ?? "" },
                    new() { FieldTitle = "ملاحظات الرد",  FieldValue = request.Request.Description ?? "" },
                    new() { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.UtcNow.ToString("dd/MM/yyyy") },
                    new() { FieldTitle = "وقت الحدث",  FieldValue = DateTime.UtcNow.ToString("HH:mm") }
                }
            });
            return Result<ReturnTaskResponse>.Success(
                   new ReturnTaskResponse() { Id = entityMapping.Id },
                 _sharedLocalizer["UpdateSuccessfully"]);

        }

    }
}


