using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.Typee.Queries.GetAllTaskTypes
{
    public class GetAllTaskTypesRequest
    {
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        [PreventInjection]
        public string? Search {  get; set; }
        public bool? IsInvocation { get; set; }
    }
}
