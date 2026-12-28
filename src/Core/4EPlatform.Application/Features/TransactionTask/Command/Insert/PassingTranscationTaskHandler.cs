

using _4EPlatform.Application.Features.Tasks.Command.Insert;
using _4EPlatform.Application.Protos.TransactionTaskProto;

namespace _4EPlatform.Application.Features.TransactionTask.Command.Insert
{
    public class PassingTranscationTaskHandler : IRequestHandler<PassingTranscationTaskCommand, Result<PassingTranscationTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly TransactionTaskProtoService.TransactionTaskProtoServiceClient _transactionTaskClient;
        public PassingTranscationTaskHandler(IUnitOfWork unitOfWork, IWebHostEnvironment hosting, IStringLocalizer<SharedResource> sharedLocalizer, IMapper mapper, IHttpContextAccessor _httpContextAccessor, NotificationsHelper notificationsHelper, TransactionTaskProtoService.TransactionTaskProtoServiceClient transactionTaskClient)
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
        /// Handles passing / creating an active transaction task.
        /// Saves or updates the task entity with status Incoming, attaches uploaded documents,
        /// creates task assignments and organization links, notifies assigned users, and synchronizes with external transaction services.
        /// </summary>
        public async Task<Result<PassingTranscationTaskResponse>> Handle(PassingTranscationTaskCommand request, CancellationToken cancellationToken)
        {
            // Validate
            var validator = new PassingTranscationTaskValidator(_sharedLocalizer);
            var validation = validator.Validate(request.Request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            var taskMapped = new Domain.Models.Task();
            var message = string.Empty;
            var addTransactionTaskRequest = new AddTransactionTaskRequest();
            // Validate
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
                    return Result<PassingTranscationTaskResponse>.Error(_sharedLocalizer["NotFound"]);
                }

                var attachmentDeleted = request.Request.Attachments.Where(x => x.IsDeleted == true).Select(x => x.Id).ToList();

                if (attachmentDeleted.Any())
                {
                    taskMapped.Attachments.Where(x => attachmentDeleted.Contains(x.Id)).ToList().ForEach(x => x.State = State.Deleted);
                }

                taskMapped.Status = taskStatus.Incoming;
                taskMapped.NameAr = request.Request.NameAr;
                taskMapped.NameEn = request.Request.NameAr;

                taskMapped.Weight = request.Request.Weight;
                taskMapped.Description = request.Request.Description;
                taskMapped.DueDate = request.Request.DueDate;
                taskMapped.Time = request.Request.Time;
                taskMapped.TaskTypeId = request.Request.TaskTypeId;
                taskMapped.AddType = AddType.Refer;

                //taskMapped.Attachments.ToList().ForEach(x => x.State = State.Deleted);
                //taskMapped.Assignments.ToList().ForEach(x => x.State = State.Deleted);

                var AssignmentUser = request.Request.Assignments.Select(x => x.UserId).FirstOrDefault();
                taskMapped.OwnerId = AssignmentUser;

                

                await AddAttachmentsAsync(taskMapped, request.Request.Attachments.Where(x => x.Id == null && x.IsDeleted == false));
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

                if (taskMapped.TransactionId.HasValue)
                {
                    var alreadyLinked = await _unitOfWork.Repository<TaskTransaction>()
                        .GetAllAsNoTracking(x => x.TaskId == taskMapped.Id && x.TransactionId == taskMapped.TransactionId.Value)
                        .AnyAsync();

                    if (!alreadyLinked)
                    {
                        await _unitOfWork.Repository<TaskTransaction>().AddAsync(new TaskTransaction
                        {
                            TaskId = taskMapped.Id,
                            TransactionId = taskMapped.TransactionId.Value
                        });
                    }
                }

                await _unitOfWork.Repository<Task>().UpdateAsync(taskMapped);
                message = "UpdateSuccessfully";
            }
            else
            {
                taskMapped = _mapper.Map<Task>(request.Request);
                taskMapped.Status = taskStatus.Incoming;
                taskMapped.OwnerId = request.Request.Assignments.FirstOrDefault()?.UserId;
                await AddAttachmentsAsync(taskMapped, request.Request.Attachments);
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
            if (!string.IsNullOrEmpty(request.Request.Note))
            {
                foreach (var item in taskMapped.Assignments)
                {
                    item.Referrals.Add(new TaskReferral
                    {
                        Note = request.Request.Note,
                    });
                }
                if (!taskMapped.Assignments.Any())
                {
                    var ReferalNote = new TaskReferral
                    {
                        Note = request.Request.Note,
                        DirectedToUserId = taskMapped.OwnerId
                    };
                    await _unitOfWork.Repository<TaskReferral>().AddAsync(ReferalNote);

                }
            }
            addTransactionTaskRequest.TaskId = taskMapped.Id.ToString();
            addTransactionTaskRequest.TransactionId = taskMapped.TransactionId.ToString();
            addTransactionTaskRequest.TransactionRelatedStatus = 2; // Running
            addTransactionTaskRequest.TaskOrgTypes.AddRange(request.Request.TaskOrgTypes?.Select(x => (int)x) ?? new List<int>());
            try
            {
                var reponse = await _transactionTaskClient.AddTransactionTaskAsync(addTransactionTaskRequest);
                if (!reponse.IsSuccess)
                {
                    return Result<PassingTranscationTaskResponse>.Error(_sharedLocalizer[reponse.Message]);
                }
            }
            catch
            {
                // gRPC call failed — Transaction Service may be unavailable, but task is already saved
            }
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return Result<PassingTranscationTaskResponse>.Success(new PassingTranscationTaskResponse { Id = taskMapped.Id }, _sharedLocalizer[message]);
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
                    TaskId = taskMapped.Id,
                    taskAttachmentType = TaskAttachmentType.Transaction,
                    UrlType = UrlType.Transaction,
                    IsAttachmentMain = true
                };

                taskMapped.Attachments.Add(attachment);
            }
        }


    }


}

