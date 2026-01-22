using ERP.Desktop.Data;
using ERP.Desktop.Data.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace ERP.Desktop.Services
{
    public class SalesService
    {
        private readonly ERPDbContext _context;

        // 🔒 System Ledgers (Master data)
        private const int SALES_LEDGER_ID = 1;
        private const int CASH_LEDGER_ID = 2;

        // 🟢 GST Setup
        private const int COMPANY_STATE_CODE = 27; // Maharashtra
        private const int CGST_LEDGER_ID = 10;
        private const int SGST_LEDGER_ID = 11;
        private const int IGST_LEDGER_ID = 12;

        public SalesService(ERPDbContext context)
        {
            _context = context;
        }

        // =====================================================
        // 🟢 CREATE SALES INVOICE (WITH GST + LEDGER)
        // =====================================================
        public void CreateInvoice(SalesInvoice invoice, List<SalesInvoiceItem> items)
        {
            using var tx = _context.Database.BeginTransaction();

            try
            {
                // 🔹 Validation
                if (invoice.PartyId <= 0)
                    throw new Exception("Party not selected");

                if (items == null || !items.Any())
                    throw new Exception("Invoice must have at least one item");

                var party = _context.Parties.Find(invoice.PartyId);
                if (party == null)
                    throw new Exception("Invalid party selected");

                // 1️⃣ Save Invoice
                _context.SalesInvoices.Add(invoice);
                _context.SaveChanges();

                // 2️⃣ Process Items
                foreach (var item in items)
                {
                    var dbItem = _context.Items.Find(item.ItemId);
                    if (dbItem == null)
                        throw new Exception("Invalid item selected");

                    // GST
                    CalculateGST(item, party, dbItem);

                    // Stock
                    dbItem.StockQty -= item.Qty;

                    item.SalesInvoiceId = invoice.Id;
                    _context.SalesInvoiceItems.Add(item);

                    // GST Ledger
                    PostGSTLedger(invoice.Id, item);
                }

                // 3️⃣ Party + Sales Ledger
                PostSalesLedger(invoice, party);

                _context.SaveChanges();
                tx.Commit();

                MessageBox.Show(
                    "Sales Invoice saved successfully",
                    "Success",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information
                );
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show(ex.Message, "Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }

        // =====================================================
        // 🟢 GST CALCULATION
        // =====================================================
        private void CalculateGST(
    SalesInvoiceItem item,
    Party party,
    Item dbItem)
        {
            var company = _context.Companies.FirstOrDefault();
            if (company == null)
                throw new Exception("Company master not found");

            item.TaxableAmount = item.Qty * item.Rate;

            var gstAmount = item.TaxableAmount * dbItem.GSTPercent / 100;

            bool isSameState = party.StateCode == company.StateCode;

            if (isSameState)
            {
                item.CGST = gstAmount / 2;
                item.SGST = gstAmount / 2;
                item.IGST = 0;
            }
            else
            {
                item.CGST = 0;
                item.SGST = 0;
                item.IGST = gstAmount;
            }
        }


        // =====================================================
        // 🟢 GST LEDGER POSTING
        // =====================================================
        private void PostGSTLedger(int invoiceId, SalesInvoiceItem item)
        {
            AddLedger(CGST_LEDGER_ID, 0, item.CGST, invoiceId);
            AddLedger(SGST_LEDGER_ID, 0, item.SGST, invoiceId);
            AddLedger(IGST_LEDGER_ID, 0, item.IGST, invoiceId);
        }

        // =====================================================
        // 🟢 SALES + PARTY LEDGER
        // =====================================================
        private void PostSalesLedger(SalesInvoice invoice, Party party)
        {
            // Party Debit
            AddLedger(party.LedgerId, invoice.TotalAmount, 0, invoice.Id);

            // Sales Credit
            AddLedger(SALES_LEDGER_ID, 0, invoice.TotalAmount, invoice.Id);
        }

        // =====================================================
        // 🟢 PAYMENT ENTRY
        // =====================================================
        public void ReceivePayment(int partyId, decimal amount)
        {
            var party = _context.Parties.Find(partyId);
            if (party == null)
            {
                MessageBox.Show("Invalid party selected");
                return;
            }

            // Cash Debit
            AddLedger(CASH_LEDGER_ID, amount, 0, "RCPT");

            // Party Credit
            AddLedger(party.LedgerId, 0, amount, "RCPT");

            _context.SaveChanges();

            MessageBox.Show(
                "Payment received successfully",
                "Payment",
                MessageBoxButton.OK,
                MessageBoxImage.Information
            );
        }

        // =====================================================
        // 🟢 CANCEL INVOICE
        // =====================================================
        public void CancelInvoice(int invoiceId)
        {
            using var tx = _context.Database.BeginTransaction();

            try
            {
                var invoice = _context.SalesInvoices.Find(invoiceId);
                if (invoice == null)
                    throw new Exception("Invoice not found");

                invoice.IsCancelled = true;

                var items = _context.SalesInvoiceItems
                    .Where(x => x.SalesInvoiceId == invoiceId);

                foreach (var item in items)
                {
                    var dbItem = _context.Items.Find(item.ItemId);
                    dbItem.StockQty += item.Qty;
                }

                var oldEntries = _context.LedgerEntries
                    .Where(x => x.VoucherNo == invoiceId.ToString());

                foreach (var e in oldEntries)
                {
                    AddLedger(e.LedgerId, e.Credit, e.Debit, "CANCEL-" + invoiceId);
                }

                _context.SaveChanges();
                tx.Commit();
            }
            catch (Exception ex)
            {
                tx.Rollback();
                MessageBox.Show(ex.Message);
            }
        }

        // =====================================================
        // 🟢 COMMON LEDGER HELPER (CLEAN CODE ❤️)
        // =====================================================
        private void AddLedger(int ledgerId, decimal debit, decimal credit, object voucherNo)
        {
            if (debit == 0 && credit == 0) return;

            _context.LedgerEntries.Add(new LedgerEntry
            {
                LedgerId = ledgerId,
                Debit = debit,
                Credit = credit,
                EntryDate = DateTime.Now,
                VoucherNo = voucherNo.ToString()
            });
        }
    }
}
