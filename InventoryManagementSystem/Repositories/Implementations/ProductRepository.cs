using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Configuration;
using System.Data.SQLite;

public class ProductRepository : IProductRepository
{
    private readonly string _connectionString;

    public ProductRepository(IConfiguration config)
    {
        _connectionString = config.GetConnectionString("SQLiteConnection");
    }

    public void Upsert(Product p)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();

        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        INSERT INTO Product
        (
            Code, TenHangHoa, MaHang, NSX, SoLuong, DVT, TrongLuongKg,
            PurTim, SalesNote, GroupKhach, NVMH, NYC, ThongTinDayDu, Ngay
        )
        VALUES
        (
            @Code, @TenHangHoa, @MaHang, @NSX, @SoLuong, @DVT, @TrongLuongKg,
            @PurTim, @SalesNote, @GroupKhach, @NVMH, @NYC, @ThongTinDayDu, @Ngay
        )
        ON CONFLICT(Code) DO UPDATE SET
            TenHangHoa    = excluded.TenHangHoa,
            MaHang        = excluded.MaHang,
            NSX           = excluded.NSX,
            SoLuong       = excluded.SoLuong,
            DVT           = excluded.DVT,
            TrongLuongKg  = excluded.TrongLuongKg,
            PurTim        = excluded.PurTim,
            SalesNote     = excluded.SalesNote,
            GroupKhach    = excluded.GroupKhach,
            NVMH          = excluded.NVMH,
            NYC           = excluded.NYC,
            ThongTinDayDu = excluded.ThongTinDayDu,
            Ngay          = excluded.Ngay;
    ";

        // helper nội bộ để tránh null
        static object Db(object? v) => v ?? DBNull.Value;

        cmd.Parameters.AddWithValue("@Code", Db(p.Code));
        cmd.Parameters.AddWithValue("@TenHangHoa", Db(p.TenHangHoa));
        cmd.Parameters.AddWithValue("@MaHang", Db(p.MaHang));
        cmd.Parameters.AddWithValue("@NSX", Db(p.NSX));
        cmd.Parameters.AddWithValue("@SoLuong", Db(p.SoLuong));
        cmd.Parameters.AddWithValue("@DVT", Db(p.DVT));
        cmd.Parameters.AddWithValue("@TrongLuongKg", Db(p.TrongLuongKg));
        cmd.Parameters.AddWithValue("@PurTim", Db(p.PurTim));
        cmd.Parameters.AddWithValue("@SalesNote", Db(p.SalesNote));
        cmd.Parameters.AddWithValue("@GroupKhach", Db(p.GroupKhach));
        cmd.Parameters.AddWithValue("@NVMH", Db(p.NVMH));
        cmd.Parameters.AddWithValue("@NYC", Db(p.NYC));
        cmd.Parameters.AddWithValue("@ThongTinDayDu", Db(p.ThongTinDayDu));
        cmd.Parameters.AddWithValue("@Ngay", Db(p.Ngay)); // yyyy-MM-dd

