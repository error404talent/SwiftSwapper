using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SwiftSwapper.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddActiveExchangeRateIndex : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_CurrencyPair",
                table: "ExchangeRates",
                column: "CurrencyPair",
                unique: true,
                filter: "[IsActive] = 1");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_CurrencyPair",
                table: "ExchangeRates");
        }
    }
}
