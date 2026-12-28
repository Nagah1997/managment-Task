using _4EPlatform.Application.Features.Tasks.Command.Insert;
using _4EPlatform.Application.Features.TransactionTask.Command.Draft;
using _4EPlatform.Application.Features.TransactionTask.Command.Insert;

namespace _4EPlatform.Application.Mappings
{

    public partial class MappingProfile : Profile
    {

        public void TaskMappingProfile()
        {

            CreateMap<InsertTaskDTO, Task>()
                 .ForMember(dest => dest.Attachments, opt => opt.Ignore())
                 .ForMember(dest => dest.Assignments, opt => opt.Ignore())
                 .ForMember(dest => dest.TaskOrgs, opt => opt.Ignore());

            CreateMap<PassingTranscationTaskRequest, Task>()
                 .ForMember(dest => dest.Attachments, opt => opt.Ignore())
                 .ForMember(dest => dest.Assignments, opt => opt.Ignore());
            CreateMap<DraftTranscationTaskRequest, Task>()
                .ForMember(dest => dest.Attachments, opt => opt.Ignore())
                .ForMember(dest => dest.Assignments, opt => opt.Ignore());


        }

    }
}
