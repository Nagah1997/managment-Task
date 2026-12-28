using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.GetAllRelatedLKSecretLevelForTask
{
    public class GetAllRelatedLKSecretLevelForTaskHandler : IRequestHandler<GetAllRelatedLKSecretLevelForTaskQuery, Result<GetAllRelatedLKSecretLevelForTaskResponse>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IStringLocalizer<SharedResource> _sharedLocalizer;

        public GetAllRelatedLKSecretLevelForTaskHandler(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> sharedLocalizer)
        {
            _unitOfWork = unitOfWork;
            _sharedLocalizer = sharedLocalizer;
        }

        /// <summary>
        /// Handles retrieving counts of related task attachments and task result attachments for specified lookup secret levels.
        /// Aggregates active attachments grouped by secret level ID and returns the combined related counts.
        /// </summary>
        public async Task<Result<GetAllRelatedLKSecretLevelForTaskResponse>> Handle(GetAllRelatedLKSecretLevelForTaskQuery request, CancellationToken cancellationToken)
        {
            var secretLevelIds = request.Dtos
                 .Select(d => d.LKSecretLevelId)
                 .Distinct()
                 .ToList();

            var TaskAttachmentCounts = await _unitOfWork.Repository<TaskAttachment>()
                .GetAllAsNoTracking(x => x.State != State.Deleted
                                      && x.LkSecretLevelId.HasValue
                                      && secretLevelIds.Contains(x.LkSecretLevelId.Value))
                .GroupBy(x => x.LkSecretLevelId!.Value)
                .Select(g => new { LKSecretLevelId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.LKSecretLevelId, x => x.Count, cancellationToken);

            var TaskResultAttachmentCounts = await _unitOfWork.Repository<TaskResultAttachment>()
                .GetAllAsNoTracking(x => x.State != State.Deleted
                                      && x.LkSecretLevelId.HasValue
                                      && secretLevelIds.Contains(x.LkSecretLevelId.Value))
                .GroupBy(x => x.LkSecretLevelId!.Value)
                .Select(g => new { LKSecretLevelId = g.Key, Count = g.Count() })
                .ToDictionaryAsync(x => x.LKSecretLevelId, x => x.Count, cancellationToken);

            var responseDtos = request.Dtos.Select(dto =>
            {
                var taskAttachmentCount = TaskAttachmentCounts.GetValueOrDefault(dto.LKSecretLevelId, 0);
                var taskResultAttachmentCount = TaskResultAttachmentCounts.GetValueOrDefault(dto.LKSecretLevelId, 0);

                return new GetAllRelatedLKSecretLevelForTaskDto
                {
                    LKSecretLevelId = dto.LKSecretLevelId,
                    RelatedCount = taskAttachmentCount + taskResultAttachmentCount
                };
            }).ToList();

            var response = new GetAllRelatedLKSecretLevelForTaskResponse
            {
                Dtos = responseDtos
            };

            return Result<GetAllRelatedLKSecretLevelForTaskResponse>.Success(
                response,
                _sharedLocalizer["RetrievedSuccessfully"]);
        }
    }
}
