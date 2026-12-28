using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.SamartPerf
{
    public record SmartBriefCommand(SmartBriefRequest Request):IRequest<SmartBriefResponse>;
}
