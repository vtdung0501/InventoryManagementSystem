using InventoryManagementSystem.Helper;
using System.Data.SQLite;

namespace InventoryManagementSystem.Data
{
    public static class DbInitializer
    {
        public static void InitializeDatabase(string connectionString)
        {
            using var conn = new SQLiteConnection(connectionString);
            conn.Open();

            var command = conn.CreateCommand();
            command.CommandText = @"
             CREATE TABLE IF NOT EXISTS Supplier (
                Id          INTEGER PRIMARY KEY AUTOINCREMENT,
                MaNcc       TEXT,           -- mã NCC nếu có
                Name        TEXT NOT NULL,  -- tên NCC
                Phone       TEXT,
                Email       TEXT,
                Address     TEXT,
                UNIQUE (MaNcc, Name)      -- tuỳ bạn: có thể UNIQUE(MaNcc) nếu MaNcc chắc chắn có
            );

            CREATE INDEX IF NOT EXISTS IX_Supplier_Name ON Supplier (Name);
                
           -- Tạo bảng Product
            CREATE TABLE IF NOT EXISTS Product (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                Code            TEXT    NOT NULL UNIQUE, -- Mã hàng, dùng cho Upsert

                TenHangHoa      TEXT,   -- Tên hàng hóa
                MaHang          TEXT,   -- Mã hàng chi tiết
                NSX             TEXT,   -- Nhà sản xuất
                SoLuong         INTEGER,
                DVT             TEXT,   -- Đơn vị tính
                TrongLuongKg    REAL,
                PurTim          TEXT,   -- Pur tìm
                SalesNote       TEXT,

                -- Thông tin bổ sung từ Google Sheet
                GroupKhach      TEXT,   -- Cột ""Khách""
                NVMH            TEXT,   -- Cột ""NVMH""
                NYC             TEXT,   -- Cột ""NYC""
                ThongTinDayDu   TEXT,   -- Cột ""Thông tin đầy đủ""
                Ngay            TEXT    -- Lưu dạng yyyy-MM-dd (SQLite lưu TEXT)
            );

            -- Tạo index hỗ trợ tìm kiếm nhanh
            CREATE INDEX IF NOT EXISTS IX_Product_Code       ON Product (Code);
            CREATE INDEX IF NOT EXISTS IX_Product_TenHangHoa ON Product (TenHangHoa);

            CREATE TABLE IF NOT EXISTS ProductSupplier (
                Id              INTEGER PRIMARY KEY AUTOINCREMENT,
                ProductId       INTEGER NOT NULL,
                SupplierId      INTEGER NOT NULL,

                -- dữ liệu báo giá / nguồn
                SourceLabel     TEXT,        -- ""Sup1"", ""Sup2"", ""WeChat"", ""Taobao"", ""Alibaba""... tuỳ bạn
                VND             REAL,
                RMB             REAL,
                Kg              REAL,
                TimeText        TEXT,        -- chuỗi ""Time"" từ sheet
                Note            TEXT,        -- ""Thông tin"" từ sheet

                -- quản trị & ưu tiên
                IsPreferred     INTEGER DEFAULT 0,  -- 1: ưu tiên dùng
                ValidFrom       TEXT,               -- yyyy-MM-dd (hoặc datetime ISO)
                ValidTo         TEXT,               -- null = còn hiệu lực
                CreatedAt       TEXT DEFAULT (datetime('now')),
                UpdatedAt       TEXT,

                FOREIGN KEY (ProductId) REFERENCES Product(Id) ON DELETE CASCADE,
                FOREIGN KEY (SupplierId) REFERENCES Supplier(Id) ON DELETE CASCADE
            );

            -- Tối ưu truy vấn
            CREATE INDEX IF NOT EXISTS IX_PS_ProductId      ON ProductSupplier (ProductId);
            CREATE INDEX IF NOT EXISTS IX_PS_SupplierId     ON ProductSupplier (SupplierId);
            CREATE INDEX IF NOT EXISTS IX_PS_ProductSupplier ON ProductSupplier (ProductId, SupplierId);
            CREATE INDEX IF NOT EXISTS IX_PS_Validity       ON ProductSupplier (ProductId, IsPreferred, ValidTo);

            -- Users
            CREATE TABLE IF NOT EXISTS [User] (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Username TEXT NOT NULL UNIQUE,
                PasswordHash TEXT NOT NULL,
                PasswordSalt TEXT NOT NULL,
                FullName TEXT,
                IsActive INTEGER NOT NULL DEFAULT 1,
                CreatedAt TEXT DEFAULT (datetime('now'))
            );

            -- Roles
            CREATE TABLE IF NOT EXISTS [Role] (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );

            -- UserRoles (N-N)
            CREATE TABLE IF NOT EXISTS [UserRole] (
                UserId INTEGER NOT NULL,
                RoleId INTEGER NOT NULL,
                PRIMARY KEY (UserId, RoleId),
                FOREIGN KEY(UserId) REFERENCES [User](Id) ON DELETE CASCADE,
                FOREIGN KEY(RoleId) REFERENCES [Role](Id) ON DELETE CASCADE
            );

            -- Seed vai trò (nếu thiếu)
            INSERT OR IGNORE INTO [Role](Name) VALUES ('ADMIN'), ('SALES'), ('SEEKER');

            -- Seed admin mặc định (username: admin / password: admin123) nếu chưa có
            -- Lưu ý: hash/salt sẽ được set ở bước seed bằng code C#, không seed trực tiếp SQL cho phần này

                
        ";

            command.ExecuteNonQuery();
            EnsureAdminSeed(connectionString);
        }

        private static void EnsureAdminSeed(string cs)
        {
            using var conn = new SQLiteConnection(cs);
            conn.Open();

            // đã có admin?
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT COUNT(*) FROM [User] WHERE Username='admin'";
                var count = Convert.ToInt32((long)cmd.ExecuteScalar());
                if (count > 0) return;
            }

            // tạo admin/admin123
            PasswordHelper.CreatePasswordHash("admin123", out var hash, out var salt);

            int userId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = @"INSERT INTO [User](Username, PasswordHash, PasswordSalt, FullName, IsActive)
                            VALUES ('admin', @ph, @ps, 'Administrator', 1);
                            SELECT last_insert_rowid();";
                cmd.Parameters.AddWithValue("@ph", hash);
                cmd.Parameters.AddWithValue("@ps", salt);
                userId = Convert.ToInt32((long)cmd.ExecuteScalar());
            }

            // gán role ADMIN
            int roleId;
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "SELECT Id FROM [Role] WHERE Name='ADMIN' LIMIT 1";
                roleId = Convert.ToInt32((long)cmd.ExecuteScalar());
            }
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandText = "INSERT OR IGNORE INTO [UserRole](UserId, RoleId) VALUES (@u, @r)";
                cmd.Parameters.AddWithValue("@u", userId);
                cmd.Parameters.AddWithValue("@r", roleId);
                cmd.ExecuteNonQuery();
            }
        }

    }
}
