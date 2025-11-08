using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Auth
{
    [AttributeUsage(AttributeTargets.Class, Inherited = true, AllowMultiple = true)]
    public class AuthorizePermissionAttribute : Attribute
    {
        public string Permission { get; }

        public AuthorizePermissionAttribute(string permission)
        {
            Permission = permission;
        }
    }
}
