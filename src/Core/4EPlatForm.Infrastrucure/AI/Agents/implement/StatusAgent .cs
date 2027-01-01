using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class StatusAgent : IStatusAgent
    {
        private readonly IUnitOfWork _unitOfWork;

        public StatusAgent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<TaskAgentResponse>> ExecuteAsync(
            string status)
        {
            if (!Enum.TryParse<taskStatus>(
                    status, true, out var statusValue) ||
                !Enum.IsDefined(typeof(taskStatus), statusValue))
            {
                throw new ArgumentException(
                    $"Invalid task status: {status}");
            }

            return await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => x.Status == statusValue)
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

