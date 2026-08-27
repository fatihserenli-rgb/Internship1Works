using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace DataAccessLayer.Migrations
{
    /// <inheritdoc />
    public partial class SeedDataAdded : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "Roles",
                type: "nvarchar(50)",
                maxLength: 50,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(max)");

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "Id", "CategoryName", "CreatedDate", "Description", "IsActive" },
                values: new object[,]
                {
                    { 1, "Bilgisayar Donanımları", new DateTime(2026, 8, 18, 16, 1, 24, 836, DateTimeKind.Local).AddTicks(7681), "Bilgisayar parçaları ve donanımları", true },
                    { 2, "Cep Telefonları", new DateTime(2026, 8, 18, 16, 1, 24, 836, DateTimeKind.Local).AddTicks(7698), "Cep telefonları ve aksesuarları", true }
                });

            migrationBuilder.InsertData(
                table: "Roles",
                columns: new[] { "Id", "CreatedDate", "IsActive", "RoleName" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1562), true, "Şube Yönetimi" },
                    { 2, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1567), true, "Kasa Satış" },
                    { 3, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1575), true, "Mobil Satış" },
                    { 4, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1576), true, "Depo" },
                    { 5, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1577), true, "Muhasebe" },
                    { 6, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(1578), true, "Teknik Servis" }
                });

            migrationBuilder.InsertData(
                table: "Suppliers",
                columns: new[] { "Id", "CompanyName", "ContactName", "CreatedDate", "IsActive", "Phone" },
                values: new object[,]
                {
                    { 1, "ABC Teknoloji A.Ş.", "Ali Yılmaz", new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(6458), true, "02121234567" },
                    { 2, "XYZ Donanım Ltd.", "Veli Demir", new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(6463), true, "02169876543" }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "Id", "Barcode", "CategoryId", "CreatedDate", "CriticalStockLevel", "IsActive", "ProductName", "SupplierId", "UnitPrice", "UnitsInStock" },
                values: new object[,]
                {
                    { 1, "8691234567890", 1, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(547), 10, true, "Intel Core i7 İşlemci", 1, 5000m, 50 },
                    { 2, "8690987654321", 2, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(558), 5, true, "Akıllı Telefon Modeli X", 2, 12000m, 20 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "Id", "CreatedDate", "FirstName", "IsActive", "LastName", "PasswordHash", "RoleId", "Username" },
                values: new object[,]
                {
                    { 1, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(193), "Haluk", true, "Saygın", "123456", 1, "haluk.saygin" },
                    { 2, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(200), "Gül", true, "Satar", "123456", 2, "gul.satar" },
                    { 3, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(202), "Fahri", true, "Cepçi", "123456", 3, "fahri.cepci" },
                    { 4, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(203), "Kerim", true, "Zulacı", "123456", 4, "kerim.zulaci" },
                    { 5, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(204), "Feyza", true, "Paragöz", "123456", 5, "feyza.paragoz" },
                    { 6, new DateTime(2026, 8, 18, 16, 1, 24, 838, DateTimeKind.Local).AddTicks(205), "Özgün", true, "Kablocu", "123456", 6, "ozgun.kablocu" }
                });

            migrationBuilder.InsertData(
                table: "SalesPersons",
                columns: new[] { "Id", "CommissionRate", "CreatedDate", "IsActive", "SalesQuota", "UserId" },
                values: new object[,]
                {
                    { 1, 0.10m, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(5387), true, 10000m, 2 },
                    { 2, 0.10m, new DateTime(2026, 8, 18, 16, 1, 24, 837, DateTimeKind.Local).AddTicks(5394), true, 10000m, 3 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Products",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SalesPersons",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Categories",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 4);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 5);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Suppliers",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Users",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Roles",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.AlterColumn<string>(
                name: "RoleName",
                table: "Roles",
                type: "nvarchar(max)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(50)",
                oldMaxLength: 50);
        }
    }
}
