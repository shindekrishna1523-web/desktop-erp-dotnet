using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ERP.Desktop.Migrations
{
    /// <inheritdoc />
    public partial class AddPartyStateCode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "StateCode",
                table: "Parties",
                type: "int",
                nullable: false,
                defaultValue: 0);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "StateCode",
                table: "Parties");
        }
    }
}
