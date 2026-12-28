
namespace _4EPlatform_API_Task.Controllers.Task
{

    public class TerminationReferralController : BaseController
    {
        private readonly IMediator _mediator;

        public TerminationReferralController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Terminates (archives) or refers a task depending on whether the caller is the owner or an assignee.
        /// </summary>
        /// <param name="dto">The termination or referral details.</param>
        [HttpPost]
        public async Task<Result<TerminationAndReferralResponse>> Post([FromBody] TerminationAndReferralDTO dto)

            => await _mediator.Send(new TerminationAndReferralCommand(dto));


        /// <summary>
        /// Retrieves the users with active in-progress assignments on a specific task.
        /// </summary>
        /// <param name="dto">The request containing the task ID.</param>
        [HttpGet("GetAssignmentsForUser")]
        public async Task<Result<GetAssignmentsForUserResponse>> GetAssignmentsForUser([FromQuery] GetAssignmentsForUserRequest dto)

            => await _mediator.Send(new GetAssignmentsForUserQuery(dto));

        /// <summary>
        /// Inserts referral notes for specified users assigned to a task and sends them notifications.
        /// </summary>
        /// <param name="dto">The request containing task ID, target user IDs, and referral note.</param>
        [HttpPost("InsertReferral")]
        public async Task<Result<InsertReferralResponse>> InsertReferral([FromBody] InsertReferralRequest dto)

            => await _mediator.Send(new InsertReferralCommand(dto));

        /// <summary>
        /// Returns a task to an assigned user with return notes and audit history.
        /// </summary>
        /// <param name="dto">The request containing task ID, user ID, and return notes.</param>
        [HttpPost("ReturnTask")]
        public async Task<Result<ReturnTaskResponse>> ReturnTask([FromBody] ReturnTaskRequest dto)

            => await _mediator.Send(new ReturnTaskCommand(dto));



        /// <summary>
        /// Converts or sets a task as a study request/invocation and processes its status transition.
        /// </summary>
        /// <param name="dto">The request containing task ID and referral notes.</param>
        [HttpPost("StudyRequest")]
        public async Task<Result<StudyRequestResponse>> PostStudyRequest([FromBody] StudyRequestRequest dto)

            => await _mediator.Send(new StudyRequestCommand(dto));


    }
}
