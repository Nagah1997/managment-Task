
namespace _4EPlatform.Application.Features.TaskType.Commands.CreateTaskType
{
    public class CreateTaskTypeHandler(IUnitOfWork _unitOfWork, IStringLocalizer<SharedResource> _sharedLocalizer)
        : IRequestHandler<CreateTaskTypesCommand, Result<GetAllTaskTypesDto>>
    {
        /// <summary>
        /// Handles creating a new task type entity.
        /// Validates unique Arabic and English names and saves the new task type definition to the database.
        /// </summary>
        public async Task<Result<GetAllTaskTypesDto>> Handle(CreateTaskTypesCommand request, CancellationToken cancellationToken)
        {
            #region validation
            // استدعاء الـ Validator الخاص بالـ Create
            var validator = new CreateTaskTypesCommandValidator(_sharedLocalizer, _unitOfWork);
            var validation = validator.Validate(request);

            if (!validation.IsValid)
                return Result.Error(new ErrorList(validation.Errors.Select(e => e.ErrorMessage).ToList()));
            #endregion

            // إنشاء الكيان الجديد (Entity) باستخدام البيانات من داخل الـ Request
            var entity = new Domain.Models.TaskType
            {
                NameAr = request.Request.NameAr ?? "",
                NameEn = request.Request.NameEn ?? "",
            };

            // إضافة وحفظ في قاعدة البيانات عبر الـ Unit of Work
            await _unitOfWork.Repository<Domain.Models.TaskType>().AddAsync(entity);
            await _unitOfWork.SaveChangesAsync();
            await _unitOfWork.CommitAsync();

            // تحضير الـ DTO للإرجاع
            var dto = new GetAllTaskTypesDto
            {
                Id = entity.Id,
                NameAr = entity.NameAr ?? "",
                NameEn = entity.NameEn ?? ""
            };

            return Result<GetAllTaskTypesDto>.Success(dto, _sharedLocalizer["CreatedSuccessfully"]);
        }
    }
}