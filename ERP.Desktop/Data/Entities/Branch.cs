using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ERP.Desktop.Data.Entities
{
    public class Branch
    {
        public int Id { get; set; }
        public int CompanyId { get; set; }
        public string? Name { get; set; }
    }

}
