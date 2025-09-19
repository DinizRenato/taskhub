using Abp.Authorization;
using Abp.Runtime.Session;
using MyCompany.Taskhub.Configuration.Dto;
using System.Threading.Tasks;

namespace MyCompany.Taskhub.Configuration;

[AbpAuthorize]
public class ConfigurationAppService : TaskhubAppServiceBase, IConfigurationAppService
{
    public async Task ChangeUiTheme(ChangeUiThemeInput input)
    {
        await SettingManager.ChangeSettingForUserAsync(AbpSession.ToUserIdentifier(), AppSettingNames.UiTheme, input.Theme);
    }
}
