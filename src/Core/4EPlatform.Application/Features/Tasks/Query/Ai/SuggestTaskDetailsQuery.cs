
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Tasks.Query.Ai
{
    public record SuggestTaskDetailsQuery(string RoughIdea) : IRequest<_4EPlatForm.Infrastrucure.AI.AiTaskAssistant.TaskSuggestion>;
}
