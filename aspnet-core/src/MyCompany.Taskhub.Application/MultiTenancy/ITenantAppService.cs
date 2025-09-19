using Abp.Application.Services;
using MyCompany.Taskhub.MultiTenancy.Dto;

namespace MyCompany.Taskhub.MultiTenancy;

public interface ITenantAppService : IAsyncCrudAppService<TenantDto, int, PagedTenantResultRequestDto, CreateTenantDto, TenantDto>
{
}

