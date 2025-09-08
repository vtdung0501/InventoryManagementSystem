using InventoryManagementSystem.Data;
using InventoryManagementSystem.Repositories.Implementations;
using InventoryManagementSystem.Repositories.Interfaces;
using InventoryManagementSystem.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using System.Data.SQLite;
using InventoryManagementSystem.Services;

namespace InventoryManagementSystem
{
    internal static class Program
    {
        private static IHost? _host;

        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.SetHighDpiMode(HighDpiMode.SystemAware);

            try
            {
                // 1) Đọc cấu hình & tạo DB nếu chưa có
                var config = BuildConfiguration();
                var connectionString = config.GetConnectionString("SQLiteConnection")!;
                DbInitializer.InitializeDatabase(connectionString); // nên có seed admin ở đây

                // 2) Khởi tạo Host + DI
                _host = CreateHostBuilder(config).Build();

                // 3) Mở LoginForm trước, đăng nhập OK mới vào Form1
                using (var scope = _host.Services.CreateScope())
                {
                    var sp = scope.ServiceProvider;

                    var login = sp.GetRequiredService<LoginForm>();
                    var dlg = login.ShowDialog();
                    if (dlg != DialogResult.OK)
                        return; // thoát nếu không đăng nhập

                    var mainForm = sp.GetRequiredService<Form1>();
                    Application.Run(mainForm);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Lỗi khởi động ứng dụng: {ex.Message}\n\nChi tiết: {ex.InnerException?.Message}",
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }

        private static IConfiguration BuildConfiguration()
        {
            return new ConfigurationBuilder()
                .SetBasePath(Directory.GetCurrentDirectory())
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
        }

        public static IHostBuilder CreateHostBuilder(IConfiguration configuration)
        {
            return Host.CreateDefaultBuilder()
                .ConfigureServices((context, services) =>
                {
                    // Config binding
                    services.Configure<AppSettings>(configuration.GetSection("AppSettings"));
                    services.AddSingleton(configuration);

                    // ========== Repositories ==========
                    services.AddSingleton<IProductRepository, ProductRepository>();
                    services.AddSingleton<ISupplierRepository, SupplierRepository>();
                    services.AddSingleton<IProductSupplierRepository, ProductSupplierRepository>();

                    // Repo + dịch vụ cho đăng nhập/phân quyền
                    services.AddSingleton<IUserRepository, UserRepository>();
                    services.AddSingleton<IAuthService, AuthService>();

                    // ========== Services ==========
                    services.AddSingleton<IGoogleSheetsService, GoogleSheetsService>();
                    services.AddSingleton<IInventoryService, InventoryService>();
                    services.AddTransient<ManageUserForm>();
                    services.AddTransient<NewUserDialog>();
                    services.AddTransient<ResetPasswordDialog>();

                    // ========== Forms ==========
                    services.AddTransient<LoginForm>(); // mở trước
                    services.AddTransient<Form1>();     // form chính
                });
        }

        public static T GetService<T>() where T : notnull
        {
            if (_host == null)
                throw new InvalidOperationException("Host is not initialized");

            return _host.Services.GetRequiredService<T>();
        }
    }
}
