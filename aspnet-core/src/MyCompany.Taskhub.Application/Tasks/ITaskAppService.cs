using Abp.Application.Services;
using Abp.Application.Services.Dto;
using MyCompany.Taskhub.Enums;
using MyCompany.Taskhub.Tasks.Dtos;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Tasks
{
    public interface ITaskAppService : IApplicationService
    {
        Task<TaskDto> GetAsync(Guid id);
        Task<PagedResultDto<TaskDto>> GetListAsync(TaskListInput input);
        Task<TaskDto> CreateAsync(CreateTaskDto input);
        Task<TaskDto> UpdateAsync(UpdateTaskDto input);
        Task DeleteAsync(Guid id);
        Task<TaskDto> ChangeStatusAsync(Guid id, StatusKind status);

        Task<int> Prioritize(List<Guid> ids, int? maxItems = null);
    }
}
