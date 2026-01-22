using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class Company
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;

        public string GSTIN { get; set; } = string.Empty;

        // GST calculation साठी compulsory
        public int StateCode { get; set; }
    }

}
