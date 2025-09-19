using MyCompany.Taskhub.Configuration.Dto;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Configuration;

public interface IConfigurationAppService
{
    Task ChangeUiTheme(ChangeUiThemeInput input);
}
