using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CrudApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class AddOrderTable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Order",
                columns: table => new
                {
                    OrderId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    OrderNumber = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Order", x => x.OrderId);
                });

            migrationBuilder.InsertData(
                table: "Order",
                columns: new[] { "OrderId", "DateCreated", "OrderNumber" },
                values: new object[] { new Guid("d472716d-61e7-4ca5-9e49-d07e171619e0"), new DateTime(2025, 9, 1, 18, 3, 10, 317, DateTimeKind.Local).AddTicks(1683), "PO123" });

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("91f17d0a-e2e1-4792-9e2a-85010f247079"),
                column: "DateCreated",
                value: new DateTime(2025, 9, 1, 18, 3, 10, 317, DateTimeKind.Local).AddTicks(1432));

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("a0bd1165-7c6a-4343-9773-82afbda5b9fa"),
                column: "DateCreated",
                value: new DateTime(2025, 9, 1, 18, 3, 10, 317, DateTimeKind.Local).AddTicks(1459));

            migrationBuilder.CreateIndex(
                name: "IX_Order_OrderNumber",
                table: "Order",
                column: "OrderNumber",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Order");

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("91f17d0a-e2e1-4792-9e2a-85010f247079"),
                column: "DateCreated",
                value: new DateTime(2025, 9, 1, 17, 53, 13, 599, DateTimeKind.Local).AddTicks(1909));

            migrationBuilder.UpdateData(
                table: "User",
                keyColumn: "UserId",
                keyValue: new Guid("a0bd1165-7c6a-4343-9773-82afbda5b9fa"),
                column: "DateCreated",
                value: new DateTime(2025, 9, 1, 17, 53, 13, 599, DateTimeKind.Local).AddTicks(1924));
        }
    }
}
