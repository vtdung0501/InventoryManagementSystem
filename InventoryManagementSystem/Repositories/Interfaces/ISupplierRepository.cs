using System.Collections.Generic;

namespace InventoryManagementSystem.Repositories.Interfaces
{
    public interface ISupplierRepository
    {
        Supplier GetOrCreateByCodeOrName(string? maNcc, string name);
        Supplier? GetById(int id);
        List<Supplier> GetAll();
    }
}
