using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TaxTrack.Api.Migrations
{
    /// <inheritdoc />
    public partial class AddTaxPaid : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "TaxPaid",
                table: "TaxReturns",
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
                name: "TaxPaid",
                table: "TaxReturns");
        }
    }
}
