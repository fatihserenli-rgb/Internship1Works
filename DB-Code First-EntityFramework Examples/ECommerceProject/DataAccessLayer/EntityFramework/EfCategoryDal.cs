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
    public class EfCategoryDal:ICategoryDal
    {
        public void Insert(Category category)
        {
            using (var context = new ECommerceContext())
            {
                context.Add(category);  // Çevirmene "Bunu ekle" diyoruz
                context.SaveChanges();  // Çevirmen işlemi onaylayıp veritabanına yolluyor
            }
        }

        public void Delete(Category category)
        {
            using (var context = new ECommerceContext())
            {
                context.Remove(category);
                context.SaveChanges();
            }
        }

        public void Update(Category category)
        {
            using (var context = new ECommerceContext())
            {
                context.Update(category);
                context.SaveChanges();
            }
        }

        public List<Category> GetAll()
        {
            using (var context = new ECommerceContext())
            {
                return context.Categories.ToList(); // Categories tablosunu listele
            }
        }

        public Category GetById(int id)
        {
            using (var context = new ECommerceContext())
            {
                return context.Categories.Find(id); // Id'ye göre tek bir kategori bul
            }
        }
    }
}
