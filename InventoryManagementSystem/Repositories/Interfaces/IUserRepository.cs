using InventoryManagementSystem.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Repositories.Interfaces
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);
        User? GetById(int id);
        List<User> GetAll();
        int Add(User u);
        void Update(User u);
        void Delete(int id);

        int GetRoleIdByName(string roleName);
        List<Role> GetAllRoles();
        List<string> GetRolesByUserId(int userId);
        void SetUserRoles(int userId, IEnumerable<int> roleIds); // replace all roles
    }

}
