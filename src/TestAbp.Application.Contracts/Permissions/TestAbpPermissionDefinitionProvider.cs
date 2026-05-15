using TestAbp.Localization;
using Volo.Abp.Authorization.Permissions;
using Volo.Abp.Localization;
using Volo.Abp.MultiTenancy;

namespace TestAbp.Permissions;

public class TestAbpPermissionDefinitionProvider : PermissionDefinitionProvider
{
    public override void Define(IPermissionDefinitionContext context)
    {
        var myGroup = context.AddGroup(TestAbpPermissions.GroupName);
        DefinePermission(myGroup, "Employee", TestAbpPermissions.PolicyEmployee.Default);
        //Define your own permissions here. Example:
        //myGroup.AddPermission(TestAbpPermissions.MyPermission1, L("Permission:MyPermission1"));
    }

    private void DefinePermission(PermissionGroupDefinition group, string displayName, string defaultPermission)
    {
        var permission = group.AddPermission(defaultPermission, L(displayName));
        permission.AddChild(defaultPermission + ".View", L("View"));
        permission.AddChild(defaultPermission + ".Create", L("Create"));
        permission.AddChild(defaultPermission + ".Edit", L("Edit"));
        permission.AddChild(defaultPermission + ".Delete", L("Delete"));
    }


    private static LocalizableString L(string name)
    {
        return LocalizableString.Create<TestAbpResource>(name);
    }
}
