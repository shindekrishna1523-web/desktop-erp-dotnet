using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using ERP.Desktop.Helpers;
using ERP.Desktop.Services;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ERP.Desktop.ViewModels
{
    public class PaymentViewModel : BaseViewModel
    {
        private readonly ERPDbContext _context;
        private readonly SalesService _salesService;

        public PaymentViewModel(ERPDbContext context)
        {
            _context = context;
            _salesService = new SalesService(_context);

            Parties = new ObservableCollection<Party>(
                _context.Parties.Where(p => p.LedgerId > 0).ToList()
            );

            ReceiveCommand = new RelayCommand(ReceivePayment);
        }

        // ===== Party Dropdown =====
        public ObservableCollection<Party> Parties { get; }

        private int _selectedPartyId;
        public int SelectedPartyId
        {
            get => _selectedPartyId;
            set
            {
                _selectedPartyId = value;
                OnPropertyChanged();
                LoadOutstanding(); // 🔥 KEY LINE
            }
        }

        // ===== Amount =====
        private decimal _amount;
        public decimal Amount
        {
            get => _amount;
            set { _amount = value; OnPropertyChanged(); }
        }

        // ===== Display Fields =====
        private decimal _totalAmount;
        public decimal TotalAmount
        {
            get => _totalAmount;
            set { _totalAmount = value; OnPropertyChanged(); }
        }

        private decimal _paidAmount;
        public decimal PaidAmount
        {
            get => _paidAmount;
            set { _paidAmount = value; OnPropertyChanged(); }
        }

        private decimal _outstanding;
        public decimal Outstanding
        {
            get => _outstanding;
            set { _outstanding = value; OnPropertyChanged(); }
        }

        public RelayCommand ReceiveCommand { get; }

        // ===== LOAD PARTY BALANCE =====
        private void LoadOutstanding()
        {
            if (SelectedPartyId <= 0) return;

            var party = _context.Parties.Find(SelectedPartyId);
            if (party == null) return;

            var entries = _context.LedgerEntries
                .Where(x => x.LedgerId == party.LedgerId)
                .ToList();

            TotalAmount = entries.Sum(x => x.Debit);
            PaidAmount = entries.Sum(x => x.Credit);
            Outstanding = TotalAmount - PaidAmount;
        }

        // ===== PAYMENT =====
        private void ReceivePayment()
        {
            if (SelectedPartyId <= 0 || Amount <= 0)
            {
                MessageBox.Show("Please select party and enter amount",
                                "Validation",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            _salesService.ReceivePayment(SelectedPartyId, Amount);

            MessageBox.Show("Payment received successfully",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            Amount = 0;
            LoadOutstanding(); // 🔁 refresh after payment
        }
    }
}
