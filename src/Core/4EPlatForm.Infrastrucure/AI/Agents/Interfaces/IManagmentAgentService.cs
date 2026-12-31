using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.Interfaces
{
    public interface IManagmentAgentService
    {
        Task<string> AskAsync(string question);
    }
}
