using Abp.MultiTenancy;
using MyCompany.Taskhub.Authorization.Users;

namespace MyCompany.Taskhub.MultiTenancy;

public class Tenant : AbpTenant<User>
{
    public Tenant()
    {
    }

    public Tenant(string tenancyName, string name)
        : base(tenancyName, name)
    {
    }
}
