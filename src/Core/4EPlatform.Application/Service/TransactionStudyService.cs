using _4EPlatform.Application.Protos.TaskAssignmentProto;
using _4EPlatform.Application.Protos.TransactionRelated;


namespace _4EPlatform.Application.Service.TransactionStudiesServices
{
    public class TransactionStudyService(IUnitOfWork _unitOfWork,IStringLocalizer<SharedResource> _sharedLocalizer
) :
        TaskTransactionRelatedProto.TaskTransactionRelatedProtoBase
    {

       
        public async override Task<AddTransactionRelatedResponse> AddTransactionRelated(AddTransactionRelatedRequest request, ServerCallContext context)
        {
            if (string.IsNullOrWhiteSpace(request.TransactionsId))
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["TransactionIdRequired"] };

            if (!Guid.TryParse(request.TransactionsId, out var transactionId))
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["TransactionIdRequired"] };

            var tasks = await _unitOfWork
                .Repository<Task>()
                .GetAllAsTracking(s => s.TransactionId == transactionId)
                .Include(s => s.Assignments)
                .ToListAsync(context.CancellationToken);

            if (tasks.Count == 0)
                return new AddTransactionRelatedResponse { Success = false, Message = _sharedLocalizer["TaskNotFound"] };

            var taskAttachmentType = (Reference)request.Reference == Reference.Completion ? TaskAttachmentType.Completed : TaskAttachmentType.FollowUp;
            var files = request.Files ?? [];

