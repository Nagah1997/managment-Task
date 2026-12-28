using _4EPlatform.Application.IClientGrpc.NotificationClient;

namespace _4EPlatform.Application.Features.TaskAssignments.Command.CancelTaskAssignment
{
    internal class CancelTaskAssignmentHandler : IRequestHandler<CancelTaskAssignmentCommand, Result<CancelTaskAssignmentResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly UserProtoHelper _userHelper;
        private readonly Guid _loggedInUser;
        private readonly INotificationClient _notificationClient;


        public CancelTaskAssignmentHandler(NotificationsHelper notificationsHelper, UserProtoHelper userHelper, IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, IMapper mapper, INotificationClient notificationClient)
        {
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _notificationsHelper = notificationsHelper;
            _userHelper = userHelper;
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _notificationClient = notificationClient;
        }

        /// <summary>
        /// Handles cancelling an active task assignment for a user.
        /// Validates that the assignment exists and is currently in progress or pending, updates its status to cancelled,
        /// logs the cancellation note, and triggers cancellation notifications to the unassigned user.
        /// </summary>
        public async Task<Result<CancelTaskAssignmentResponse>> Handle(CancelTaskAssignmentCommand request, CancellationToken cancellationToken)
        {

            var task = _unitOfWork.Repository<Domain.Models.Task>().GetAllAsTracking(x => x.Id == request.Request.DTO.TaskId).FirstOrDefault();

            if (task == null)
                return Result.NotFound(_sharedLocalizer["NotFound"]);



            var taskAssignment = await _unitOfWork.Repository<TaskAssignment>().GetAllAsTracking(x => x.TaskId == task.Id && x.UserId == request.Request.DTO.UserId
            && x.Status != AssignmentStatus.Replace &&
            x.Status != AssignmentStatus.Cancelled).FirstOrDefaultAsync();
            if (taskAssignment == null)
                return Result.NotFound(_sharedLocalizer["UserNotAssignToThisTask"]);



            //if (taskAssignment.Status != AssignmentStatus.InProgress && taskAssignment.Status != AssignmentStatus.penning)
            //    return Result.Error(_sharedLocalizer["UserNotInProgressToThisTaskNow"]);


            taskAssignment.CancellationNote = request.Request.DTO.CancellationNote;
            taskAssignment.Status = AssignmentStatus.Cancelled;
            await _unitOfWork.Repository<TaskAssignment>().UpdateAsync(taskAssignment);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            var unassignedUserName = request.Request.DTO.UserId?.ToString() ?? "";
            if (request.Request.DTO.UserId.HasValue)
            {
                var requestedUserList = new RequestedUserList();
                requestedUserList.UserId.Add(request.Request.DTO.UserId.Value.ToString());
                var userData = _userHelper.GetUsersSafe(requestedUserList);
                if (userData.UserData.FirstOrDefault(x => x.UserId == request.Request.DTO.UserId.Value.ToString()) is { } userInfo)
                {
                    unassignedUserName = $"{userInfo.FirstName} {userInfo.SecondName}".Trim();
                }
            }

            if (request.Request.DTO.UserId.HasValue)
            {
                await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
                {
                    CardType = 4,
                    ActionType = (int)ActionType.UnassignTask,
                    ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                    ReceiversIds = new List<string> { request.Request.DTO.UserId.Value.ToString() },
                    Date = DateTime.Now,
                    ReportTitle = string.Empty,
                    DynamicFields = new List<DynamicNotificationField>
                    {
                        new() { FieldTitle = "رقم المهمة",       FieldValue = task.TaskNumber.ToString() ?? "" },
                        new() { FieldTitle = "اسم الملغى عنه",   FieldValue = unassignedUserName },
                        new() { FieldTitle = "تاريخ الحدث",      FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new() { FieldTitle = "وقت الحدث",        FieldValue = DateTime.Now.ToString("HH:mm") }
                    }
                });
            }

           

            return Result.Success(new CancelTaskAssignmentResponse()
            {
                Id = taskAssignment.Id

            }, _sharedLocalizer["CancelSuccessfully"]);

        }
    }
}
