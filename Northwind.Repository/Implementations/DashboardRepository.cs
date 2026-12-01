using Microsoft.EntityFrameworkCore;
using Northwind.DbAccess.Models;
using Northwind.Repository.Interfaces;
using Northwind.ViewModel.Dashboard;

namespace Northwind.Repository.Implementations
{
    public class DashboardRepository : IDashboardRepository
    {
        private readonly NorthwindContext _context;

        public DashboardRepository(NorthwindContext context)
        {
            _context = context;
        }

        public async Task<int> GetTotalProductsAsync() => await _context.Products.CountAsync();
        public async Task<int> GetActiveProductsAsync() => await _context.Products.CountAsync(p => !p.Discontinued);
        public async Task<int> GetTotalActiveCustomersAsync(DateTime? date)
        {
            var refDate = date ?? DateTime.UtcNow;
            var threeMonthsAgo = refDate.AddMonths(-3);

            return await _context.Customers
                .Include(c => c.Orders)
                .Where(c => c.Orders.Any(o => o.OrderDate >= threeMonthsAgo))
                .CountAsync();
        }
        public async Task<int> GetTotalEmployeesAsync() => await _context.Employees.CountAsync();
        public async Task<int> GetTotalOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            return await GetFilteredOrders(date, customerId, employeeId, mode).CountAsync();
        }
        public async Task<int> GetPendingOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            return await GetFilteredOrders(date, customerId, employeeId, mode)
                .CountAsync(o => o.ShippedDate == null);
        }
        public async Task<int> GetShippedOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            return await GetFilteredOrders(date, customerId, employeeId, mode)
                .CountAsync(o => o.ShippedDate != null);
        }
        public async Task<int> GetTotalOverdueOrderAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            var limitDate = DateTime.UtcNow.AddDays(-3);
            return await GetFilteredOrders(date, customerId, employeeId, mode)
                .CountAsync(o => o.ShippedDate == null && o.RequiredDate.HasValue && o.RequiredDate.Value < limitDate);
        }
        public async Task<decimal> GetTotalSalesAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            return await GetFilteredOrders(date, customerId, employeeId, mode)
                .SelectMany(o => o.OrderDetails)
                .SumAsync(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount));
        }
        public async Task<List<Tuple<int, string, int, decimal>>> GetTopProductsAsync(int limit, DateTime? date, char mode)
        {
            var top = await _context.OrderDetails
                .Include(od => od.Product)
                .GroupBy(od => new { od.ProductId, od.Product.ProductName })
                .Select(g => new
                {
                    g.Key.ProductId,
                    g.Key.ProductName,
                    QtySold = g.Sum(x => x.Quantity),
                    Revenue = g.Sum(x => x.UnitPrice * x.Quantity * (decimal)(1 - x.Discount))
                })
                .OrderByDescending(x => x.QtySold)
                .Take(limit)
                .ToListAsync();

            return top.Select(x => Tuple.Create(x.ProductId, x.ProductName, (int)x.QtySold, x.Revenue)).ToList();
        }
        public async Task<List<Tuple<string, string, int, decimal>>> GetTopCustomersAsync(int limit, DateTime? date, char mode)
        {
            var top = await _context.Orders
                .Where(o => o.CustomerId != null)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .GroupBy(o => new { o.CustomerId, o.Customer.CompanyName })
                .Select(g => new
                {
                    g.Key.CustomerId,
                    g.Key.CompanyName,
                    RepeatOrders = g.Count(),
                    TotalSpent = g.SelectMany(o => o.OrderDetails).Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderByDescending(x => x.RepeatOrders)
                .Take(limit)
                .ToListAsync();

            return top.Select(x => Tuple.Create(x.CustomerId!, x.CompanyName, x.RepeatOrders, x.TotalSpent)).ToList();
        }
        public async Task<List<Order>> GetOverdueOrdersAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            // Telat lebih dari 3 hari dari tanggal seharusnya diterima customer (RequiredDate)
            var limitDate = DateTime.UtcNow.AddDays(-3);

            return await GetFilteredOrders(date, customerId, employeeId, mode)
                .Include(o => o.Customer)
                .Where(o => o.ShippedDate == null && o.RequiredDate.HasValue && o.RequiredDate.Value < limitDate)
                .ToListAsync();
        }
        public async Task<List<MonthlySalesDto>> GetMonthlySalesAsync(DateTime? date, string? customerId, int employeeId, char mode)
        {
            var query = GetFilteredOrders(date, customerId, employeeId, mode)
                .Include(o => o.OrderDetails)
                .AsQueryable();
            var monthlySales = await query
                .GroupBy(o => new { o.OrderDate.Value.Year, o.OrderDate.Value.Month })
                .Select(g => new MonthlySalesDto
                {
                    Year = g.Key.Year,
                    Month = g.Key.Month,
                    TotalSales = g.SelectMany(o => o.OrderDetails).Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderBy(x => x.Year).ThenBy(x => x.Month)
                .ToListAsync();
            return monthlySales;
        }
        public async Task<List<RecentOrderDto>> GetRecentOrder()
        {
            return await _context.Orders
                .OrderByDescending(o => o.OrderDate)
                .Take(15)
                .Select(o => new RecentOrderDto
                {
                    OrderId = o.OrderId,
                    CustomerId = o.CustomerId,
                    OrderDate = o.OrderDate
                })
                .ToListAsync();
        }
        public async Task<List<SimpleProductDto>> GetLowStockProductsAsnc()
        {
            return await _context.Products
                .Where(p => p.UnitsInStock < 10 && !p.Discontinued)
                .Select(p => new SimpleProductDto
                {
                    ProductId = p.ProductId,
                    ProductName = p.ProductName,
                    UnitsInStock = (int)p.UnitsInStock!,
                    UnitsOnOrder = (int)p.UnitsOnOrder!,
                    UnitPrice = (decimal)p.UnitPrice!,
                    ReorderLevel = (int)p.ReorderLevel!,
                    Discontinued = p.Discontinued
                })
                .ToListAsync();
        }

        // Additional method to get order summary
        public async Task<OrderSummaryDto> GetOrderSummaryAsync(DateTime? date, int employeeId, string? customerId, char mode)
        {
            var summary = new OrderSummaryDto
            {
                TotalOrders = await GetTotalOrdersAsync(date, customerId, employeeId, mode),
                ShippedOrders = await GetShippedOrdersAsync(date, customerId, employeeId, mode),
                PendingOrders = await GetPendingOrdersAsync(date, customerId, employeeId, mode),
                OverdueOrders = await GetTotalOverdueOrderAsync(date, customerId, employeeId, mode),
                TotalSales = Math.Round(await GetTotalSalesAsync(date, customerId, employeeId, mode), 2)
            };
            return summary;
        }

        // Helper method to filter orders based on optional parameters
        private IQueryable<Order> GetFilteredOrders(DateTime? date, string? customerId, int employeeId, char mode)
        {
            if (!string.IsNullOrEmpty(customerId) && employeeId != 0)
            {
                throw new ArgumentException("CustomerId dan EmployeeId tidak boleh diisi bersamaan.");
            }

            var query = _context.Orders.AsQueryable();

            if (date.HasValue)
            {
                DateTime startDate;
                DateTime endDate;
                if (char.ToUpper(mode) == 'Y')
                {
                    // Rentang 1 tahun penuh berdasarkan tahun dari date
                    startDate = new DateTime(date.Value.Year, 1, 1);
                    endDate = startDate.AddYears(1).AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else if (char.ToUpper(mode) == 'M')
                {
                    // Rentang 1 bulan penuh berdasarkan bulan & tahun dari date
                    startDate = new DateTime(date.Value.Year, date.Value.Month, 1);
                    endDate = startDate.AddMonths(1).AddHours(23).AddMinutes(59).AddSeconds(59);
                }
                else
                {
                    startDate = DateTime.MinValue;
                    endDate = DateTime.UtcNow.AddHours(23).AddMinutes(59).AddSeconds(59);
                }

                query = query.Where(o => o.OrderDate >= startDate && o.OrderDate < endDate);
            }

            if (!string.IsNullOrEmpty(customerId))
            {
                query = query.Where(o => o.CustomerId == customerId);
            }

            if (employeeId != 0)
            {
                query = query.Where(o => o.EmployeeId == employeeId);
            }

            return query;
        }
    }
}