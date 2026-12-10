using Microsoft.Data.SqlClient;
using ProductCatalog.API.DTOs;

namespace ProductCatalog.API.Services
{
    public class SqlReportService : ISqlReportService
    {
        private readonly string _connectionString;

        public SqlReportService(IConfiguration configuration)
        {
            _connectionString = configuration.GetConnectionString("DefaultConnection") ?? string.Empty;
        }

        public async Task<IEnumerable<CustomerOrderReportDTO>> GetCustomerOrderReportAsync()
        {
            const string query = @"
SELECT c.Id AS CustomerId,
       c.Name AS CustomerName,
       COUNT(o.Id) AS OrderCount,
       ISNULL(SUM(o.TotalAmount), 0) AS TotalAmount,
       ISNULL(AVG(o.TotalAmount), 0) AS AverageOrderAmount,
       ISNULL(MAX(o.TotalAmount), 0) AS HighestOrderAmount
FROM Customers c
INNER JOIN Orders o ON o.CustomerId = c.Id
GROUP BY c.Id, c.Name
ORDER BY TotalAmount DESC;";

            return await ExecuteAsync(query);
        }

        public async Task<IEnumerable<CustomerOrderReportDTO>> GetCustomerOrderLeftReportAsync()
        {
            const string query = @"
SELECT c.Id AS CustomerId,
       c.Name AS CustomerName,
       COUNT(o.Id) AS OrderCount,
       ISNULL(SUM(o.TotalAmount), 0) AS TotalAmount,
       ISNULL(AVG(o.TotalAmount), 0) AS AverageOrderAmount,
       ISNULL(MAX(o.TotalAmount), 0) AS HighestOrderAmount
FROM Customers c
LEFT JOIN Orders o ON o.CustomerId = c.Id
GROUP BY c.Id, c.Name
ORDER BY TotalAmount DESC;";

            return await ExecuteAsync(query);
        }

        private async Task<IEnumerable<CustomerOrderReportDTO>> ExecuteAsync(string query)
        {
            var report = new List<CustomerOrderReportDTO>();

            await using var connection = new SqlConnection(_connectionString);
            await using var command = new SqlCommand(query, connection);

            await connection.OpenAsync();
            await using var reader = await command.ExecuteReaderAsync();

            while (await reader.ReadAsync())
            {
                report.Add(new CustomerOrderReportDTO
                {
                    CustomerId = reader.GetInt32(0),
                    CustomerName = reader.GetString(1),
                    OrderCount = reader.GetInt32(2),
                    TotalAmount = reader.GetDecimal(3),
                    AverageOrderAmount = reader.GetDecimal(4),
                    HighestOrderAmount = reader.GetDecimal(5)
                });
            }

            return report;
        }
    }
}
