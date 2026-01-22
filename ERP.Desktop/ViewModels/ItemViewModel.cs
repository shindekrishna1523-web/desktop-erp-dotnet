using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using ERP.Desktop.Helpers;
using System.Windows;

namespace ERP.Desktop.ViewModels
{
    public class ItemViewModel : BaseViewModel
    {
        private readonly ERPDbContext _context;

        public ItemViewModel(ERPDbContext context)
        {
            _context = context;
            SaveCommand = new RelayCommand(Save);
        }

        private string _name;
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private string _hsn;
        public string HSN
        {
            get => _hsn;
            set { _hsn = value; OnPropertyChanged(); }
        }

        private decimal _gstPercent;
        public decimal GSTPercent
        {
            get => _gstPercent;
            set { _gstPercent = value; OnPropertyChanged(); }
        }

        private decimal _rate;
        public decimal Rate
        {
            get => _rate;
            set { _rate = value; OnPropertyChanged(); }
        }

        private decimal _stockQty;
        public decimal StockQty
        {
            get => _stockQty;
            set { _stockQty = value; OnPropertyChanged(); }
        }

        public RelayCommand SaveCommand { get; }

        private void Save()
        {
            // ✅ Basic validation
            if (string.IsNullOrWhiteSpace(Name))
            {
                MessageBox.Show("Please enter Item Name",
                                "Validation",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var item = new Item
            {
                Name = Name,
                HSN = HSN,
                GSTPercent = GSTPercent,
                Rate = Rate,
                StockQty = StockQty
            };

            _context.Items.Add(item);
            _context.SaveChanges();

            // ✅ USER FRIENDLY MESSAGE
            MessageBox.Show(
                "Item saved successfully!",
                "Success",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );

            // ✅ Clear form after save
            Name = "";
            HSN = "";
            GSTPercent = 0;
            Rate = 0;
            StockQty = 0;
        }
    }
}
