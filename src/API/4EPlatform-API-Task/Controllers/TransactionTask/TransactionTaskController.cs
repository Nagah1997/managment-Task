using _4EPlatform.Application.Features.TransactionTask.Command.Draft;
using _4EPlatform.Application.Features.TransactionTask.Command.Insert;
using _4EPlatform.Application.Features.TransactionTask.Query.GetById;

namespace _4EPlatform_API_Task.Controllers.TransactionTask
{
    public class TransactionTaskController : BaseController
    {
        private IMediator _mediator;

        public TransactionTaskController(IMediator mediator)
        {
            _mediator = mediator;
        }



        /// <summary>
        /// Retrieves transaction task details by task or transaction identifier.
        /// </summary>
        /// <param name="Id">The unique identifier of the task or transaction.</param>
        [HttpGet("{Id}")]
        public async Task<Result<TransactionTaskDto>> Get(Guid Id)

            => await _mediator.Send(new GetTranscationTaskByIdQuery(Id));

        /// <summary>
        /// Saves or updates a draft transaction task with its attachments and organizations.
        /// </summary>
        /// <param name="dto">The draft transaction task data and files.</param>
        [HttpPost("DraftTranscationTask")]
        public async Task<Result<DraftTranscationTaskResponse>> Draft([FromForm] DraftTranscationTaskRequest dto)

          => await _mediator.Send(new DraftTranscationTaskCommand(dto));


        /// <summary>
        /// Passes and activates a transaction task, synchronizing it with external transaction services and notifying assignees.
        /// </summary>
        /// <param name="dto">The transaction task creation and assignment data.</param>
        [HttpPost("PassingTranscationTask")]
        public async Task<Result<PassingTranscationTaskResponse>> Passing([FromForm] PassingTranscationTaskRequest dto)

          => await _mediator.Send(new PassingTranscationTaskCommand(dto));

    }
}
