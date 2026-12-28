using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.AiTaskAssistant
{
    public class SmartOcrRequest
    {
        public IFormFile File { get; set; } = default!;

        public bool BypassCache { get; set; }
    }
}
