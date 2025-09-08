using InventoryManagementSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Services
{
    public interface IAuthService
    {
        Task<CurrentUser?> LoginAsync(string username, string password);
        CurrentUser? Current { get; }
        void ResetPassword(int userId, string newPassword);
    }
}
