namespace _4EPlatform.Application.Features.TaskAssignments.Query.GetAssignmentsForUserForAllTask
{
    public class GetAssignmentsForUserForAllTaskHandler : IRequestHandler<GetAssignmentsForUserForAllTaskQuery, Result<GetAssignmentsForUserForAllTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoHelper _userHelper;
        public GetAssignmentsForUserForAllTaskHandler(
            IUnitOfWork unitOfWork,
            IHttpContextAccessor httpContextAccessor,
            IStringLocalizer<SharedResource> sharedLocalizer,
             UserProtoHelper userHelper
          )
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;
            _userHelper = userHelper;

        }

        /// <summary>
        /// Handles retrieving all distinct assigned users across tasks created by the logged-in user.
        /// Extracts user IDs assigned to tasks created by the user and fetches their detailed profile information from the user proto service.
        /// </summary>
        public async Task<Result<GetAssignmentsForUserForAllTaskResponse>> Handle(GetAssignmentsForUserForAllTaskQuery request, CancellationToken cancellationToken)
        {


            var TaskAssignmentIds = await _unitOfWork.Repository<TaskAssignment>()
                                        .GetAllAsTracking(t => t.CreatedBy == _loggedInUser)
                                      .Select(t => t.UserId.ToString())
                                      .ToListAsync(cancellationToken);



            #region usersProto
            var userIds = new RequestedUserList();
            userIds.UserId.AddRange(TaskAssignmentIds);

            // هنا بنستخدم الفانكشن الآمنة
            var allUserData = _userHelper.GetUsersSafe(userIds);
            var taskAssignmentData = new List<GetAssignmentsForUserForAllTaskDTO>();


            foreach (var user in allUserData.UserData)
            {

                var taskAssignment = new GetAssignmentsForUserForAllTaskDTO()
                {
                    UserId = Guid.TryParse(user.UserId, out var userId) ? userId : Guid.Empty,
                    UserImage = user.ImgUrl,
                    UserName = $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}"
                };

                taskAssignmentData.Add(taskAssignment);
            }


            #endregion
            var response = new GetAssignmentsForUserForAllTaskResponse()
            {
                DTO = taskAssignmentData
            };

            return Result<GetAssignmentsForUserForAllTaskResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);

        }
    }
}