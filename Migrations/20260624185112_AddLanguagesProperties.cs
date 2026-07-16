using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KeyNest.Migrations
{
    /// <inheritdoc />
    public partial class AddLanguagesProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1,
                column: "Languages",
                value: "[\"English\",\"Spanish\",\"French\"]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2,
                column: "Languages",
                value: "[\"English\",\"Spanish\",\"French\"]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3,
                column: "Languages",
                value: "[\"English\",\"Spanish\",\"French\",\"German\",\"Italian\",\"Portuguese\",\"Russian\"]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4,
                column: "Languages",
                value: "[\"English\",\"Spanish\",\"French\",\"German\",\"Italian\",\"Portuguese\",\"Russian\",\"Japanese\",\"Korean\"]");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1,
                column: "Languages",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2,
                column: "Languages",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3,
                column: "Languages",
                value: "[]");

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4,
                column: "Languages",
                value: "[]");
        }
    }
}
