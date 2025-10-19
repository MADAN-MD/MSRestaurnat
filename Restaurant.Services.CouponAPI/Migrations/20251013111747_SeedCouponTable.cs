using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Restaurant.Services.CouponAPI.Migrations
{
    /// <inheritdoc />
    public partial class SeedCouponTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Coupons",
                columns: new[] { "Id", "CouponCode", "CreatedDate", "Discount", "MinAmmount", "UpdatedDate" },
                values: new object[,]
                {
                    { 1, "MD110", new DateTime(2025, 10, 13, 15, 17, 47, 141, DateTimeKind.Local).AddTicks(5633), 10.0, 20, new DateTime(2025, 10, 13, 15, 17, 47, 141, DateTimeKind.Local).AddTicks(5648) },
                    { 2, "ME243", new DateTime(2025, 10, 13, 15, 17, 47, 141, DateTimeKind.Local).AddTicks(5652), 10.0, 20, new DateTime(2025, 10, 13, 15, 17, 47, 141, DateTimeKind.Local).AddTicks(5653) }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Coupons",
                keyColumn: "Id",
                keyValue: 2);
        }
    }
}
