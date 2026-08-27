using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class fnl : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "Salary",
                table: "Users",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(2219));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(2237));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(5149));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(5162));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6104));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6109));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6110));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6111));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6112));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 639, DateTimeKind.Local).AddTicks(6112));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(302));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(313));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(1597));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(1601));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5394), 70000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5401), 60000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5402), 50000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5404), 40000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5405), 40000m });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                columns: new[] { "CreatedDate", "Salary" },
                values: new object[] { new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5407), 40000m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Salary",
                table: "Users");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 836, DateTimeKind.Local).AddTicks(7681));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 836, DateTimeKind.Local).AddTicks(7698));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(547));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(558));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1562));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1567));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1575));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1576));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1577));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1578));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(5394));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(6458));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(6463));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(193));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(200));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(202));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(203));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(204));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(205));
        }
    }
}
