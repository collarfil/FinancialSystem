using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinancialSystemApp.Services
{
    public interface ICurrentUserService
    {
        string? Username { get; }
        string? Role { get; }
        bool IsAuthenticated { get; }
        bool HasPermission(string permission);
        Task InitializeAsync();
        Task LoginAsync(string username, string role);
        Task LogoutAsync();
    }
}