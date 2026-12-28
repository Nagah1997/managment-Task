namespace _4EPlatform_API_Task.Controllers.Task
{
    public class GetRefferalForTaskController : BaseController
    {
        private readonly IMediator _mediator;

        public GetRefferalForTaskController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves referral notes and assignment chains for a specific task based on user permissions.
        /// </summary>
        /// <param name="dto">The request containing the task ID.</param>
        [HttpGet]
        public async Task<Result<GetRefferalForTaskResponse>> Get([FromQuery] GetRefferalForTaskRequest dto)

            => await _mediator.Send(new GetRefferalForTaskQuery(dto));


    }
}
