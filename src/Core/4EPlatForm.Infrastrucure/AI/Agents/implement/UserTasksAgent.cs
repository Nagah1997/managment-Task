using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class UserTasksAgent : IUserTasksAgent
    {
        private readonly IUnitOfWork _unitOfWork;

        public UserTasksAgent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskAgentResponse>> ExecuteAsync(
            Guid userId)
        {
            return await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => x.OwnerId == userId)
                .Select(x => new TaskAgentResponse
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn,
                    Status = x.Status.ToString(),
                    DueDate = x.DueDate
                })
                .ToListAsync();
        }
    }
    
    }

