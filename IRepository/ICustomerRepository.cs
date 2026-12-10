using ProductCatalog.API.Models;

namespace ProductCatalog.API.IRepository
{
    public interface ICustomerRepository
    {
        Task<Customer?> GetByIdAsync(int id);
    }
}
