using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class LedgerEntry
    {
        public int Id { get; set; }
        public int LedgerId { get; set; }
        public DateTime EntryDate { get; set; }
        public decimal Debit { get; set; }
        public decimal Credit { get; set; }
        public string? VoucherNo { get; set; }
    }

}
