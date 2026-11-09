using System;
using System.Collections.Generic;
using System.Text;

namespace Northwind.ViewModel.Dashboard
{
    public class SimpleProductDto
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int UnitsInStock { get; set; }
        public int UnitsOnOrder { get; set; }
        public decimal UnitPrice { get; set; }
        public int ReorderLevel { get; set; }
        public bool Discontinued { get; set; }
    }
}
