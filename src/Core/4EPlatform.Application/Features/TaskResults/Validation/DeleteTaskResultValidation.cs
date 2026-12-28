namespace _4EPlatform.Application.Features.TaskResults.Validation
{
    public class DeleteTaskResultValidation : AbstractValidator<DeleteTaskResultDto>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;

        public DeleteTaskResultValidation(IStringLocalizer<SharedResource> stringLocalizer, IUnitOfWork unitOfWork)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;

            RuleFor(x => x.TaskResultId).NotEmpty()
                                        .WithMessage(_stringLocalizer["TaskResultIdRequired"] ?? "Task REsult Id is required");

        }
    }
}
