using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SwiftSwapper.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedInitialData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Currencies",
                columns: new[] { "Code", "IsActive", "Name", "Symbol" },
                values: new object[,]
                {
                    { "BWP", true, "Botswana Pula", "P" },
                    { "RUB", true, "Russian Ruble", "₽" }
                });

            migrationBuilder.InsertData(
                table: "ExchangeRates",
                columns: new[] { "RateRecordId", "CurrencyPair", "FromCurrency", "IsActive", "Rate", "ToCurrency", "UpdatedAt", "UpdatedBy" },
                values: new object[] { 1, "BWPRUB", "BWP", true, 5.02m, "RUB", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), null });

            migrationBuilder.InsertData(
                table: "Liquidity",
                columns: new[] { "LiquidityId", "AvailableBalance", "Currency", "UpdatedAt" },
                values: new object[,]
                {
                    { 1, 0m, "BWP", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) },
                    { 2, 0m, "RUB", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "ExchangeRates",
                keyColumn: "RateRecordId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Liquidity",
                keyColumn: "LiquidityId",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Liquidity",
                keyColumn: "LiquidityId",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Code",
                keyValue: "BWP");

            migrationBuilder.DeleteData(
                table: "Currencies",
                keyColumn: "Code",
                keyValue: "RUB");
        }
    }
}
