namespace _4EPlatform.Application.Features.Termination_Referral.DTO
{
    public record TerminationAndReferralDTO
    {
        public Guid TaskId { get; init; }
        [PreventInjection]
        public string? ReferralNote { get; init; }
        [PreventInjection]
        public string? actionUrl { get; set; }
        public TaskFinishType? taskFinishType { get; set; }
        public List<Guid>? AssigneeIds { get; init; }
    }
}
