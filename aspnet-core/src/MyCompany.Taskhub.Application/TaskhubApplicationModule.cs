using Abp.AutoMapper;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MyCompany.Taskhub.Authorization;

namespace MyCompany.Taskhub;

[DependsOn(
    typeof(TaskhubCoreModule),
    typeof(AbpAutoMapperModule))]
public class TaskhubApplicationModule : AbpModule
{
    public override void PreInitialize()
    {
        Configuration.Authorization.Providers.Add<TaskhubAuthorizationProvider>();
    }

    public override void Initialize()
    {
        var thisAssembly = typeof(TaskhubApplicationModule).GetAssembly();

        IocManager.RegisterAssemblyByConvention(thisAssembly);

        Configuration.Modules.AbpAutoMapper().Configurators.Add(
            // Scan the assembly for classes which inherit from AutoMapper.Profile
            cfg => cfg.AddMaps(thisAssembly)
        );
    }
}
