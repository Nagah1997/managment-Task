
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Tasks.Query.Ai
{
    public class SuggestTaskDetailsQueryHandler(_4EPlatForm.Infrastrucure.AI.AiTaskAssistant.ITaskAssistant assistant)
     : IRequestHandler<SuggestTaskDetailsQuery, _4EPlatForm.Infrastrucure.AI.AiTaskAssistant.TaskSuggestion>
    {
        public Task<_4EPlatForm.Infrastrucure.AI.AiTaskAssistant.TaskSuggestion> Handle(SuggestTaskDetailsQuery request, CancellationToken ct)
            => assistant.SuggestAsync(request.RoughIdea, ct);
    }
}
