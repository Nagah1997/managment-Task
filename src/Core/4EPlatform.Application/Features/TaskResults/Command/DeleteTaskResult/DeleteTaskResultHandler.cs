namespace _4EPlatform.Application.Features.TaskResults.Command.DeleteTaskResult
{
    public class DeleteTaskResultHandler : IRequestHandler<DeleteTaskResultCommand, Result<DeleteTaskResultResponse>>
    {


        private readonly IUnitOfWork _unitOfWork;

        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        private readonly Guid _loggedInUser;

        public DeleteTaskResultHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);

        }

        /// <summary>
        /// Handles soft-deleting a task result and its associated attachments.
        /// Verifies that the task result was created by the logged-in user and that their assignment is currently in progress.
        /// </summary>
        public async Task<Result<DeleteTaskResultResponse>> Handle(DeleteTaskResultCommand request, CancellationToken cancellationToken)
        {
            var validation = new DeleteTaskResultValidation(_sharedLocalizer, _unitOfWork);
            var validationResult = validation.Validate(request.DeleteDto);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var TaskResult = _unitOfWork.Repository<TaskResult>().GetAllAsTracking(tr => tr.Id == request.DeleteDto.TaskResultId
                                                                                       && tr.CreatedBy == _loggedInUser
                                                                                       && tr.Task.Assignments.Any(a => a.UserId == _loggedInUser &&
                                                                                       a.Status == AssignmentStatus.InProgress)).FirstOrDefault();
            if (TaskResult == null)
                return Result.Error(_sharedLocalizer["YouAreNotTheCreatorOfThisTaskResult"]);


            foreach (var folder in TaskResult.Attachments)
            {
                folder.State = State.Deleted;
            }

            TaskResult.State = State.Deleted;

            await _unitOfWork.Repository<TaskResult>().UpdateAsync(TaskResult);


            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Result.Success(new DeleteTaskResultResponse(), _sharedLocalizer["DeletedSuccessfully"]);

        }
    }
}
