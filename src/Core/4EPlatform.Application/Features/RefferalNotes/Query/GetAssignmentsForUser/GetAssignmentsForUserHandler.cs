namespace _4EPlatform.Application.Features.RefferalNotes.Query.GetAssignmentsForUser
{
    public class GetAssignmentsForUserHandler : IRequestHandler<GetAssignmentsForUserQuery, Result<GetAssignmentsForUserResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private readonly UserProtoHelper _userHelper;


        public GetAssignmentsForUserHandler(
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
        /// Handles retrieving in-progress assigned users for a specific task.
        /// Extracts user IDs with in-progress assignments and enriches user information (name, avatar) via the user proto service.
        /// </summary>
        public async Task<Result<GetAssignmentsForUserResponse>> Handle(GetAssignmentsForUserQuery request, CancellationToken cancellationToken)
        {


            var task = await _unitOfWork.Repository<Task>()
                                        .GetAllAsTracking(t => t.Id == request.DTO.taskId)
                                        .FirstOrDefaultAsync();

            if (task == null)
                return Result<GetAssignmentsForUserResponse>.NotFound(_sharedLocalizer["NotFound"]);

            var TaskAssignmentIds = task.Assignments.Where(t => t.Status == AssignmentStatus.InProgress)
                                      .Select(t => t.UserId.ToString())
                                      .ToList();



            #region usersProto
            var userIds = new RequestedUserList();
            userIds.UserId.AddRange(TaskAssignmentIds);

            // هنا بنستخدم الفانكشن الآمنة
            var allUserData = _userHelper.GetUsersSafe(userIds);
            var taskAssignmentData = new List<GetAssignmentsForUserDTO>();


            foreach (var user in allUserData.UserData)
            {

                var taskAssignment = new GetAssignmentsForUserDTO();
                taskAssignment.UserId = Guid.TryParse(user.UserId, out var userId) ? userId : Guid.Empty;
                taskAssignment.UserImage = user.ImgUrl;
                taskAssignment.UserName = $"{user.FirstName} {user.SecondName} {user.ThirdName} {user.FourthName}";
                taskAssignmentData.Add(taskAssignment);
            }


            #endregion
            var response = new GetAssignmentsForUserResponse()
            {
                DTO = taskAssignmentData
            };

            return Result<GetAssignmentsForUserResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);


        }
    }
}