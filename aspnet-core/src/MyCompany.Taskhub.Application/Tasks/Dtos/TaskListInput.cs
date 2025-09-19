using Abp.Application.Services.Dto;
using MyCompany.Taskhub.Entities.Tasks;
using MyCompany.Taskhub.Enums;

namespace MyCompany.Taskhub.Tasks.Dtos
{
    public class TaskListInput : PagedAndSortedResultRequestDto
    {
        public StatusKind? Status { get; set; }
        public PriorityKind? Priority { get; set; }
        public string Filter { get; set; } // título/descrição
    }
}
