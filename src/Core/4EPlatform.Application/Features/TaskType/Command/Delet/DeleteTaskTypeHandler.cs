

namespace _4EPlatform.Application.Features.TaskType.Commands.DeleteTaskType
{
    public class DeleteTaskTypeHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<DeleteTaskTypeCommand, Result<DeleteTaskTypeResponse>>
    {
        /// <summary>
        /// Handles soft-deleting an existing task type entity by its identifier.
        /// Marks the entity state as deleted and persists the change.
        /// </summary>
        public async Task<Result<DeleteTaskTypeResponse>> Handle(DeleteTaskTypeCommand request, CancellationToken cancellationToken)
        {
            var entity = await _unitOfWork.Repository<Domain.Models.TaskType>()
                .GetByIdAsync(request.Id);

            // 2. لو مش موجود نرجع Error
            if (entity == null)
                return Result<DeleteTaskTypeResponse>.Error(_sharedLocalizer["NotFound"]);
            entity.State = State.Deleted;

            // 3. تنفيذ عملية الحذف (غالباً الـ Repository عندك بيدعم الـ Soft Delete تلقائياً)
            await _unitOfWork.Repository<Domain.Models.TaskType>().UpdateAsync(entity);

            // 4. حفظ التغييرات
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // 5. إرجاع نتيجة نجاح
            return Result<DeleteTaskTypeResponse>.Success(new DeleteTaskTypeResponse(), _sharedLocalizer["DeletedSuccessfully"]);
        }
    }
}