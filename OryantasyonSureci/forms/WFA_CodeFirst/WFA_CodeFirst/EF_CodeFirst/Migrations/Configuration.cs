namespace EF_CodeFirst.Migrations
{
    using EF_CodeFirst.ORM.Entity;
    using System;
    using System.Data.Entity;
    using System.Data.Entity.Migrations;
    using System.Linq;

    internal sealed class Configuration : DbMigrationsConfiguration<EF_CodeFirst.ORM.Context.ProjectContext>
    {
        public Configuration()
        {
            AutomaticMigrationsEnabled = true;
        }

        protected override void Seed(EF_CodeFirst.ORM.Context.ProjectContext context) //metotta yok tanımlı db'miz context adı ile teslim edilmiş.
        {
            #region kendi açıklamaları
            //  This method will be called after migrating to the latest version.

            //  You can use the DbSet<T>.AddOrUpdate() helper extension method
            //  to avoid creating duplicate seed data. 
            #endregion

            //Herhangi bir kategori yoksa

            if (!context.Categories.Any()) //Categorilerde ekleyeceğimiz kategori yoksa dedik. Any metodu ile.. yoksa ürünü ekleyecek. update databeslerde sürekli ekleme yapmayacak.
            {
                Category category = new Category();
                category.CategoryName = "Beverages";
                category.Description = "asdsadasd";
                context.Categories.Add(category);
                context.SaveChanges();
            }

            //Herhangi bir tedarikçi yoksa
            if (!context.Suppliers.Any())
            {
                Supplier supplier = new Supplier();
                supplier.CompanyName = "Adam Ticaret";
                context.Suppliers.Add(supplier);
                context.SaveChanges();
            }
            //Herhangi bir ürün yoksa
            if (!context.Products.Any())
            {
                Product product = new Product();
                product.ProductName = "Chai";
                product.UnitPrice = 15;
                product.CategoryId = context.Categories.FirstOrDefault(x => x.CategoryName == "Beverages").ID; //Beverages olan kategorinin ID'si ne ise o Kategoriye eklemek istediğimiz için bunu kullandık. Bize ID'yi vericek.
                product.SupplierId = context.Suppliers.FirstOrDefault(x => x.CompanyName == "Adam Ticaret").ID;
                context.Products.Add(product);
                context.SaveChanges();
            }
        }
    }
}
