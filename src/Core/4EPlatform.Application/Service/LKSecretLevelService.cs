using _4EPlatform.Application.Features.GetAllRelatedLKSecretLevelForTask;
using _4EPlatform.Application.Proto.RelatedLKSecretLevelForTasksProto;

namespace _4EPlatform.Application.Service.LKSecretLevelServices
{
    public class LKSecretLevelService : RelatedLKSecretLevelForTasksProtoService.RelatedLKSecretLevelForTasksProtoServiceBase
    {
        private readonly IMediator _mediator;

        public LKSecretLevelService(IMediator mediator)
        {
            _mediator = mediator;
        }

        public override async Task<ResponseGetAllRelatedLKSecretLevelForTasks> GetAllRelatedLKSecretLevelForTasks(
            RequestGetAllRelatedLKSecretLevelForTasks request,
            ServerCallContext context)
        {
            if (request.LKSecretLevelRequest is null || request.LKSecretLevelRequest.Count == 0)
            {
                return new ResponseGetAllRelatedLKSecretLevelForTasks
                {
                    IsSuccess = false,
                    Message = "No secret level IDs provided"
                };
            }

            var requestDtos = request.LKSecretLevelRequest
                .Select(x => new GetAllRelatedLKSecretLevelForTaskRequest
                {
                    LKSecretLevelId = Guid.TryParse(x.LKSecretLevelId, out var parsedId)
                        ? parsedId
                        : Guid.Empty
                })
                .ToList();

            var query = new GetAllRelatedLKSecretLevelForTaskQuery(requestDtos);
            var result = await _mediator.Send(query, context.CancellationToken);

            if (!result.IsSuccess)
            {
                return new ResponseGetAllRelatedLKSecretLevelForTasks
                {
                    IsSuccess = false,
                    Message = result.Value?.Message ?? "An error occurred"
                };
            }

            var response = new ResponseGetAllRelatedLKSecretLevelForTasks
            {
                IsSuccess = true,
                Message = "Retrieved Successfully"
            };

            response.LKSecretLevelsData.AddRange(result.Value.Dtos.Select(x => new ResponseGetAllRelatedLKSecretLevelForTasksProto
            {
                LKSecretLevelId = x.LKSecretLevelId.ToString(),
                RelatedCount = x.RelatedCount
            }));

            return response;
        }
    }
}
