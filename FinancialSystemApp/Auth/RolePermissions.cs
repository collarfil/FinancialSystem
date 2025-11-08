using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Auth
{
    public static class RolePermissions
    {
        public static readonly Dictionary<string, List<string>> PermissionsByRole = new()
        {
            [Roles.SuperAdmin] = new() {
                Permissions.ManageUsers,
                Permissions.PayrollGeneration,
                Permissions.AddEditStaff,
                Permissions.BackupRestore,
                Permissions.ViewFinancialReports,
                Permissions.AddVouchersPettyCash,
                Permissions.AuditTrailLogs
            },
            // Add other roles...
        };
    }
}
