namespace InventoryManagementSystem
{
    public class AppSettings
    {
        public string SheetId { get; set; } = string.Empty;
        public string Range { get; set; } = "A2:AB30000";
        public GoogleSheetsSettings GoogleSheets { get; set; } = new();
    }

    public class GoogleSheetsSettings
    {
        public string CredentialsPath { get; set; } = "credentials.json";
    }
}
