using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class Party
    {
        public int Id { get; set; }
        public string? Name { get; set; }
        public string? PartyType { get; set; }
        public string? GSTIN { get; set; }
        public int StateCode { get; set; }
        public int LedgerId { get; set; }

        
    }

}
