using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.RAG
{
    public interface IVectorStore   
    {
        Task AddAsync(
            Guid id,
            float[] vector,
            string role,
            string content,
            string title);

        Task<List<string>> SearchAsync(
            float[] vector,
            string role,
            int limit = 3);
    }
}
