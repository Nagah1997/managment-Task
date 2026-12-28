using _4EPlatform.Application.Features.Termination_Referral.Validation;
using _4EPlatform.Application.IClientGrpc.Lookup;
using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Application.Protos.TransactionTaskProto;
namespace _4EPlatform.Application.Features.Termination_Referral
{
    public class TerminationAndReferralHandler : IRequestHandler<TerminationAndReferralCommand, Result<TerminationAndReferralResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly UserProtoHelper _userHelper;
        private readonly TransactionTaskProtoService.TransactionTaskProtoServiceClient _transactionTaskClient;
        private readonly INotificationClient _notificationClient;
        private readonly ILookupClient _lookupClient;


        public TerminationAndReferralHandler(IUnitOfWork unitOfWork, NotificationsHelper notificationsHelper, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor httpContextAccessor, UserProtoHelper userHelper, TransactionTaskProtoService.TransactionTaskProtoServiceClient transactionTaskClient, INotificationClient notificationClient, ILookupClient lookupClient)
        {
            _userHelper = userHelper;
            _notificationsHelper = notificationsHelper;
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor); // user id log in now
            _transactionTaskClient = transactionTaskClient;
            _notificationClient = notificationClient;
            _lookupClient = lookupClient;
        }

        /// <summary>
        /// Handles the termination (archiving) or referral of a task.
        /// If requested by the owner, marks the task as archived, updates remaining in-progress assignments, and completes external transactions.
        /// If requested by an assignee, updates the assignment status (e.g. UnderReview, penning, or Cancelled) and sends referral notifications.
        /// </summary>
        public async Task<Result<TerminationAndReferralResponse>> Handle(TerminationAndReferralCommand request, CancellationToken cancellationToken)
        {

            var validation = new TerminationAndReferralValidation(_sharedLocalizer, _unitOfWork);
            var validationResult = validation.Validate(request.TerminationReferralDto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));



            var task = _unitOfWork.Repository<Domain.Models.Task>()
                                  .GetAllAsTracking()
                                  .FirstOrDefault(x => x.Id == request.TerminationReferralDto.TaskId);


            if (task == null)
                return Result.NotFound(_sharedLocalizer["NotFound"]);

            if (task.Status == taskStatus.Archived)
                return Result.Success(new TerminationAndReferralResponse{Message = _sharedLocalizer["TerminateOrReferThisTask"]});

            var CurentUserTaskAssignment = task.Assignments.FirstOrDefault(x => x.UserId == _loggedInUser && x.Status != AssignmentStatus.Completed);

            var isTaskOwner = task.OwnerId == _loggedInUser || task.CreatedBy == _loggedInUser;
            if (!isTaskOwner && !task.Assignments.Any(x => x.UserId == _loggedInUser))
                return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);

            // first case: if the logged in user is the owner of the task
            if (isTaskOwner)
            {
                task.OwnerId ??= _loggedInUser;

                task.Status = taskStatus.Archived;

                // Fix: mark all remaining InProgress assignments as Completed so that
                // the archived task no longer appears in any assignee's Inbox.
                foreach (var assignment in task.Assignments
                    .Where(a => a.Status == AssignmentStatus.InProgress))
                {
                    assignment.Status = AssignmentStatus.Completed;
                }

                if (request.TerminationReferralDto.ReferralNote != null)
                {
                    var assigneeIds = request.TerminationReferralDto.AssigneeIds?.Distinct().ToList();
                    if (assigneeIds != null && assigneeIds.Any())
                    {
                        foreach (var assigneeId in assigneeIds)
                        {
                            await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                            {
                                TaskAssignmentId = CurentUserTaskAssignment?.Id,
                                Note = request.TerminationReferralDto.ReferralNote,
                                DirectedToUserId = assigneeId
                            });
                        }
                    }
                    else
                    {
                        await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                        {
                            TaskAssignmentId = CurentUserTaskAssignment?.Id ,
                            Note = request.TerminationReferralDto.ReferralNote,
                        });
                    }
                }

                await _unitOfWork.Repository<Domain.Models.Task>().UpdateAsync(task);

                // Save DB changes FIRST before any external gRPC calls to avoid connection timeout
                try
                {
                    await _unitOfWork.SaveChangesAsync();
                    await _unitOfWork.CommitAsync();
                }
                catch (Exception ex)
                {
                    try { await _unitOfWork.RollbackAsync(); } catch { /* ignore */ }
                    return Result.Error(new ErrorList(new List<string> { ex.Message }));
                }

                // Notification: to legal Supervisor (after DB save)
                var legalSupervisorId = await _lookupClient.GetDefaultUser(DefaultUserType.Legal, TeamMemberType.LegalSupervisor);
                if (legalSupervisorId.HasValue && legalSupervisorId.Value != Guid.Empty)
                {
                    var ownerUserList = new RequestedUserList();
                    ownerUserList.UserId.Add(_loggedInUser.ToString());
                    var ownerData = _userHelper.GetUsersSafe(ownerUserList);
                    var ownerName = ownerData.UserData
                        .FirstOrDefault(x => x.UserId == _loggedInUser.ToString())
                        is { } ownerInfo
                            ? $"{ownerInfo.FirstName} {ownerInfo.SecondName}".Trim()
                            : _loggedInUser.ToString();

                    await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
                    {
                        CardType = 4,
                        ActionType = (int)ActionType.CompleteAndForwardTask,
                        ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                        ReceiversIds = new List<string> { legalSupervisorId.Value.ToString() },
                        Date = DateTime.Now,
                        ReportTitle = string.Empty,
                        DynamicFields = new List<DynamicNotificationField>
                        {
                            new() { FieldTitle = "رقم المهمة",  FieldValue = task.TaskNumber.ToString() ?? "" },
                            new() { FieldTitle = "اسم المنهي",  FieldValue = ownerName },
                            new() { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                            new() { FieldTitle = "وقت الحدث",  FieldValue = DateTime.Now.ToString("HH:mm") }
                        }
                    });
                }

                if (task.TransactionId != null)
                {
                    try
                    {
                        var updateTransactionTaskStatusRequest = new UpdateTransactionTaskStatusRequest()
                        {
                            TaskFinishType = (int)(request.TerminationReferralDto.taskFinishType == null ? TaskFinishType.Finish : request.TerminationReferralDto.taskFinishType.Value),
                            TransactionRelatedStatus = 3,
                            TaskId = task.Id.ToString(),
                            TransactionId = task.TransactionId.ToString()
                        };
                        var updateTransactionTaskStatusResponse = _transactionTaskClient.UpdateTransactionTaskStatus(updateTransactionTaskStatusRequest);
                        if (!updateTransactionTaskStatusResponse.IsSuccess)
                        {
                            return Result.Forbidden(_sharedLocalizer[updateTransactionTaskStatusResponse.Message]);
                        }
                    }
                    catch
                    {
                        // Transaction service is down or unreachable — continue without blocking the operation
                    }
                }

                return Result.Success(new TerminationAndReferralResponse
                {
                    Message = _sharedLocalizer["TerminateOrReferThisTask"]
                });
            }

            // second case: if the logged in user is assigned to the task
            else
            {
                if (CurentUserTaskAssignment?.Status != AssignmentStatus.Completed)
                {
                    if (string.IsNullOrWhiteSpace(request.TerminationReferralDto.ReferralNote))
                        return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);

                    var assigneeIds = request.TerminationReferralDto.AssigneeIds?.Distinct().ToList();
                    if (assigneeIds != null && assigneeIds.Any())
                    {
                        foreach (var assigneeId in assigneeIds)
                        {
                            await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                            {
                                TaskAssignmentId = CurentUserTaskAssignment.Id,
                                Note = request.TerminationReferralDto.ReferralNote,
                                DirectedToUserId = assigneeId
                            });
                        }
                    }
                    else
                    {
                        await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                        {
                            TaskAssignmentId = CurentUserTaskAssignment.Id,
                            Note = request.TerminationReferralDto.ReferralNote,
                        });
                    }

                    var history = new TaskHistory
                    {
                        TableName = "TaskReferrals",
                        TaskMemberId = CurentUserTaskAssignment.Id,
                        HistoryAction = HistoryAction.Passing,
                        Note = request.TerminationReferralDto.ReferralNote,
                    };

                    task.Histories.Add(history);

                    CurentUserTaskAssignment.Status = AssignmentStatus.Completed;
                    await _unitOfWork.Repository<TaskAssignment>().UpdateAsync(CurentUserTaskAssignment);

                    if (task.Assignments.Where(x => x.Status != AssignmentStatus.Cancelled && x.Status != AssignmentStatus.Replace)
                                        .All(x => x.Status != AssignmentStatus.InProgress))
                    {
                        task.Status = taskStatus.UnderReview;
                        history.Status = taskStatus.UnderReview;
                    }
                    else
                    {
                        task.Status = taskStatus.UnderReview;
                        history.Status = taskStatus.UnderReview;
                    }

                    await _unitOfWork.Repository<Domain.Models.Task>().UpdateAsync(task);

                    try
                    {
                        await _unitOfWork.SaveChangesAsync();
                        await _unitOfWork.CommitAsync();
                    }
                    catch (Exception ex)
                    {
                        try { await _unitOfWork.RollbackAsync(); } catch { /* ignore */ }
                        return Result.Error(new ErrorList(new List<string> { ex.Message }));
                    }

                    // Notification: إنهاء وإحالة المهمة (المكلَّف هو من أنهى دوره → يُرسَل الإشعار لمالك المهمة)
                    var taskOwnerId = (task.OwnerId ?? task.CreatedBy).ToString();

                    var assigneeUserList = new RequestedUserList();
                    assigneeUserList.UserId.Add(_loggedInUser.ToString());
                    var assigneeData = _userHelper.GetUsersSafe(assigneeUserList);
                    var assigneeName = assigneeData.UserData
                        .FirstOrDefault(x => x.UserId == _loggedInUser.ToString())
                        is { } assigneeInfo
                            ? $"{assigneeInfo.FirstName} {assigneeInfo.SecondName}".Trim()
                            : _loggedInUser.ToString();

                    await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
                    {
                        CardType = 4,
                        ActionType = (int)ActionType.CompleteAndForwardTask,
                        ActionUrl = $"/shared-cards/tasks/task-details/{task.Id}",
                        ReceiversIds = new List<string> { taskOwnerId },
                        Date = DateTime.Now,
                        ReportTitle = string.Empty,
                        DynamicFields = new List<DynamicNotificationField>
                        {
                            new() { FieldTitle = "رقم المهمة",  FieldValue = task.TaskNumber.ToString() ?? "" },
                            new() { FieldTitle = "اسم المكلف",  FieldValue = assigneeName },
                            new() { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.UtcNow.ToString("dd/MM/yyyy") },
                            new() { FieldTitle = "وقت الحدث",  FieldValue = DateTime.UtcNow.ToString("HH:mm") }
                        }
                    });

                    return Result.Success(new TerminationAndReferralResponse
                    {
                        Message = _sharedLocalizer["TerminateOrReferThisTask"]
                    });
                }
                else
                    return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);
            }
        }


    }
}


