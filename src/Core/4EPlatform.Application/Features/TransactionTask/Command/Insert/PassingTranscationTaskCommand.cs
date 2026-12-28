

using _4EPlatform.Application.Features.Tasks.Command.Insert;

namespace _4EPlatform.Application.Features.TransactionTask.Command.Insert
{
    public class PassingTranscationTaskCommand : IRequest<Result<PassingTranscationTaskResponse>>
    {
      
        public PassingTranscationTaskRequest Request { get; set; }

        public PassingTranscationTaskCommand(PassingTranscationTaskRequest request)
        {
            Request = request;
        }
    }
}
