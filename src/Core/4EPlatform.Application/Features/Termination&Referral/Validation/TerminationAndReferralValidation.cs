namespace _4EPlatform.Application.Features.Termination_Referral.Validation
{
    public class TerminationAndReferralValidation : AbstractValidator<TerminationAndReferralDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public TerminationAndReferralValidation(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(x => x.TaskId)
           .NotEmpty()
           .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required");
        }
    }
}
