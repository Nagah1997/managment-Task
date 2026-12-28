
namespace _4EPlatform_API_Task.Controllers.TaskAssignment
{
    public class TaskAssignmentController : BaseController
    {
        private IMediator _mediator;

        public TaskAssignmentController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Assigns one or more users to a task and dispatches assignment notifications.
        /// </summary>
        /// <param name="dto">The task ID and list of user IDs to assign.</param>
        [HttpPost]
        public async Task<Result<InsertTaskAssignmentResponse>> Post([FromBody] InsertTaskAssignmentDTO dto)

            => await _mediator.Send(new InsertTaskAssignmentCommand(new InsertTaskAssignmentRequest() { DTO = dto }));


        /// <summary>
        /// Cancels an active or pending task assignment for a specified user and logs the cancellation note.
        /// </summary>
        /// <param name="dto">The task ID, user ID, and cancellation reason note.</param>
        [HttpPut("CancelTaskAssignment")]
        public async Task<Result<CancelTaskAssignmentResponse>> CancelTaskAssignment([FromBody] CancelTaskAssignmentDTO dto)

            => await _mediator.Send(new CancelTaskAssignmentCommand(new CancelTaskAssignmentRequest() { DTO = dto }));



        /// <summary>
        /// Replaces an assigned user on a task with another user.
        /// </summary>
        /// <param name="dto">The request containing task ID, target user to replace, replacement user ID, and replacement notes.</param>
        [HttpPost("ReplaceTaskAssignment")]
        public async Task<Result<ReplaceTaskAssignmentResponse>> ReplaceTaskAssignment([FromBody] ReplaceTaskAssignmentRequest dto)

            => await _mediator.Send(new ReplaceTaskAssignmentCommand(dto));

        /// <summary>
        /// Retrieves all distinct users assigned to tasks created by the logged-in user.
        /// </summary>
        [HttpGet("GetAssignmentsForUserForAllTask")]
        public async Task<Result<GetAssignmentsForUserForAllTaskResponse>> GetAssignmentsForUserForAllTask()

           => await _mediator.Send(new GetAssignmentsForUserForAllTaskQuery());

    }
}
