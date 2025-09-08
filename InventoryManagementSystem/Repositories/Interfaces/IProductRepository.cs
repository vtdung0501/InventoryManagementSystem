public interface IProductRepository
{
    void Upsert(Product product);
    void Delete(int id);
    Product GetById(int id);
    List<Product> GetAll();
    Product GetByCode(string code);
    Product? GetByProductCode(string productCode);
}
