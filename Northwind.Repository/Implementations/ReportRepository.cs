using Microsoft.EntityFrameworkCore;
using Northwind.DbAccess.Models;
using Northwind.Repository.Interfaces;

namespace Northwind.Repository.Implementations
{
    public class ReportRepository : IReportRepository
    {
        private readonly NorthwindContext _context;

        public ReportRepository(NorthwindContext context) { _context = context; }

        public async Task<List<Tuple<string, int, decimal>>> GetSalesByMonthAsync(DateTime start, DateTime end)
        {
            var data = await _context.Orders
            .Where(o => o.OrderDate >= start && o.OrderDate <= end)
            .GroupBy(o => new
            {
                Year = o.OrderDate!.Value.Year,
                Month = o.OrderDate!.Value.Month
            })
            .Select(g => new
            {
                Year = g.Key.Year,
                Month = g.Key.Month,
                OrderCount = g.Count(),
                TotalSales = g.SelectMany(o => o.OrderDetails)
                    .Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
            })
            .OrderBy(x => x.Year)
            .ThenBy(x => x.Month)
            .ToListAsync();

            return data.Select(x => Tuple.Create($"{x.Year}-{x.Month}", x.OrderCount, x.TotalSales)).ToList();
        }

        public async Task<List<Tuple<string, int, decimal>>> GetSalesByProductAsync(DateTime start, DateTime end)
        {
            var data = await _context.OrderDetails
                .Include(od => od.Product)
                .Include(od => od.Order)
                .Where(o => o.Order.OrderDate >= start && o.Order.OrderDate <= end)
                .GroupBy(od => od.Product.ProductName)
                .Select(g => new
                {
                    ProductName = g.Key,
                    OrderCount = g.Sum(od => od.Quantity),
                    TotalSales = g.Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderByDescending(x => x.TotalSales)
                .ToListAsync();

            return data.Select(x => Tuple.Create(x.ProductName, x.OrderCount, x.TotalSales)).ToList();
        }

        public async Task<List<Tuple<string, int, decimal>>> GetSalesByCategoryAsync(DateTime start, DateTime end)
        {
            var data = await _context.OrderDetails
                .Include(od => od.Product).ThenInclude(p => p.Category)
                .Include(od => od.Order)
                .Where(o => o.Order.OrderDate >= start && o.Order.OrderDate <= end)
                .GroupBy(od => od.Product.Category.CategoryName)
                .Select(g => new
                {
                    CategoryName = g.Key,
                    OrderCount = g.Sum(od => od.Quantity),
                    TotalSales = g.Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderByDescending(x => x.TotalSales)
                .ToListAsync();

            return data.Select(x => Tuple.Create(x.CategoryName, x.OrderCount, x.TotalSales)).ToList();
        }

        public async Task<List<Tuple<string, int, decimal>>> GetSalesByCustomerAsync(DateTime start, DateTime end)
        {
            var data = await _context.Orders
                .Where(o => o.CustomerId != null && o.OrderDate >= start && o.OrderDate <= end)
                .Include(o => o.Customer)
                .Include(o => o.OrderDetails)
                .GroupBy(o => o.Customer.CompanyName)
                .Select(g => new
                {
                    CompanyName = g.Key,
                    OrderCount = g.Count(),
                    TotalSales = g.SelectMany(o => o.OrderDetails).Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderByDescending(x => x.TotalSales)
                .ToListAsync();

            return data.Select(x => Tuple.Create(x.CompanyName, x.OrderCount, x.TotalSales)).ToList();
        }

        public async Task<List<Tuple<string, int, decimal>>> GetSalesByEmployeeAsync(DateTime start, DateTime end)
        {
            var data = await _context.Orders
                .Where(o => o.EmployeeId != null && o.OrderDate >= start && o.OrderDate <= end)
                .Include(o => o.Employee)
                .Include(o => o.OrderDetails)
                .GroupBy(o => o.Employee.FirstName + " " + o.Employee.LastName)
                .Select(g => new
                {
                    EmployeeName = g.Key,
                    OrderCount = g.Count(),
                    TotalSales = g.SelectMany(o => o.OrderDetails).Sum(od => od.UnitPrice * od.Quantity * (decimal)(1 - od.Discount))
                })
                .OrderByDescending(x => x.TotalSales)
                .ToListAsync();

            return data.Select(x => Tuple.Create(x.EmployeeName, x.OrderCount, x.TotalSales)).ToList();
        }
    }
}