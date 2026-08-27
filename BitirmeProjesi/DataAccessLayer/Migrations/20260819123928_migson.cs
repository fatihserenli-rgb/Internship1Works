using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class migson : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "PermissionName",
                table: "Permissions",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(5824));

            migrationBuilder.UpdateData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(5840));

            migrationBuilder.InsertData(
                table: "Permissions",
                columns: new[] { "Id", "CreatedDate", "IsActive", "PermissionName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8558), true, "ProductOperations" },
                    { 2, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8563), true, "SuppliersOperations" },
                    { 3, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8564), true, "EmployeeOperations" },
                    { 4, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8564), true, "ReportOperations" },
                    { 5, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8565), true, "NewSale" },
                    { 6, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8566), true, "WaitingSales" },
                    { 7, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8567), true, "Sales" },
                    { 8, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8567), true, "WaitingTeslimler" },
                    { 9, new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(8568), true, "Taxes" }
                });

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(9661));

            migrationBuilder.UpdateData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 225, DateTimeKind.Local).AddTicks(9669));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(574));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(579));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(579));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(580));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(581));

            migrationBuilder.UpdateData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(582));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(5387));

            migrationBuilder.UpdateData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(5396));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(6272));

            migrationBuilder.UpdateData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(6279));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9965));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9973));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9974));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9976));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9977));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(9978));

            migrationBuilder.InsertData(
                table: "RolePermissions",
                columns: new[] { "Id", "CreatedDate", "IsActive", "PermissionId", "RoleId" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1353), true, 1, 1 },
                    { 2, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1356), true, 2, 1 },
                    { 3, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1357), true, 3, 1 },
                    { 4, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1358), true, 4, 1 },
                    { 5, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1358), true, 1, 2 },
                    { 6, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1359), true, 5, 2 },
                    { 7, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1360), true, 6, 2 },
                    { 8, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1360), true, 7, 2 },
                    { 9, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1361), true, 1, 3 },
                    { 10, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1362), true, 5, 3 },
                    { 11, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1362), true, 6, 3 },
                    { 12, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1363), true, 7, 3 },
                    { 13, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1364), true, 1, 4 },
                    { 14, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1365), true, 4, 4 },
                    { 15, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1365), true, 8, 4 },
                    { 16, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1366), true, 4, 5 },
                    { 17, new DateTime(2026, 8, 19, 15, 39, 28, 226, DateTimeKind.Local).AddTicks(1367), true, 9, 5 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "RolePermissions",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Permissions",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.AlterColumn<string>(
                name: "PermissionName",
                table: "Permissions",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);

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
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5394));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5401));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5402));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5404));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5405));

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6,
                column: "CreatedDate",
                value: new DateTime(2026, 8, 18, 17, 30, 6, 640, DateTimeKind.Local).AddTicks(5407));
        }
    }
}
