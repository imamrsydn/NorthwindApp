using Northwind.Provider.Interfaces;
using Northwind.Repository.Interfaces;
using Northwind.ViewModel.Auth;
using Northwind.ViewModel.Report;

namespace Northwind.Provider.Implementations
{
    public class ReportProvider : IReportProvider
    {
        private readonly IReportRepository _repo;

        public ReportProvider(IReportRepository repo) { _repo = repo; }

        public async Task<ApiResponse<List<SalesReportDto>>> GetSalesByGroupAsync(string groupBy, int? year, DateTime start, DateTime end)
        {
            List<Tuple<string, int, decimal>> data = groupBy.ToLower() switch
            {
                "bymonth" => await _repo.GetSalesByMonthAsync(year ?? DateTime.UtcNow.Year),
                "byproduct" => await _repo.GetSalesByProductAsync(start, end),
                "bycategory" => await _repo.GetSalesByCategoryAsync(start, end),
                "bycustomer" => await _repo.GetSalesByCustomerAsync(start, end),
                "byemployee" => await _repo.GetSalesByEmployeeAsync(start, end),
                _ => await _repo.GetSalesByMonthAsync(DateTime.UtcNow.Year)
            };

            var res = data.Select(x => new SalesReportDto
            {
                GroupKey = x.Item1,
                TotalOrders = x.Item2,
                TotalSalesAmount = Math.Round(x.Item3, 2)
            }).ToList();

            return ApiResponse<List<SalesReportDto>>.SuccessResult(res);
        }
    }
}