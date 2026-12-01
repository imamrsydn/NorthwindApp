using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Northwind.Provider.Interfaces;
using Northwind.ViewModel.Report;

namespace Noerthwind.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    //[Authorize(Roles = "SuperAdmin")] // Khusus SuperAdmin
    public class ReportsController : ControllerBase
    {
        private readonly IReportProvider _reportProvider;

        public ReportsController(IReportProvider reportProvider)
        {
            _reportProvider = reportProvider;
        }

        // groupBy options: byMonth, byProduct, byCategory, byCustomer, byEmployee
        [HttpGet("sales")]
        public async Task<IActionResult> GetSalesReport([FromQuery] ReportRequestDto request)
        {
            var result = await _reportProvider.GetSalesByGroupAsync(request.GroupBy, request.Year, request.StartDate, request.EndDate);
            return Ok(result);
        }
    }
}