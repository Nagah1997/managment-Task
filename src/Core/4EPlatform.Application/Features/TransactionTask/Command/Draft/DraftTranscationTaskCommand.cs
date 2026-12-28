

namespace _4EPlatform.Application.Features.TransactionTask.Command.Draft
{
    public class DraftTranscationTaskCommand :
    IRequest<Result<DraftTranscationTaskResponse>>
    {
        public DraftTranscationTaskRequest Request { get; set; }

        public DraftTranscationTaskCommand(DraftTranscationTaskRequest request)
        {
            Request = request;
        }
    }
}
