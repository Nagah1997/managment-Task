namespace _4EPlatform.Application.Features.TaskResults.Validation
{
    public class GetTaskResultDTOValidator : AbstractValidator<GetTaskResultDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;

        public GetTaskResultDTOValidator(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;

            RuleFor(x => x.TaskId).NotEqual(Guid.Empty)
                                  .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required.");

            RuleFor(x => x.PageSize).GreaterThan(0).NotNull().NotEmpty()
                                    .WithMessage(_stringLocalizer["PageSizeRequired"] ?? "PageSize must be greater than 0.");

            RuleFor(x => x.PageIndex).GreaterThan(0)
                                    .WithMessage(_stringLocalizer["PageIndexRequired"] ?? "PageIndex must be greater than 0.");

        }
    }
}
