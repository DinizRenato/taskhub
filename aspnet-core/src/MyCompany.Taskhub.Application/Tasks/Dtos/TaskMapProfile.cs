using AutoMapper;
using MyCompany.Taskhub.Entities.Tasks;

namespace MyCompany.Taskhub.Tasks.Dtos
{
    public class TaskMapProfile : Profile
    {
        public TaskMapProfile()
        {
            // Entity -> DTO (preenche IsOverdue calculado)
            CreateMap<TaskEntity, TaskDto>()
                .ForMember(d => d.IsOverdue, opt => opt.MapFrom(s => s.IsOverdue));

            // Create DTO -> Entity (usa a regra de domínio UpdateContent)
            CreateMap<CreateTaskDto, TaskEntity>()
                .ForMember(d => d.Title, opt => opt.Ignore())
                .ForMember(d => d.Description, opt => opt.Ignore())
                .ForMember(d => d.AcceptanceCriteria, opt => opt.Ignore())
                .ForMember(d => d.DomainContext, opt => opt.Ignore())
                .ForMember(d => d.LabelsCsv, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.UpdateContent(src.Title, src.Description, src.AcceptanceCriteria,
                                       src.DomainContext, src.LabelsCsv);
                    dest.Priority = src.Priority;
                    dest.StartDate = src.StartDate;
                    dest.DueDate = src.DueDate;
                    dest.EstimateHours = src.EstimateHours;
                    dest.StoryPoints = src.StoryPoints;
                });

            // Update DTO -> Entity (atualiza a instância já carregada do banco)
            CreateMap<UpdateTaskDto, TaskEntity>()
                .ForMember(d => d.Title, opt => opt.Ignore())
                .ForMember(d => d.Description, opt => opt.Ignore())
                .ForMember(d => d.AcceptanceCriteria, opt => opt.Ignore())
                .ForMember(d => d.DomainContext, opt => opt.Ignore())
                .ForMember(d => d.LabelsCsv, opt => opt.Ignore())
                .ForMember(d => d.Priority, opt => opt.Ignore())
                .ForMember(d => d.StartDate, opt => opt.Ignore())
                .ForMember(d => d.DueDate, opt => opt.Ignore())
                .ForMember(d => d.EstimateHours, opt => opt.Ignore())
                .ForMember(d => d.StoryPoints, opt => opt.Ignore())
                // Evita sobrescrever campos de IA/controle por mapeamento automático
                .ForMember(d => d.AiSummary, opt => opt.Ignore())
                .ForMember(d => d.AiTopics, opt => opt.Ignore())
                .ForMember(d => d.AiUpdatedAt, opt => opt.Ignore())
                .ForMember(d => d.AiNeedsReview, opt => opt.Ignore())
                .ForMember(d => d.AiPriorityScore, opt => opt.Ignore())
                .ForMember(d => d.AiPriorityRank, opt => opt.Ignore())
                .ForMember(d => d.AiPriorityReason, opt => opt.Ignore())
                .ForMember(d => d.AiPriorityUpdatedAt, opt => opt.Ignore())
                .AfterMap((src, dest) =>
                {
                    dest.UpdateContent(src.Title, src.Description, src.AcceptanceCriteria,
                                       src.DomainContext, src.LabelsCsv);
                    dest.Priority = src.Priority;
                    dest.StartDate = src.StartDate;
                    dest.DueDate = src.DueDate;
                    dest.EstimateHours = src.EstimateHours;
                    dest.StoryPoints = src.StoryPoints;
                });
        }
    }
}
