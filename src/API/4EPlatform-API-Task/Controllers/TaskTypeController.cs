
using _4EPlatform.Application.Features.TaskType.Queries.GetTaskTypeById;

namespace _4EPlatform_API_Task.Controllers
{
    public class TaskTypeController : BaseController
    {
        private readonly IMediator _mediator;

        public TaskTypeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Retrieves a paginated list of task types with optional filtering by search text or invocation flag.
        /// </summary>
        /// <param name="dto">The pagination and search filter criteria.</param>
        [HttpGet]
        public async Task<Result<GetAllTaskTypesResponse>> Get([FromQuery] GetAllTaskTypesRequest dto)
       => await _mediator.Send(new GetAllTaskTypesQuery(dto));


        /// <summary>
        /// Retrieves the details of a single task type by its unique identifier.
        /// </summary>
        /// <param name="id">The unique identifier of the task type.</param>
        [HttpGet("{id}")]
        public async Task<Result<GetAllTaskTypesDto>> GetById(Guid id)
        {
            return await _mediator.Send(new GetTaskTypeByIdQuery(id));
        }

        /// <summary>
        /// Creates a new task type definition.
        /// </summary>
        /// <param name="request">The data transfer object containing Arabic and English names of the new task type.</param>
        [HttpPost]
        public async Task<GetAllTaskTypesDto> Create([FromBody] UpdateTaskTypeRequest request)

              => await _mediator.Send(new CreateTaskTypesCommand(request));



        /// <summary>
        /// Updates the details of an existing task type.
        /// </summary>
        /// <param name="id">The unique identifier of the task type to update.</param>
        /// <param name="request">The updated task type data.</param>
        [HttpPut("{id}")]
        public async Task<UpdateTaskTypeResponse> Update(Guid id, [FromBody] UpdateTaskTypeRequest request)

            => await _mediator.Send(new UpdateTaskTypeCommand(request, id));


    }
}
