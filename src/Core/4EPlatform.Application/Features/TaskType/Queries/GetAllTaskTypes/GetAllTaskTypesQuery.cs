using _4EPlatform.Application.Features.TaskTypes.Queries.GetAllTaskTypes;
using _4EPlatform.Application.Features.Typee.Queries.GetAllTaskTypes;
using MediatR;
using System;

namespace _4EPlatform.Application.Features.TaskTypes.Queries.GetAllTaskTypes
{
    public class GetAllTaskTypesQuery : IRequest<Result<GetAllTaskTypesResponse>>
    {
        public GetAllTaskTypesRequest Request { get; set; }

        public GetAllTaskTypesQuery(GetAllTaskTypesRequest request )
        {
            Request = request;
        }
    }
}