using DataAccessLayer.Entity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.Context
{
    public class ProjectContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            // Eğer SQL Server kullanıyorsan UseSqlServer metodunu çağırıyoruz
            // Güvenlik uyarısı almamak için "TrustServerCertificate=True;" eklemek modern sürümlerde faydalıdır.
            optionsBuilder.UseSqlServer("server=localhost\\SQLEXPRESS;database=filmDB;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        public DbSet<Category> Categories { get; set; }
        public DbSet<Movie> Movies { get; set; }
        public DbSet<MoviesCategory> MoviesCategories { get; set; }
        public DbSet<Saloon> Saloons { get; set; }
        public DbSet<Session> Sessions { get; set; }
        public DbSet<Theater> Theaters { get; set; }
        public DbSet<Week> Weeks { get; set; }

    }
}
