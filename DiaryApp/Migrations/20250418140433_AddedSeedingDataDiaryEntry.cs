using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DiaryApp.Migrations
{
    /// <inheritdoc />
    public partial class AddedSeedingDataDiaryEntry : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "DiaryEntries",
                columns: new[] { "Id", "Content", "Created", "Title" },
                values: new object[,]
                {
                    { 1, "Went hiking with Anisha!", new DateTime(2025, 4, 18, 19, 49, 32, 420, DateTimeKind.Local).AddTicks(7074), "Went Hiking" },
                    { 2, "Went shopping with Anisha!", new DateTime(2025, 4, 18, 19, 49, 32, 420, DateTimeKind.Local).AddTicks(7201), "Went Shopping" },
                    { 3, "Went to a date with Anisha!", new DateTime(2025, 4, 18, 19, 49, 32, 420, DateTimeKind.Local).AddTicks(7202), "Went Dating" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "DiaryEntries",
                keyColumn: "Id",
                keyValue: 3);
        }
    }
}
