namespace _4EPlatform.Application.Features.TaskHistories
{
    public class GetAllTaskHistoryHandler : IRequestHandler<GetAllTaskHistoryQuery, Result<GetAllTaskHistoryResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoHelper _userHelper;
        public GetAllTaskHistoryHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer, UserProtoHelper userHelper)
        {
            _unitOfWork = unitOfWork;
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userHelper = userHelper;
        }

        /// <summary>
        /// Handles retrieving paginated task history and audit trail logs.
        /// Applies filters for task ID, specific action, and date ranges. Enriches history records with user names and avatar details.
        /// </summary>
        public async Task<Result<GetAllTaskHistoryResponse>> Handle(GetAllTaskHistoryQuery request, CancellationToken cancellationToken)
        {
            bool searchByUserName = !string.IsNullOrWhiteSpace(request.Request.search);

            List<GetAllTaskHistoryDto> list;

            if (searchByUserName)
            {
                list = await _unitOfWork.Repository<TaskHistory>()
                    .GetAllAsNoTracking(
                        x => x.TaskId == request.Request.taskId
                          && (request.Request.Action == null || x.HistoryAction == request.Request.Action)
                          && (request.Request.DateFrom == null || x.CreatedOn.Date >= request.Request.DateFrom.Value.Date)
                          && (request.Request.DateTo == null || x.CreatedOn.Date <= request.Request.DateTo.Value.Date))
                    .OrderByDescending(x => x.CreatedOn)
                    .Select(x => new GetAllTaskHistoryDto()
                    {
                        Id = x.Id,
                        Note = x.Note,
                        TaskId = x.TaskId,
                        TableName = x.TableName,
                        Action = x.HistoryAction,
                        TaskStatus = x.Status,
                        CreateOn = x.CreatedOn,
                        OldValue = x.OldValue,
                        NewValue = x.NewValue,
                        CreatedBy = x.CreatedBy,
                        OwnerId = x.Task != null && x.Task.TaskType.IsInvocation == true ? x.Task.OwnerId : null,
                        TaskMemberId = x.TaskMemberId,
                        AssignmentDtos = x.Task != null
                            ? x.Task.Assignments.Where(s => s.Id == x.RecordId).Select(s => new TaskAssignmentDto()
                            {
                                Id = s.Id,
                                UserId = s.UserId,
                                CreatedBy = s.CreatedBy,
                                Status = s.Status,
                            }).ToList()
                            : new List<TaskAssignmentDto>(),
                    })
                    .ToListAsync(cancellationToken) ?? new List<GetAllTaskHistoryDto>();
            }
            else
            {
                list = await _unitOfWork.Repository<TaskHistory>().GetAllAsNoTrackingDescending(
                    x => x.TaskId == request.Request.taskId
                      && (request.Request.Action == null || x.HistoryAction == request.Request.Action)
                      && (request.Request.DateFrom == null || x.CreatedOn.Date >= request.Request.DateFrom.Value.Date)
                      && (request.Request.DateTo == null || x.CreatedOn.Date <= request.Request.DateTo.Value.Date),
                    x => x.CreatedOn, request.Request.PageIndex, request.Request.PageSize, ref _ResponsePagination)
                    .Select(x => new GetAllTaskHistoryDto()
                    {
                        Id = x.Id,
                        Note = x.Note,
                        TaskId = x.TaskId,
                        TableName = x.TableName,
                        Action = x.HistoryAction,
                        TaskStatus = x.Status,
                        CreateOn = x.CreatedOn,
                        OldValue = x.OldValue,
                        NewValue = x.NewValue,
                        CreatedBy = x.CreatedBy,
                        OwnerId = x.Task != null && x.Task.TaskType.IsInvocation == true ? x.Task.OwnerId : null,
                        TaskMemberId = x.TaskMemberId,
                        AssignmentDtos = x.Task != null
                            ? x.Task.Assignments.Where(s => s.Id == x.RecordId).Select(s => new TaskAssignmentDto()
                            {
                                Id = s.Id,
                                UserId = s.UserId,
                                CreatedBy = s.CreatedBy,
                                Status = s.Status,
                            }).ToList() : new List<TaskAssignmentDto>(),
                    })
                    .ToListAsync(cancellationToken) ?? new List<GetAllTaskHistoryDto>();
            }

            #region usersProto
            var userIds = new RequestedUserList();
            userIds.UserId.AddRange(list.SelectMany(x => x.AssignmentDtos).Select(x => x.UserId.ToString()).ToList());
            userIds.UserId.AddRange(list.SelectMany(x => x.AssignmentDtos).Select(x => x.CreatedBy.ToString()).ToList());
            userIds.UserId.AddRange(list.Select(x => x.OwnerId?.ToString() ?? "").ToList());
            userIds.UserId.AddRange(list.Select(x => x.CreatedBy.ToString()).ToList());
            userIds.UserId.AddRange(list.Select(x => x.TaskMemberId?.ToString() ?? "").ToList());

            var allUserData = _userHelper.GetUsersSafe(userIds);
            #endregion

            foreach (var user in list.SelectMany(x => x.AssignmentDtos).Select(x => x))
            {
                user.AdminImage = allUserData.UserData.Where(us => us.UserId.ToLower() == user.CreatedBy?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
                user.UserIamge = allUserData.UserData.Where(us => us.UserId.ToLower() == user.UserId?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
                user.FullName = allUserData.UserData.Where(us => us.UserId.ToLower() == user.UserId?.ToString().ToLower())
                   .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
                user.FullNameAdmin = allUserData.UserData.Where(us => us.UserId.ToLower() == user.CreatedBy?.ToString().ToLower())
                .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
            }

            foreach (var item in list)
            {
                item.CreatedName = allUserData.UserData.Where(us => us.UserId.ToLower() == item.CreatedBy?.ToString().ToLower())
                   .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
                item.CreatedImage = allUserData.UserData.Where(us => us.UserId.ToLower() == item.CreatedBy?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
                item.OwnerName = allUserData.UserData.Where(us => us.UserId.ToLower() == item.OwnerId?.ToString().ToLower())
                   .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
                item.OwnerImage = allUserData.UserData.Where(us => us.UserId.ToLower() == item.OwnerId?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
                item.TaskMemberName = allUserData.UserData.Where(us => us.UserId.ToLower() == item.TaskMemberId?.ToString().ToLower())
                .Select(x => $"{x.FirstName} {x.SecondName} {x.ThirdName} {x.FourthName}").FirstOrDefault();
                item.TaskMemberImage = allUserData.UserData.Where(us => us.UserId.ToLower() == item.TaskMemberId?.ToString().ToLower()).Select(x => x.ImgUrl).FirstOrDefault();
            }

            if (searchByUserName)
            {
                var searchLower = request.Request.search!.ToLower();

                list = list.Where(item =>
                    (item.TaskMemberName != null && item.TaskMemberName.ToLower().Contains(searchLower)) ||
                    (item.CreatedName    != null && item.CreatedName.ToLower().Contains(searchLower))    ||
                    (item.OwnerName      != null && item.OwnerName.ToLower().Contains(searchLower))      ||
                    item.AssignmentDtos.Any(a =>
                        a.FullName     != null && a.FullName.ToLower().Contains(searchLower))
                ).ToList();

                var totalItems = list.Count;
                var pageSize   = request.Request.PageSize > 0 ? request.Request.PageSize : 10;
                var pageIndex  = request.Request.PageIndex > 0 ? request.Request.PageIndex : 1;
                var totalPages = (int)Math.Ceiling((double)totalItems / pageSize);

                list = list
                    .Skip((pageIndex - 1) * pageSize)
                    .Take(pageSize)
                    .ToList();

                _ResponsePagination.TotalItems = totalItems;
                _ResponsePagination.PageIndex  = pageIndex;
                _ResponsePagination.PageSize   = pageSize;
                _ResponsePagination.TotalPages = totalPages;
            }

            var response = new GetAllTaskHistoryResponse()
            {
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Tasks = list
            };

            return Result<GetAllTaskHistoryResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

