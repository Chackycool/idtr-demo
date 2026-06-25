using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace IDTR.Demo.Data.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Materials",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Code = table.Column<string>(type: "TEXT", maxLength: 30, nullable: false),
                    Name = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Group = table.Column<string>(type: "TEXT", maxLength: 50, nullable: false),
                    Unit = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    Stock = table.Column<decimal>(type: "TEXT", precision: 18, scale: 3, nullable: false),
                    Supplier = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    CreatedAtUtc = table.Column<DateTime>(type: "TEXT", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Materials", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Materials",
                columns: new[] { "Id", "Code", "CreatedAtUtc", "Group", "Name", "Stock", "Supplier", "Unit" },
                values: new object[,]
                {
                    { 1, "AL-001", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Метал", "Алюмінієвий профіль", 1250.5m, "Demo Metal", "кг" },
                    { 2, "PVC-010", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Полімер", "ПВХ гранулят", 480m, "Demo Polymer", "кг" },
                    { 3, "GL-200", new DateTime(2026, 1, 1, 0, 0, 0, 0, DateTimeKind.Utc), "Скло", "Склопакет 24 мм", 75m, "Demo Glass", "шт" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Materials_Code",
                table: "Materials",
                column: "Code",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Materials");
        }
    }
}
