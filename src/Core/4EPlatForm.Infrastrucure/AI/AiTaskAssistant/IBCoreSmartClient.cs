using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.AiTaskAssistant
{
    public interface IBCoreSmartClient
    {
        Task<string> GenerateResponseAsync(
      string prompt,
      CancellationToken cancellationToken = default);
        Task<string> ExtractTextAsync(
     IFormFile file,
     CancellationToken cancellationToken = default);
    }
}
