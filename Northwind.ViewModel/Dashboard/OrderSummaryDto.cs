using System;
using System.Collections.Generic;
using System.Text;

namespace Northwind.ViewModel.Dashboard
{
    public class OrderSummaryDto
    {
        public int TotalOrders { get; set; }
        public int ShippedOrders { get; set; }
        public int PendingOrders { get; set; }
        public int OverdueOrders { get; set; }
        public decimal TotalSales { get; set; }
    }
}
