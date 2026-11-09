using System;
using System.Collections.Generic;
using System.Text;

namespace Northwind.ViewModel.Dashboard
{
    public class MonthlySalesDto
    {
        public int Year { get; set; }
        public int Month { get; set; }
        public decimal TotalSales { get; set; }
    }
}
