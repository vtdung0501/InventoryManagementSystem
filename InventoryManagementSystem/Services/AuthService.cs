using InventoryManagementSystem.Helper;
using InventoryManagementSystem.Model;
using InventoryManagementSystem.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly string _cs;
        public CurrentUser? Current { get; private set; }
        public AuthService(IUserRepository userRepo, IConfiguration cfg)
        { _userRepo = userRepo; _cs = cfg.GetConnectionString("SQLiteConnection")!; }

        //public Task<CurrentUser?> LoginAsync(string u, string p) { /* như trước */ return Task.FromResult<CurrentUser?>(null); }
        public Task<CurrentUser?> LoginAsync(string username, string password)
        {
            var u = _userRepo.GetByUsername(username);
            if (u == null || !u.IsActive) return Task.FromResult<CurrentUser?>(null);
            if (!PasswordHelper.VerifyPassword(password, u.PasswordHash, u.PasswordSalt))
                return Task.FromResult<CurrentUser?>(null);

            var roles = _userRepo.GetRolesByUserId(u.Id);
            Current = new CurrentUser { Id = u.Id, Username = u.Username, FullName = u.FullName, Roles = roles.ToHashSet(StringComparer.OrdinalIgnoreCase) };
            return Task.FromResult(Current);
        }

        public void ResetPassword(int userId, string newPassword)
        {
            PasswordHelper.CreatePasswordHash(newPassword, out var hash, out var salt);
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "UPDATE [User] SET PasswordHash=@ph, PasswordSalt=@ps WHERE Id=@id";
            cmd.Parameters.AddWithValue("@ph", hash);
            cmd.Parameters.AddWithValue("@ps", salt);
            cmd.Parameters.AddWithValue("@id", userId);
            cmd.ExecuteNonQuery();
        }
    }
}
