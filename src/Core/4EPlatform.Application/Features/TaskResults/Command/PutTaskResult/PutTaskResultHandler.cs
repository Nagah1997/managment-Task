using Application.Features.TaskResults.Command;

namespace _4EPlatform.Application.Features.TaskResults.Command.PutTaskResult
{
    public class PutTaskResultHandler : IRequestHandler<PutTaskResultCommand, Result<PutTaskResultResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        private readonly Guid _loggedInUser;

        public PutTaskResultHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = sharedLocalizer;

            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        /// <summary>
        /// Handles updating an existing task result and managing its attachments.
        /// Verifies that the task result was submitted by the logged-in user with an in-progress assignment,
        /// updates description and attachment states (marking removed files as deleted and uploading newly added files).
        /// </summary>
        public async Task<Result<PutTaskResultResponse>> Handle(PutTaskResultCommand request, CancellationToken cancellationToken)
        {
            var validation = new PutTaskResultValidation(_sharedLocalizer);
            var validationResult = validation.Validate(request.PutTaskResultDto);


            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var CurrentTaskResult = _unitOfWork.Repository<TaskResult>().GetAllAsTracking(tr => tr.Id == request.PutTaskResultDto.TaskResultId
                                                                                         && tr.CreatedBy == _loggedInUser
                                                                                         && tr.Task.Assignments.Any(a => a.UserId == _loggedInUser &&
                                                                                         a.Status == AssignmentStatus.InProgress)).FirstOrDefault();
            if (CurrentTaskResult == null)
                return Result.Error(_sharedLocalizer["YouAreNotTheCreatorOfThisTaskResult"]);

            var CurrentTaskResultFiles = CurrentTaskResult.Attachments.ToList();

            CurrentTaskResult.Description = request.PutTaskResultDto.Description;
            await _unitOfWork.Repository<TaskResult>().UpdateAsync(CurrentTaskResult);


            var CurrentTaskResultFromUser = request.PutTaskResultDto.Attachments.ToList();


            foreach (var OldValue in CurrentTaskResultFiles)
            {
                bool WithUsOrNOt = CurrentTaskResultFromUser.Any(f => f.TaskResultAttachmentId == OldValue.Id);

                if (!WithUsOrNOt)
                {
                    OldValue.State = State.Deleted;
                }

            }

            await _unitOfWork.Repository<TaskResultAttachment>().UpdateRangeAsync(CurrentTaskResultFiles);

            var UploadedFiles = new List<TaskResultAttachment>();

            foreach (var newFile in CurrentTaskResultFromUser.Where(x => x.TaskResultAttachmentId == Guid.Empty))
            {
                if (newFile.File != null)
                {
                    var filePath = await Upload.UploadFileSmartAsync(newFile.File, _hosting, $"TaskResult/{Guid.NewGuid()}/TaskResultAttachments");

                    var attachmentToAdd = new TaskResultAttachment
                    {
                        TaskResultId = CurrentTaskResult.Id,
                        FileUrl = filePath,
                        FileName = newFile.File.FileName,
                        Name = newFile.Name,
                        Description = newFile.Description,
                        Note = newFile.Note,
                        LkSecretLevelId = newFile.LkSecretLevelId,
                    };
                    UploadedFiles.Add(attachmentToAdd);
                }
            }

            await _unitOfWork.Repository<TaskResultAttachment>().AddRangeAsync(UploadedFiles);

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();


            return Result.Success(new PutTaskResultResponse(), _sharedLocalizer["UpdateSuccessfully"]);

        }



    }
}