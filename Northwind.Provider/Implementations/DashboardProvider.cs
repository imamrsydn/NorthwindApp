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
                TotalCustomers = await _dashboardRepository.GetTotalCustomersAsync(),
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
    }
}