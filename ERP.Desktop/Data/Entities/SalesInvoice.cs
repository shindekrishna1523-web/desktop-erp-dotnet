using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class SalesInvoice
    {
        public int Id { get; set; }
        public DateTime InvoiceDate { get; set; }
        public int PartyId { get; set; }
        public Party Party { get; set; }
        public decimal TotalAmount { get; set; }
        public bool IsCancelled { get; set; }
    }

}
