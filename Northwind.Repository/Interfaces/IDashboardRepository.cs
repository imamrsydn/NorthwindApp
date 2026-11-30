using Northwind.DbAccess.Models;
using Northwind.ViewModel.Dashboard;

namespace Northwind.Repository.Interfaces
{
    public interface IDashboardRepository
    {
        Task<int> GetTotalProductsAsync();
        Task<int> GetActiveProductsAsync();
        Task<int> GetTotalActiveCustomersAsync(DateTime? date);
        Task<int> GetTotalEmployeesAsync();
        Task<int> GetTotalOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<int> GetPendingOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<int> GetShippedOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<decimal> GetTotalSalesAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<int> GetTotalOverdueOrderAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<List<Tuple<int, string, int, decimal>>> GetTopProductsAsync(int limit, DateTime? date, char mode);
        Task<List<Tuple<string, string, int, decimal>>> GetTopCustomersAsync(int limit, DateTime? date, char mode);
        Task<List<Order>> GetOverdueOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<List<MonthlySalesDto>> GetMonthlySalesAsync(DateTime? date, string? customerId, int employeeId, char mode);
        Task<List<RecentOrderDto>> GetRecentOrder();
        Task<List<SimpleProductDto>> GetLowStockProductsAsnc();
        Task<OrderSummaryDto> GetOrderSummaryAsync(DateTime? date, int employeeId, string? customerId, char mode);
    }
}