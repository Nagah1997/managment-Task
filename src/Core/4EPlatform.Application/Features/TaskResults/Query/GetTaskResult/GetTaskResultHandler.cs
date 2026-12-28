using _4EPlatform.Application.LookupsProto.Protos;

namespace _4EPlatform.Application.Features.TaskResults.Query.GetTaskResult
{
    public class GetTaskResultHandler : IRequestHandler<GetTaskResultQuery, Result<GetTaskResultResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly LookUpsService.LookUpsServiceClient _lookUpClient;
        private ResponsePagination _ResponsePagination;

        // اضافة باجينيشن
        public GetTaskResultHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor _httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserProtoService.UserProtoServiceClient userProto,
            LookUpsService.LookUpsServiceClient lookUpClient

        )
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor); ;
            _sharedLocalizer = sharedLocalizer;
            _userProto = userProto;
            _lookUpClient = lookUpClient;
            _ResponsePagination = new ResponsePagination();

        }

        /// <summary>
        /// Handles retrieving task execution results and attachments for a task.
        /// Filters visible results based on whether the user is the creator or an assigned user,
        /// applies pagination, and enriches assignee and creator details via gRPC user services.
        /// </summary>
        public async Task<Result<GetTaskResultResponse>> Handle(GetTaskResultQuery request, CancellationToken cancellationToken)
        {
            var validation = new GetTaskResultDTOValidator(_sharedLocalizer);
            var validationResult = validation.Validate(request.DTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            // task it selfe
            var task = await _unitOfWork.Repository<Task>()
                .GetAllAsNoTracking(a => a.Id == request.DTO.TaskId)
                .FirstOrDefaultAsync(cancellationToken) ?? new Task();


            // current user is creator of the task or not
            bool isCreator = task.CreatedBy == _loggedInUser;
            bool isOwner = task.OwnerId == _loggedInUser;

            // get all task results and its attachments and task assignment
            var AllTaskResult = _unitOfWork.Repository<TaskResult>()
                                           .GetAllAsTracking(a => a.TaskId == request.DTO.TaskId).ToList();

            if (AllTaskResult.Count() <= 0)
                return Result<GetTaskResultResponse>.NotFound(_sharedLocalizer["NotFound"]);


            // intial value for visible results
            List<TaskResult> visibleResults;

            // 2 results cases based on user login if he is creator or not
            if (isCreator || isOwner)
            {
                // if he is creator he will see all results
                visibleResults = AllTaskResult.ToList();
            }
            else
            {
                // if no he will see his results and his creator by him results and so on
                var allAssignments = await _unitOfWork.Repository<TaskAssignment>()
                                                      .GetAllAsNoTracking(a => a.TaskId == task.Id)
                                                      .ToListAsync(cancellationToken);

                var allowedUserIds = BuildAllowedUserIds(allAssignments, _loggedInUser);

                visibleResults = AllTaskResult
                    .Where(r => allowedUserIds.Contains(r.CreatedBy))
                    .ToList();
            }

            // pagination 
            int totalItems = visibleResults.Count;
            int pageSize = request.DTO.PageSize;
            int pageIndex = request.DTO.PageIndex;

            var paginatedResults = visibleResults.OrderByDescending(x => x.CreatedOn)
                                                 .Skip((pageIndex - 1) * pageSize)
                                                 .Take(pageSize)
                                                 .ToList();

            // Buld Dto
            var resultDtos = new List<TaskResultDto>();

            foreach (var result in paginatedResults)
            {
                var userResponse = await _userProto.GetUserByIdAsync(new RequestGetUserById { UserId = result.CreatedBy.ToString() });

                string? createdByName = string.Join(" ", new[] { userResponse.FirstName, userResponse.SecondName, userResponse.ThirdName, userResponse.FourthName }
                                              .Where(x => !string.IsNullOrEmpty(x)));

                var dto = new TaskResultDto
                {
                    Id = result.Id,
                    Description = result.Description,
                    createdByid = result.CreatedBy,
                    createdAt = result.CreatedOn,
                    createdByName = createdByName,
                    Attachments = result.Attachments.Select(att => new TaskResultAttachmentDto
                    {
                        Id = att.Id,
                        FileName = att.FileName,
                        Name = att.Name,
                        FileUrl = att.FileUrl,
                        Description = att.Description,
                        Note = att.Note,
                        LkSecretLevelId = att.LkSecretLevelId
                    }).ToList()
                };

                resultDtos.Add(dto);
            }

            //add secret level to dtos
            PopulateLookupData(resultDtos);

            _ResponsePagination.PageIndex = pageIndex;
            _ResponsePagination.PageSize = pageSize;
            _ResponsePagination.TotalItems = totalItems;
            _ResponsePagination.TotalPages = (int)Math.Ceiling(totalItems / (double)pageSize);


            // crate response
            var response = new GetTaskResultResponse
            {
                TaskResults = resultDtos,
                Pagination = _ResponsePagination
            };

            return Result<GetTaskResultResponse>.Success(response);
        }

        private static HashSet<Guid> BuildAllowedUserIds(List<TaskAssignment> assignments, Guid rootUserId)
        {
            var allowed = new HashSet<Guid> { rootUserId };
            var queue = new Queue<Guid>();

            queue.Enqueue(rootUserId);

            while (queue.Count > 0)
            {
                var current = queue.Dequeue();

                var children = assignments
                    .Where(a => a.CreatedBy == current && a.UserId.HasValue)
                    .Select(a => a.UserId!.Value);

                foreach (var child in children)
                {
                    if (allowed.Add(child))
                    {
                        queue.Enqueue(child);
                    }
                }
            }

            return allowed;
        }


        private void PopulateLookupData(List<TaskResultDto> entities)
        {
            var lookupIds = new RequestedLookUpList();

            var secretLevelIds = entities
                .SelectMany(e => e.Attachments)
                .Where(a => a.LkSecretLevelId.HasValue)
                .Select(a => a.LkSecretLevelId!.Value.ToString())
                .Distinct()
                .ToList();

            if (!secretLevelIds.Any())
                return;

            lookupIds.LookUpId.AddRange(secretLevelIds);

            var lookups = GetLookupSafe(lookupIds);

            foreach (var attachment in entities.SelectMany(e => e.Attachments))
            {
                if (!attachment.LkSecretLevelId.HasValue)
                    continue;

                var lookup = lookups.LookUpData
                    .FirstOrDefault(us =>
                        us.Id.Equals(
                            attachment.LkSecretLevelId.Value.ToString(),
                            StringComparison.OrdinalIgnoreCase));

                attachment.LkSecretLevelNameAr = lookup?.NameAr ?? "";
                attachment.LkSecretLevelNameEn = lookup?.NameEn ?? "";
            }
        }

        public ResponseLookUpSecertLevelList GetLookupSafe(RequestedLookUpList ids)
        {
            try
            {
                var response = _lookUpClient.GetListOfSecretLevel(ids);

                if (response == null || response.LookUpData == null)
                    return new ResponseLookUpSecertLevelList();

                return response;
            }
            catch
            {
                return new ResponseLookUpSecertLevelList();
            }
        }
    }
}