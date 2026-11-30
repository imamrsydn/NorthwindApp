using Northwind.DbAccess.Models;
using Northwind.Provider.Interfaces;
using Northwind.Repository.Interfaces;
using Northwind.ViewModel.Auth;
using Northwind.ViewModel.Dashboard;

namespace Northwind.Provider.Implementations
{
    public class DashboardProvider : IDashboardProvider
    {
        private readonly IDashboardRepository _dashboardRepository;
        private readonly IUserRepository _userRepository;

        public DashboardProvider(IDashboardRepository dashboardRepository, IUserRepository userRepository)
        {
            _dashboardRepository = dashboardRepository;
            _userRepository = userRepository;
        }

        public async Task<ApiResponse<DashboardSummaryDto>> GetDashboardSummaryAsync(DateTime? date, string? username, char mode)
        {
            DateTime? latestDate;
            if (date.HasValue)
            {
                latestDate = date.Value.AddMonths(-1);
            }
            else
            {
                latestDate = null;
            }

            var user = await _userRepository.GetByUsernameAsync(username ?? "Administrator");
            var topProdData = await _dashboardRepository.GetTopProductsAsync(5, date, mode);
            var topCustData = await _dashboardRepository.GetTopCustomersAsync(5, date, mode);
            var overdueData = await _dashboardRepository.GetOverdueOrdersAsync(date, user?.CustomerId, user?.EmployeeId ?? 0, mode);
            var orderSummary = await _dashboardRepository.GetOrderSummaryAsync(date, user?.EmployeeId ?? 0, user?.CustomerId, mode);
            var latestOrderSummary = await _dashboardRepository.GetOrderSummaryAsync(latestDate, user?.EmployeeId ?? 0, user?.CustomerId, mode);
            var today = DateTime.UtcNow;

            var summary = new DashboardSummaryDto
            {
                TotalProducts = await _dashboardRepository.GetTotalProductsAsync(),
                ActiveProducts = await _dashboardRepository.GetActiveProductsAsync(),
                TotalActiveCustomers = await _dashboardRepository.GetTotalActiveCustomersAsync(date),
                TotalEmployees = await _dashboardRepository.GetTotalEmployeesAsync(),

                OrderSummary = orderSummary,
                LatestOrderSummary = latestOrderSummary,
                MonthlySales = await _dashboardRepository.GetMonthlySalesAsync(date, user?.CustomerId, user?.EmployeeId ?? 0, mode),
                RecentOrders = await _dashboardRepository.GetRecentOrder(),
                TopProducts = topProdData.Select(x => new TopProductDto
                {
                    ProductId = x.Item1,
                    ProductName = x.Item2,
                    QuantitySold = x.Item3,
                    TotalRevenue = Math.Round(x.Item4, 2)
                }).ToList(),
                TopCustomers = topCustData.Select(x => new TopCustomerDto
                {
                    CustomerId = x.Item1,
                    CompanyName = x.Item2,
                    RepeatOrderCount = x.Item3,
                    TotalSpent = Math.Round(x.Item4, 2)
                }).ToList(),
                OverdueOrders = overdueData.Select(o => new OverdueOrderDto
                {
                    OrderId = o.OrderId,
                    CustomerName = o.Customer?.CompanyName ?? string.Empty,
                    OrderDate = o.OrderDate,
                    RequiredDate = o.RequiredDate,
                    DaysOverdue = o.RequiredDate.HasValue ? (today - o.RequiredDate.Value).Days : 0
                }).ToList(),
                LowStockProducts = await _dashboardRepository.GetLowStockProductsAsnc()
            };

            return ApiResponse<DashboardSummaryDto>.SuccessResult(summary);
        }

        private static string CustomerCategory(Customer c, List<string> top10IdsIn3Months)
        {
            if (c.Orders == null || c.Orders.Count == 0)
                return "Never Purchased";

            var lastOrderDate = c.Orders.Max(o => o.OrderDate);
            var threeMonthsAgo = DateTime.UtcNow.AddMonths(-3);

            if (lastOrderDate == null || lastOrderDate <= threeMonthsAgo)
                return "InActive";

            var ordersIn3Months = c.Orders.Where(o => o.OrderDate >= threeMonthsAgo).ToList();
            decimal totalSpent3Months = ordersIn3Months
                .SelectMany(o => o.OrderDetails)
                .Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount));

            decimal avgMonthly = totalSpent3Months / 3;

            // Rule VIP: Rata-rata Total Transaksi >= $2000/bulan ATAU Top 10 customer
            if (avgMonthly >= 2000 || top10IdsIn3Months.Contains(c.CustomerId))
                return "VIP";

            // Rule Distributor: Min 2 transaksi dalam 3 bulan terakhir & avg/bulan antara $500 - $1000
            if (ordersIn3Months.Count >= 2 && avgMonthly >= 500 && avgMonthly <= 1000)
                return "Distributor";

            return "Regular";
        }

    }
}