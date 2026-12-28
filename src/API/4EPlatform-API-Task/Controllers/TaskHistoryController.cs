
namespace _4EPlatform_API_Task.Controllers
{
    public class TaskHistoryController : BaseController

    {

        private IMediator _mediator;

        public TaskHistoryController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves paginated audit history logs for a specific task.
        /// Supports filtering by action, date range, and user name.
        /// </summary>
        /// <param name="dto">The request parameters containing task ID, filters, and pagination options.</param>
        [HttpGet]
        public async Task<Result<GetAllTaskHistoryResponse>> Get([FromQuery] GetAllTaskHistoryRequest dto) => await _mediator.Send(new GetAllTaskHistoryQuery(dto));


    }
}
