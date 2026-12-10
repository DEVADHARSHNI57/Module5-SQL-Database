using ProductCatalog.API.Models;

namespace ProductCatalog.API.IRepository
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int id);
        Task AddAsync(Product product);
        Task SaveChangesAsync();

    }
}
