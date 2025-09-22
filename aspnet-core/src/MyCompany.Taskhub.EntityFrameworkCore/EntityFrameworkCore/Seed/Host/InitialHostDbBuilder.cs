using MyCompany.Taskhub.Migrations.Seed.Host;

namespace MyCompany.Taskhub.EntityFrameworkCore.Seed.Host;

public class InitialHostDbBuilder
{
    private readonly TaskhubDbContext _context;

    public InitialHostDbBuilder(TaskhubDbContext context)
    {
        _context = context;
    }

    public void Create()
    {
        new DefaultEditionCreator(_context).Create();
        new DefaultLanguagesCreator(_context).Create();
        new HostRoleAndUserCreator(_context).Create();
        new DefaultSettingsCreator(_context).Create();
        new TaskInitialDataBuilder(_context).Create();
        _context.SaveChanges();
    }
}
