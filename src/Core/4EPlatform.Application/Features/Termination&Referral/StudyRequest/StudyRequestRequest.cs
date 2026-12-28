
namespace _4EPlatform.Application.Features.Termination_Referral.StudyRequest
{
    public class StudyRequestRequest
    {
        public Guid TaskId { get; init; }
        [PreventInjection]
        public string? ReferralNote { get; init; }
    }
}
