namespace Northwind.ViewModel.Report
{
    public class ReportRequestDto
    {
        public string GroupBy { get; set; } = "byMonth"; // byMonth, byProduct, byCategory, byCustomer, byEmployee
        public int? Year { get; set; } = DateTime.UtcNow.Year;
        public DateTime StartDate { get; set; } = new DateTime(DateTime.UtcNow.Year, 1, 1);
        public DateTime EndDate { get; set; } = DateTime.UtcNow.AddDays(1);
    }
}

