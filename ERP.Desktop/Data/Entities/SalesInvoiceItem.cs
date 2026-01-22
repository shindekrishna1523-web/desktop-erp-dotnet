using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using ERP.Desktop.Data.Entities;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class SalesInvoiceItem
    {
        public int Id { get; set; }
        public int SalesInvoiceId { get; set; }

        // 🔥 NEW
        public Item Item { get; set; }
        public int ItemId { get; set; }

        public decimal Qty { get; set; }
        public decimal Rate { get; set; }

        public decimal TaxableAmount { get; set; }
        public decimal CGST { get; set; }
        public decimal SGST { get; set; }
        public decimal IGST { get; set; }
    }
}