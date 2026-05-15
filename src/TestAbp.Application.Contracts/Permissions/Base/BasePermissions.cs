using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace TestAbp.Permissions.Base;

public class BasePermissions
{
    public static class StandardOperations
    {
        public const string View = ".View";
        public const string Create = ".Create";
        public const string Edit = ".Edit";
        public const string Delete = ".Delete";
        public const string ManagePermissions = ".ManagePermissions";
    }
}
