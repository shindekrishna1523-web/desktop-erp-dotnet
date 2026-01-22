//using ERP.Desktop.Data;
//using ERP.Desktop.Data.DTOs;
//using ERP.Desktop.DTOs;
//using System.Linq;

//namespace ERP.Desktop.ViewModels
//{
//    public class GSTReportViewModel
//    {
//        public GSTReportDto Report { get; set; }

//        public GSTReportViewModel(ERPDbContext context)
//        {
//            Report = new GSTReportDto
//            {
//                TotalTaxable = context.SalesInvoiceItems.Sum(x => x.TaxableAmount),
//                CGST = context.SalesInvoiceItems.Sum(x => x.CGST),
//                SGST = context.SalesInvoiceItems.Sum(x => x.SGST),
//                IGST = context.SalesInvoiceItems.Sum(x => x.IGST)
//            };
//        }
//    }
//}

using ERP.Desktop.Data;
using System.Linq;

namespace ERP.Desktop.ViewModels
{
    public class GSTReportViewModel : BaseViewModel
    {
        private readonly ERPDbContext _context;

        // ✅ NEW CONSTRUCTOR
        public GSTReportViewModel(ERPDbContext context)
        {
            _context = context;
            Load();
        }

        public decimal TotalTaxable { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal IGST { get; set; }

        private void Load()
        {
            TotalTaxable = _context.SalesInvoiceItems.Sum(x => x.TaxableAmount);
            CGST = _context.SalesInvoiceItems.Sum(x => x.CGST);
            SGST = _context.SalesInvoiceItems.Sum(x => x.SGST);
            IGST = _context.SalesInvoiceItems.Sum(x => x.IGST);
        }
    }
}
