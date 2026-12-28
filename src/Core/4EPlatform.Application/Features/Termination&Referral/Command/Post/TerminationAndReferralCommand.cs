namespace _4EPlatform.Application.Features.Termination_Referral
{
    public class TerminationAndReferralCommand : IRequest<Result<TerminationAndReferralResponse>>
    {
        public TerminationAndReferralDTO TerminationReferralDto { get; set; }

        public TerminationAndReferralCommand(TerminationAndReferralDTO terminationReferralDTO)
        {
            TerminationReferralDto = terminationReferralDTO;
        }
    }
}
