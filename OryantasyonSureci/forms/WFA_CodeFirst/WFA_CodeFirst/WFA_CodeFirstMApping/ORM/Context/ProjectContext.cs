using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WFA_CodeFirstMApping.ORM.Entity;

namespace WFA_CodeFirstMApping.ORM.Context
{
    public class ProjectContext:DbContext
    {
        public ProjectContext()
        {
            Database.Connection.ConnectionString = "server=DESKTOP-JOE5KI8\\SQLEXPRESS02;database=SchoolDB;Trusted_Connection=True;";
        }
        public DbSet<Student> Students { get; set; }
        public DbSet<Teacher> Teachers { get; set; }
        public DbSet<AppUser> AppUsers { get; set; }
        protected override void OnModelCreating(DbModelBuilder modelBuilder) //updatedatabase yaparken bu metot devreye girer.
        {

            //Entity Splitimg --

            modelBuilder.Entity<AppUser>().Map(map =>
            {
                map.Properties(x => new
                {
                    x.ID,
                    x.UserName,
                    x.Password
                });
                map.ToTable("Users");
            }).Map(map =>
            {
                map.Properties(x => new
                {
                    x.ID,
                    x.FirstName,
                    x.LastName,
                    x.Email,
                    x.Address,
                    x.PhoneNumber,
                    x.Region,
                    x.Country
                });
                map.ToTable("User Details");
            });

            //many to many
            modelBuilder.Entity<Teacher>() //leftmap =>teacher - rightmap=>student
                .HasMany(x => x.Students) //hasmany birdencok... x(teacher) birden çok student'ı olur
                .WithMany(x => x.Teachers)//withmany onunla beraber... x(student) birden çok teacher'ı olur.
                .Map(map => 
                {
                    map.ToTable("TeachersandStudents"); //tablo adı Totable
                    map.MapLeftKey("TeacherId"); //solanahtar => yukarıdaki leftmap(Teacher) teacher'a teacherId baglıcak
                    map.MapRightKey("StudentId");//tam tersi...
                });


            base.OnModelCreating(modelBuilder);
        }

    }
}
