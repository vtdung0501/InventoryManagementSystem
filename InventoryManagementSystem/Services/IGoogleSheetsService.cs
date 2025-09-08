namespace InventoryManagementSystem.Services
{
    // IGoogleSheetsService.cs
    public interface IGoogleSheetsService
    {
        Task<IList<GoogleSheetRow>> ReadRowsAsync();

        // NEW: map Code -> rowIndex (1-based, theo sheet)
        Task<Dictionary<string, int>> GetCodeToRowMapAsync();

        // NEW: cập nhật 1 dòng theo rowIndex
        Task UpdateRowAsync(int rowIndex, GoogleSheetRow row);

        // NEW: append 1 dòng mới cuối sheet
        Task AppendRowAsync(GoogleSheetRow row);

        // NEW: Xoá hẳn 1 dòng trên Google Sheet theo Code
        Task<bool> DeleteProductByCodeAsync(string code);
    }


}