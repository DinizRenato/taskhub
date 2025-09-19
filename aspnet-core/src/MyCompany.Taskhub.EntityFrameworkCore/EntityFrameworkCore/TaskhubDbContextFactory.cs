using MyCompany.Taskhub.Configuration;
using MyCompany.Taskhub.Web;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace MyCompany.Taskhub.EntityFrameworkCore;

/* This class is needed to run "dotnet ef ..." commands from command line on development. Not used anywhere else */
public class TaskhubDbContextFactory : IDesignTimeDbContextFactory<TaskhubDbContext>
{
    public TaskhubDbContext CreateDbContext(string[] args)
    {
        var builder = new DbContextOptionsBuilder<TaskhubDbContext>();

        /*
         You can provide an environmentName parameter to the AppConfigurations.Get method. 
         In this case, AppConfigurations will try to read appsettings.{environmentName}.json.
         Use Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT") method or from string[] args to get environment if necessary.
         https://docs.microsoft.com/en-us/ef/core/cli/dbcontext-creation?tabs=dotnet-core-cli#args
         */
        var configuration = AppConfigurations.Get(WebContentDirectoryFinder.CalculateContentRootFolder());

        TaskhubDbContextConfigurer.Configure(builder, configuration.GetConnectionString(TaskhubConsts.ConnectionStringName));

        return new TaskhubDbContext(builder.Options);
    }
}
