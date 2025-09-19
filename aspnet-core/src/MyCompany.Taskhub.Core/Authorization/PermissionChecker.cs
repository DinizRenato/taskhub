using Abp.Authorization;
using MyCompany.Taskhub.Authorization.Roles;
using MyCompany.Taskhub.Authorization.Users;

namespace MyCompany.Taskhub.Authorization;

public class PermissionChecker : PermissionChecker<Role, User>
{
    public PermissionChecker(UserManager userManager)
        : base(userManager)
    {
    }
}
