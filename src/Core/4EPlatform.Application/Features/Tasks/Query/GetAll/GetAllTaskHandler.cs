namespace _4EPlatform.Application.Features.Tasks.Query.GetAll
{
    public class GetAllTaskHandler : IRequestHandler<GetAllTasksQuery, Result<GetAllTasksResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly Guid _loggedInUser;
        public ResponsePagination _ResponsePagination;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        /// <summary>
        /// Handles retrieving archived tasks created by the logged-in user.
        /// Applies an optional search filter on the Arabic or English task name
        /// and returns the result as a paginated list containing basic task information.
        /// </summary>
        public GetAllTaskHandler(IUnitOfWork unitOfWork, IHttpContextAccessor _httpContextAccessor, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _loggedInUser = LoggedInUserProvider.GetLoggedInUserId(_httpContextAccessor);
            _ResponsePagination = new ResponsePagination();
            _sharedLocalizer = sharedLocalizer;

        }

        public async Task<Result<GetAllTasksResponse>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            var list = await _unitOfWork.Repository<Task>().GetAllAsTracking(x =>
             x.Status == taskStatus.Archived
            //&&/* x.CreatedBy == _loggedInUser*/
            && (string.IsNullOrEmpty(request.Request.search) || x.NameAr.Contains(request.Request.search) || (x.NameEn ?? "").Contains(request.Request.search))

            , request.Request.PageIndex, request.Request.PageSize, ref _ResponsePagination)

                 .Select(x => new GetAllTaskDto()
                 {
                     Id = x.Id,
                     NameAr = x.NameAr,


                 })
                 .ToListAsync(cancellationToken);


            var response = new GetAllTasksResponse()
            {
                PageIndex = _ResponsePagination.PageIndex,
                PageSize = _ResponsePagination.PageSize,
                TotalPages = _ResponsePagination.TotalPages,
                TotalItems = _ResponsePagination.TotalItems,
                Tasks = list
            };

            return Result<GetAllTasksResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }

}

