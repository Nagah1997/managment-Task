
using _4EPlatform.Application.Features.Tasks.Query.Ai;
using _4EPlatform.Application.Features.Tasks.Query.CheckTask;
using _4EPlatform.Application.Features.Tasks.Query.Taskstsics;
using _4EPlatform.Application.Helpers;
using Domain.Enums;
using static _4EPlatform.Application.Helpers.NotificationsHelper;

namespace _4EPlatform_API_Task.Controllers.Task
{
    public class TaskController : BaseController
    {
        private IMediator _mediator;
        private readonly NotificationsHelper _notificationsHelper;


        public TaskController(IMediator mediator, NotificationsHelper notificationsHelper)
        {
            _mediator = mediator;
            _notificationsHelper = notificationsHelper;
        }
        /// <summary>
        /// Handles the creation of a new task.
        /// Validates the request, maps the DTO to the task entity, and initializes the task
        /// with status "Incoming". Adds task assignments, uploads and attaches files,
        /// and creates relations with cases, tasks, studies, and transactions if provided.
        /// </summary>
        /// <param name="dto">The data transfer object containing the details of the task to be created, including</param>  
        /// 
        [HttpPost("suggest")]
        public async Task<ActionResult<_4EPlatForm.Infrastrucure.AI.AiTaskAssistant.TaskSuggestion>> Suggest(SuggestTaskDetailsQuery query, CancellationToken ct)
    => Ok(await _mediator.Send(query, ct));
        [HttpPost]

        public async Task<Result<InsertTaskResponse>> Post([FromForm] InsertTaskDTO dto)

            => await _mediator.Send(new InsertTaskCommand(new InsertTaskRequest() { DTO = dto }));

        /// <summary>
        /// Handles retrieving archived tasks created by the logged-in user.
        /// Applies an optional search filter on the Arabic or English task name
        /// and returns the result as a paginated list containing basic task information.
        /// </summary>
        /// <param name="dto">The data transfer object containing the search criteria and pagination parameters for retrieving archived tasks created by the logged-in user.</param>
        [HttpGet]
        public async Task<Result<GetAllTasksResponse>> Get([FromQuery] GetAllTasksRequest dto)

            => await _mediator.Send(new GetAllTasksQuery(dto));

        /// <summary>
        /// Handles the retrieval of incoming tasks assigned to the logged-in user.
        /// Applies filtering based on search text, task status, task types, due dates,
        /// received dates, and assignment id. 
        /// Returns paginated tasks excluding Draft and Archived statuses,
        /// </summary>
        /// 
        ///param name="dto">The filter criteria for retrieving incoming tasks, 
        ///including search text, task status, task types, due dates, 
        ///received dates, and assignment id.
        ///</param>
        ///  
       [HttpGet("statics")]

        public async Task<Result<GetTaskStaticsDto>> statics()

            => await _mediator.Send(new GetTaskStaticsQuery());
      
        [HttpGet("InComing")]

        public async Task<Result<GetAllInComingTasksResponse>> Get([FromQuery] GetAllFilterRequest dto)

            => await _mediator.Send(new GetAllInComingTasksQuery(dto));

        /// <summary>
        /// Handles retrieving tasks created by the logged-in user that are currently in progress.
        /// Applies filtering based on search text, task status, task types, due dates, received dates,
        /// and assignment id. Excludes tasks with Draft or Archived status.
        /// Returns paginated tasks with their assignments (InProgress or Completed),
        /// and enriches assignment data with user full name and image retrieved from the user service.
        ///
        /// </summary>
        /// <param name="dto">The filter criteria for retrieving in-progress tasks,</param>
        [HttpGet("InProgress")]
        public async Task<Result<GetAllInProgressTasksResponse>> GetAllInProgress([FromQuery] GetAllFilterRequest dto)

            => await _mediator.Send(new GetAllInProgressTasksQuery(dto));
        /// <summary>
        /// Handles retrieving archived tasks related to the logged-in user.
        /// Returns tasks with status Archived that were either created by the user
        /// or assigned to the user with a Completed assignment.
        /// Applies filtering based on search text, task status, task types,
        /// due dates, received dates, and assignment id.
        /// </summary>
        /// <param name="dto">The filter criteria for retrieving archived tasks,
        /// including search text, task status,
        /// task types, due dates, received dates, and assignment id.</param>
        [HttpGet("InArchive")]
        public async Task<Result<GetAllInArchiveTasksResponse>> GetAllInArchive([FromQuery] GetAllFilterRequest dto)

            => await _mediator.Send(new GetAllInArchiveTasksQuery(dto));
        /// <summary>
        /// Checks the status and permission level of the logged-in user relative to a specific task.
        /// Returns 2 if the task is archived, 1 if the user is the owner, creator, or has an active assignment, and 0 otherwise.
        /// </summary>
        /// <param name="dto">The request containing the task ID to check.</param>
        [HttpGet("CheckTask")]
        public async Task<Result<CheckTaskResponse>> CheckTask([FromQuery] CheckTaskRequest dto)

          => await _mediator.Send(new CheckTaskQuery(dto));

        [HttpGet("ByDate")]
        public async Task<Result<GetAllTasksResponse>> GetTaskByDate([FromQuery] DateTime date)

            => await _mediator.Send(new GetTaskByDateQuery(date));

        /// <summary>
        /// Handles retrieving a task by its Id if the logged-in user has access to it.
        /// The task is returned if it is not archived, or if it is archived but the user
        /// is either the creator of the task or has a completed assignment on it.
        /// Includes task details such as attachments, organizations, and assignments.
        /// Additionally enriches the result with user information and lookup data.
        /// </summary>
        /// <param name="Id">The unique identifier of the task to retrieve.</param>
        [HttpGet("{Id}")]
        public async Task<Result<GetTaskByIdResponseDto>> Get(Guid Id)

            => await _mediator.Send(new GetTaskByIdQuery(Id));

    

    //[HttpPost("send-static")]
    //    public async Task<IActionResult> SendStatic()
    //    {
    //        var dto = new NotificationsDTO
    //        {
                
    //            ActionType = ActionType.AddNewTask, // عدّل حسب enum بتاعك
    //            SenderId = "3eb17e81-ede8-4b02-90a1-3625e695af03", // من الـ token اللي ظهر قبل كده كمثال
    //            ActionUrl = TaskNotificationType.AddTask,
    //            TaskId = Guid.NewGuid(),
    //            CardType = CardType.Tasks,
    //            Receivers = new List<Receivers>
    //            {
    //                new Receivers
    //                {
    //                    UserId = Guid.NewGuid(),
    //                    Email = "abdllaibrahim22@gmail.com"
    //                }
    //            },
    //            DynamicFields = new List<DynamicFields>
    //            {
    //                new DynamicFields
    //                {
    //                    FieldTitle = "OrderNumber",
    //                    FieldValue = "12345"
    //                },
    //                new DynamicFields
    //                {
    //                    FieldTitle = "OrderDay",
    //                    FieldValue = "Today"
    //                },
    //                new DynamicFields
    //                {
    //                    FieldTitle = "OrderDay",
    //                    FieldValue = "Today"
    //                },
    //                new DynamicFields
    //                {
    //                    FieldTitle = "OrderDay",
    //                    FieldValue = "Today"
    //                }
    //            }
    //        };

    //        var response = await _notificationsHelper.sendNotification(dto);

    //        return Ok(new { response.Message });
    //    }
    }
}
