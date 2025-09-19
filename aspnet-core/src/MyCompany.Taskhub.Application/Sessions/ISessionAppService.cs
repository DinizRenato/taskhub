using Abp.Application.Services;
using MyCompany.Taskhub.Sessions.Dto;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Sessions;

public interface ISessionAppService : IApplicationService
{
    Task<GetCurrentLoginInformationsOutput> GetCurrentLoginInformations();
}
