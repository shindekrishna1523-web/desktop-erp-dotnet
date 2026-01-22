using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using System.Linq;

namespace ERP.Desktop.ViewModels
{
    public class DashboardViewModel
    {
        public string CompanyName { get; set; }
        public string GSTIN { get; set; }
        public string StateText { get; set; }

        public DashboardViewModel()
        {
            using var db = new ERPDbContext();
            var company = db.Companies.FirstOrDefault();

            if (company != null)
            {
                CompanyName = company.Name;
                GSTIN = company.GSTIN;
                StateText = company.StateCode == 27 ? "Maharashtra" : company.StateCode.ToString();
            }
        }
    }
}
