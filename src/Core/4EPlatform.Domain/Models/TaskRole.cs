using _4EPlatform.Domain.Models.BaseEntities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Domain.Models
{
    public class TaskRole:AuditEntity<Guid>
    {
  
        public string ?RoleName { get; set; }

        public int MaxTitleLength { get; set; }

        public int MaxDescriptionLength { get; set; }
    }
}
