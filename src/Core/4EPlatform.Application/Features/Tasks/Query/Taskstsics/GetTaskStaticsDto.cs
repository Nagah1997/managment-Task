using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Tasks.Query.Taskstsics
{
    public class GetTaskStaticsDto
    {
        public int TotalTasks { get; set; }

        public int Incoming { get; set; }
        public int InProgress { get; set; }
        public int UnderReview { get; set; }
        public int Returned { get; set; }
        public int Archived { get; set; }
        public int Draft { get; set; }

        public int Overdue { get; set; }
    }
}
