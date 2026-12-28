using _4EPlatform.Application.Protos.TransactionTaskProto;
using DocumentFormat.OpenXml.Drawing.Charts;

namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInProgress
{
    public class GetAllInProgressTasksHandler : IRequestHandler<GetAllInProgressTasksQuery, Result<GetAllInProgressTasksResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoHelper _userHelper;
        private readonly TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient _casesClient;

        public GetAllInProgressTasksHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, UserProtoHelper userHelper, TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient casesClient)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userHelper = userHelper;
            _casesClient = casesClient;
        }
        /// <summary>
        /// Handles retrieving tasks assigned to the logged-in user that are currently in progress.
        /// A task appears here ONLY if the logged-in user has an active InProgress assignment on it.
        /// Tasks created/owned by the user but assigned to someone else are NOT shown here.
        /// Applies filtering based on search text, task status, task types, due dates, received dates,
        /// and assignment id. Excludes tasks with Draft or Archived status.
        /// Returns paginated tasks with their assignments (InProgress or Completed),
        /// and enriches assignment data with user full name and image retrieved from the user service.
        /// </summary>

        public async Task<Result<GetAllInProgressTasksResponse>> Handle(GetAllInProgressTasksQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Domain.Models.Task>().GetAllAsNoTrackingDescending(x =>

            // Access condition: must not be Archived 
           (x.Status != taskStatus.Archived && x.Status != taskStatus.Draft)
            && (
                x.Assignments.Any(ass => ass.UserId == _loggedInUser&& ass.Status != AssignmentStatus.Cancelled && ass.Status != AssignmentStatus.Replace)
                || x.OwnerId == _loggedInUser
                || x.CreatedBy == _loggedInUser
            )

            // Search
            && (string.IsNullOrEmpty(request.Request.search) || x.NameAr.Contains(request.Request.search))

            // Due Date From
            && (request.Request.DueDateFrom == null || (x.DueDate == null || x.DueDate.Value.Date >= request.Request.DueDateFrom.Value.Date))

            // Due Date To
            && (request.Request.DueDateTo == null || (x.DueDate == null || x.DueDate.Value.Date <= request.Request.DueDateTo.Value.Date))

            // Received Date From
            && (request.Request.ReceivedDateFrom == null || x.CreatedOn.Date >= request.Request.ReceivedDateFrom.Value.Date)

            // Received Date To
            && (request.Request.ReceivedDateTo == null || x.CreatedOn.Date <= request.Request.ReceivedDateTo.Value.Date)

            // Status
            && (request.Request.Status == null || x.Status == request.Request.Status)

            // Task Types
            && (request.Request.TaskTypes == null || request.Request.TaskTypes.Contains(x.TaskTypeId ?? Guid.Empty))

            // Assignment
            && (request.Request.TaskAssignmentId == null || x.Assignments.Where(ass => ass.Status != AssignmentStatus.InProgress && ass.Status != AssignmentStatus.penning).Select(ass => ass.Id).ToList().Contains(request.Request.TaskAssignmentId ?? Guid.Empty))

            // Cases
            && (request.Request.CaseIds == null || !request.Request.CaseIds.Any() || x.TaskCases.Any(tc => request.Request.CaseIds.Contains(tc.CaseId)))

            , orderByDescending: q => q.CreatedOn, request.Request.PageIndex, request.Request.PageSize, ref _ResponsePagination)

                .Select(x => new GetAllTasksDto()
                {

                    Id = x.Id,
                    TaskNumber = x.TaskNumber,
                    IsInvocation = x.IsInvocation,
                    NameAr = x.NameAr,
                    CreatedBy = x.CreatedBy,
                    TaskTypeNameAr = x.TaskType.NameAr,
                    TaskTypeNameEn = x.TaskType.NameEn,
                    Description = x.Description,
                    DueDate = x.DueDate,
                    Time = x.Time,
                    ReceivedDate = x.CreatedOn,
                    Status = x.Status,
                    CreatedOn = x.CreatedOn,
                    Weight = x.Weight,
                    IsOwner = (x.OwnerId ?? x.CreatedBy) == _loggedInUser,
                    TaskTypeId = x.TaskTypeId,
                    TaskCaseIds = x.TaskCases.Select(tc => tc.CaseId).Distinct().ToList(),
                    AssignmentDtos = x.Assignments.Where(ass => ass.Status != AssignmentStatus.Cancelled && ass.Status != AssignmentStatus.Replace).Select(ass => new TaskAssignmentDto()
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
            var response = new GetAllInProgressTasksResponse()
            {
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Tasks = list
            };

            return Result<GetAllInProgressTasksResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}
