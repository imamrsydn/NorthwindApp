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

        public async Task<ApiResponse<List<SalesReportDto>>> GetSalesByGroupAsync(ReportRequestDto request)
        {
            List<Tuple<string, int, decimal>> data = request.GroupBy.ToLower() switch
            {
                "bymonth" => await _repo.GetSalesByMonthAsync(request.StartDate, request.EndDate),
                "byproduct" => await _repo.GetSalesByProductAsync(request.StartDate, request.EndDate),
                "bycategory" => await _repo.GetSalesByCategoryAsync(request.StartDate, request.EndDate),
                "bycustomer" => await _repo.GetSalesByCustomerAsync(request.StartDate, request.EndDate),
                "byemployee" => await _repo.GetSalesByEmployeeAsync(request.StartDate, request.EndDate),
                _ => await _repo.GetSalesByMonthAsync(request.StartDate, request.EndDate)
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