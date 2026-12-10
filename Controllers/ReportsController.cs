using Microsoft.AspNetCore.Mvc;
using ProductCatalog.API.Services;

namespace ProductCatalog.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportsController : ControllerBase
    {
        private readonly ISqlReportService _reportService;

        public ReportsController(ISqlReportService reportService)
        {
            _reportService = reportService;
        }

        [HttpGet("customer-orders")]
        public async Task<IActionResult> GetCustomerOrderReport()
        {
            var report = await _reportService.GetCustomerOrderReportAsync();
            return Ok(report);
        }

        [HttpGet("customer-orders-left")]
        public async Task<IActionResult> GetCustomerOrderLeftReport()
        {
            var report = await _reportService.GetCustomerOrderLeftReportAsync();
            return Ok(report);
        }
    }
}
