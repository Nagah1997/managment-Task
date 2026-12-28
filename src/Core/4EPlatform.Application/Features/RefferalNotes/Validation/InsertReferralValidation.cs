namespace _4EPlatform.Application.Features.RefferalNotes.Validation
{
    public class InsertReferralValidation : AbstractValidator<InsertReferralDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public InsertReferralValidation(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(x => x.TaskId)
           .NotEmpty()
           .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required");


            RuleFor(x => x.ReferralNote)
        .NotEmpty().NotNull()
            .WithMessage(_stringLocalizer["ReferralNoteRequired"] ?? "ReferralNote is required");
            RuleFor(x => x.UserIds).NotNull()
            .WithMessage(_stringLocalizer["ReferralNoteRequired"] ?? "ReferralNote is required");


        }
    }
}

