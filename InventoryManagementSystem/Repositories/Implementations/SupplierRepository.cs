using System;
using System.Collections.Generic;
using System.Data.SQLite;
using InventoryManagementSystem.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;

namespace InventoryManagementSystem.Repositories.Implementations
{
    public class SupplierRepository : ISupplierRepository
    {
        private readonly string _cs;

        public SupplierRepository(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("SQLiteConnection")!;
        }

        private static object Db(object? v) => v ?? DBNull.Value;

        public Supplier GetOrCreateByCodeOrName(string? maNcc, string name)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            // 1) Tìm NCC
            using (var cmd = conn.CreateCommand())
            {
                if (!string.IsNullOrWhiteSpace(maNcc))
                {
                    cmd.CommandText = "SELECT Id, MaNcc, Name FROM Supplier WHERE MaNcc = @MaNcc LIMIT 1";
                    cmd.Parameters.AddWithValue("@MaNcc", maNcc);
                }
                else
                {
                    cmd.CommandText = "SELECT Id, MaNcc, Name FROM Supplier WHERE Name = @Name LIMIT 1";
                    cmd.Parameters.AddWithValue("@Name", name);
                }

                using var rd = cmd.ExecuteReader();
                if (rd.Read())
                {
                    return new Supplier
                    {
                        Id = rd.GetInt32(0),
                        MaNcc = rd.IsDBNull(1) ? null : rd.GetString(1),
                        Name = rd.GetString(2)
                    };
                }
            }

            // 2) Nếu chưa có thì tạo mới
            using (var insert = conn.CreateCommand())
            {
                insert.CommandText = @"INSERT INTO Supplier (MaNcc, Name) VALUES (@MaNcc, @Name);
                                       SELECT last_insert_rowid();";
                insert.Parameters.AddWithValue("@MaNcc", Db(maNcc));
                insert.Parameters.AddWithValue("@Name", Db(name));

                var id = Convert.ToInt32((long)insert.ExecuteScalar());
                return new Supplier { Id = id, MaNcc = maNcc, Name = name };
            }
        }

        public Supplier? GetById(int id)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, MaNcc, Name FROM Supplier WHERE Id = @Id";
            cmd.Parameters.AddWithValue("@Id", id);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new Supplier
            {
                Id = rd.GetInt32(0),
                MaNcc = rd.IsDBNull(1) ? null : rd.GetString(1),
                Name = rd.GetString(2)
            };
        }

        public List<Supplier> GetAll()
        {
            var list = new List<Supplier>();
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "SELECT Id, MaNcc, Name FROM Supplier";

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new Supplier
                {
                    Id = rd.GetInt32(0),
                    MaNcc = rd.IsDBNull(1) ? null : rd.GetString(1),
                    Name = rd.GetString(2)
                });
            }
            return list;
        }
    }
}
