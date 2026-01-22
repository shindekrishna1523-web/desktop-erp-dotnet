using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Desktop.Migrations
{
    /// <inheritdoc />
    public partial class AddCompanyMaster : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "GSTIN",
                table: "Companies",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<int>(
                name: "StateCode",
                table: "Companies",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_SalesInvoices_PartyId",
                table: "SalesInvoices",
                column: "PartyId");

            migrationBuilder.AddForeignKey(
                name: "FK_SalesInvoices_Parties_PartyId",
                table: "SalesInvoices",
                column: "PartyId",
                principalTable: "Parties",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_SalesInvoices_Parties_PartyId",
                table: "SalesInvoices");

            migrationBuilder.DropIndex(
                name: "IX_SalesInvoices_PartyId",
                table: "SalesInvoices");

            migrationBuilder.DropColumn(
                name: "GSTIN",
                table: "Companies");

            migrationBuilder.DropColumn(
                name: "StateCode",
                table: "Companies");
        }
    }
}
