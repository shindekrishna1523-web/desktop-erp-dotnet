using ERP.Desktop.Data;
using ERP.Desktop.Data.DTOs;
using ERP.Desktop.DTOs;
using System.Collections.Generic;
using System.Linq;

namespace ERP.Desktop.ViewModels
{
    public class OutstandingReportViewModel
    {
        public List<OutstandingDto> Data { get; set; }

        public OutstandingReportViewModel(ERPDbContext context)
        {
            Data = context.LedgerEntries
                .GroupBy(x => x.LedgerId)
                .Select(g => new OutstandingDto
                {
                    LedgerId = g.Key,
                    Balance = g.Sum(x => x.Debit - x.Credit)
                }).ToList();
        }
    }
}
