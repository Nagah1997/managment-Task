using _4EPlatform.Application.IClientGrpc.NotificationClient;
using _4EPlatform.Application.Proto.TransactionProto;
using _4EPlatform.Application.Protos.TransactionTaskProto;
using _4EPlatForm.Infrastrucure.Casching;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using Pipelines.Sockets.Unofficial.Buffers;

namespace _4EPlatform.Application.Features.Tasks.Command.Insert
{
    public class InsertTaskHandler : IRequestHandler<InsertTaskCommand, Result<InsertTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IWebHostEnvironment _hosting;
        private readonly ICacheService _cacheService;
        private readonly TransactionTaskProtoService.TransactionTaskProtoServiceClient _transactionTaskProtoServiceClient;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly IMapper _mapper;
        private readonly Guid _loggedInUser;
        private readonly NotificationsHelper _notificationsHelper;
        private readonly INotificationClient _notificationClient;
        // private readonly TransactionProtoService.TransactionProtoServiceClient _transactionProtoServiceClient;
        public InsertTaskHandler(IUnitOfWork unitOfWork, ICacheService cacheService ,NotificationsHelper notificationsHelper, IWebHostEnvironment hosting, TransactionTaskProtoService.TransactionTaskProtoServiceClient transactionTaskProtoServiceClient,
            IStringLocalizer<SharedResource> sharedLocalizer, IHttpContextAccessor _httpContextAccessor, IMapper mapper,
            INotificationClient notificationClient)

