using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace KeyNest.Migrations
{
    /// <inheritdoc />
    public partial class AddSomeProperties : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Developer",
                table: "Items",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Languages",
                table: "Items",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "[]");

            migrationBuilder.AddColumn<string>(
                name: "Publisher",
                table: "Items",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<DateOnly>(
                name: "ReleaseDate",
                table: "Items",
                type: "date",
                nullable: false,
                defaultValue: new DateOnly(1, 1, 1));

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Developer", "Languages", "Publisher", "ReleaseDate" },
                values: new object[] { "Rockstar Games", "[]", "Rockstar Games", new DateOnly(2018, 10, 26) });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Developer", "Languages", "Publisher", "ReleaseDate" },
                values: new object[] { "Rockstar North", "[]", "Rockstar Games", new DateOnly(2013, 9, 17) });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Developer", "Languages", "Publisher", "ReleaseDate" },
                values: new object[] { "Infinity Ward", "[]", "Activision", new DateOnly(2019, 10, 25) });

            migrationBuilder.UpdateData(
                table: "Items",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Developer", "Languages", "Publisher", "ReleaseDate" },
                values: new object[] { "Capcom", "[]", "Capcom", new DateOnly(2026, 2, 27) });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Developer",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Languages",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "Publisher",
                table: "Items");

            migrationBuilder.DropColumn(
                name: "ReleaseDate",
                table: "Items");
        }
    }
}
