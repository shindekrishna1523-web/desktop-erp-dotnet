using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using ERP.Desktop.Helpers;
using ERP.Desktop.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Windows;

namespace ERP.Desktop.ViewModels
{
    public class SalesViewModel : BaseViewModel
    {
        private readonly ERPDbContext _context;

        public SalesViewModel()
        {
            _context = new ERPDbContext();

            // 🔹 Load master data
            Parties = new ObservableCollection<Party>(_context.Parties.ToList());
            Items = new ObservableCollection<Item>(_context.Items.ToList());

            // 🔹 One empty row by default
            InvoiceItems = new ObservableCollection<SalesInvoiceItem>
            {
                new SalesInvoiceItem()
            };

            SaveInvoiceCommand = new RelayCommand(SaveInvoice);
        }

        // ================= PARTY =================

        public ObservableCollection<Party> Parties { get; }

        private Party _selectedParty;
        public Party SelectedParty
        {
            get => _selectedParty;
            set
            {
                _selectedParty = value;
                OnPropertyChanged();
                LoadOutstanding();
            }
        }

        // ================= OUTSTANDING =================

        private decimal _outstanding;
        public decimal Outstanding
        {
            get => _outstanding;
            set { _outstanding = value; OnPropertyChanged(); }
        }

        private void LoadOutstanding()
        {
            if (SelectedParty == null || SelectedParty.LedgerId == 0)
            {
                Outstanding = 0;
                return;
            }

            Outstanding = _context.LedgerEntries
                .Where(x => x.LedgerId == SelectedParty.LedgerId)
                .Sum(x => x.Debit - x.Credit);
        }

        // ================= ITEMS =================

        public ObservableCollection<Item> Items { get; }
        public ObservableCollection<SalesInvoiceItem> InvoiceItems { get; }

        // ================= SAVE =================

        public RelayCommand SaveInvoiceCommand { get; }

        private void SaveInvoice()
        {
            if (SelectedParty == null)
            {
                MessageBox.Show("Please select a party",
                                "Validation",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            if (!InvoiceItems.Any(x => x.Item != null && x.Qty > 0))
            {
                MessageBox.Show("Please add at least one item",
                                "Validation",
                                MessageBoxButton.OK,
                                MessageBoxImage.Warning);
                return;
            }

            var invoice = new SalesInvoice
            {
                PartyId = SelectedParty.Id,
                InvoiceDate = DateTime.Now,
                TotalAmount = InvoiceItems.Sum(x =>
                    x.TaxableAmount + x.CGST + x.SGST + x.IGST)
            };

            var service = new SalesService(new ERPDbContext());
            service.CreateInvoice(invoice, InvoiceItems.ToList());

            MessageBox.Show("Sales Invoice saved successfully",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);

            // 🔄 Reset screen
            InvoiceItems.Clear();
            InvoiceItems.Add(new SalesInvoiceItem());
            SelectedParty = null;
            Outstanding = 0;
        }
    }
}
