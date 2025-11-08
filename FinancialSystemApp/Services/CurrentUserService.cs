using FinancialSystemApp.Services;
using System.Threading.Tasks;
using FinancialSystemApp.Auth;

namespace FinancialSystemApp.Services
{
    public class CurrentUserService : ICurrentUserService
    {
        private const string UsernameKey = "current_username";
        private const string RoleKey = "current_role";
        private bool _initialized = false;

        public string? Username { get; private set; }
        public string? Role { get; private set; }
        public bool IsAuthenticated => !string.IsNullOrEmpty(Username);

        public async Task InitializeAsync()
        {
            if (_initialized) return;

            Username = await SecureStorage.Default.GetAsync(UsernameKey);
            Role = await SecureStorage.Default.GetAsync(RoleKey);
            _initialized = true;
        }

        public async Task LoginAsync(string username, string role)
        {
            Username = username;
            Role = role;
            await SecureStorage.Default.SetAsync(UsernameKey, username);
            await SecureStorage.Default.SetAsync(RoleKey, role);
        }

        public Task LogoutAsync()
        {
            Username = null;
            Role = null;
            SecureStorage.Default.Remove(UsernameKey);
            SecureStorage.Default.Remove(RoleKey);
            return Task.CompletedTask;
        }

        public bool HasPermission(string permission)
        {
            if (string.IsNullOrWhiteSpace(Role)) return false;
            return RolePermissions.PermissionsByRole.TryGetValue(Role, out var permissions) &&
                   permissions.Contains(permission);
        }
    }
}