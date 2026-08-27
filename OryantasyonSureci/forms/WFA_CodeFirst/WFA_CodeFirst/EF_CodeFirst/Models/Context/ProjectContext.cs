

using EF_CodeFirst.ORM.Entity;
using System.Data.Entity; //DbContext nesnesini barındıran kütüphane

namespace EF_CodeFirst.ORM.Context
{
    public class ProjectContext:DbContext
    {
        //Nuget Package Manager (NPM)
        /*
         .Net ortamında kullanmak istediğimiz farklı kütüphaneleri çekebildiğimiz paket yöneticisidir. Projeye sağ tıkladıktan sonra "Manage Nuget Package" menüsünden ulaşabilirsiniz.
         */

        public ProjectContext()
        {
            Database.Connection.ConnectionString = "server=DESKTOP-JOE5KI8\\SQLEXPRESS02;database=ProjectDB;Trusted_Connection=True;";
        }

        //DbSet<> => DbSet, generic bir yapıdır dışarıdan almış olduğu nesneyi veri tabanı objesi haline getirir.

        public DbSet<Category> Categories { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Supplier> Suppliers { get; set; }

        //Tools=> nuget Package Manager => package manager console açıldıktan sonra console keranına aşağıdaki kodu yazarak migration'ı aktif etmemiz gerekmektedir. Aktif edildikten sonra proje içerisinde Migrations isminde bir klasör ve bu klasöt içerisinde configuration isminde bir class oluşturacak. Configuration.cs isimli class'ın constructor'ında bulunan AutomaticMigrationsEnable özelliğini true olarak değiştirip kaydedin.
        //aşağıdaki kod => enable-migrations

        //database'i güncellemek için update-database yazıyoruz console'a. Silme gibi işlemlerde uyarı veriyor. o zaman update-database -force yazılmalı.
    }
}
