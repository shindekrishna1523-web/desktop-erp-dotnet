using Microsoft.EntityFrameworkCore;
using ERP.Desktop.Data.Entities;

namespace ERP.Desktop.Data
{
    public class ERPDbContext : DbContext
    {
        public DbSet<Company> Companies { get; set; }
        public DbSet<Branch> Branches { get; set; }
        public DbSet<Party> Parties { get; set; }
        public DbSet<Ledger> Ledgers { get; set; }
        public DbSet<Item> Items { get; set; }
        public DbSet<SalesInvoice> SalesInvoices { get; set; }
        public DbSet<SalesInvoiceItem> SalesInvoiceItems { get; set; }
        public DbSet<LedgerEntry> LedgerEntries { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlServer(
           "Server=DESKTOP-6TARA93\\SQLEXPRESS;Database=DesktopERP;Trusted_Connection=True;TrustServerCertificate=True;");

        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Item
            modelBuilder.Entity<Item>()
                .Property(x => x.Rate)
                .HasPrecision(18, 4);

            modelBuilder.Entity<Item>()
                .Property(x => x.StockQty)
                .HasPrecision(18, 4);

            // Sales Invoice
            modelBuilder.Entity<SalesInvoice>()
                .Property(x => x.TotalAmount)
                .HasPrecision(18, 2);

            // Sales Invoice Item
            modelBuilder.Entity<SalesInvoiceItem>()
                .Property(x => x.Qty)
                .HasPrecision(18, 4);

            modelBuilder.Entity<SalesInvoiceItem>()
                .Property(x => x.Rate)
                .HasPrecision(18, 4);

            modelBuilder.Entity<SalesInvoiceItem>()
           .Property(x => x.TaxableAmount)
            .HasPrecision(18, 2);

            modelBuilder.Entity<SalesInvoiceItem>()
                .Property(x => x.CGST)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalesInvoiceItem>()
                .Property(x => x.SGST)
                .HasPrecision(18, 2);

            modelBuilder.Entity<SalesInvoiceItem>()
                .Property(x => x.IGST)
                .HasPrecision(18, 2);


            // Ledger Entry
            modelBuilder.Entity<LedgerEntry>()
                .Property(x => x.Debit)
                .HasPrecision(18, 2);

            modelBuilder.Entity<LedgerEntry>()
                .Property(x => x.Credit)
                .HasPrecision(18, 2);

            // Item - GST Percent
            modelBuilder.Entity<Item>()
                .Property(x => x.GSTPercent)
                .HasPrecision(5, 2);
        }
    }
}
