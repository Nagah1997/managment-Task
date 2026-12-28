using _4EPlatform.Application.IClientGrpc.NotificationClient;

namespace _4EPlatform.Application.Features.RefferalNotes.Command.InsertReferral
{
    public class InsertReferralHandler : IRequestHandler<InsertReferralCommand, Result<InsertReferralResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly INotificationClient _notificationClient;
        private readonly Guid _loggedInUser;


        public InsertReferralHandler(IUnitOfWork unitOfWork, INotificationClient notificationClient, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;

            _notificationClient = notificationClient;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _sharedLocalizer = sharedLocalizer;

        }

        /// <summary>
        /// Handles adding referral notes to assigned users on a task.
        /// Validates that the task is active and not archived, ensures all specified users are assigned to the task,
        /// creates referral records, records task history, and sends notifications to the referred users.
        /// </summary>
        public async Task<Result<InsertReferralResponse>> Handle(InsertReferralCommand request, CancellationToken cancellationToken)
        {

            var validation = new InsertReferralValidation(_sharedLocalizer, _unitOfWork);
            var validationResult = validation.Validate(request.Request.DTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));



            var task = _unitOfWork.Repository<Task>()
                                  .GetAllAsTracking()
                                  .FirstOrDefault(x => x.Id == request.Request.DTO.TaskId);


            if (task == null)
                return Result.NotFound(_sharedLocalizer["NotFound"]);

            if (task.Status == taskStatus.Archived)
                return Result.Forbidden(_sharedLocalizer["TaskWithThisIdArchived"]);


            int matchedCount = task.Assignments
                .Where(x => x.UserId.HasValue && request.Request.DTO.UserIds.Contains(x.UserId.Value))
                .Select(x => x.UserId!.Value)
                .Distinct()
                .Count();

            bool allUsersExist = matchedCount == request.Request.DTO.UserIds.Count;


            if (!allUsersExist)
                return Result.Error("One or more users are not assigned to this task.");


            var assignments = task.Assignments.Where(x => x.UserId.HasValue && request.Request.DTO.UserIds.Contains(x.UserId.Value))
                                    .Select(x => new
                                    {
                                        x.Id,
                                        x.UserId
                                    })
                                    .ToList();
            var referrals = assignments.Select(a => new TaskReferral
            {
                TaskAssignmentId = a.Id,
                Note = request.Request.DTO.ReferralNote

            }).ToList();


            foreach (var userId in request.Request.DTO.UserIds)
            {
                var history = new TaskHistory
                {
                    TableName = "TaskReferrals",
                    TaskMemberId = userId,
                    HistoryAction = HistoryAction.ReferralNote,
                    Status = task.Status,
                    Note = request.Request.DTO.ReferralNote,
                };

                task.Histories.Add(history);
            }

            await _unitOfWork.Repository<TaskReferral>().AddRangeAsync(referrals);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
            {
                CardType = 4,
                ActionType = (int)ActionType.CompleteAndForwardTask,
                ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                ReceiversIds = request.Request.DTO.UserIds.Select(u => u.ToString()).Distinct().ToList(),
                Date = DateTime.Now,
                ReportTitle = string.Empty,
                DynamicFields = new List<DynamicNotificationField>
                {
                    new() { FieldTitle = "رقم المهمة",  FieldValue = task.TaskNumber.ToString() ?? "" },
                    new() { FieldTitle = "اسم المهمة",  FieldValue = task.NameAr?.ToString() ?? "" },
                    new() { FieldTitle = "تاريخ المهمة", FieldValue = task.DueDate?.ToString("dd/MM/yyyy") ?? "" },
                    new() { FieldTitle = "وقت المهمة",  FieldValue = task.Time.ToString() ?? "" }
                }
            });



            return Result.Success(new InsertReferralResponse
            {
                Message = _sharedLocalizer["TerminateOrReferThisTask"]
            });
        }
    }
}



