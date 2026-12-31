using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class StatisticsAgent : IStatisticsAgent
    {
        private readonly IUnitOfWork _unitOfWork;

        public StatisticsAgent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<TaskStatisticsDto> ExecuteAsync()
        {
            var query = _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x => true);

            var now = DateTime.Now;

            return new TaskStatisticsDto
            {
                TotalTasks = await query.CountAsync(),
                Incoming = await query.CountAsync(
                    x => x.Status == taskStatus.Incoming),
                InProgress = await query.CountAsync(
                    x => x.Status == taskStatus.InProgress),
                UnderReview = await query.CountAsync(
                    x => x.Status == taskStatus.UnderReview),
                Returned = await query.CountAsync(
                    x => x.Status == taskStatus.Returned),
                Archived = await query.CountAsync(
                    x => x.Status == taskStatus.Archived),
                Draft = await query.CountAsync(
                    x => x.Status == taskStatus.Draft),
                Overdue = await query.CountAsync(
                    x => x.DueDate.HasValue &&
                         x.DueDate.Value < now)
            };
        }
    }
    
    }

