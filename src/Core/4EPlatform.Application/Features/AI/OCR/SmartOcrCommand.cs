using _4EPlatForm.Infrastrucure.AI.AiTaskAssistant;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.AI.OCR
{
    public record SmartOcrCommand(
     SmartOcrRequest Request
 ) : IRequest<SmartOcrResponse>;
}
