using _4EPlatform.Application.Protos.TransactionTaskProto;
namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInArchive
{
    public class GetAllInArchiveTasksHandler : IRequestHandler<GetAllInArchiveTasksQuery, Result<GetAllInArchiveTasksResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoService.UserProtoServiceClient _userProto;
        private readonly UserProtoHelper _userHelper;
        private readonly TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient _casesClient;
        public GetAllInArchiveTasksHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, UserProtoService.UserProtoServiceClient userProto, UserProtoHelper userHelper, TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient casesClient)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userProto = userProto;
            _userHelper = userHelper;
            _casesClient = casesClient;
        }
        /// <summary>
        /// Handles retrieving archived tasks related to the logged-in user.
        /// Returns tasks with status Archived that were either created by the user
        /// or assigned to the user with a Completed assignment.
        /// Applies filtering based on search text, task status, task types,
        /// due dates, received dates, and assignment id.
        /// Returns paginated tasks with their assignments and enriches assignment
        /// data with user full name and image retrieved from the user service.
        /// </summary>

        public async Task<Result<GetAllInArchiveTasksResponse>> Handle(GetAllInArchiveTasksQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Domain.Models.Task>().GetAllAsNoTrackingDescending(x =>
            x.Status == taskStatus.Archived && x.Status != taskStatus.Draft
            && (x.OwnerId == _loggedInUser || x.Assignments.Select(x => x.UserId).Contains(_loggedInUser))
            && (string.IsNullOrEmpty(request.Request.search) || x.NameAr.Contains(request.Request.search))
            && (request.Request.DueDateFrom == null || (x.DueDate == null || x.DueDate.Value.Date >= request.Request.DueDateFrom.Value.Date))
            && (request.Request.DueDateTo == null || (x.DueDate == null || x.DueDate.Value.Date <= request.Request.DueDateTo.Value.Date))
            && (request.Request.ReceivedDateFrom == null || x.CreatedOn.Date >= request.Request.ReceivedDateFrom.Value.Date)
            && (request.Request.ReceivedDateTo == null || x.CreatedOn.Date <= request.Request.ReceivedDateTo.Value.Date)
            && (request.Request.Status == null || x.Status == request.Request.Status)
            && (request.Request.TaskTypes == null || request.Request.TaskTypes.Contains(x.TaskTypeId ?? Guid.Empty))
            && (request.Request.TaskAssignmentId == null || x.Assignments.Where(ass => x.CreatedBy == _loggedInUser || ass.CreatedBy == _loggedInUser && ass.Status == AssignmentStatus.Completed).Select(ass => ass.Id).ToList().Contains(request.Request.TaskAssignmentId ?? Guid.Empty))
            && (request.Request.CaseIds == null || !request.Request.CaseIds.Any() || x.TaskCases.Any(tc => request.Request.CaseIds.Contains(tc.CaseId)))
            , orderByDescending: q => q.CreatedOn, request.Request.PageIndex, request.Request.PageSize, ref _ResponsePagination)
               .Select(x => new GetAllTasksDto()
               {
                   Id = x.Id,
                   TaskNumber = x.TaskNumber,
                   NameAr = x.NameAr,
                   Description = x.Description,
                   DueDate = x.DueDate,
                   CreatedBy = x.CreatedBy,
                   Time = x.Time,
                   ReceivedDate = x.CreatedOn,
                   Status = x.Status,
                   Weight = x.Weight,
                   TaskTypeId = x.TaskTypeId,
                   TaskTypeNameAr = x.TaskType.NameAr,
                   TaskTypeNameEn = x.TaskType.NameEn,
                   IsInvocation = x.IsInvocation,
                   CreatedOn = x.CreatedOn,
                   IsOwner = (x.OwnerId ?? x.CreatedBy) == _loggedInUser,
                   TaskCaseIds = x.TaskCases.Select(tc => tc.CaseId).ToList(),
                   AssignmentDtos = x.Assignments.Where(ass => x.CreatedBy == _loggedInUser || ass.CreatedBy == _loggedInUser && ass.Status == AssignmentStatus.Completed).Select(ass => new TaskAssignmentDto()
                   {
                       Id = ass.Id,
                       UserId = ass.UserId,
                       Status = ass.Status,

                   }).ToList() ?? new List<TaskAssignmentDto>(),
               })
           .ToListAsync(cancellationToken);

            #region casesProto
            var allCaseIds = list
                .SelectMany(x => x.TaskCaseIds)
                .Distinct()
                .ToList();

            if (allCaseIds.Any())
            {
                try
                {
                    var casesGrpcRequest = new GetCasesByIdsRequest();
                    casesGrpcRequest.CaseIds.AddRange(
                        allCaseIds.Select(id => id.ToString()));

                    var casesResponse = _casesClient.GetCasesByIds(casesGrpcRequest);

                    var caseLookup = casesResponse.CaseProtoModel
                        .Select((c, i) => new { Index = i, Dto = new TaskCaseDto { CaseName = c.CaseName, Code = c.Code } })
                        .ToDictionary(x => allCaseIds[x.Index], x => x.Dto);

                    foreach (var task in list.Where(t => t.TaskCaseIds.Any()))
                    {
                        task.RelatedCases = task.TaskCaseIds
                            .Where(id => caseLookup.ContainsKey(id))
                            .Select(id => caseLookup[id])
                            .ToList();
                    }
                }
                catch
                {
                    // Cases service unavailable – resilient, returns empty lists
                }
            }
            #endregion

            #region usersProto
            var userIds = new RequestedUserList();
            userIds.UserId.AddRange(
                list.SelectMany(x => x.AssignmentDtos)
                    .Select(x => x.UserId.ToString())
                    .ToList()
            );

            // هنا بنستخدم الفانكشن الآمنة
            var allUserData = _userHelper.GetUsersSafe(userIds);
            #endregion
            foreach (var user in list.SelectMany(x => x.AssignmentDtos).Select(x => x))
            {
                user.UserIamge = allUserData.UserData.Where(us => us.UserId.ToLower() == user?.UserId?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
                user.FullName = allUserData.UserData.Where(us => us.UserId.ToLower() == user?.UserId?.ToString().ToLower())
                   .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
                user.UserName = allUserData.UserData.Where(us => us.UserId.ToLower() == user?.UserId?.ToString().ToLower()).Select(x => x.UserName).FirstOrDefault();
            }
            var response = new GetAllInArchiveTasksResponse()
            {
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Tasks = list

            };

            return Result<GetAllInArchiveTasksResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);

        }

    }
}
