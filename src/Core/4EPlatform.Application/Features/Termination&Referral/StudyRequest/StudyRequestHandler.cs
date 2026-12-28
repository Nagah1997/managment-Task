namespace _4EPlatform.Application.Features.Termination_Referral.StudyRequest
{
    public class StudyRequestHandler : IRequestHandler<StudyRequestCommand, Result<StudyRequestResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly Guid _loggedInUser;

        public StudyRequestHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
        }


        /// <summary>
        /// Handles marking a task as an invocation/study request and processing its termination or referral.
        /// If the logged-in user created the task, marks the task as archived and adds referral notes;
        /// otherwise updates assignment status and triggers study request workflow actions.
        /// </summary>
        public async Task<Result<StudyRequestResponse>> Handle(StudyRequestCommand request, CancellationToken cancellationToken)
        {


            var task = _unitOfWork.Repository<Domain.Models.Task>()
                                  .GetAllAsTracking()
                                  .FirstOrDefault(x => x.Id == request.Request.TaskId) ?? new Domain.Models.Task();




            if (task.Status == taskStatus.Archived)
                return Result.Forbidden(_sharedLocalizer["TaskWithThisIdArcheved"]);

            var CurentUserTaskAssignment = task.Assignments.FirstOrDefault(x => x.UserId == _loggedInUser);
            var isTaskCreator = task.CreatedBy == _loggedInUser;
            if (CurentUserTaskAssignment == null && !isTaskCreator)
                return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);

            // create task in vocation 
            task.IsInvocation = true;
            // first case: if the logged in user is the creator of the task
            if (task.CreatedBy == _loggedInUser)
            {

                task.Status = taskStatus.Archived;

                if (request.Request.ReferralNote != null)
                    await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                    {
                        TaskAssignmentId = CurentUserTaskAssignment.Id,
                        Note = request.Request.ReferralNote,
                    });

                await _unitOfWork.Repository<Domain.Models.Task>().UpdateAsync(task);

            }

            // second case: if the logged in user is assigned to the task
            else
            {

                if (CurentUserTaskAssignment.Status == AssignmentStatus.InProgress)
                {
                    if (string.IsNullOrWhiteSpace(request.Request.ReferralNote))
                        return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);

                    await _unitOfWork.Repository<TaskReferral>().AddAsync(new TaskReferral
                    {
                        TaskAssignmentId = CurentUserTaskAssignment.Id,
                        Note = request.Request.ReferralNote,
                    });


                    var history = new TaskHistory
                    {
                        TableName = "TaskReferrals",
                        TaskMemberId = CurentUserTaskAssignment.Id,
                        HistoryAction = HistoryAction.Passing,

                        Note = request.Request.ReferralNote,
                    };

                    task.Histories.Add(history);

                    CurentUserTaskAssignment.Status = AssignmentStatus.Completed;
                    await _unitOfWork.Repository<TaskAssignment>().UpdateAsync(CurentUserTaskAssignment);


                    if (task.Assignments.All(x => x.Status != AssignmentStatus.InProgress))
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

                }

                else
                    return Result.Forbidden(_sharedLocalizer["YouCannotTerminateOrReferThisTask"]);


            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();
            return Result.Success(new StudyRequestResponse
            {
                Message = _sharedLocalizer["TerminateOrReferThisTask"]
            });
        }
    }
}

