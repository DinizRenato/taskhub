using Abp.AspNetCore.Mvc.Controllers;
using Abp.IdentityFramework;
using Microsoft.AspNetCore.Identity;

namespace MyCompany.Taskhub.Controllers
{
    public abstract class TaskhubControllerBase : AbpController
    {
        protected TaskhubControllerBase()
        {
            LocalizationSourceName = TaskhubConsts.LocalizationSourceName;
        }

        protected void CheckErrors(IdentityResult identityResult)
        {
            identityResult.CheckErrors(LocalizationManager);
        }
    }
}
