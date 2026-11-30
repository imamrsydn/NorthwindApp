namespace Northwind.ViewModel.Dashboard
{
    public class DashboardSummaryDto
    {
        public int TotalProducts { get; set; }
        public int ActiveProducts { get; set; }
        public int TotalActiveCustomers { get; set; }
        public int TotalEmployees { get; set; }

        public OrderSummaryDto OrderSummary { get; set; } = new OrderSummaryDto();
        public OrderSummaryDto LatestOrderSummary { get; set; } = new OrderSummaryDto();
        public List<MonthlySalesDto> MonthlySales { get; set; } = [];
        public List<RecentOrderDto> RecentOrders { get; set; } = [];
        public List<TopProductDto> TopProducts { get; set; } = [];
        public List<TopCustomerDto> TopCustomers { get; set; } = [];
        public List<OverdueOrderDto> OverdueOrders { get; set; } = [];
        public List<SimpleProductDto> LowStockProducts { get; set; } = [];
    }
}