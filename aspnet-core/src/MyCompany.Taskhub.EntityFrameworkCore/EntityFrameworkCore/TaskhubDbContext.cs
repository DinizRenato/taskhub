using Abp.Zero.EntityFrameworkCore;
using MyCompany.Taskhub.Authorization.Roles;
using MyCompany.Taskhub.Authorization.Users;
using MyCompany.Taskhub.MultiTenancy;
using Microsoft.EntityFrameworkCore;
using MyCompany.Taskhub.Entities.Tasks;

namespace MyCompany.Taskhub.EntityFrameworkCore;

public class TaskhubDbContext : AbpZeroDbContext<Tenant, Role, User, TaskhubDbContext>
{
    /* Define a DbSet for each entity of the application */

    public TaskhubDbContext(DbContextOptions<TaskhubDbContext> options)
        : base(options)
    {
    }

    public DbSet<TaskEntity> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TaskEntity>(b =>
        {
            b.Property(x => x.EstimateHours)
             .HasPrecision(9, 2);
        });
    }
}
