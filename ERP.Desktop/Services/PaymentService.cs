using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using System.Windows;

namespace ERP.Desktop.Services
{
    public class PaymentService
    {
        private readonly ERPDbContext _context;

        // System Ledger IDs (normally from DB)
        private const int CASH_LEDGER_ID = 2;

        public PaymentService(ERPDbContext context)
        {
            _context = context;
        }

        public void ReceivePayment(int partyId, decimal amount)
        {
            var party = _context.Parties.Find(partyId);

            if (party == null || party.LedgerId <= 0)
            {
                MessageBox.Show("Invalid party selected",
                                "Error",
                                MessageBoxButton.OK,
                                MessageBoxImage.Error);
                return;
            }

            // Cash / Bank Debit
            _context.LedgerEntries.Add(new LedgerEntry
            {
                LedgerId = CASH_LEDGER_ID,
                Debit = amount,
                Credit = 0,
                EntryDate = DateTime.Now,
                VoucherNo = "RCPT"
            });

            // Party Credit
            _context.LedgerEntries.Add(new LedgerEntry
            {
                LedgerId = party.LedgerId,
                Credit = amount,
                Debit = 0,
                EntryDate = DateTime.Now,
                VoucherNo = "RCPT"
            });

            _context.SaveChanges();

            MessageBox.Show("Payment received successfully",
                            "Success",
                            MessageBoxButton.OK,
                            MessageBoxImage.Information);
        }


    }
}
