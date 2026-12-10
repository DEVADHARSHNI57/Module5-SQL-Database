namespace ProductCatalog.API.DTOs
{
    public class CustomerOrderReportDTO
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public int OrderCount { get; set; }
        public decimal TotalAmount { get; set; }
        public decimal AverageOrderAmount { get; set; }
        public decimal HighestOrderAmount { get; set; }
    }
}
