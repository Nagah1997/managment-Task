using _4EPlatform.Application.Features.TaskResults.DTO;

namespace _4EPlatform.Application.Mappings
{
    public class AddTaskResultMapping : Profile
    {
        public AddTaskResultMapping()
        {
            CreateMap<AddTaskResultDTO, Domain.Models.TaskResult>()
                 .ForMember(dest => dest.Attachments, opt => opt.Ignore());
        }

    }
}
