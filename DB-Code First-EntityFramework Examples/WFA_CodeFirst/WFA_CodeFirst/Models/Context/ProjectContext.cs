using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirst.Models.Entity;
using WFA_CodeFirst.Models.Mapping;

namespace WFA_CodeFirst.Models.Context
{
    public class ProjectContext:DbContext
    {
        public ProjectContext()
        {
            Database.Connection.ConnectionString = "server=localhost\\SQLEXPRESS;database=InstDB;Trusted_Connection=True;";
        }

        public DbSet<User> Users { get; set; }
        public DbSet<UserProfile> UserProfiles { get; set; }
        public DbSet<Photo> Photos { get; set; }

        public DbSet<PhotoComment> PhotoComments { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // İŞTE EKSİK OLAN KISIM BURASI OLABİLİR:
            modelBuilder.Configurations.Add(new UserProfileConfiguration());
            modelBuilder.Configurations.Add(new UserConfiguration());
            modelBuilder.Configurations.Add(new PhotoConfiguration());
            modelBuilder.Configurations.Add(new PhotoCommentConfiguration());

            base.OnModelCreating(modelBuilder);
        }
    }
}
