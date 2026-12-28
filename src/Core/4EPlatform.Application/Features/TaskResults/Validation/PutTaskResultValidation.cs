namespace _4EPlatform.Application.Features.TaskResults.Validation
{
    public class PutTaskResultValidation : AbstractValidator<PutTaskResultDto>
    {

        private readonly IStringLocalizer<SharedResource> _stringLocalizer;


        public PutTaskResultValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;


            RuleFor(x => x.TaskAssignmentId).NotEmpty()
                                            .WithMessage(_stringLocalizer["TaskAssignmentIDRequired"] ?? "TaskAssignmentId is required");


            RuleFor(x => x.TaskId).NotEmpty()
                                  .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required");

            RuleFor(x => x.TaskAssignmentId).NotEmpty()
                                            .WithMessage(_stringLocalizer["DescriptionRequired"] ?? "Description is required");

        }
    }
}
