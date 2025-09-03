using Educbank.School.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace Educbank.School.Permissions;

public class SchoolPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(SchoolPermissions.GroupName);

        //Define your own permissions here. Example:
        //myGroup.AddPermission(SchoolPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<SchoolResource>(name);
    }
}
