using _4EPlatForm.Infrastrucure.AI.Agents.implement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.Interfaces
{
    public interface IUserTasksAgent
    {
        Task<List<TaskAgentResponse>> ExecuteAsync(Guid userId);
    }
}
