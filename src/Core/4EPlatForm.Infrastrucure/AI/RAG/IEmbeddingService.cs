using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.RAG
{
    public interface IEmbeddingService
    {
        Task<float[]> GenerateAsync(
            string text,
            CancellationToken cancellationToken = default);
        Task<float[]> GenerateDocumentAsync(string text, CancellationToken cancellationToken = default);
    }
}
