using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using ERP.Desktop.Helpers;
using System.Linq;
using System.Windows;

namespace ERP.Desktop.ViewModels
{
    public class CompanyViewModel : BaseViewModel
    {
        private readonly ERPDbContext _context;

        public CompanyViewModel()
        {
            _context = new ERPDbContext();

            var company = _context.Companies.FirstOrDefault();
            if (company != null)
            {
                Name = company.Name;
                GSTIN = company.GSTIN;
                StateCode = company.StateCode;
            }

            SaveCommand = new RelayCommand(Save);
        }

        public string Name { get; set; }
        public string GSTIN { get; set; }
        public int StateCode { get; set; }

        public RelayCommand SaveCommand { get; }

        private void Save()
        {
            var company = _context.Companies.FirstOrDefault();

            if (company == null)
            {
                company = new Company();
                _context.Companies.Add(company);
            }

            company.Name = Name;
            company.GSTIN = GSTIN;
            company.StateCode = StateCode;

            _context.SaveChanges();

            MessageBox.Show("Company saved successfully",
                            "Company Master",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }
    }
}
