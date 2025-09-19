using MyCompany.Taskhub.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace MyCompany.Taskhub.Tasks.Dtos
{
    public class UpdateTaskDto
    {
        [Required] public Guid Id { get; set; }

        [Required, StringLength(180)]
        public string Title { get; set; }

        [StringLength(8000)]
        public string Description { get; set; }

        [StringLength(4000)]
        public string AcceptanceCriteria { get; set; }

        [StringLength(1000)]
        public string DomainContext { get; set; }

        public PriorityKind Priority { get; set; } = PriorityKind.Medium;

        public DateTime? StartDate { get; set; }
        public DateTime? DueDate { get; set; }
        public decimal? EstimateHours { get; set; }
        public int? StoryPoints { get; set; }

        [StringLength(1024)]
        public string LabelsCsv { get; set; }
    }
}
