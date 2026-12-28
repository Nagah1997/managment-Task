using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.TransactionTask.Query.GetById
{
    public class TaskOrgsDto
    {

        public Guid Id { get; set; }
        public Guid TaskId { get; set; }

        public TaskOrgType taskOrgType { get; set; }
    }
}
