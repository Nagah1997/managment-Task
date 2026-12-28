namespace _4EPlatform.Application.Features.TaskResults.Command.AddTaskResult
{
    public class AddTaskResultHandler : IRequestHandler<AddTaskResultCommand, Result<AddTaskResultResponse>>
    {

        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;

        public AddTaskResultHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper, IHttpContextAccessor _httpContextAccessor)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
        }

        /// <summary>
        /// Handles adding an execution result to a task.
        /// Verifies that the user has an active in-progress assignment for the task, uploads and attaches files,
        /// creates the task result record, and marks the task as under review.
        /// </summary>
        public async Task<Result<AddTaskResultResponse>> Handle(AddTaskResultCommand request, CancellationToken cancellationToken)
        {

            var validation = new AddTaskResultValidation(_unitOfWork, _sharedLocalizer);
            var validationResult = validation.Validate(request.addTaskResultDTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var CurrentUser = _unitOfWork.Repository<Domain.Models.Task>()
                                               .GetAllAsNoTracking(a => a.Id == request.addTaskResultDTO.TaskId
                                                                     && a.Assignments.Any(x => x.UserId == _loggedInUser
                                                                                       && x.Status != AssignmentStatus.Completed)).FirstOrDefault();

            if (CurrentUser == null)
                return Result.Error(_sharedLocalizer["YouAreNotAssignedToThisTask"]);



            var taskResultModel =new TaskResult()
            {


                TaskId = request.addTaskResultDTO.TaskId,
                Description = request.addTaskResultDTO.Description,
                TaskAssignmentId= CurrentUser.Assignments.FirstOrDefault(u => u.UserId == _loggedInUser)?.Id
            };
        

            if (request.addTaskResultDTO.Attachments.Any())
            {
                var TaskList = new List<TaskResultAttachment>();
                foreach (var req in request.addTaskResultDTO.Attachments)
                {
                    var attachment = new TaskResultAttachment();
                    var filePath = await Upload.UploadFileSmartAsync(req.File, _hosting, $"TaskResult/{Guid.NewGuid()}/TaskResultAttachments");
                    //create model
                    attachment.FileUrl = filePath;
                    attachment.FileName = req.File.FileName;
                    attachment.Name = req.Name;
                    attachment.Description = req.Description;
                    attachment.Note = req.Note;
                    attachment.LkSecretLevelId = req.LkSecretLevelId;

                    TaskList.Add(attachment);
                }
                taskResultModel.Attachments = TaskList;
            }

            await _unitOfWork.Repository<TaskResult>().AddAsync(taskResultModel);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result.Success(new AddTaskResultResponse()
            {
                Id = taskResultModel.Id,
            }, _sharedLocalizer["AddedSuccessfully"]);

        }
    }
}
