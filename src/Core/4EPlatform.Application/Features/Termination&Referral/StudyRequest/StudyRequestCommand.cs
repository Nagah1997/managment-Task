
namespace _4EPlatform.Application.Features.Termination_Referral.StudyRequest
{
    public class StudyRequestCommand : IRequest<Result<StudyRequestResponse>>
    {
        public StudyRequestRequest Request { get; set; }

        public StudyRequestCommand(StudyRequestRequest request)
        {
            Request = request;
        }
    }
}
