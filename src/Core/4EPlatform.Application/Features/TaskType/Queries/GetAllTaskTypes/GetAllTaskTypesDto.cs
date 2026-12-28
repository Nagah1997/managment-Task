namespace _4EPlatform.Application.Features.TaskTypes.Queries.GetAllTaskTypes
{
    public class GetAllTaskTypesDto
    {
        public Guid Id { get; set; }
        public string NameAr { get; set; }
        public string NameEn { get; set; }
        public bool IsSeed { get; set; }
        public bool IsInvocation { get; set; }
    }
}