            foreach (var task in tasks)
            {


                var transactionStudy = new TransactionAttachmentNote
                {
                    TaskId = task.Id,
                    taskAttachmentType = taskAttachmentType,
                    Note = request.NoteRefel
                };
                await _unitOfWork.Repository<TransactionAttachmentNote>().AddAsync(transactionStudy);
                await _unitOfWork.SaveChangesAsync();

                foreach (var file in files)
                {
                    Guid? lkSecretLevelId = Guid.TryParse(file.LkSecretLevelId, out var secretId) ? secretId : null;
                    Guid? lkAttachmentTypeId = Guid.TryParse(file.LkAttachmentTypeId, out var attachmentTypeId) ? attachmentTypeId : null;

                    task.Attachments.Add(new TaskAttachment
                    {
                        Name = file.Name,
                        FileName = file.FileName,
                        FileUrl = file.Path,
                        LkSecretLevelId = file.IsMain ? null : lkSecretLevelId,
                        LkAttachmentTypeId = file.IsMain ? null : lkAttachmentTypeId,
                        Note = file.Note,
                        Description = file.Descreption,
                        taskAttachmentType = taskAttachmentType,
                        IsAttachmentMain = file.IsMain,
                        UrlType = UrlType.Transaction ,
                        TransactionAttachmentNoteId = transactionStudy.Id,
                    });
                }

                foreach (var assignment in task.Assignments)
                {
                    assignment.Referrals.Add(new TaskReferral { Note = request.NoteRefel });
                }
            }

            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            return new AddTransactionRelatedResponse
            {
                Success = true,
                Message = _sharedLocalizer["AddSuccessfully"]
            };
        }
        public async override Task<GetProcessorsAndConnectionsInTaskResponse> GetProcessorsAndConnectionsInTask(GetProcessorsAndConnectionsInTaskRequest request, ServerCallContext context)
        {
            var referenceIds = request.GetProcessorsAndConnectionsInTaskList
               .Where(x => !string.IsNullOrWhiteSpace(x.ReferenceId))
               .Select(x => Guid.TryParse(x.ReferenceId, out var id) ? id : (Guid?)null)
               .Where(x => x.HasValue)
               .Select(x => x.Value)
               .ToList();

            var transactionIds = request.GetProcessorsAndConnectionsInTaskList
                .Where(x => !string.IsNullOrWhiteSpace(x.TransactionsId))
                .Select(x => Guid.TryParse(x.TransactionsId, out var id) ? id : (Guid?)null)
                .Where(x => x.HasValue)
                .Select(x => x.Value)
                .Distinct()
                .ToList();

            var Tasks = _unitOfWork.Repository<Task>()
                .GetAllAsNoTracking(x => referenceIds.Contains(x.Id) || (x.TransactionId != null && transactionIds.Contains(x.TransactionId.Value)))
                .ToList();


            if (!Tasks.Any() )
            {
                return new GetProcessorsAndConnectionsInTaskResponse
                {
                    IsSuccess = false,
                    Message = _sharedLocalizer["StudyNotFound"]
                };
            }


            var TasksList = new List<GetProcessorsAndConnectionsResponseInTaskList>();

            TasksList.AddRange(Tasks.Select(s => {
                var relatedId = request.GetProcessorsAndConnectionsInTaskList
                    .FirstOrDefault(x => x.ReferenceId == s.Id.ToString()||
                    x.TransactionsId == s.TransactionId?.ToString())?.RelatedId;
                return MapStudyToProto(s, relatedId);
            }));



            var response = new GetProcessorsAndConnectionsInTaskResponse()
            {
                IsSuccess = true,
                GetProcessorsAndConnectionsResponseInTaskList = { TasksList },
                Message = _sharedLocalizer["RetrievedSuccessfully"]

            };
            return response;
        }
        private GetProcessorsAndConnectionsResponseInTaskList MapStudyToProto(Task item, string relatedId = null)
        {
            return new GetProcessorsAndConnectionsResponseInTaskList
            {
                RelatedId = relatedId,
                TransactionsId = item.TransactionId?.ToString(),

                ReferenceId = item.Id.ToString(),

                TaskTypeAr = item?.TaskType?.NameAr ?? null,
                TaskTypeEn = item?.TaskType?.NameEn ?? null,

                Status = (int?)item.Status,

                OwnerId = item.Assignments?.FirstOrDefault(x => x.Status == AssignmentStatus.InProgress)?.UserId?.ToString(),

                CreatedOn = item.CreatedOn.ToString(),
                Note = item.Description,

                Attachments =
                 {
                     item.Attachments.Where(x=>!new[] { TaskAttachmentType.Completed, TaskAttachmentType.FollowUp }.Contains(x.taskAttachmentType))
                     .Select(a => new ProcessorsAndConnectionsInTaskAttachmentDto
                     {
                         Id = a.Id.ToString(),

                         LKSecretLevelId = a.LkSecretLevelId?.ToString(),

                         LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),

                         Note = a.Note,

                         Descreption = a.Description,

                         Path = a.FileUrl,

                         FileName = a.FileName,

                         Name = a.Name,

                         AttachmentType = (int?)a.taskAttachmentType ?? -1,

                         UrlType = (int?)a.UrlType ?? -1,
                     })
                 },
                CompletionAttachment = new CompletionAttachment
                {
                    Groups =
                     {
                         item.TransactionAttachmentNotes
                         .Where(n => n.taskAttachmentType == TaskAttachmentType.Completed)
                             .Select(g => new CompletionAttachmentGroup
                             {
                                 Note = g.Note,
                                 Attachments =
                                 {
                                     g.TaskAttachments
                                         .Where(a => a.taskAttachmentType == TaskAttachmentType.Completed)
                                         .Select(a => new ProcessorsAndConnectionsInTaskAttachmentDto
                                         {
                                             Id = a.Id.ToString(),
                                             LKSecretLevelId = a.LkSecretLevelId?.ToString(),
                                             LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),
                                             Note = a.Note,
                                             Descreption = a.Description,
                                             Path = a.FileUrl,
                                             FileName = a.FileName,
                                             Name = a.Name,
                                             AttachmentType = (int?)a.taskAttachmentType ?? -1,
                                             UrlType = (int?)a.UrlType ?? -1,
                                             CreatOn = a.CreatedOn.ToString(),
                                         })
                                 }
                             })
                     }
                },
                FollowUpAttachment = new FollowUpAttachment
                {
                    FollowUpAttachmentGroup =
                     {
                         item.TransactionAttachmentNotes
                         .Where(n => n.taskAttachmentType == TaskAttachmentType.FollowUp)
                             .Select(g => new FollowUpAttachmentGroup
                             {
                                 Note = g.Note,
                                 Attachments =
                                 {
                                     g.TaskAttachments
                                         .Where(a => a.taskAttachmentType == TaskAttachmentType.FollowUp)
                                         .Select(a => new ProcessorsAndConnectionsInTaskAttachmentDto
                                         {
                                             Id = a.Id.ToString(),
                                             LKSecretLevelId = a.LkSecretLevelId?.ToString(),
                                             LKAttachmentTypeId = a.LkAttachmentTypeId?.ToString(),
                                             Note = a.Note,
                                             Descreption = a.Description,
                                             Path = a.FileUrl,
                                             FileName = a.FileName,
                                             Name = a.Name,
                                             AttachmentType = (int?)a.taskAttachmentType ?? -1,
                                             UrlType = (int?)a.UrlType ?? -1,
                                             CreatOn = a.CreatedOn.ToString(),
                                         })
                                 }
                             })
                     }
                }
            };
        }

    }
}
