using _4EPlatform.Application.Features.TransactionTask.Command.Insert;

namespace _4EPlatform.Application.Features.Tasks.Validations
{
    public class PassingTranscationTaskValidator : AbstractValidator<PassingTranscationTaskRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public PassingTranscationTaskValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            RuleFor(m => m.NameAr)
                      .NotEmpty().WithMessage(_stringLocalizer["NameIsRequired"] ?? "Name is required");
            RuleFor(x => x.Time)
                .NotEmpty()
                .WithMessage(_stringLocalizer["TimeIsRequired"] ?? "Time is required");
            RuleFor(x => x.DueDate)
           .NotEmpty().NotNull()
           .WithMessage(_stringLocalizer["DueDateRequired"] ?? "Due date is required");
            RuleFor(x => x.Weight)
               .GreaterThan(0)
               .WithMessage("Weight must be greater than zero.")
               .When(x => x.Weight.HasValue);

        }
    }
}
