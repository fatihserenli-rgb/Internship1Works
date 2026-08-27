using DataAccessLayer.Abstracts;
using DataAccessLayer.Context;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer.EntityFramework
{
    public class EfProductDal:IProductDal
    {
        public void Insert(Product product)
        {
            // context nesnesini yaratıyoruz
            using (var context = new ECommerceContext())
            {
                context.Add(product);  // EF Core'un hazır Ekleme metodu
                context.SaveChanges(); // Veritabanına kaydet
            }
        }

        public void Delete(Product product)
        {
            using (var context = new ECommerceContext())
            {
                context.Remove(product); // EF Core'un hazır Silme metodu
                context.SaveChanges();
            }
        }

        public void Update(Product product)
        {
            using (var context = new ECommerceContext())
            {
                context.Update(product); // EF Core'un hazır Güncelleme metodu
                context.SaveChanges();
            }
        }

        public List<Product> GetAll()
        {
            using (var context = new ECommerceContext())
            {
                return context.Products.ToList(); // Tablodaki verileri listeye çevir
            }
        }

        public Product GetById(int id)
        {
            using (var context = new ECommerceContext())
            {
                return context.Products.Find(id); // Id'ye göre bul getir
            }
        }
    }
}
