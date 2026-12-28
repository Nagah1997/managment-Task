namespace _4EPlatform.Application.Features.TaskType.Queries.GetTaskTypeById
{
    public class GetTaskTypeByIdHandler : IRequestHandler<GetTaskTypeByIdQuery, Result<GetAllTaskTypesDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetTaskTypeByIdHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles retrieving details of a task type by its identifier.
        /// Returns task type information including Arabic and English names.
        /// </summary>
        public async Task<Result<GetAllTaskTypesDto>> Handle(GetTaskTypeByIdQuery request, CancellationToken cancellationToken)
        {
            var taskType = await _unitOfWork.Repository<Domain.Models.TaskType>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .Select(x => new GetAllTaskTypesDto
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn
                })
                .FirstOrDefaultAsync() ?? new GetAllTaskTypesDto();


            return Result<GetAllTaskTypesDto>.Success(taskType, _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}