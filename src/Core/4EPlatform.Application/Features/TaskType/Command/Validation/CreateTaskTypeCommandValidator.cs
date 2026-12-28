namespace _4EPlatform.Application.Features.TaskType.Command.Validation
{
    public class CreateTaskTypesCommandValidator : AbstractValidator<CreateTaskTypesCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;
        public CreateTaskTypesCommandValidator(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;



            RuleFor(m => m.Request.NameAr)
                 .NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                 .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer")
                 .Matches(@"^[\u0600-\u06FF\s0-9._]+$").WithMessage(_stringLocalizer["NameInArabicMustBeWrittenInArabicAAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(m => m.Request.NameEn)
                .NotEmpty().WithMessage(_stringLocalizer["NameEnglishMustNotEmpty"] ?? "Error Localizer")
                .NotNull().WithMessage(_stringLocalizer["NameEnglishNotNULL"] ?? "Error Localizer")
                .Matches(@"^[A-Za-z\s0-9._]+$").WithMessage(_stringLocalizer["NameInEnglishMustBeWrittenInEnglishAndCanContainNumbers"] ?? "Error Localizer");

            RuleFor(x => x)
               .Must(IsUniqueNameCombination)
               .WithMessage(_stringLocalizer["TheCombinationOfNameArAndNameEnMustBeUnique"] ?? "Error Localizer");
        }
        private bool IsUniqueNameCombination(CreateTaskTypesCommand command)
        {
            if (_unitOfWork == null)
                throw new InvalidOperationException("UnitOfWork is not initialized.");

            var repository = _unitOfWork.Repository<Domain.Models.TaskType>();

            if (repository == null)
                throw new InvalidOperationException("Repository is not initialized.");

            var existingEntity = repository.GetAllAsNoTracking(x =>
                (x.NameAr == command.Request.NameAr || x.NameEn == command.Request.NameEn))
                .FirstOrDefault();

            return existingEntity == null;
        }
    }
}


