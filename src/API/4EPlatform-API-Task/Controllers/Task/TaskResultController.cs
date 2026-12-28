
namespace _4EPlatform_API_Task.Controllers.Task
{
    public class TaskResultController : BaseController
    {
        private readonly IMediator _mediator;

        public TaskResultController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves task execution results and attached documents for a given task.
        /// </summary>
        /// <param name="dto">The request containing the task ID and pagination parameters.</param>
        [HttpGet]
        public async Task<Result<GetTaskResultResponse>> Get([FromQuery] GetTaskResultDTO dto)
        {
            return await _mediator.Send(new GetTaskResultQuery(dto));
        }

        /// <summary>
        /// Submits an execution result and attachments for an assigned task.
        /// </summary>
        /// <param name="Dto">The task result details and uploaded files.</param>
        [HttpPost]
        public async Task<Result<AddTaskResultResponse>> Post([FromForm] AddTaskResultDTO Dto)
        {
            return await _mediator.Send(new AddTaskResultCommand(Dto));
        }

        /// <summary>
        /// Updates an existing task execution result and manages its attachments.
        /// </summary>
        /// <param name="dto">The updated task result data and attachment modifications.</param>
        [HttpPut]
        public async Task<Result<PutTaskResultResponse>> Put([FromForm] PutTaskResultDto dto)
        {
            return await _mediator.Send(new PutTaskResultCommand(dto));
        }

        /// <summary>
        /// Soft-deletes a task execution result and its attachments.
        /// </summary>
        /// <param name="taskResultId">The identifier of the task result to delete.</param>
        [HttpDelete("id")]
        public async Task<Result<DeleteTaskResultResponse>> Delete(DeleteTaskResultDto taskResultId)

        {
            return await _mediator.Send(new DeleteTaskResultCommand(taskResultId));
        }

    }
}
