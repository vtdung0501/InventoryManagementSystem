using InventoryManagementSystem.Model;
using System.Collections.Generic;

namespace InventoryManagementSystem.Repositories.Interfaces
{
    public interface IProductSupplierRepository
    {
        int AddOffer(ProductSupplier offer);
        List<ProductSupplier> GetOffers(int productId);

        // ⬅️ Thêm mới
        void DeleteOffersByProductId(int productId);

        // (tuỳ chọn giữ lại)
        ProductSupplier? GetPreferredOffer(int productId);
        ProductSupplier? GetCheapestOffer(int productId);
    }
}
