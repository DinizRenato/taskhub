using Abp.Application.Services;
using MyCompany.Taskhub.Authorization.Accounts.Dto;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Authorization.Accounts;

public interface IAccountAppService : IApplicationService
{
    Task<IsTenantAvailableOutput> IsTenantAvailable(IsTenantAvailableInput input);

    Task<RegisterOutput> Register(RegisterInput input);
}
