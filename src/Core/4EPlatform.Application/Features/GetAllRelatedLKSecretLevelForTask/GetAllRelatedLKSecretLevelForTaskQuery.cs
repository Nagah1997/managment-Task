using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace _4EPlatform.Application.Features.GetAllRelatedLKSecretLevelForTask
{
    public class GetAllRelatedLKSecretLevelForTaskQuery : IRequest<Result<GetAllRelatedLKSecretLevelForTaskResponse>>
    {
        public List<GetAllRelatedLKSecretLevelForTaskRequest> Dtos { get; set; }


        public GetAllRelatedLKSecretLevelForTaskQuery(List<GetAllRelatedLKSecretLevelForTaskRequest> dtos)
        {

            Dtos = dtos;
        }
    }
}
