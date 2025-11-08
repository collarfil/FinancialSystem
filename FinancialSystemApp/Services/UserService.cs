using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FinancialSystemApp.Auth;
using FinancialSystemApp.Core.Models;
using FinancialSystemApp.Data;
using Microsoft.EntityFrameworkCore;

namespace FinancialSystemApp.Services
{
   public class UserService
    {
        private readonly FinancialDbContext _Db;

        public UserService(FinancialDbContext Db)
        {
            _Db = Db;
            _Db.Database.EnsureCreated(); // Create DB and seed admin
        }

        public async Task<User?> AuthenticateAsync(string username, string password)
        {
            return await _Db.Users
                .FirstOrDefaultAsync(u => u.Username == username && u.Password == password);
        }

        public async Task<User?> GetUserByUsernameAsync(string username)
        {
            return await _Db.Users.FirstOrDefaultAsync(u => u.Username == username);
        }

        public async Task AddUserAsync(User user)
        {
            _Db.Users.Add(user);
            await _Db.SaveChangesAsync();
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _Db.Users.ToListAsync();
        }

        public async Task<bool> UserExistsAsync(string username)
        {
            return await _Db.Users.AnyAsync(u => u.Username == username);
        }
        public async Task SeedAdminUserAsync()
        {
            var exists = await _Db.Users.AnyAsync(u => u.Username == "admin");
            if (!exists)
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Password = "admin123",
                    Role = Roles.SuperAdmin
                };

                _Db.Users.Add(adminUser);
                await _Db.SaveChangesAsync();
            }
        }
        


    }
}

