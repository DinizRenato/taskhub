using Abp.Events.Bus;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MyCompany.Taskhub.Configuration;
using MyCompany.Taskhub.EntityFrameworkCore;
using MyCompany.Taskhub.Migrator.DependencyInjection;
using Castle.MicroKernel.Registration;
using Microsoft.Extensions.Configuration;

namespace MyCompany.Taskhub.Migrator;

[DependsOn(typeof(TaskhubEntityFrameworkModule))]
public class TaskhubMigratorModule : AbpModule
{
    private readonly IConfigurationRoot _appConfiguration;

    public TaskhubMigratorModule(TaskhubEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbSeed = true;

        _appConfiguration = AppConfigurations.Get(
            typeof(TaskhubMigratorModule).GetAssembly().GetDirectoryPathOrNull()
        );
    }

    public override void PreInitialize()
    {
        Configuration.DefaultNameOrConnectionString = _appConfiguration.GetConnectionString(
            TaskhubConsts.ConnectionStringName
        );

        Configuration.BackgroundJobs.IsJobExecutionEnabled = false;
        Configuration.ReplaceService(
            typeof(IEventBus),
            () => IocManager.IocContainer.Register(
                Component.For<IEventBus>().Instance(NullEventBus.Instance)
            )
        );
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TaskhubMigratorModule).GetAssembly());
        ServiceCollectionRegistrar.Register(IocManager);
    }
}
