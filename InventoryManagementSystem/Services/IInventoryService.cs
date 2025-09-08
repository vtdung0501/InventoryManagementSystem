
namespace InventoryManagementSystem.Services
{
    public interface IInventoryService
    {
        Task SyncFromGoogleSheetAsync();
        Task SyncToGoogleSheetAsync();

        Task SyncToGoogleSheetAsync(IEnumerable<string> codes);

        Task<bool> DeleteByCodeAsync(string code, bool deleteOnSheet = true);

    }

}