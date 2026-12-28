namespace _4EPlatform.Application.Features.TaskTypes.Queries.GetAllTaskTypes
{
    public class GetAllTaskTypesHandler
        : IRequestHandler<GetAllTaskTypesQuery, Result<GetAllTaskTypesResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;
        private ResponsePagination _responsePagination;

        public GetAllTaskTypesHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
            _responsePagination = new ResponsePagination();
        }

        /// <summary>
        /// Handles retrieving a paginated list of task types.
        /// Applies optional search filtering on Arabic and English names, as well as invocation filtering.
        /// </summary>
        public async Task<Result<GetAllTaskTypesResponse>> Handle(  GetAllTaskTypesQuery request,CancellationToken cancellationToken)
        {
            var taskTypes = await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.TaskType>()
                .GetAllAsTracking(
                    x =>
                        (
                            request.Request.IsInvocation == null 
                            || x.IsInvocation == request.Request.IsInvocation
                        )
                        &&
                        (
                            string.IsNullOrEmpty(request.Request.Search)
                            || x.NameAr.Contains(request.Request.Search)
                            || x.NameEn.Contains(request.Request.Search)
                        ),
                    request.Request.PageIndex,
                    request.Request.PageSize,
                    ref _responsePagination)
                .Select(x => new GetAllTaskTypesDto
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    IsSeed = x.IsSeed,
                    IsInvocation = x.IsInvocation
                })
                .ToListAsync(cancellationToken);

            var response = new GetAllTaskTypesResponse
            {
                TaskTypes = taskTypes,
                PageIndex = _responsePagination.PageIndex,
                PageSize = _responsePagination.PageSize,
                TotalItems = _responsePagination.TotalItems,
                TotalPages = _responsePagination.TotalPages
            };


            return Result<GetAllTaskTypesResponse>.Success(response, _sharedLocalizer["RetrievedSuccessfully"]);
        }




        }
    }
