namespace Northwind.Repository.Interfaces
{
    public interface IReportRepository
    {
        Task<List<Tuple<string, int, decimal>>> GetSalesByMonthAsync(DateTime start, DateTime end);
        Task<List<Tuple<string, int, decimal>>> GetSalesByProductAsync(DateTime start, DateTime end);
        Task<List<Tuple<string, int, decimal>>> GetSalesByCategoryAsync(DateTime start, DateTime end);
        Task<List<Tuple<string, int, decimal>>> GetSalesByCustomerAsync(DateTime start, DateTime end);
        Task<List<Tuple<string, int, decimal>>> GetSalesByEmployeeAsync(DateTime start, DateTime end);
    }
}