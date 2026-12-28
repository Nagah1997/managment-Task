using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.SamartPerf
{
    public class SmartBriefRequest
    {
        public string Text { get; set; } = string.Empty;

        public string? AdditionalComment { get; set; }

        public string? OutputLength { get; set; }
    }
}
