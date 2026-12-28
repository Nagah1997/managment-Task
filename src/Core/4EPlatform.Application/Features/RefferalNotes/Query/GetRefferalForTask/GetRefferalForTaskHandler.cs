

namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetRefferalForTask
{
    public class GetRefferalForTaskHandler : IRequestHandler<GetRefferalForTaskQuery, Result<GetRefferalForTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoService.UserProtoServiceClient _userProto;

        public GetRefferalForTaskHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
            UserProtoService.UserProtoServiceClient userProto)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userProto = userProto;
        }

        /// <summary>
        /// Handles retrieving referral notes and assignment chains for a specific task based on user permissions.
        /// Task creators can view all referrals; assignees can view referrals related directly to them or within their referral hierarchy.
        /// </summary>
        public async Task<Result<GetRefferalForTaskResponse>> Handle(GetRefferalForTaskQuery request, CancellationToken cancellationToken)
        {

            var validation = new GetRefferalForTaskRequestValidation(_sharedLocalizer);
            var validationResult = validation.Validate(request.DTO);

            if (!validationResult.IsValid)
                return Result.Error(new ErrorList(validationResult.Errors.Select(e => e.ErrorMessage).ToList()));


            var task = await _unitOfWork.Repository<Task>()
                                        .GetAllAsTracking(t => t.Id == request.DTO.taskId)
                                        .FirstOrDefaultAsync();
            // is user task admin or not
            if (task == null)
                return Result<GetRefferalForTaskResponse>.NotFound(_sharedLocalizer["NotFound"]);

            bool isCreator = task.CreatedBy == _loggedInUser;
            bool isOwner = task.OwnerId == _loggedInUser;

            // all asignments for the task
            var allAssignments = _unitOfWork.Repository<TaskAssignment>()
                                                  .GetAllAsTracking(a => a.TaskId == request.DTO.taskId)
                                                  .Include(a => a.Referrals)
                                                  .ToList();

            var referralChainUsers = GetReferralChainUsers(allAssignments, _loggedInUser);


            // if he is creator seee everything
            var visibleAssignments = (isCreator || isOwner)
                ? allAssignments
                : allAssignments.Where(a =>
                    a.UserId == _loggedInUser ||
                    a.CreatedBy == _loggedInUser ||
                    referralChainUsers.Contains(a.UserId ?? Guid.Empty)
                ).ToList();

            // الفلاتر النهائية: لازم يكون في Notes
            var assignmentsWithNotes = visibleAssignments
                .Where(a => a.Referrals.Any(r => !string.IsNullOrEmpty(r.Note)))
                .ToList();

            if (!assignmentsWithNotes.Any())
            {
                return Result<GetRefferalForTaskResponse>.Success(
                    new GetRefferalForTaskResponse { ReferralsListRes = new List<RefferalForTaskDTO>() }
                );
            }

            // جمع الـUsers اللي لازم نجيب بياناتهم
            var userIds = visibleAssignments.SelectMany(a => a.Referrals.Where(r => !string.IsNullOrEmpty(r.Note))
                    .SelectMany(r => new[] { r.CreatedBy, a.UserId ?? Guid.Empty }))
                .Where(id => id != Guid.Empty)
                .ToHashSet();

            var usersData = await GetUsersData(userIds);

            // Build DTO Response
            var referralsList = new List<RefferalForTaskDTO>();

            foreach (var assignment in visibleAssignments)
            {
                var notes = assignment.Referrals.Where(r => !string.IsNullOrEmpty(r.Note)).ToList();

                referralsList.AddRange(notes.Select(r => new RefferalForTaskDTO
                {
                    ReferralId = r.Id,
                    AssignmentId = assignment.Id,
                    Note = r.Note,
                    CreatedOn = r.CreatedOn,

                    FromUserId = r.CreatedBy,
                    FromUserName = usersData[r.CreatedBy].Name,
                    FromUserJobTitle = usersData[r.CreatedBy].JobTitle,
                    FromUserImage = usersData[r.CreatedBy].Image,

                    ToUserId = assignment.UserId ?? Guid.Empty,
                    ToUserName = assignment.UserId.HasValue ? usersData[assignment.UserId.Value].Name : "",
                    ToUserJobTitle = assignment.UserId.HasValue ? usersData[assignment.UserId.Value].JobTitle : "",
                    ToUserImage = assignment.UserId.HasValue ? usersData[assignment.UserId.Value].Image : ""
                }));
            }

            var response = new GetRefferalForTaskResponse
            {
                ReferralsListRes = referralsList.OrderBy(r => r.CreatedOn).ToList()
            };

            var pageNumber = request.DTO.PageNumber <= 0 ? 1 : request.DTO.PageNumber;
            var pageSize = request.DTO.PageSize <= 0 ? 10 : request.DTO.PageSize;

            var totalCount = referralsList.Count;
            var pagedData = referralsList
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            var pagination = new ResponsePagination
            {
                PageIndex = pageNumber,
                PageSize = pageSize,
                TotalItems = totalCount,
                TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
            };

            var finalResponse = new GetRefferalForTaskResponse
            {
                ReferralsListRes = pagedData,
                PaginationRes = pagination
            };

            return Result<GetRefferalForTaskResponse>.Success(finalResponse);
        }

        private async Task<Dictionary<Guid, UserDetailsDto>> GetUsersData(HashSet<Guid> users)
        {
            var dict = new Dictionary<Guid, UserDetailsDto>();

            foreach (var userId in users)
            {
                var response = await _userProto.GetUserByIdAsync(new RequestGetUserById { UserId = userId.ToString() });

                var fullName = string.Join(" ",
                    new[] { response.FirstName, response.SecondName, response.ThirdName, response.FourthName }
                    .Where(x => !string.IsNullOrEmpty(x)));

                dict[userId] = new UserDetailsDto
                {
                    UserId = userId,
                    Name = fullName,
                    JobTitle = response.JobNameAr,
                    Image = response.ImgUrl
                };
            }

            return dict;
        }

        private HashSet<Guid> GetReferralChainUsers(List<TaskAssignment> allAssignments, Guid rootUser)
        {
            var result = new HashSet<Guid>();
            var queue = new Queue<Guid>();
            queue.Enqueue(rootUser);

            while (queue.Any())
            {
                var current = queue.Dequeue();

                // هات الإحالات اللي current عملها
                var nextUsers = allAssignments
                    .Where(a => a.CreatedBy == current && a.UserId.HasValue)
                    .Select(a => a.UserId.Value)
                    .ToList();

                foreach (var user in nextUsers)
                {
                    if (!result.Contains(user))
                    {
                        result.Add(user);
                        queue.Enqueue(user); // كمل السلسلة
                    }
                }
            }

            return result;
        }
    }
}
