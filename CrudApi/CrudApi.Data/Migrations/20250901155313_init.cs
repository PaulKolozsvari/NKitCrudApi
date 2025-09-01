using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace CrudApi.Data.Migrations
{
    /// <inheritdoc />
    public partial class init : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "NKitHttpExceptionResponse",
                columns: table => new
                {
                    NKitExceptionResponseId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    HttpStatusCode = table.Column<int>(type: "int", nullable: false),
                    ExceptionMessage = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    InnerExceptionMessage = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    ExceptionOriginatingClassName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    ExceptionOriginatingFunctionName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    ContentType = table.Column<string>(type: "varchar(200)", maxLength: 200, nullable: false),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    EventName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime", nullable: false),
                    ExceptionStackTrace = table.Column<string>(type: "varchar(MAX)", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NKitHttpExceptionResponse", x => x.NKitExceptionResponseId);
                });

            migrationBuilder.CreateTable(
                name: "NKitLogEntry",
                columns: table => new
                {
                    NKitLogEntryId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    Message = table.Column<string>(type: "varchar(MAX)", nullable: false),
                    Source = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    ClassName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    FunctionName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    StackTrace = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    EventId = table.Column<int>(type: "int", nullable: false),
                    EventName = table.Column<string>(type: "varchar(MAX)", nullable: true),
                    DateCreated = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_NKitLogEntry", x => x.NKitLogEntryId);
                });

            migrationBuilder.CreateTable(
                name: "User",
                columns: table => new
                {
                    UserId = table.Column<Guid>(type: "uniqueidentifier", nullable: false),
                    UserName = table.Column<string>(type: "varchar(50)", nullable: false),
                    Password = table.Column<string>(type: "varchar(50)", nullable: false),
                    DateCreated = table.Column<DateTime>(type: "datetime", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_User", x => x.UserId);
                });

            migrationBuilder.InsertData(
                table: "User",
                columns: new[] { "UserId", "DateCreated", "Password", "UserName" },
                values: new object[,]
                {
                    { new Guid("91f17d0a-e2e1-4792-9e2a-85010f247079"), new DateTime(2025, 9, 1, 17, 53, 13, 599, DateTimeKind.Local).AddTicks(1909), "admin", "admin" },
                    { new Guid("a0bd1165-7c6a-4343-9773-82afbda5b9fa"), new DateTime(2025, 9, 1, 17, 53, 13, 599, DateTimeKind.Local).AddTicks(1924), "default", "default" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_User_UserName",
                table: "User",
                column: "UserName",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "NKitHttpExceptionResponse");

            migrationBuilder.DropTable(
                name: "NKitLogEntry");

            migrationBuilder.DropTable(
                name: "User");
        }
    }
}
