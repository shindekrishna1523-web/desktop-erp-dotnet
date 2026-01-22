using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class Item
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string HSN { get; set; }
        public decimal GSTPercent { get; set; }
        public decimal Rate { get; set; }
        public decimal StockQty { get; set; }
    }

}
