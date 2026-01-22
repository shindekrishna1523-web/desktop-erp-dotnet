using ERP.Desktop.Data;
using ERP.Desktop.Data.DTOs;
using ERP.Desktop.DTOs;

namespace ERP.Desktop.ViewModels
{
    public class SalesReportViewModel
    {
        public List<SalesReportDto> SalesData { get; set; }

        public SalesReportViewModel(ERPDbContext context)
        {
            SalesData = context.SalesInvoices
                .Where(x => !x.IsCancelled)
                .Select(x => new SalesReportDto
                {
                    InvoiceId = x.Id,
                    Date = x.InvoiceDate,
                    PartyName = context.Parties
                        .Where(p => p.Id == x.PartyId)
                        .Select(p => p.Name)
                        .FirstOrDefault(),
                    Amount = x.TotalAmount
                }).ToList();
        }
    }
}
