using Abp.AutoMapper;
using MyCompany.Taskhub.Entities.Tasks;
using MyCompany.Taskhub.Enums;
using System;

namespace MyCompany.Taskhub.Tasks.Dtos
{
    [AutoMapFrom(typeof(TaskEntity))]
    public class TaskDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string AcceptanceCriteria { get; set; }
        public string DomainContext { get; set; }

        public StatusKind Status { get; set; }
        public PriorityKind Priority { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? EstimateHours { get; set; }
        public int? StoryPoints { get; set; }
        public string LabelsCsv { get; set; }

        // IA – manteremos para uso futuro
        public double? AiPriorityScore { get; set; }
        public int? AiPriorityRank { get; set; }
        public string AiPriorityReason { get; set; }
        public DateTime? AiPriorityUpdatedAt { get; set; }

        public bool IsOverdue { get; set; } // vamos preencher no serviço
    }
}
