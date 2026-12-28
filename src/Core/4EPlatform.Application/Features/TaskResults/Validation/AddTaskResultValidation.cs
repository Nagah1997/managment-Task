namespace _4EPlatform.Application.Features.TaskResults.NewFolder
{
    public class AddTaskResultValidation : AbstractValidator<AddTaskResultDTO>
    {
        private readonly IStringLocalizer<SharedResource> _stringLocalizer;
        private readonly IUnitOfWork _unitOfWork;


        public AddTaskResultValidation(IUnitOfWork unitOfWork, IStringLocalizer<SharedResource> stringLocalizer)
        {
            _stringLocalizer = stringLocalizer;
            _unitOfWork = unitOfWork;



            RuleFor(x => x.TaskId)
           .NotEmpty()
           .WithMessage(_stringLocalizer["TaskIdRequired"] ?? "TaskId is required");

        
            RuleFor(x => x)
     .Must(TaskNotFound)
     .WithMessage(_stringLocalizer["TaskNotFound"] ?? "Error Localizer");
        }

        private bool TaskNotFound(AddTaskResultDTO command)
        {

            if (_unitOfWork == null)
            {
                throw new InvalidOperationException("UnitOfWork is not initialized.");
            }

            var repository = _unitOfWork.Repository<Task>();
            if (repository == null)
            {
                throw new InvalidOperationException("Repository is not initialized.");
            }
            var existingLKStudyDirection = repository.GetAllAsTracking(x => x.Id == command.TaskId).FirstOrDefault();

            return existingLKStudyDirection != null;
        }


    }


}

