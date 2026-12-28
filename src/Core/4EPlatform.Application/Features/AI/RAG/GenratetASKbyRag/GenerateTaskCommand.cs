using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.RAG.GenratetASKbyRag
{
    public record GenerateTaskCommand(
        string Problem,
        Guid RoleId
    ) : IRequest<GeneratedTaskDto>;
}