        {
            _cacheService = cacheService;
            _notificationsHelper = notificationsHelper;
            _unitOfWork = unitOfWork;
            _hosting = hosting;
            _transactionTaskProtoServiceClient = transactionTaskProtoServiceClient;
            _sharedLocalizer = sharedLocalizer;
            _mapper = mapper;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _notificationClient = notificationClient;
        }
        /// <summary>
        /// Handles the creation of a new task.
        /// Validates the request, maps the DTO to the task entity, and initializes the task
        /// with status "Incoming". Adds task assignments, uploads and attaches files,
        /// and creates relations with cases, tasks, studies, and transactions if provided.
        /// After saving the task, a notification is sent to the assigned users.
        /// Returns the created task Id upon successful insertion.
        /// </summary>
        public async Task<Result<InsertTaskResponse>> Handle(InsertTaskCommand request, CancellationToken cancellationToken)
        {

            // Validate
            var validator = new InsertTaskValidation(_unitOfWork, _sharedLocalizer);
            var validation = validator.Validate(request);
            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));

            #region CommentedCode
            //if (request.Request.DTO.AddType == AddType.Save)
            //{



            //    if (request.Request.DTO.TaskId != null)
            //    {
            //        var task = await _unitOfWork.Repository<Task>().GetAllAsTracking(x => x.Id == request.Request.DTO.TaskId).FirstOrDefaultAsync();

            //        if (task == null)
            //            return Result<InsertTaskResponse>.Error(_sharedLocalizer["NotFound"]);
            //        _mapper.Map(request.Request.DTO, task);
            //        if (request.Request.DTO.Attachments.Any())
            //        {
            //            var sentIds = request.Request.DTO.Attachments
            //                .Where(x => x.Id != null)
            //                .Select(x => x.Id)
            //                .ToList();

            //            task.Attachments
            //                .Where(ex => !sentIds.Contains(ex.Id))
            //                .ToList()
            //                .ForEach(ex => ex.State = State.Deleted);
            //        }
            //        foreach (var item in request.Request.DTO.Attachments)
            //        {

            //            var attachment = new TaskAttachment();
            //            var filePath = await Upload.UploadFileSmartAsync(item.File, _hosting, $"Task/{Guid.NewGuid()}/TaskAttachments");
            //            attachment.FileName = Path.GetFileName(filePath);
            //            attachment.FileUrl = filePath;
            //            attachment.Note = item.Note;
            //            attachment.Description = item.Description;
            //            attachment.LkSecretLevelId = item.LkSecretLevelId;
            //            attachment.LkAttachmentTypeId = item.LkAttachmentTypeId;
            //            attachment.Name = item.Name;
            //            attachment.TaskId = task.Id;
            //            attachment.taskAttachmentType = item.taskAttachmentType;

            //            attachment.IsAttachmentMain = item.IsAttachmentMain;
            //            task.Attachments.Add(attachment);

            //        }


            //        await _unitOfWork.Repository<Task>().UpdateAsync(task);
            //        await _unitOfWork.SaveChangesAsync();
            //        await _unitOfWork.CommitAsync();
            //        return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //        {
            //            Id = task.Id
            //        }, _sharedLocalizer["UpdatedSuccessfully"]);

            //    }
            //    else
            //    {

            //        var TaskMapped = _mapper.Map<Task>(request.Request.DTO);
            //        TaskMapped.Status = taskStatus.Incoming;


            //        if (request.Request.DTO.TaskOrgs.Any())
            //        {
            //            foreach (var item in request.Request.DTO.TaskOrgs)
            //            {
            //                TaskMapped.TaskOrgs.Add(new TaskOrg
            //                {
            //                    taskOrgType = item
            //                });
            //            }
            //        }


            //        if (request.Request.DTO.Assignments.Any() && request.Request.DTO.IsInvocation == false)
            //        {
            //            TaskMapped.OwnerId = _loggedInUser;
            //            foreach (var item in request.Request.DTO.Assignments)
            //            {
            //                TaskMapped.Assignments.Add(new TaskAssignment
            //                {
            //                    UserId = item.UserId,
            //                    TaskId = TaskMapped.Id,
            //                    Status = AssignmentStatus.penning, 
            //                });
            //            }
            //        }

            //        if (request.Request.DTO.Attachments.Any())
            //        {

            //            foreach (var item in request.Request.DTO.Attachments)
            //            {

            //                var attachment = new TaskAttachment();
            //                var filePath = await Upload.UploadFileSmartAsync(item.File, _hosting, $"Task/{Guid.NewGuid()}/TaskAttachments");
            //                attachment.FileName = Path.GetFileName(filePath);
            //                attachment.FileUrl = filePath;
            //                attachment.Note = item.Note;
            //                attachment.Description = item.Description;
            //                attachment.LkSecretLevelId = item.LkSecretLevelId;
            //                attachment.LkAttachmentTypeId = item.LkAttachmentTypeId;
            //                attachment.Name = item.Name;
            //                attachment.TaskId = TaskMapped.Id;
            //                attachment.taskAttachmentType = item.taskAttachmentType;

            //                attachment.IsAttachmentMain = item.IsAttachmentMain;
            //                TaskMapped.Attachments.Add(attachment);

            //            }

            //        }
            //        if (request.Request.DTO.TransactionId != null && request.Request.DTO.IsInvocation == true)
            //        {
            //            TaskMapped.OwnerId = request.Request.DTO.Assignments.FirstOrDefault(x => x.UserId != null)?.UserId;
            //        }




            //        #region related
            //        if (request.Request.DTO.Cases.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Cases)
            //            {
            //                TaskMapped.TaskCases.Add(new TaskCase
            //                {
            //                    CaseId = item
            //                });
            //            }
            //        }

            //        if (request.Request.DTO.Tasks.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Tasks)
            //            {
            //                TaskMapped.RelatedTasks.Add(new TaskRelation
            //                {
            //                    RelatedTaskId = item
            //                });
            //            }
            //        }
            //        if (request.Request.DTO.Studies.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Studies)
            //            {
            //                TaskMapped.TaskStudies.Add(new TaskStudy
            //                {
            //                    StudyId = item
            //                });
            //            }
            //        }



            //        #endregion
            //        await _unitOfWork.Repository<Task>().AddAsync(TaskMapped);

            //        await _unitOfWork.SaveChangesAsync();
            //        await _unitOfWork.CommitAsync();
            //        await _notificationsHelper.sendNotification(new NotificationsDTO
            //        {
            //            ActionType = ActionType.AddNewTask,

            //            DynamicFields = new List<DynamicFields>
            //    {
            //        new DynamicFields
            //        {
            //            FieldTitle = "رقم المهمة",
            //            FieldValue = TaskMapped.TaskNumber.ToString() ??""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "وقت الإنجاز",
            //            FieldValue = TaskMapped.DueDate?.ToString("dd/MM/yyyy") ?? ""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "اسم المهمة",
            //            FieldValue = TaskMapped.NameAr.ToString()??""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "تاريخ الحدث",
            //            FieldValue = DateTime.UtcNow.ToString("dd/MM/yyyy")
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "وقت الحدث",
            //            FieldValue = DateTime.UtcNow.ToString("HH:mm")
            //        }
            //    },
            //            SenderId = _loggedInUser.ToString(),
            //            Receivers = request.Request.DTO.Assignments
            //    .Where(x => x.UserId != null || !string.IsNullOrEmpty(x.Email))
            //   .Select(x => new Receivers
            //   {
            //       UserId = x.UserId ?? Guid.Empty,
            //       Email = x.Email ?? string.Empty
            //   }).ToList(),
            //            ActionUrl = TaskNotificationType.AddTask,
            //            TaskId = TaskMapped.Id
            //        });



            //        if (request.Request.DTO.Transactions.Any())
            //        {



            //            var result = await _transactionProtoServiceClient.SaveTaskTransactionAsync(new SaveTaskTransactionRequest
            //            {
            //                TaskId = TaskMapped.Id.ToString(),
            //                TransactionId = request.Request.DTO.Transactions.FirstOrDefault().ToString(),
            //            });


            //            if (result.IsSuccess)
            //            {

            //                return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //                {
            //                    Id = TaskMapped.Id
            //                }, _sharedLocalizer["AddedSuccessfully"]);
            //            }
            //            else { return Result<InsertTaskResponse>.Error(_sharedLocalizer[result.Message]); }




            //        }

            //        return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //        {
            //            Id = TaskMapped.Id
            //        }, _sharedLocalizer["AddedSuccessfully"]);

            //    }
            //}
            //if (request.Request.DTO.AddType == AddType.Refer)
            //{
            //    var existingtask = await _unitOfWork.Repository<Task>()
            //  .GetAllAsTracking(x =>
            //      (request.Request.DTO.TaskId != null && x.Id == request.Request.DTO.TaskId)
            //  )
            //  .Include(x => x.Attachments)
            //  .Include(x => x.Assignments).FirstOrDefaultAsync();
            //    if (existingtask != null)
            //    {

            //        _mapper.Map(request.Request.DTO, existingtask);

            //        if (request.Request.DTO.Attachments != null && request.Request.DTO.Attachments.Any())
            //        {
            //            var deletedIds = request.Request.DTO.Attachments
            //                .Where(x => x.Id != null)
            //                .Select(x => x.Id)
            //                .ToList();

            //            var matchedAttachments = existingtask.Attachments
            //                .Where(ex => deletedIds.Contains(ex.Id))
            //                .ToList();

            //            matchedAttachments.ForEach(ex => ex.State = State.Deleted);
            //            foreach (var item in request.Request.DTO.Attachments)
            //            {

            //                var attachment = new TaskAttachment();
            //                var filePath = await Upload.UploadFileSmartAsync(item.File, _hosting, $"Task/{Guid.NewGuid()}/TaskAttachments");
            //                attachment.FileName = Path.GetFileName(filePath);
            //                attachment.FileUrl = filePath;
            //                attachment.Note = item.Note;
            //                attachment.Description = item.Description;
            //                attachment.LkSecretLevelId = item.LkSecretLevelId;
            //                attachment.LkAttachmentTypeId = item.LkAttachmentTypeId;
            //                attachment.Name = item.Name;
            //                attachment.TaskId = existingtask.Id;
            //                attachment.taskAttachmentType = item.taskAttachmentType;

            //                attachment.IsAttachmentMain = item.IsAttachmentMain;
            //                existingtask.Attachments.Add(attachment);

            //            }
            //        }





            //        await _unitOfWork.Repository<Task>().UpdateAsync(existingtask);

            //        await _unitOfWork.SaveChangesAsync();
            //        await _unitOfWork.CommitAsync();


            //        return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //        {
            //            Id = existingtask.Id
            //        }, _sharedLocalizer["UpdatedSuccessfully"]);


            //    }

            //    else
            //    {
            //        var TaskMapped = _mapper.Map<Task>(request.Request.DTO);
            //        TaskMapped.Status = taskStatus.Incoming;


            //        if (request.Request.DTO.TaskOrgs.Any())
            //        {
            //            foreach (var item in request.Request.DTO.TaskOrgs)
            //            {
            //                TaskMapped.TaskOrgs.Add(new TaskOrg
            //                {
            //                    taskOrgType = item
            //                });
            //            }
            //        }


            //        if (request.Request.DTO.Assignments.Any() )
            //        {
            //            TaskMapped.OwnerId = _loggedInUser;
            //           var AssignmentsToAdd = request.Request.DTO.Assignments.Except(request.Request.DTO.Assignments.Where(x => x.UserId == _loggedInUser)).ToList();
            //            foreach (var item in AssignmentsToAdd)
            //            {
            //                TaskMapped.Assignments.Add(new TaskAssignment
            //                {
            //                    UserId = item.UserId,
            //                    TaskId = TaskMapped.Id,
            //                    Status = AssignmentStatus.penning, // Fix: tasks start in Inbox (penning), not InProgress
            //                });
            //            }
            //        }

            //        if (request.Request.DTO.Attachments.Any())
            //        {

            //            foreach (var item in request.Request.DTO.Attachments)
            //            {

            //                var attachment = new TaskAttachment();
            //                var filePath = await Upload.UploadFileSmartAsync(item.File, _hosting, $"Task/{Guid.NewGuid()}/TaskAttachments");
            //                attachment.FileName = Path.GetFileName(filePath);
            //                attachment.FileUrl = filePath;
            //                attachment.Note = item.Note;
            //                attachment.Description = item.Description;
            //                attachment.LkSecretLevelId = item.LkSecretLevelId;
            //                attachment.LkAttachmentTypeId = item.LkAttachmentTypeId;
            //                attachment.Name = item.Name;
            //                attachment.TaskId = TaskMapped.Id;
            //                attachment.taskAttachmentType = item.taskAttachmentType;

            //                attachment.IsAttachmentMain = item.IsAttachmentMain;
            //                TaskMapped.Attachments.Add(attachment);

            //            }

            //        }
            //        if (request.Request.DTO.TransactionId != null && request.Request.DTO.IsInvocation == true)
            //        {
            //            TaskMapped.OwnerId = request.Request.DTO.Assignments.FirstOrDefault(x => x.UserId != null)?.UserId;
            //        }




            //        #region related
            //        if (request.Request.DTO.Cases.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Cases)
            //            {
            //                TaskMapped.TaskCases.Add(new TaskCase
            //                {
            //                    CaseId = item
            //                });
            //            }
            //        }

            //        if (request.Request.DTO.Tasks.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Tasks)
            //            {
            //                TaskMapped.RelatedTasks.Add(new TaskRelation
            //                {
            //                    RelatedTaskId = item
            //                });
            //            }
            //        }
            //        if (request.Request.DTO.Studies.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Studies)
            //            {
            //                TaskMapped.TaskStudies.Add(new TaskStudy
            //                {
            //                    StudyId = item
            //                });
            //            }
            //        }
            //        if (request.Request.DTO.Transactions.Any())
            //        {
            //            foreach (var item in request.Request.DTO.Transactions)
            //            {
            //                TaskMapped.TaskTransactions.Add(new TaskTransaction
            //                {
            //                    TransactionId = item
            //                });
            //            }
            //            TaskMapped.TransactionId = request.Request.DTO.Transactions.FirstOrDefault();
            //        }


            //        #endregion
            //        await _unitOfWork.Repository<Task>().AddAsync(TaskMapped);

            //        await _unitOfWork.SaveChangesAsync();
            //        await _unitOfWork.CommitAsync();
            //        await _notificationsHelper.sendNotification(new NotificationsDTO
            //        {
            //            ActionType = ActionType.AddNewTask,

            //            DynamicFields = new List<DynamicFields>
            //    {
            //        new DynamicFields
            //        {
            //            FieldTitle = "رقم المهمة",
            //            FieldValue = TaskMapped.TaskNumber.ToString() ??""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "وقت الإنجاز",
            //            FieldValue = TaskMapped.DueDate?.ToString("dd/MM/yyyy") ?? ""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "اسم المهمة",
            //            FieldValue = TaskMapped.NameAr.ToString()??""
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "تاريخ الحدث",
            //            FieldValue = DateTime.UtcNow.ToString("dd/MM/yyyy")
            //        },
            //        new DynamicFields
            //        {
            //            FieldTitle = "وقت الحدث",
            //            FieldValue = DateTime.UtcNow.ToString("HH:mm")
            //        }
            //    },
            //            SenderId = _loggedInUser.ToString(),
            //            Receivers = request.Request.DTO.Assignments
            //    .Where(x => x.UserId != null || !string.IsNullOrEmpty(x.Email))
            //   .Select(x => new Receivers
            //   {
            //       UserId = x.UserId ?? Guid.Empty,
            //       Email = x.Email ?? string.Empty
            //   }).ToList(),
            //            ActionUrl = TaskNotificationType.AddTask,
            //            TaskId = TaskMapped.Id
            //        });
            //        if (request.Request.DTO.Transactions.Any())
            //        {



            //            var result = await _transactionProtoServiceClient.ReferTaskTransactionAsync(new ReferTaskTransactionRequest
            //            {
            //                TaskId = TaskMapped.Id.ToString(),
            //                TransactionId = request.Request.DTO.Transactions.FirstOrDefault().ToString(),
            //            });


            //            if (result.IsSuccess)
            //            {

            //                return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //                {
            //                    Id = TaskMapped.Id
            //                }, _sharedLocalizer["AddedSuccessfully"]);
            //            }
            //            else { return Result<InsertTaskResponse>.Error(_sharedLocalizer[result.Message]); }




            //        }
            //        return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            //        {
            //            Id = TaskMapped.Id
            //        }, _sharedLocalizer["AddedSuccessfully"]);
            //    }


            //}
            #endregion

            var TaskMapp = _mapper.Map<Task>(request.Request.DTO);
            TaskMapp.Status = taskStatus.Incoming;


            if (request.Request.DTO.TaskOrgs.Any())
            {
                foreach (var item in request.Request.DTO.TaskOrgs)
                {
                    TaskMapp.TaskOrgs.Add(new TaskOrg
                    {
                        taskOrgType = item
                    });
                }
            }


            if (request.Request.DTO.Assignments.Any() && request.Request.DTO.IsInvocation == false)
            {
                TaskMapp.OwnerId = _loggedInUser;
                var AssignmentsToAdd = request.Request.DTO.Assignments.Except(request.Request.DTO.Assignments.Where(x => x.UserId == _loggedInUser)).ToList();
                foreach (var item in AssignmentsToAdd)
                {
                    TaskMapp.Assignments.Add(new TaskAssignment
                    {
                        UserId = item.UserId,
                        TaskId = TaskMapp.Id,
                        Status = AssignmentStatus.penning, // Fix: tasks start in Inbox (penning), not InProgress
                    });
                }
            }

            if (request.Request.DTO.Attachments.Any())
            {

                foreach (var item in request.Request.DTO.Attachments)
                {

                    var attachment = new TaskAttachment();
                    var filePath = await Upload.UploadFileSmartAsync(item.File, _hosting, $"Task/{Guid.NewGuid()}/TaskAttachments");
                    attachment.FileName = Path.GetFileName(filePath);
                    attachment.FileUrl = filePath;
                    attachment.Note = item.Note;
                    attachment.Description = item.Description;
                    attachment.LkSecretLevelId = item.LkSecretLevelId;
                    attachment.LkAttachmentTypeId = item.LkAttachmentTypeId;
                    attachment.Name = item.Name;
                    attachment.TaskId = TaskMapp.Id;
                    attachment.taskAttachmentType = item.taskAttachmentType;

                    attachment.IsAttachmentMain = item.IsAttachmentMain;
                    TaskMapp.Attachments.Add(attachment);

                }

            }
            if (request.Request.DTO.TransactionId != null && request.Request.DTO.IsInvocation == true)
            {
                TaskMapp.OwnerId = request.Request.DTO.Assignments.FirstOrDefault(x => x.UserId != null)?.UserId;
            }

            await _unitOfWork.Repository<Task>().AddAsync(TaskMapp);
            #region related
            if (request.Request.DTO.Cases.Any())
            {
                foreach (var item in request.Request.DTO.Cases)
                {
                    TaskMapp.TaskCases.Add(new TaskCase
                    {
                        CaseId = item
                    });
                }
            }

            if (request.Request.DTO.Tasks.Any())
            {
                foreach (var item in request.Request.DTO.Tasks)
                {
                    TaskMapp.RelatedTasks.Add(new TaskRelation
                    {
                        RelatedTaskId = item
                    });
                }
            }
            if (request.Request.DTO.Studies.Any())
            {
                foreach (var item in request.Request.DTO.Studies)
                {
                    TaskMapp.TaskStudies.Add(new TaskStudy
                    {
                        StudyId = item
                    });
                }
            }
            if (request.Request.DTO.Transactions.Any())
            {
                foreach (var item in request.Request.DTO.Transactions)
                {
                    TaskMapp.TaskTransactions.Add(new TaskTransaction
                    {
                        TransactionId = item
                    });
                }
                TaskMapp.TransactionId = request.Request.DTO.Transactions.FirstOrDefault();
                var res = await _transactionTaskProtoServiceClient.AddTransactionTaskAsync(new AddTransactionTaskRequest
                {
                    TaskId = TaskMapp.Id.ToString(),
                    TransactionId = TaskMapp.TransactionId.ToString(),
                    TransactionRelatedStatus = (int)TransactionRelatedStatus.Inprogress,
                });
            }


            #endregion


            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

          

            await _cacheService.RemoveAsync(
                $"tasks:statistics:{TaskMapp.OwnerId}",
                cancellationToken);
            var receiversIds = request.Request.DTO.Assignments
                .Where(x => x.UserId != null && x.UserId != _loggedInUser)
                .Select(x => x.UserId!.Value.ToString())
                .Distinct()
                .ToList();

            if (receiversIds.Count > 0)
            {
                await _notificationClient.SendDynamicNotifications(new DynamicNotificationsRequest
                {
                    CardType = 4,
                    ActionType = (int)ActionType.AddNewTask,
                    ActionUrl = $"/shared-cards/tasks/task-details/{TaskMapp.Id}",
                    ReceiversIds = receiversIds,
                    Date = DateTime.Now,
                    ReportTitle = string.Empty,
                    DynamicFields = new List<DynamicNotificationField>
                    {
                        new() { FieldTitle = "رقم المهمة",  FieldValue = TaskMapp.TaskNumber.ToString() ?? "" },
                        new() { FieldTitle = "وقت الإنجاز",  FieldValue = TaskMapp.DueDate?.ToString("dd/MM/yyyy") ?? "" },
                        new() { FieldTitle = "اسم المهمة",  FieldValue = TaskMapp.NameAr?.ToString() ?? "" },
                        new() { FieldTitle = "تاريخ الحدث", FieldValue = DateTime.Now.ToString("dd/MM/yyyy") },
                        new() { FieldTitle = "وقت الحدث",  FieldValue = DateTime.Now.ToString("HH:mm") }
                    }
                });
            }

            return Result<InsertTaskResponse>.Success(new InsertTaskResponse
            {
                Id = TaskMapp.Id
            }, _sharedLocalizer["AddedSuccessfully"]);
        }
    }
}
