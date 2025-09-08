using InventoryManagementSystem.Model;
using InventoryManagementSystem.Repositories.Interfaces;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Data.SQLite;

namespace InventoryManagementSystem.Repositories.Implementations
{
    public class ProductSupplierRepository : IProductSupplierRepository
    {
        private readonly string _cs;

        public ProductSupplierRepository(IConfiguration cfg)
        {
            _cs = cfg.GetConnectionString("SQLiteConnection")!;
        }

        private static object Db(object? v) => v ?? DBNull.Value;

        public int AddOffer(ProductSupplier offer)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO ProductSupplier
                (ProductId, SupplierId, SourceLabel, VND, RMB, Kg, TimeText, Note, 
                 IsPreferred, ValidFrom, ValidTo, CreatedAt, UpdatedAt)
                VALUES
                (@ProductId, @SupplierId, @SourceLabel, @VND, @RMB, @Kg, @TimeText, @Note,
                 @IsPreferred, @ValidFrom, @ValidTo, datetime('now'), NULL);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("@ProductId", offer.ProductId);
            cmd.Parameters.AddWithValue("@SupplierId", offer.SupplierId);
            cmd.Parameters.AddWithValue("@SourceLabel", Db(offer.SourceLabel));
            cmd.Parameters.AddWithValue("@VND", Db(offer.VND));
            cmd.Parameters.AddWithValue("@RMB", Db(offer.RMB));
            cmd.Parameters.AddWithValue("@Kg", Db(offer.Kg));
            cmd.Parameters.AddWithValue("@TimeText", Db(offer.TimeText));
            cmd.Parameters.AddWithValue("@Note", Db(offer.Note));
            cmd.Parameters.AddWithValue("@IsPreferred", offer.IsPreferred ? 1 : 0);
            cmd.Parameters.AddWithValue("@ValidFrom", Db(offer.ValidFrom));
            cmd.Parameters.AddWithValue("@ValidTo", Db(offer.ValidTo));

            var id = Convert.ToInt32((long)cmd.ExecuteScalar());
            return id;
        }

        public List<ProductSupplier> GetOffers(int productId)
        {
            var list = new List<ProductSupplier>();
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT Id, ProductId, SupplierId, SourceLabel, VND, RMB, Kg, 
                                       TimeText, Note, IsPreferred, ValidFrom, ValidTo
                                FROM ProductSupplier
                                WHERE ProductId = @ProductId";
            cmd.Parameters.AddWithValue("@ProductId", productId);

            using var rd = cmd.ExecuteReader();
            while (rd.Read())
            {
                list.Add(new ProductSupplier
                {
                    Id = rd.GetInt32(0),
                    ProductId = rd.GetInt32(1),
                    SupplierId = rd.GetInt32(2),
                    SourceLabel = rd.IsDBNull(3) ? null : rd.GetString(3),
                    VND = rd.IsDBNull(4) ? null : rd.GetDecimal(4),
                    RMB = rd.IsDBNull(5) ? null : rd.GetDecimal(5),
                    Kg = rd.IsDBNull(6) ? null : (float)rd.GetDouble(6),
                    TimeText = rd.IsDBNull(7) ? null : rd.GetString(7),
                    Note = rd.IsDBNull(8) ? null : rd.GetString(8),
                    IsPreferred = rd.GetInt32(9) == 1,
                    ValidFrom = rd.IsDBNull(10) ? null : rd.GetString(10),
                    ValidTo = rd.IsDBNull(11) ? null : rd.GetString(11)
                });
            }
            return list;
        }

        public void CloseOffersForProduct(int productId)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"UPDATE ProductSupplier
                                SET ValidTo = datetime('now'), UpdatedAt = datetime('now')
                                WHERE ProductId = @ProductId AND ValidTo IS NULL";
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.ExecuteNonQuery();
        }

        public ProductSupplier? GetPreferredOffer(int productId)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT Id, ProductId, SupplierId, SourceLabel, VND, RMB, Kg, 
                                       TimeText, Note, IsPreferred, ValidFrom, ValidTo
                                FROM ProductSupplier
                                WHERE ProductId = @ProductId AND IsPreferred = 1
                                LIMIT 1";
            cmd.Parameters.AddWithValue("@ProductId", productId);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new ProductSupplier
            {
                Id = rd.GetInt32(0),
                ProductId = rd.GetInt32(1),
                SupplierId = rd.GetInt32(2),
                SourceLabel = rd.IsDBNull(3) ? null : rd.GetString(3),
                VND = rd.IsDBNull(4) ? null : rd.GetDecimal(4),
                RMB = rd.IsDBNull(5) ? null : rd.GetDecimal(5),
                Kg = rd.IsDBNull(6) ? null : (float)rd.GetDouble(6),
                TimeText = rd.IsDBNull(7) ? null : rd.GetString(7),
                Note = rd.IsDBNull(8) ? null : rd.GetString(8),
                IsPreferred = rd.GetInt32(9) == 1,
                ValidFrom = rd.IsDBNull(10) ? null : rd.GetString(10),
                ValidTo = rd.IsDBNull(11) ? null : rd.GetString(11)
            };
        }

        public ProductSupplier? GetCheapestOffer(int productId)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"SELECT Id, ProductId, SupplierId, SourceLabel, VND, RMB, Kg, 
                                       TimeText, Note, IsPreferred, ValidFrom, ValidTo
                                FROM ProductSupplier
                                WHERE ProductId = @ProductId
                                ORDER BY VND ASC
                                LIMIT 1";
            cmd.Parameters.AddWithValue("@ProductId", productId);

            using var rd = cmd.ExecuteReader();
            if (!rd.Read()) return null;

            return new ProductSupplier
            {
                Id = rd.GetInt32(0),
                ProductId = rd.GetInt32(1),
                SupplierId = rd.GetInt32(2),
                SourceLabel = rd.IsDBNull(3) ? null : rd.GetString(3),
                VND = rd.IsDBNull(4) ? null : rd.GetDecimal(4),
                RMB = rd.IsDBNull(5) ? null : rd.GetDecimal(5),
                Kg = rd.IsDBNull(6) ? null : (float)rd.GetDouble(6),
                TimeText = rd.IsDBNull(7) ? null : rd.GetString(7),
                Note = rd.IsDBNull(8) ? null : rd.GetString(8),
                IsPreferred = rd.GetInt32(9) == 1,
                ValidFrom = rd.IsDBNull(10) ? null : rd.GetString(10),
                ValidTo = rd.IsDBNull(11) ? null : rd.GetString(11)
            };
        }

        public void DeleteOffersByProductId(int productId)
        {
            using var conn = new SQLiteConnection(_cs);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = "DELETE FROM ProductSupplier WHERE ProductId = @ProductId";
            cmd.Parameters.AddWithValue("@ProductId", productId);
            cmd.ExecuteNonQuery();
        }
    }
}
