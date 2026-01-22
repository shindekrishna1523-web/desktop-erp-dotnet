using System;

namespace ERP.Desktop.DTOs
{
    public class SalesReportDto
    {
        public int InvoiceId { get; set; }
        public DateTime Date { get; set; }
        public string? PartyName { get; set; }
        public decimal Amount { get; set; }
    }
}
