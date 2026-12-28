using _4EPlatform.Application.Features.Tasks.Command.Insert;
using _4EPlatform.Application.Features.TransactionTask.Command.Insert;
using _4EPlatform.Application.Protos.TransactionTaskProto;

namespace _4EPlatform.Application.Features.TransactionTask.Command.Draft
{
    public class DraftTranscationTaskHandler : IRequestHandler<DraftTranscationTaskCommand, Result<DraftTranscationTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly TransactionTaskProtoService.TransactionTaskProtoServiceClient _transactionTaskClient;

        public DraftTranscationTaskHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper, IHttpContextAccessor _httpContextAccessor, NotificationsHelper notificationsHelper, TransactionTaskProtoService.TransactionTaskProtoServiceClient transactionTaskClient)
        {
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _notificationsHelper = notificationsHelper;
            _transactionTaskClient = transactionTaskClient;
        }

        /// <summary>
        /// Handles creating or updating a draft transaction task.
        /// Saves or updates task details, attachments, and assignments with "Draft" status,
        /// and optionally links with external transaction services if a draft transaction exists.
        /// </summary>
        public async Task<Result<DraftTranscationTaskResponse>> Handle(DraftTranscationTaskCommand request, CancellationToken cancellationToken)
        {
            // Validate
            var validator = new DraftTranscationTaskValidator(_sharedLocalizer);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            var taskMapped = new Domain.Models.Task();
            var message = string.Empty;

            if (request.Request.Id != null)
            {
                taskMapped = _unitOfWork.Repository<Domain.Models.Task>()
                    .GetAllAsTracking(x => x.Id == request.Request.Id)
                    .Include(x => x.TaskOrgs)
                    .Include(x => x.Attachments)
                    .Include(x => x.Assignments)
                    .FirstOrDefault();
                if (taskMapped == null)
                {
                    return Result<DraftTranscationTaskResponse>.Error(_sharedLocalizer["NotFound"]);
                }

                var attachmentDeleted = request.Request.Attachments.Where(x => x.IsDeleted == true).Select(x => x.Id).ToList();

                if (attachmentDeleted.Any())
                {
                    taskMapped.Attachments.Where(x => attachmentDeleted.Contains(x.Id)).ToList().ForEach(x => x.State = State.Deleted);
                }

                taskMapped.Status = taskStatus.Draft;
                taskMapped.NameAr = request.Request.NameAr;
                taskMapped.NameEn = request.Request.NameAr;
                taskMapped.Weight = request.Request.Weight;
                taskMapped.Description = request.Request.Description;
                taskMapped.DueDate = request.Request.DueDate;
                taskMapped.Time = request.Request.Time;
                taskMapped.TaskTypeId = request.Request.TaskTypeId;
                //taskMapped.Assignments.ToList().ForEach(x => x.State = State.Deleted);
                var AssignmentUser = taskMapped.Assignments.Select(x => x.UserId).ToList();

                taskMapped.OwnerId = AssignmentUser.FirstOrDefault() ?? _loggedInUser;

                //if (request.Request.Assignments.Any())
                //{
                //    var deletedAssignmentUser = AssignmentUser.Where(x => !request.Request.Assignments.Select(a => a.UserId).Contains(x)).ToList();
                //    taskMapped.Assignments.Where(x => deletedAssignmentUser.Contains(x.UserId)).ToList().ForEach(x => x.State = State.Deleted);

                //    var newAssignmentUser = request.Request.Assignments.Where(x => !AssignmentUser.Contains(x.UserId)).ToList();

                //    AddAssignments(taskMapped, newAssignmentUser);
                //}
                //else
                //{
                //    taskMapped.Assignments.ToList().ForEach(ex => ex.State = State.Deleted);
                //}
                await AddAttachmentsAsync(taskMapped, request.Request.Attachments.Where(x => x.Id == null && x.IsDeleted != true));

                if (request.Request.TaskOrgTypes != null)
                {
                    taskMapped.TaskOrgs.ToList().ForEach(x => x.State = State.Deleted);
                    foreach (var org in request.Request.TaskOrgTypes)
                    {
                        taskMapped.TaskOrgs.Add(new TaskOrg()
                        {
                            taskOrgType = org,
                        });
                    }
                }
                await _unitOfWork.Repository<Task>().UpdateAsync(taskMapped);
                message = "UpdateSuccessfully";
            }
            else
            {
                taskMapped = _mapper.Map<Task>(request.Request);
                taskMapped.Status = taskStatus.Draft;
                taskMapped.NameEn ??= string.Empty;
                taskMapped.OwnerId = request.Request.Assignments.FirstOrDefault()?.UserId ?? _loggedInUser;
                //AddAssignments(taskMapped, request.Request.Assignments);
                await AddAttachmentsAsync(taskMapped, request.Request.Attachments.Where(x => x.Id == null && x.IsDeleted != true));

                if (request.Request.TaskOrgTypes != null)
                {
                    foreach (var org in request.Request.TaskOrgTypes)
                    {
                        taskMapped.TaskOrgs.Add(new TaskOrg()
                        {
                            taskOrgType = org,

                        });
                    }
                }

                await _unitOfWork.Repository<Task>().AddAsync(taskMapped);
                message = "AddSuccessfully";
            }

            // BUG FIX: Save first so taskMapped.Id is committed before sending gRPC
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // Now taskMapped.Id is valid — send gRPC with correct ID
            var addTransactionTaskRequest = new AddTransactionTaskRequest();
            addTransactionTaskRequest.TaskId = taskMapped.Id.ToString();
            addTransactionTaskRequest.TransactionId = taskMapped.TransactionId.ToString();
            addTransactionTaskRequest.TransactionRelatedStatus = 1; // Draft
            addTransactionTaskRequest.TaskOrgTypes.AddRange(request.Request.TaskOrgTypes?.Select(x => (int)x) ?? new List<int>());

            try
            {
                var reponse = await _transactionTaskClient.AddTransactionTaskAsync(addTransactionTaskRequest);
                if (!reponse.IsSuccess)
                {
                    return Result<DraftTranscationTaskResponse>.Error(_sharedLocalizer[reponse.Message]);
                }
            }
            catch
            {
                // gRPC call failed — Transaction Service may be unavailable, but draft is already saved
            }

            return Result<DraftTranscationTaskResponse>.Success(new DraftTranscationTaskResponse { Id = taskMapped.Id }, _sharedLocalizer[message]);
        }


        private void AddAssignments(Task taskMapped, IEnumerable<TaskAssignmentDTO> assignments)
        {
            if (assignments == null || !assignments.Any())
                return;

            foreach (var item in assignments)
            {
                taskMapped.Assignments.Add(new TaskAssignment
                {
                    UserId = item.UserId,
                    TaskId = taskMapped.Id,
                    Status = AssignmentStatus.penning
                });
            }
        }

        private async System.Threading.Tasks.Task AddAttachmentsAsync(
                Task taskMapped,
                IEnumerable<TransactionAttachmentsDTO> attachments)
        {
            if (attachments == null || !attachments.Any())
                return;

            foreach (var item in attachments)
            {
                var filePath = await Upload.UploadFileSmartAsync(
                    item.File,
                    _hosting,
                    $"Task/{Guid.NewGuid()}/TaskAttachments");

                var attachment = new TaskAttachment
                {
                    FileName = Path.GetFileName(filePath),
                    FileUrl = filePath,
                    Note = item.Note,
                    Description = item.Description,
                    LkSecretLevelId = item.LkSecretLevelId,
                    LkAttachmentTypeId = item.LkAttachmentTypeId,
                    Name = item.Name,
                    // NOTE: TaskId is intentionally NOT set here.
                    // When adding a new Task, taskMapped.Id is Guid.Empty at this point.
                    // EF Core resolves the FK automatically via the Attachments navigation property.
                    taskAttachmentType = TaskAttachmentType.Transaction,
                    UrlType = UrlType.Transaction,
                    IsAttachmentMain = true
                };

                taskMapped.Attachments.Add(attachment);
            }
        }
    }
}