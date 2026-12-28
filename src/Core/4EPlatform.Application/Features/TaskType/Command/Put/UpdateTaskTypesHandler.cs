namespace _4EPlatform.Application.Features.TaskType.Commands.UpdateTaskType
{
    public class UpdateTaskTypeHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer) :
        IRequestHandler<UpdateTaskTypeCommand, Result<UpdateTaskTypeResponse>>
    {
        /// <summary>
        /// Handles updating the details of an existing task type.
        /// Validates unique name constraints and updates the Arabic and English names of the specified task type.
        /// </summary>
        public async Task<Result<UpdateTaskTypeResponse>> Handle(UpdateTaskTypeCommand request, CancellationToken cancellationToken)
        {
            #region validation
            // إنشاء الـ Validator وتمرير الـ Localizer والـ UnitOfWork عشان الـ Unique Name Check
            var validator = new UpdateTaskTypesValidator(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            #endregion

            // 1. البحث عن الـ Entity في قاعدة البيانات
            // استخدمي GetAllAsTracking (بدون NoTracking) لأننا هنعدل على الـ Entity
            var entity = _unitOfWork.Repository<Domain.Models.TaskType>()
                .GetAllAsTracking(x => x.Id == request.Id)
                .FirstOrDefault();

            if (entity == null)
                return Result<UpdateTaskTypeResponse>.Error(_sharedLocalizer["NotFound"]);

            // 2. تحديث البيانات من الـ Request DTO
            entity.NameAr = request.Request.NameAr ?? "";
            entity.NameEn = request.Request.NameEn ?? "";

            // 3. تنفيذ عملية التعديل والحفظ
            await _unitOfWork.Repository<Domain.Models.TaskType>().UpdateAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // 4. إرجاع النتيجة
            return Result<UpdateTaskTypeResponse>.Success(
                new UpdateTaskTypeResponse() { Id = entity.Id },
                _sharedLocalizer["UpdatedSuccessfully"]
            );
        }
    }
}