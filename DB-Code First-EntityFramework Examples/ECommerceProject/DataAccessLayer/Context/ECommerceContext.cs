using EntityLayer.Concrete;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Context
{
    public class ECommerceContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Eğer SQL Server kullanıyorsan UseSqlServer metodunu çağırıyoruz
            // Güvenlik uyarısı almamak için "TrustServerCertificate=True;" eklemek modern sürümlerde faydalıdır.
            optionsBuilder.UseSqlServer("server=localhost\\SQLEXPRESS;database=DENEME;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
    }
}
