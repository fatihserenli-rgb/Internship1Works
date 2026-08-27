using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Teknoroma.DataAccess.Configurations
{
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.Property(x => x.Barcode).IsRequired().HasMaxLength(50);
            builder.Property(x => x.ProductName).IsRequired().HasMaxLength(100);
            builder.Property(x => x.UnitPrice).HasColumnType("decimal(18,2)");

            builder.HasData(
            new Product { Id = 1, CategoryId = 1, SupplierId = 1, Barcode = "8691234567890", ProductName = "Intel Core i7 İşlemci", UnitPrice = 5000m, UnitsInStock = 50, CriticalStockLevel = 10 },
            new Product { Id = 2, CategoryId = 2, SupplierId = 2, Barcode = "8690987654321", ProductName = "Akıllı Telefon Modeli X", UnitPrice = 12000m, UnitsInStock = 20, CriticalStockLevel = 5 }
            );
        }
    }

    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.HasData(
                new Category { Id = 1, CategoryName = "Bilgisayar Donanımları", Description = "Bilgisayar parçaları ve donanımları" },
                new Category { Id = 2, CategoryName = "Cep Telefonları", Description = "Cep telefonları ve aksesuarları" }
            );
        }
    }

    public class SupplierConfiguration : IEntityTypeConfiguration<Supplier>
    {
        public void Configure(EntityTypeBuilder<Supplier> builder)
        {
            builder.HasData(
                new Supplier { Id = 1, CompanyName = "ABC Teknoloji A.Ş.", ContactName = "Ali Yılmaz", Phone = "02121234567" },
                new Supplier { Id = 2, CompanyName = "XYZ Donanım Ltd.", ContactName = "Veli Demir", Phone = "02169876543" }
            );
        }
    }
}
