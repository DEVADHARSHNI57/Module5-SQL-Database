using ProductCatalog.API.DTOs;

namespace ProductCatalog.API.Services
{
    public interface ISqlReportService
    {
        Task<IEnumerable<CustomerOrderReportDTO>> GetCustomerOrderReportAsync();

        Task<IEnumerable<CustomerOrderReportDTO>> GetCustomerOrderLeftReportAsync();
    }
}
