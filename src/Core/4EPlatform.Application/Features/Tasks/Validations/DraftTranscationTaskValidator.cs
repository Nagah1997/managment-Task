

using _4EPlatform.Application.Features.Tasks.Command.Insert;
using _4EPlatform.Application.Features.TransactionTask.Command.Draft;

namespace _4EPlatform.Application.Features.Tasks.Validations
{
    public class DraftTranscationTaskValidator : AbstractValidator<DraftTranscationTaskRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        public DraftTranscationTaskValidator(IStringLocalizer<SharedResource> stringLocalizer)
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
