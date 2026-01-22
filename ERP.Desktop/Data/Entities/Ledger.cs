using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class Ledger
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string LedgerType { get; set; }
        // Asset, Liability, Income, Expense
    }

}
