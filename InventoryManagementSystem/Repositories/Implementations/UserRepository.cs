using InventoryManagementSystem.Model;
using InventoryManagementSystem.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryManagementSystem.Repositories.Implementations
{
    public class UserRepository : IUserRepository
    {
        private readonly string _cs;
        public UserRepository(IConfiguration cfg) { _cs = cfg.GetConnectionString("SQLiteConnection")!; }
        private static object Db(object? v) => v ?? DBNull.Value;

        public User? GetById(int id)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id,Username,PasswordHash,PasswordSalt,FullName,IsActive FROM [User] WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            return new User
            {
                Id = rd.GetInt32(0),
                Username = rd.GetString(1),
                PasswordHash = rd.GetString(2),
                PasswordSalt = rd.GetString(3),
                FullName = rd.IsDBNull(4) ? null : rd.GetString(4),
                IsActive = rd.GetInt32(5) == 1
            };
        }

        // public User? GetByUsername(string username) { /* như trước */ return null; } // bạn giữ bản đã có
        public User? GetByUsername(string username)
        {
            using var conn = new SQLiteConnection(_cs); conn.Open();
            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, Username, PasswordHash, PasswordSalt, FullName, IsActive FROM [User] WHERE Username=@u LIMIT 1";
            cmd.Parameters.AddWithValue("@u", username);
            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;
            return new User
            {
                Id = rd.GetInt32(0),
                Username = rd.GetString(1),
                PasswordHash = rd.GetString(2),
                PasswordSalt = rd.GetString(3),
                FullName = rd.IsDBNull(4) ? null : rd.GetString(4),
                IsActive = rd.GetInt32(5) == 1
            };
        }

        public List<User> GetAll()
        {
            var list = new List<User>();
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id,Username,FullName,IsActive FROM [User] ORDER BY Username";
            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new User
                {
                    Id = rd.GetInt32(0),
                    Username = rd.GetString(1),
                    FullName = rd.IsDBNull(2) ? null : rd.GetString(2),
                    IsActive = rd.GetInt32(3) == 1
                });
            }
            return list;
        }

        public int Add(User u)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"INSERT INTO [User](Username,PasswordHash,PasswordSalt,FullName,IsActive)
                          VALUES(@un,@ph,@ps,@fn,@ia); SELECT last_insert_rowid();";
            cmd.Parameters.AddWithValue("@un", u.Username);
            cmd.Parameters.AddWithValue("@ph", u.PasswordHash);
            cmd.Parameters.AddWithValue("@ps", u.PasswordSalt);
            cmd.Parameters.AddWithValue("@fn", Db(u.FullName));
            cmd.Parameters.AddWithValue("@ia", u.IsActive ? 1 : 0);
            return Convert.ToInt32((long)cmd.ExecuteScalar());
        }

        public void Update(User u)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"UPDATE [User] SET FullName=@fn, IsActive=@ia WHERE Id=@id";
            cmd.Parameters.AddWithValue("@fn", Db(u.FullName));
            cmd.Parameters.AddWithValue("@ia", u.IsActive ? 1 : 0);
            cmd.Parameters.AddWithValue("@id", u.Id);
            cmd.ExecuteNonQuery();
        }

        public void Delete(int id)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "DELETE FROM [User] WHERE Id=@id";
            cmd.Parameters.AddWithValue("@id", id);
            cmd.ExecuteNonQuery();
        }

        public int GetRoleIdByName(string name)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id FROM [Role] WHERE Name=@n LIMIT 1";
            cmd.Parameters.AddWithValue("@n", name);
            var r = cmd.ExecuteScalar();
            return r == null ? 0 : Convert.ToInt32((long)r);
        }

        public List<Role> GetAllRoles()
        {
            var list = new List<Role>();
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = "SELECT Id,Name FROM [Role] ORDER BY Name";
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) list.Add(new Role { Id = rd.GetInt32(0), Name = rd.GetString(1) });
            return list;
        }

        public List<string> GetRolesByUserId(int userId)
        {
            var list = new List<string>();
            using var c = new SQLiteConnection(_cs); c.Open();
            using var cmd = c.CreateCommand();
            cmd.CommandText = @"SELECT r.Name FROM [UserRole] ur JOIN [Role] r ON r.Id=ur.RoleId
                          WHERE ur.UserId=@u";
            cmd.Parameters.AddWithValue("@u", userId);
            using var rd = cmd.ExecuteReader();
            while (rd.Read()) list.Add(rd.GetString(0));
            return list;
        }

        public void SetUserRoles(int userId, IEnumerable<int> roleIds)
        {
            using var c = new SQLiteConnection(_cs); c.Open();
            using var tx = c.BeginTransaction();
            using (var del = c.CreateCommand())
            {
                del.Transaction = tx;
                del.CommandText = "DELETE FROM [UserRole] WHERE UserId=@u";
                del.Parameters.AddWithValue("@u", userId);
                del.ExecuteNonQuery();
            }
            foreach (var rid in roleIds)
            {
                using var ins = c.CreateCommand();
                ins.Transaction = tx;
                ins.CommandText = "INSERT INTO [UserRole](UserId,RoleId) VALUES(@u,@r)";
                ins.Parameters.AddWithValue("@u", userId);
                ins.Parameters.AddWithValue("@r", rid);
                ins.ExecuteNonQuery();
            }
            tx.Commit();
        }
    }

}
