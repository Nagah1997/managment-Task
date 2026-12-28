using _4EPlatform.Application.Features.TransactionTask.Query.GetById;
using _4EPlatform.Application.LookupsProto.Protos;
using _4EPlatform.Application.Protos.TransactionTaskProto;
using AngleSharp.Dom;
using DocumentFormat.OpenXml.Office2021.DocumentTasks;
using DocumentFormat.OpenXml.Vml.Office;

namespace _4EPlatform.Application.Features.Tasks.Query.GetById
{
    public class GetTaskRoleByIdHandler : IRequestHandler<GetTaskRoleByIdQuery, Result<GetTaskRoleByIdResponseDto>>
    {
        private readonly IUnitOfWork _unitOfWork;
 
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

    

        public GetTaskRoleByIdHandler(
            IUnitOfWork unitOfWork,
          
            IStringLocalizer<SharedResource> sharedLocalizer
        )
        {
  
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;

        }

     
        public async Task<Result<GetTaskRoleByIdResponseDto>> Handle(
            GetTaskRoleByIdQuery request,
            CancellationToken cancellationToken)
        {
            var task = await _unitOfWork.Repository<Domain.Models.TaskRole>()
                .GetAllAsTracking(x =>x.Id == request.Id ) .FirstOrDefaultAsync();

            if (task == null)
                return Result<GetTaskRoleByIdResponseDto>.NotFound(
                    _sharedLocalizer["NotFound"]);

            var processedTaskIds = new List<Guid>();
       
         
       
         

            return Result<GetTaskRoleByIdResponseDto>.Success(
                new GetTaskRoleByIdResponseDto
                {
                    RoleName = task.RoleName,
                    MaxTitleLength = task.MaxTitleLength,
                    MaxDescriptionLength = task.MaxDescriptionLength
                },
                _sharedLocalizer["RetrievedSuccessfully"]);
        }

   

    }


}