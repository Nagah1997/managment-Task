using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.RAG
{
    public interface IAIService
    {
        Task<string> GenerateAsync(
            string prompt,
            CancellationToken cancellationToken = default);
    }
}
