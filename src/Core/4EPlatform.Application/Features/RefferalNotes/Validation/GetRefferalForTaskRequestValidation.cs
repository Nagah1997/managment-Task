namespace _4EPlatform.Application.Features.RefferalNotes.Validation
{
    public class GetRefferalForTaskRequestValidation : AbstractValidator<GetRefferalForTaskRequest>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;


        public GetRefferalForTaskRequestValidation(IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            ;

            RuleFor(x => x.taskId)
          .NotEmpty()
          .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required");

            RuleFor(x => x.PageNumber)
           .GreaterThan(0)
           .WithMessage(_stringLocalizer["PageIndexRequired"] ?? "PageNumber must be greater than zero");


            RuleFor(x => x.PageSize)
           .GreaterThan(0)
           .WithMessage(_stringLocalizer["PageSizeRequired"] ?? "PageSize must be greater than zero");
        }
    }
}
