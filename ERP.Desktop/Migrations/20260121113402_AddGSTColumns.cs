using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Desktop.Migrations
{
    /// <inheritdoc />
    public partial class AddGSTColumns : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "GSTAmount",
                table: "SalesInvoiceItems",
                newName: "TaxableAmount");

            migrationBuilder.AddColumn<decimal>(
                name: "CGST",
                table: "SalesInvoiceItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "IGST",
                table: "SalesInvoiceItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "SGST",
                table: "SalesInvoiceItems",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "CGST",
                table: "SalesInvoiceItems");

            migrationBuilder.DropColumn(
                name: "IGST",
                table: "SalesInvoiceItems");

            migrationBuilder.DropColumn(
                name: "SGST",
                table: "SalesInvoiceItems");

            migrationBuilder.RenameColumn(
                name: "TaxableAmount",
                table: "SalesInvoiceItems",
                newName: "GSTAmount");
        }
    }
}
