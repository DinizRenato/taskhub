using Abp.Modules;
using Abp.Reflection.Extensions;
using MyCompany.Taskhub.Configuration;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Configuration;

namespace MyCompany.Taskhub.Web.Host.Startup
{
    [DependsOn(
       typeof(TaskhubWebCoreModule))]
    public class TaskhubWebHostModule : AbpModule
    {
        private readonly IWebHostEnvironment _env;
        private readonly IConfigurationRoot _appConfiguration;

        public TaskhubWebHostModule(IWebHostEnvironment env)
        {
            _env = env;
            _appConfiguration = env.GetAppConfiguration();
        }

        public override void Initialize()
        {
            IocManager.RegisterAssemblyByConvention(typeof(TaskhubWebHostModule).GetAssembly());
        }
    }
}
