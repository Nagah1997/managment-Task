using _4EPlatform.Application.Protos.TransactionTaskProto;

namespace _4EPlatform.Application.Features.Tasks.Query.GetAllInComing
{
    public class GetAllInComingTasksHandler : IRequestHandler<GetAllInComingTasksQuery, Result<GetAllInComingTasksResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoHelper _userHelper;
        private readonly TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient _casesClient;

        /// <summary>
        /// Handles the retrieval of incoming tasks assigned to the logged-in user.
        /// Applies filtering based on search text, task status, task types, due dates,
        /// received dates, and assignment id. 
        /// Returns paginated tasks excluding Draft and Archived statuses,
        /// and includes assignment information (InProgress or Completed) created by the user.
        /// Additionally enriches assignment data with user full name and image
        /// retrieved from the user service.
        /// </summary>
        public GetAllInComingTasksHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer, UserProtoHelper userHelper, TaskRealtedCasesrotoService.TaskRealtedCasesrotoServiceClient casesClient)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userHelper = userHelper;
            _casesClient = casesClient;
        }

        public async Task<Result<GetAllInComingTasksResponse>> Handle(GetAllInComingTasksQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Domain.Models.Task>().GetAllAsNoTrackingDescending(x =>
            
            (x.Status != taskStatus.Archived && x.Status != taskStatus.Draft)
            && x.Assignments.Any(ass =>
                ass.UserId == _loggedInUser &&
                ass.Status != AssignmentStatus.Cancelled && ass.Status != AssignmentStatus.Replace&&
                ass.Status != AssignmentStatus.Completed
            )

            // Search
            &&
            (
                string.IsNullOrEmpty(request.Request.search) ||
                x.NameAr.Contains(request.Request.search)
            )

            // Due Date From
            &&
            (
                request.Request.DueDateFrom == null ||
                x.DueDate == null ||
                x.DueDate.Value.Date >= request.Request.DueDateFrom.Value.Date
            )

            // Due Date To
            &&
            (
                request.Request.DueDateTo == null ||
                x.DueDate == null ||
                x.DueDate.Value.Date <= request.Request.DueDateTo.Value.Date
            )

            // Received Date From
            &&
            (
                request.Request.ReceivedDateFrom == null ||
                x.CreatedOn.Date >= request.Request.ReceivedDateFrom.Value.Date
            )

            // Received Date To
            &&
            (
                request.Request.ReceivedDateTo == null ||
                x.CreatedOn.Date <= request.Request.ReceivedDateTo.Value.Date
            )

            // Status
            &&
            (
                request.Request.Status == null ||
                x.Status == request.Request.Status
            )

            // Task Types
            &&
            (
                request.Request.TaskTypes == null ||
                request.Request.TaskTypes.Contains(x.TaskTypeId ?? Guid.Empty)
            )

            // Cases
            &&
            (
                request.Request.CaseIds == null ||
                !request.Request.CaseIds.Any() ||
                x.TaskCases.Any(tc => request.Request.CaseIds.Contains(tc.CaseId))
            )

            // Assignment
            &&
            (
                request.Request.TaskAssignmentId == null ||
                x.Assignments.Any(ass =>
                    ass.CreatedBy == _loggedInUser &&
                    ass.Status != AssignmentStatus.Completed &&
                    ass.Id == request.Request.TaskAssignmentId.Value
                )
            ),

        orderByDescending: q => q.CreatedOn,
        request.Request.PageIndex,
        request.Request.PageSize,
        ref _ResponsePagination
    )
                 .Select(x => new GetAllTasksDto()
                 {

                     Id = x.Id,
                     TaskNumber = x.TaskNumber,
                     NameAr = x.NameAr,
                     CreatedBy = x.CreatedBy,
                     Description = x.Description,
                     DueDate = x.DueDate,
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
                     AssignmentDtos = x.Assignments.Where(ass => ass.UserId == _loggedInUser && ass.Status != AssignmentStatus.Completed).Select(ass => new TaskAssignmentDto()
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

                    // بنبني dictionary CaseId → CaseDto عشان الـ mapping يكون سريع O(1)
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
                    // Cases service unavailable – return empty lists (resilient, same pattern as UserProtoHelper)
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

            var response = new GetAllInComingTasksResponse()
            {
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Tasks = list
            };

            return Result<GetAllInComingTasksResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
