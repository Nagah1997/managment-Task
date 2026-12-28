namespace _4EPlatform.Application.Features.RefferalNotes.Command.InsertReferral
{
    public class InsertReferralCommand : IRequest<Result<InsertReferralResponse>>
    {
        public InsertReferralRequest Request { get; set; }

        public InsertReferralCommand(InsertReferralRequest ReferralDTO)
        {
            Request = ReferralDTO;
        }

    }
}
