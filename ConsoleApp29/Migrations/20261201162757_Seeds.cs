using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace ConsoleApp29.Migrations
{
    /// <inheritdoc />
    public partial class Seeds : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Branches",
                columns: new[] { "Code", "Address", "Name", "PhoneNumber" },
                values: new object[,]
                {
                    { "ALX-01", "25 Corniche Road, Alexandria", "Alexandria Branch", "0345780002" },
                    { "CAI-01", "10 Tahrir Square, Cairo", "Cairo Main Branch", "0225780001" },
                    { "GIZ-01", "5 Pyramids Street, Giza", "Giza Branch", "0235780003" }
                });

            migrationBuilder.InsertData(
                table: "Managers",
                columns: new[] { "Id", "BranchCode", "Email", "FullName", "HireDate", "PhoneNumber" },
                values: new object[,]
                {
                    { 1, "CAI-01", "khaled.mahmoud@nationalbank.com", "Khaled Mahmoud", new DateTime(2018, 3, 1, 0, 0, 0, 0, DateTimeKind.Unspecified), "01012345678" },
                    { 2, "ALX-01", "sara.hassan@nationalbank.com", "Sara Hassan", new DateTime(2020, 7, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "01123456789" },
                    { 3, "GIZ-01", "omar.fathy@nationalbank.com", "Omar Fathy", new DateTime(2022, 1, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "01234567890" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Managers",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "ALX-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "CAI-01");

            migrationBuilder.DeleteData(
                table: "Branches",
                keyColumn: "Code",
                keyValue: "GIZ-01");
        }
    }
}
