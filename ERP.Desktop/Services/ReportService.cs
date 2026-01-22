using ERP.Desktop.Data;
using ERP.Desktop.Data.DTOs;
using ERP.Desktop.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Desktop.Services
{
    public class ReportService
    {
        private readonly ERPDbContext _context;

        public ReportService(ERPDbContext context)
        {
            _context = context;
        }

        public List<OutstandingDto> GetOutstandingReport()
        {
            return _context.LedgerEntries
                .GroupBy(x => x.LedgerId)
                .Select(g => new OutstandingDto
                {
                    LedgerId = g.Key,
                    Balance = g.Sum(x => x.Debit - x.Credit)
                })
                .ToList();
        }
        public List<SalesReportDto> GetSalesReport()
        {
            return _context.SalesInvoices
                .Where(x => !x.IsCancelled)
                .Select(x => new SalesReportDto
                {
                    InvoiceId = x.Id,
                    Date = x.InvoiceDate,
                    PartyName = _context.Parties
                                  .Where(p => p.Id == x.PartyId)
                                  .Select(p => p.Name)
                                  .First(),
                    Amount = x.TotalAmount
                }).ToList();
        }
        public GSTReportDto GetGSTReport()
        {
            return new GSTReportDto
            {
                TotalTaxable = _context.SalesInvoiceItems.Sum(x => x.TaxableAmount),
                CGST = _context.SalesInvoiceItems.Sum(x => x.CGST),
                SGST = _context.SalesInvoiceItems.Sum(x => x.SGST),
                IGST = _context.SalesInvoiceItems.Sum(x => x.IGST)
            };
        }
    }
}
