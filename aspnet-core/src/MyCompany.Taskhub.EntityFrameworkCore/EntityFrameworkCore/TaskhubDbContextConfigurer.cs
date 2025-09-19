using Microsoft.EntityFrameworkCore;
using System.Data.Common;

namespace MyCompany.Taskhub.EntityFrameworkCore;

public static class TaskhubDbContextConfigurer
{
    public static void Configure(DbContextOptionsBuilder<TaskhubDbContext> builder, string connectionString)
    {
        builder.UseSqlServer(connectionString);
    }

    public static void Configure(DbContextOptionsBuilder<TaskhubDbContext> builder, DbConnection connection)
    {
        builder.UseSqlServer(connection);
    }
}
