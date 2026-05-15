using TestAbp.Permissions.Base;

namespace TestAbp.Permissions;

public static class TestAbpPermissions
{
    public const string GroupName = "TestAbp";

    public static class PolicyEmployee
    {
        public const string Default = GroupName + ".Employee";
        public const string View = Default + BasePermissions.StandardOperations.View;
        public const string Create = Default + BasePermissions.StandardOperations.Create;
        public const string Edit = Default + BasePermissions.StandardOperations.Edit;
        public const string Delete = Default + BasePermissions.StandardOperations.Delete;
    }

    //Add your own permission names. Example:
    //public const string MyPermission1 = GroupName + ".MyPermission1";
}
