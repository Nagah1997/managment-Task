using _4EPlatform.Application.Features.TaskAssignments.Command.InsertTaskAssignment;
using _4EPlatform.Domain.Models;

namespace _4EPlatform.Application.Mappings
{

    public partial class MappingProfile : Profile
    {

        public void TaskAssignmentMappingProfile()
        {

            CreateMap<InsertTaskAssignmentDTO, TaskAssignment>()
                 .ForMember(dest => dest.Referrals, opt => opt.Ignore());


        }

    }
}
