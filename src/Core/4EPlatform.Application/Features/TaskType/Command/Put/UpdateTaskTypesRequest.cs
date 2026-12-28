namespace _4EPlatform.Application.Features.TaskType.Commands.UpdateTaskType
{
    public class UpdateTaskTypeRequest
     {
        [PreventInjection]
        public string? NameAr { get; set; }
        [PreventInjection]
        public string? NameEn { get; set; }
    }

}
