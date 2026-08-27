using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Teknoroma.DataAccess.Configurations
{
    public class UserConfiguration : IEntityTypeConfiguration<User>
    {
        public void Configure(EntityTypeBuilder<User> builder)
        {
            builder.Property(x => x.Username).IsRequired().HasMaxLength(50);
            builder.Property(x => x.PasswordHash).IsRequired();
            builder.Property(x => x.FirstName).HasMaxLength(50);
            builder.Property(x => x.LastName).HasMaxLength(50);
            builder.Property(x => x.Salary).HasColumnType("decimal(18,2)");

            builder.HasData(
            new User { Id = 1, RoleId = 1, FirstName = "Haluk", LastName = "Saygın", Username = "haluk.saygin", PasswordHash = "123456", Salary = 70000m },
            new User { Id = 2, RoleId = 2, FirstName = "Gül", LastName = "Satar", Username = "gul.satar", PasswordHash = "123456", Salary = 60000m },
            new User { Id = 3, RoleId = 3, FirstName = "Fahri", LastName = "Cepçi", Username = "fahri.cepci", PasswordHash = "123456", Salary = 50000m },
            new User { Id = 4, RoleId = 4, FirstName = "Kerim", LastName = "Zulacı", Username = "kerim.zulaci", PasswordHash = "123456", Salary = 40000m },
            new User { Id = 5, RoleId = 5, FirstName = "Feyza", LastName = "Paragöz", Username = "feyza.paragoz", PasswordHash = "123456", Salary = 40000m },
            new User { Id = 6, RoleId = 6, FirstName = "Özgün", LastName = "Kablocu", Username = "ozgun.kablocu", PasswordHash = "123456", Salary = 40000m }
            );
        }

    }

    public class SalesPersonConfiguration : IEntityTypeConfiguration<SalesPerson>
    {
        public void Configure(EntityTypeBuilder<SalesPerson> builder)
        {
            // Bire-Bir (1-1) İlişki Konfigürasyonu
            builder.HasOne(x => x.User)
                   .WithOne(u => u.SalesPerson)
                   .HasForeignKey<SalesPerson>(x => x.UserId);

            // Parasal değerler için hassasiyet ayarı (Virgülden önce 16, virgülden sonra 2 hane)
            builder.Property(x => x.SalesQuota).HasColumnType("decimal(18,2)");
            builder.Property(x => x.CommissionRate).HasColumnType("decimal(5,2)");

            builder.HasData(
            new SalesPerson { Id = 1, UserId = 2, SalesQuota = 10000m, CommissionRate = 0.10m }, // Gül Satar
            new SalesPerson { Id = 2, UserId = 3, SalesQuota = 10000m, CommissionRate = 0.10m }  // Fahri Cepçi
            );
        }
    }

    public class RoleConfiguration : IEntityTypeConfiguration<Role>
    {
        public void Configure(EntityTypeBuilder<Role> builder)
        {
            builder.Property(x => x.RoleName).IsRequired().HasMaxLength(50);

            // Seed Data (Başlangıç Verileri)
            builder.HasData(
                new Role { Id = 1, RoleName = "Şube Yönetimi" },
                new Role { Id = 2, RoleName = "Kasa Satış" },
                new Role { Id = 3, RoleName = "Mobil Satış" },
                new Role { Id = 4, RoleName = "Depo" },
                new Role { Id = 5, RoleName = "Muhasebe" },
                new Role { Id = 6, RoleName = "Teknik Servis" }
            );
        }
    }

    public class PermissionConfiguration : IEntityTypeConfiguration<Permission>
    {
        public void Configure(EntityTypeBuilder<Permission> builder)
        {
            builder.Property(x => x.PermissionName).IsRequired().HasMaxLength(50);

            builder.HasData(
            new Permission { Id = 1, PermissionName = "ProductOperations" },
            new Permission { Id = 2, PermissionName = "SuppliersOperations" },
            new Permission { Id = 3, PermissionName = "EmployeeOperations" },
            new Permission { Id = 4, PermissionName = "ReportOperations" },
            new Permission { Id = 5, PermissionName = "NewSale" },
            new Permission { Id = 6, PermissionName = "WaitingSales" },
            new Permission { Id = 7, PermissionName = "Sales" },
            new Permission { Id = 8, PermissionName = "WaitingTeslimler" },
            new Permission { Id = 9, PermissionName = "Taxes" }
            );
        }
    }

    public class RolePermissionConfiguration : IEntityTypeConfiguration<RolePermission>
    {
        public void Configure(EntityTypeBuilder<RolePermission> builder)
        {
            builder.HasData(
            new RolePermission { Id = 1, RoleId = 1, PermissionId = 1},
            new RolePermission { Id = 2, RoleId = 1, PermissionId = 2 },
            new RolePermission { Id = 3, RoleId = 1, PermissionId = 3 },
            new RolePermission { Id = 4, RoleId = 1, PermissionId = 4 },
            new RolePermission { Id = 5, RoleId = 2, PermissionId = 1 },
            new RolePermission { Id = 6, RoleId = 2, PermissionId = 5 },
            new RolePermission { Id = 7, RoleId = 2, PermissionId = 6 },
            new RolePermission { Id = 8, RoleId = 2, PermissionId = 7 },
            new RolePermission { Id = 9, RoleId = 3, PermissionId = 1 },
            new RolePermission { Id = 10, RoleId = 3, PermissionId = 5 },
            new RolePermission { Id = 11, RoleId = 3, PermissionId = 6 },
            new RolePermission { Id = 12, RoleId = 3, PermissionId = 7 },
            new RolePermission { Id = 13, RoleId = 4, PermissionId = 1 },
            new RolePermission { Id = 14, RoleId = 4, PermissionId = 4 },
            new RolePermission { Id = 15, RoleId = 4, PermissionId = 8 },
            new RolePermission { Id = 16, RoleId = 5, PermissionId = 4 },
            new RolePermission { Id = 17, RoleId = 5, PermissionId = 9 }
            );
        }
    }
}
