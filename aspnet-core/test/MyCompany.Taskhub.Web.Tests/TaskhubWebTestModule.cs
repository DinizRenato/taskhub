using Abp.AspNetCore;
using Abp.AspNetCore.TestBase;
using Abp.Modules;
using Abp.Reflection.Extensions;
using MyCompany.Taskhub.EntityFrameworkCore;
using MyCompany.Taskhub.Web.Startup;
using Microsoft.AspNetCore.Mvc.ApplicationParts;

namespace MyCompany.Taskhub.Web.Tests;

[DependsOn(
    typeof(TaskhubWebMvcModule),
    typeof(AbpAspNetCoreTestBaseModule)
)]
public class TaskhubWebTestModule : AbpModule
{
    public TaskhubWebTestModule(TaskhubEntityFrameworkModule abpProjectNameEntityFrameworkModule)
    {
        abpProjectNameEntityFrameworkModule.SkipDbContextRegistration = true;
    }

    public override void PreInitialize()
    {
        Configuration.UnitOfWork.IsTransactional = false; //EF Core InMemory DB does not support transactions.
    }

    public override void Initialize()
    {
        IocManager.RegisterAssemblyByConvention(typeof(TaskhubWebTestModule).GetAssembly());
    }

    public override void PostInitialize()
    {
        IocManager.Resolve<ApplicationPartManager>()
            .AddApplicationPartsIfNotAddedBefore(typeof(TaskhubWebMvcModule).Assembly);
    }
}