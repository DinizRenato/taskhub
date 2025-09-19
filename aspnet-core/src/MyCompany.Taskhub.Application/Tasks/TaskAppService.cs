using Abp.Application.Services;
using Abp.Application.Services.Dto;
using Abp.Domain.Repositories;
using Abp.Linq.Extensions;
using Microsoft.EntityFrameworkCore;
using MyCompany.Taskhub.Entities.Tasks;
using MyCompany.Taskhub.Enums;
using MyCompany.Taskhub.SemanticKernel;
using MyCompany.Taskhub.Tasks.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Tasks
{
    public class TaskAppService : ApplicationService, ITaskAppService
    {


        public TaskAppService(
            IRepository<TaskEntity, Guid> repository, TaskPrioritizer prioritizer)
        {
            _repository = repository;
            _prioritizer = prioritizer;
        }

        private readonly IRepository<TaskEntity, Guid> _repository;
        private readonly TaskPrioritizer _prioritizer;

        public async Task<TaskDto> ChangeStatusAsync(Guid id, StatusKind status)
        {
            var entity = await _repository.GetAsync(id);
            entity.MoveTo(status);
            await _repository.UpdateAsync(entity);

            return ObjectMapper.Map<TaskDto>(entity);
        }

        public async Task<TaskDto> CreateAsync(CreateTaskDto input)
        {

            var entity = ObjectMapper.Map<TaskEntity>(input); // Profile chama UpdateContent + seta campos
            await _repository.InsertAsync(entity);
            await CurrentUnitOfWork.SaveChangesAsync(); // garante Id preenchido

            return ObjectMapper.Map<TaskDto>(entity);
        }

        public async Task DeleteAsync(Guid id)
        {
            await _repository.DeleteAsync(id);
        }

        public async Task<TaskDto> GetAsync(Guid id)
        {
            var entity = await _repository.GetAsync(id);
            return ObjectMapper.Map<TaskDto>(entity);
        }

        public async Task<PagedResultDto<TaskDto>> GetListAsync(TaskListInput input)
        {
            var query = _repository.GetAll()
                .WhereIf(!string.IsNullOrWhiteSpace(input.Filter),
                    x => x.Title.Contains(input.Filter) || x.Description.Contains(input.Filter))
                .WhereIf(input.Status.HasValue, x => x.Status == input.Status.Value)
                .WhereIf(input.Priority.HasValue, x => x.Priority == input.Priority.Value);

            // Ordenação padrão: prioridade desc, vencimento asc, criação desc
            input.Sorting ??= "Priority DESC, DueDate ASC, CreationTime DESC";

            var totalCount = await query.CountAsync();

            var items = await query
                .OrderBy(input.Sorting)
                .PageBy(input)
                .ToListAsync();

            var list = ObjectMapper.Map<List<TaskDto>>(items);
            return new PagedResultDto<TaskDto>(totalCount, list);
        }

        public async Task<TaskDto> UpdateAsync(UpdateTaskDto input)
        {
            var entity = await _repository.GetAsync(input.Id);
            ObjectMapper.Map(input, entity); // Profile usa AfterMap -> UpdateContent + demais campos
            await _repository.UpdateAsync(entity);

            return ObjectMapper.Map<TaskDto>(entity);
        }

        public async Task<int> Prioritize(List<Guid> ids, int? maxItems = null)
        {
            var applied = await _prioritizer.PrioritizeAndPersistAsync(
            (ids == null || ids.Count == 0) ? null : ids,
            maxItems ?? 50);

            return applied;
        }
    }
}
