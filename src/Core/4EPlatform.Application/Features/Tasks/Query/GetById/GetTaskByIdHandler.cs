using _4EPlatform.Application.Features.TransactionTask.Query.GetById;
using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Application.Protos.TransactionTaskProto;
using AngleSharp.Dom;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using DocumentFormat.OpenXml.Vml.Office;

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskByIdHandler : IRequestHandler<GetTaskByIdQuery, Result<GetTaskByIdResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly UserProtoHelper _userHelper;
        private readonly LookUpsService.LookUpsServiceClient _lookupclient;
        private  readonly TransactionTaskProtoService.TransactionTaskProtoServiceClient _transactionTaskProtoServiceClient;
        public readonly TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient _taskRealtedCasesrotoServiceClient;
        public readonly TaskRealtedStudyProtoService.TaskRealtedStudyProtoServiceClient _taskRealtedStudyProtoServiceClient;

        public GetTaskByIdHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor _httpContextAccessor,
            TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient taskRealtedCasesrotoServiceClient,
            TaskRealtedStudyProtoService.TaskRealtedStudyProtoServiceClient taskRealtedStudyProtoServiceClient,
            TransactionTaskProtoService.TransactionTaskProtoServiceClient transactionTaskProtoServiceClient,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserProtoService.UserProtoServiceClient userProto,
            UserProtoHelper userHelper,
            LookUpsService.LookUpsServiceClient lookupclient)
        {
            _taskRealtedCasesrotoServiceClient = taskRealtedCasesrotoServiceClient;
            _taskRealtedStudyProtoServiceClient = taskRealtedStudyProtoServiceClient;
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _sharedLocalizer = sharedLocalizer;
            _userProto = userProto;
            _userHelper = userHelper;
            _lookupclient = lookupclient;
            _transactionTaskProtoServiceClient = transactionTaskProtoServiceClient;
        }

        /// <summary>
        /// Handles retrieving a task by its Id if the logged-in user has access to it.
        /// The task is returned if it is not archived, or if it is archived but the user
        /// is either the creator of the task or has a completed assignment on it.
        /// Includes task details such as attachments, organizations, and assignments.
        /// Additionally enriches the result with user information and lookup data.
        /// </summary>
        public async Task<Result<GetTaskByIdResponseDto>> Handle(
            GetTaskByIdQuery request,
            CancellationToken cancellationToken)
        {
            var task = await _unitOfWork.Repository<Domain.Models.Task>()
                .GetAllAsTracking(x =>
                    x.Id == request.Id
                    &&
                    (
                        x.Status != taskStatus.Archived
                        ||
                        (
                            x.CreatedBy == _loggedInUser
                            || x.OwnerId == _loggedInUser
                            || x.Assignments.Any(ass => ass.UserId == _loggedInUser)
                        )
                    )
                )
                .Include(x => x.TaskType)
                .Include(x => x.Attachments)
                .Include(x => x.Assignments)
                .Include(x => x.TaskOrgs)
                .Include(x => x.RelatedTasks)
                .Include(x => x.TaskStudies)
                .Include(x => x.TaskCases)
                .FirstOrDefaultAsync();

            if (task == null)
                return Result<GetTaskByIdResponseDto>.NotFound(
                    _sharedLocalizer["NotFound"]);

            var processedTaskIds = new List<Guid>();
            if (task.AddType == AddType.Refer)
            {
                var transactionId = task.TransactionId ?? Guid.Empty;
                processedTaskIds = await _unitOfWork
                    .Repository<TaskTransaction>()
                    .GetAllAsNoTracking(x => x.TransactionId == transactionId)
                    .Select(x => x.TaskId)
                    .ToListAsync();
            }

            var entity = new TaskDto()
            {
                Id = task.Id,
                TaskNumber = task.TaskNumber,
                NameAr = task.NameAr,
                TransactionId = task.TransactionId,
                Description = task.Description,
                DueDate = task.DueDate,
                Time = task.Time,
                ReceivedDate = task.CreatedOn,
                Status = task.Status,
                Weight = task.Weight,
                CreatedBy = task.OwnerId ?? task.CreatedBy,
                TaskTypeId = task.TaskTypeId,
                TaskTypeName = task.TaskType?.NameAr ?? "",
                IsInvocation = task.IsInvocation,

                RelatedTaskIds = task.RelatedTasks
                    .Select(rt => rt.RelatedTaskId)
                    .ToList(),

                RelatedStudiesIds = task.TaskStudies
                    .Select(ts => ts.StudyId.ToString())
                    .ToList(),

                RelatedCaseIds = task.TaskCases
                    .Select(ts => ts.CaseId.ToString())
                    .ToList(),

                AttachmentDtos = task.Attachments
                    .Select(at => new TaskAttachmentDto()
                    {
                        Id = at.Id,
                        FileName = at.FileName,
                        FileUrl = at.FileUrl,
                        Description = at.Description,
                        Name = at.Name,
                        Note = at.Note,
                        LkSecretLevelId = at.LkSecretLevelId,
                        taskAttachmentType = at.taskAttachmentType,
                        UrlType = at.UrlType,
                        IsAttachmentMain = at.IsAttachmentMain,
                    })
                    .ToList(),

                TaskOrgsDtos = task.TaskOrgs
                    .Select(at => new TaskOrgsDto()
                    {
                        Id = at.Id,
                        TaskId = at.TaskId,
                        taskOrgType = at.taskOrgType,
                    })
                    .ToList(),

                AssignmentDtos = task.Assignments.Where(x=> x.Status != AssignmentStatus.Replace && x.Status != AssignmentStatus.Cancelled)
                    .Select(ass => new TaskAssignmentDto()
                    {
                        Id = ass.Id,
                        UserId = ass.UserId,
                        CreatedBy = ass.CreatedBy,
                        Status = ass.Status,
                    })
                    .ToList(),
            };

            PopulateUsersData(entity);
            PopulateLookupData(entity);

            if (entity.RelatedTaskIds.Any())
            {
                entity.RelatedTaskDto =
                    await GetRelatedTasksData(entity.RelatedTaskIds);
            }

            if (entity.RelatedStudiesIds.Any())
            {
                entity.RelatedStudyDtos =
                    await GetRelatedStudiesData(entity.RelatedStudiesIds);
            }

            if (entity.RelatedCaseIds.Any())
            {
                entity.RelatedCaseDtos =
                    await GetRelatedCasesData(entity.RelatedCaseIds);
            }

            if (entity.TransactionId != null)
            {
                entity.realtedTransactionDTO =
                    await GetRelatedTransctionsData(
                        entity.TransactionId.ToString() ?? "");
            }

            return Result<GetTaskByIdResponseDto>.Success(
                new GetTaskByIdResponseDto
                {
                    processedTasks = processedTaskIds,  
                    task = entity
                },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }

        public ResponseLookUpSecertLevelList GetLookupSafe(RequestedLookUpList ids)
        {
            try
            {
                var response = _lookupclient.GetListOfSecretLevel(ids);

                if (response == null || response.LookUpData == null)
                    return new ResponseLookUpSecertLevelList();

                return response;
            }
            catch
            {
                return new ResponseLookUpSecertLevelList();
            }
        }

        private void PopulateUsersData(PublicInformaitonUsersDto entity)
        {
            var userIds = new RequestedUserList();

            if (entity.CreatedBy != null)
                userIds.UserId.Add(entity.CreatedBy.ToString());

            if (entity?.AssignmentDtos != null)
            {
                userIds.UserId.AddRange(
                    entity.AssignmentDtos
                        .Where(x => x.UserId != null)
                        .Select(x => x.UserId.ToString())
                        .ToList()
                );
            }

            var allUserData = _userHelper.GetUsersSafe(userIds);

            if (entity.CreatedBy != null)
            {
                entity.CreatedByImage = allUserData.UserData
                    .Where(us => us.UserId.Equals(
                        entity.CreatedBy.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.ImgUrl)
                    .FirstOrDefault();

                entity.CreatedByName = allUserData.UserData
                    .Where(us => us.UserId.Equals(
                        entity.CreatedBy.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x =>
                        $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}")
                    .FirstOrDefault();
            }

            foreach (var user in entity.AssignmentDtos)
            {
                user.UserIamge = allUserData.UserData
                    .Where(us => us.UserId.Equals(
                        user.UserId.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x => x.ImgUrl)
                    .FirstOrDefault();

                user.FullName = allUserData.UserData
                    .Where(us => us.UserId.Equals(
                        user.UserId.ToString(),
                        StringComparison.OrdinalIgnoreCase))
                    .Select(x =>
                        $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}")
                    .FirstOrDefault();
            }
        }

        private void PopulateLookupData(TaskDto entity)
        {
            var lookupIds = new RequestedLookUpList();

            lookupIds.LookUpId.AddRange(
                entity.AttachmentDtos
                    .Select(x => x.LkSecretLevelId.ToString())
            );

            var lookups = GetLookupSafe(lookupIds);

            foreach (var attachment in entity.AttachmentDtos)
            {
                var lookup = lookups.LookUpData
                    .FirstOrDefault(us =>
                        us.Id.Equals(
                            attachment.LkSecretLevelId.ToString(),
                            StringComparison.OrdinalIgnoreCase));

                attachment.LkSecretLevelNameAr = lookup?.NameAr ?? "";
                attachment.LkSecretLevelNameEn = lookup?.NameEn ?? "";
            }
        }

        private async Task<List<RelatedTaskDto>> GetRelatedTasksData(
            List<Guid> relatedTasksIds)
        {
            var tasks = await _unitOfWork
                .Repository<Domain.Models.Task>()
                .GetAllAsTracking(x => relatedTasksIds.Contains(x.Id))
                .Select(x => new RelatedTaskDto
                {
                    Id = x.Id,
                    TaskNumber = x.TaskNumber,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    CreatedBy = x.CreatedBy,

                    AssignmentDtos = x.Assignments
                        .Where(ass =>
                            x.CreatedBy == _loggedInUser ||
                            ass.CreatedBy == _loggedInUser &&
                            ass.Status == AssignmentStatus.Completed)
                        .Select(ass => new TaskAssignmentDto()
                        {
                            Id = ass.Id,
                            UserId = ass.UserId,
                            Status = ass.Status,
                        })
                        .ToList()
                })
                .ToListAsync();

            foreach (var task in tasks)
            {
                PopulateUsersData(task);
            }

            return tasks;
        }

        private async Task<List<RelatedStudydto>> GetRelatedStudiesData(
            List<string> RelatedStudiesIds)
        {
            var request = new GetStudiesByIdsRequest();

            request.StudyIds.AddRange(RelatedStudiesIds);

            var RelatedStudyDtos =
                await _taskRealtedStudyProtoServiceClient
                    .GetStudiesByIdsAsync(request);

            var realtedStudies =
                RelatedStudyDtos.StudyProtoModel
                    .Select(x => new RelatedStudydto
                    {
                        StudyDescription = x.StudyDescrbtion,
                        Code = x.Code,

                        CreatedBy =
                            Guid.TryParse(
                                x.CreatedBy,
                                out var createdById)
                                ? createdById
                                : (Guid?)null,

                        AssignmentDtos = x.UserIds
                            .Select(userId => new TaskAssignmentDto
                            {
                                UserId =
                                    Guid.TryParse(
                                        userId,
                                        out var parsedUserId)
                                        ? parsedUserId
                                        : (Guid?)null,
                            })
                            .ToList()
                    })
                    .ToList();

            foreach (var realtedStudy in realtedStudies)
            {
                PopulateUsersData(realtedStudy);
            }

            return realtedStudies;
        }

        private async Task<List<RelatedCaseDto>> GetRelatedCasesData(
            List<string> RelatedCasesIds)
        {
            var request = new GetCasesByIdsRequest();

            request.CaseIds.AddRange(RelatedCasesIds);

            var RelatedCasesDtos =
                _taskRealtedCasesrotoServiceClient.GetCasesByIds(request);

            var realtedCases =
                RelatedCasesDtos.CaseProtoModel
                    .Select(x => new RelatedCaseDto
                    {
                        LawsuitDescription = x.LawsuitDescription,
                        CaseName = x.CaseName,
                        Code = x.Code,

                        CreatedBy =
                            Guid.TryParse(
                                x.CreatedBy,
                                out var createdById)
                                ? createdById
                                : (Guid?)null,

                        AssignmentDtos = x.UserIds
                            .Select(userId => new TaskAssignmentDto
                            {
                                UserId =
                                    Guid.TryParse(
                                        userId,
                                        out var parsedUserId)
                                        ? parsedUserId
                                        : (Guid?)null,
                            })
                            .ToList()
                    })
                    .ToList();

            foreach (var realtedCase in realtedCases)
            {
                PopulateUsersData(realtedCase);
            }

            return realtedCases;
        }

        private async Task<RealtedTransactionDTO> GetRelatedTransctionsData(
            string TransctionIds)
        {
            try
            {
                var request = new GetTransactionByIdRequest();

                request.TransactionId = TransctionIds ?? "";

                var RelatedTransactionsDtos =
                    await _transactionTaskProtoServiceClient
                        .GetTransactionByIdAsync(request);

                var model = RelatedTransactionsDtos?.GetTransactionByIdModel;

                if (model == null)
                    return null;

                var tran = new RealtedTransactionDTO()
                {
                    TransactionNumber = model.TransactionNumber,
                    Content = model.Content,
                    Subject = model.Subject,

                    CreatedBy =
                        Guid.TryParse(model.CreatedBy, out var createdById)
                            ? createdById
                            : (Guid?)null,

                    AssignmentDtos = model.UserIds
                        .Select(userId => new TaskAssignmentDto
                        {
                            UserId =
                                Guid.TryParse(userId, out var parsedUserId)
                                    ? parsedUserId
                                    : (Guid?)null,
                        })
                        .ToList()
                };

                PopulateUsersData(tran);

                return tran;
            }
            catch
            {
                // Transaction service is down or unreachable — return null gracefully
                return null;
            }
        }
    }

    public class PublicInformaitonUsersDto
    {
        public Guid? CreatedBy { get; set; }

        public string? CreatedByName { get; set; }

        public string? CreatedByImage { get; set; }

        public List<TaskAssignmentDto>? AssignmentDtos { get; set; }
            = new List<TaskAssignmentDto>();
    }
}