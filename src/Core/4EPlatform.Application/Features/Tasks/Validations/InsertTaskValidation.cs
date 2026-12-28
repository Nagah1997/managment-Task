using _4EPlatform.Application.Features.Tasks.Command.Insert;

namespace _4EPlatform.Application.Features.Tasks.Validations
{
    internal class InsertTaskValidation : AbstractValidator<InsertTaskCommand>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertTaskValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;


            RuleFor(m => m.Request.DTO.NameAr).NotEmpty().WithMessage(_stringLocalizer["NameArMustNotEmpty"] ?? "Error Localizer")
                        .NotNull().WithMessage(_stringLocalizer["NameArabicNotNULL"] ?? "Error Localizer");

            RuleFor(m => m.Request.DTO.Weight)
                .GreaterThan(0)
                .WithMessage(_stringLocalizer["WeightMustBeGreaterThanZero"])
                .When(m => m.Request.DTO.Weight != 0);
            RuleFor(x => x.Request.DTO.DueDate)
           .NotEmpty().NotNull()
           .WithMessage(_stringLocalizer["DueDateRequired"] ?? "Due date is required");
            RuleFor(x => x.Request.DTO.TaskTypeId)
    .NotEmpty()
    .WithMessage(_stringLocalizer["OrganizationIsRequired"] ?? "Organization is required.");
            RuleFor(x => x.Request.DTO.Assignments)
.NotEmpty()
.WithMessage(_stringLocalizer["AssignmentsIsRequired"] ?? "Assignments are required.");
            RuleFor(x => x.Request.DTO.Weight)
.NotEmpty()
.WithMessage(_stringLocalizer["WeightIsRequired"] ?? "Weight is required.");
            RuleFor(x => x.Request.DTO.Weight)
   .GreaterThan(0)
   .WithMessage("Weight must be greater than zero.")
   ;



        }

    }
}

