using _4EPlatForm.Infrastrucure.AI.Agents.Interfaces;
using _4EPlatForm.Infrastrucure.UnitOfWork;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatForm.Infrastrucure.AI.Agents.implement
{
    public class OverdueAgent : IOverdueAgent
    {
        private readonly IUnitOfWork _unitOfWork;

        public OverdueAgent(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<List<GetAllTaskDtolate>> ExecuteAsync()
        {
            return await _unitOfWork
                .Repository<_4EPlatform.Domain.Models.Task>()
                .GetAllAsTracking(x =>
                    x.DueDate.HasValue &&
                    x.DueDate.Value < DateTime.Now)
                .Select(x => new GetAllTaskDtolate
                {
                    Id = x.Id,
                    NameAr = x.NameAr,
                    NameEn = x.NameEn
                })
                .ToListAsync();
        }
    }

    
    }