        cmd.ExecuteNonQuery();
    }


    public void Delete(int id)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "DELETE FROM Product WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", id);
        cmd.ExecuteNonQuery();
    }

    public Product GetById(int id)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();

        var cmd = conn.CreateCommand();
        cmd.CommandText = "SELECT * FROM Product WHERE Id = @Id";
        cmd.Parameters.AddWithValue("@Id", id);

        using var reader = cmd.ExecuteReader();
        return reader.Read() ? MapReader(reader) : null;
    }

    public Product? GetByCode(string code)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        SELECT Id, Code, TenHangHoa, MaHang, NSX, SoLuong, DVT, TrongLuongKg,
               PurTim, SalesNote, GroupKhach, NVMH, NYC, ThongTinDayDu, Ngay
        FROM Product
        WHERE Code = @Code
        LIMIT 1;";
        cmd.Parameters.AddWithValue("@Code", code);

        using var rd = cmd.ExecuteReader();
        return rd.Read() ? MapReader(rd) : null;
    }

    public Product? GetByProductCode(string productCode)
    {
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        SELECT Id, Code, TenHangHoa, MaHang, NSX, SoLuong, DVT, TrongLuongKg,
               PurTim, SalesNote, GroupKhach, NVMH, NYC, ThongTinDayDu, Ngay
        FROM Product
        WHERE MaHang = @productCode
        ;
        ";
        cmd.Parameters.AddWithValue("@productCode", productCode);
        using var rd = cmd.ExecuteReader();
        return rd.Read() ? MapReader(rd) : null;
    }

    public List<Product> GetAll()
    {
        var list = new List<Product>();
        using var conn = new SQLiteConnection(_connectionString);
        conn.Open();
        using var cmd = conn.CreateCommand();
        cmd.CommandText = @"
        SELECT Id, Code, TenHangHoa, MaHang, NSX, SoLuong, DVT, TrongLuongKg,
               PurTim, SalesNote, GroupKhach, NVMH, NYC, ThongTinDayDu, Ngay
        FROM Product;";
        using var rd = cmd.ExecuteReader();
        while (rd.Read()) list.Add(MapReader(rd));
        return list;
    }


    private Product MapReader(SQLiteDataReader reader)
    {
        int oId = reader.GetOrdinal("Id");
        int oCode = reader.GetOrdinal("Code");
        int oTenHangHoa = reader.GetOrdinal("TenHangHoa");
        int oMaHang = reader.GetOrdinal("MaHang");
        int oNSX = reader.GetOrdinal("NSX");
        int oSoLuong = reader.GetOrdinal("SoLuong");
        int oDVT = reader.GetOrdinal("DVT");
        int oTrongLuongKg = reader.GetOrdinal("TrongLuongKg");
        int oPurTim = reader.GetOrdinal("PurTim");
        int oSalesNote = reader.GetOrdinal("SalesNote");
        int oGroupKhach = reader.GetOrdinal("GroupKhach");
        int oNVMH = reader.GetOrdinal("NVMH");
        int oNYC = reader.GetOrdinal("NYC");
        int oThongTinDayDu = reader.GetOrdinal("ThongTinDayDu");
        int oNgay = reader.GetOrdinal("Ngay");

        return new Product
        {
            Id = reader.GetInt32(oId),
            Code = reader.IsDBNull(oCode) ? "" : reader.GetString(oCode),
            TenHangHoa = reader.IsDBNull(oTenHangHoa) ? null : reader.GetString(oTenHangHoa),
            MaHang = reader.IsDBNull(oMaHang) ? null : reader.GetString(oMaHang),
            NSX = reader.IsDBNull(oNSX) ? null : reader.GetString(oNSX),
            SoLuong = reader.IsDBNull(oSoLuong) ? (int?)null : reader.GetInt32(oSoLuong),
            DVT = reader.IsDBNull(oDVT) ? null : reader.GetString(oDVT),
            // REAL → provider trả double: đọc GetDouble rồi cast về float
            TrongLuongKg = reader.IsDBNull(oTrongLuongKg) ? (float?)null : (float)reader.GetDouble(oTrongLuongKg),
            PurTim = reader.IsDBNull(oPurTim) ? null : reader.GetString(oPurTim),
            SalesNote = reader.IsDBNull(oSalesNote) ? null : reader.GetString(oSalesNote),
            GroupKhach = reader.IsDBNull(oGroupKhach) ? null : reader.GetString(oGroupKhach),
            NVMH = reader.IsDBNull(oNVMH) ? null : reader.GetString(oNVMH),
            NYC = reader.IsDBNull(oNYC) ? null : reader.GetString(oNYC),
            ThongTinDayDu = reader.IsDBNull(oThongTinDayDu) ? null : reader.GetString(oThongTinDayDu),
            // Ngày lưu TEXT yyyy-MM-dd — để string hoặc tự parse khi cần
            Ngay = reader.IsDBNull(oNgay) ? null : reader.GetString(oNgay)
        };
    }

}
