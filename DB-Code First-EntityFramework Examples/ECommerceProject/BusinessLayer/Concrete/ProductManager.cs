using BusinessLayer.Abstract;
using DataAccessLayer.Abstracts;
using EntityLayer.Concrete;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrete
{
    public class ProductManager : IProductService
    {
        // 1. DİKKAT: Sadece Interface'i tanımlıyoruz, EfProductDal yazmıyoruz!
        private readonly IProductDal _productDal;

        // 2. Yapıcı Metot (Constructor Injection)
        // Diyoruz ki: "Bu sınıfın çalışması için bana IProductDal kurallarına uyan bir kiler görevlisi ver."
        public ProductManager(IProductDal productDal)
        {
            _productDal = productDal;
        }

        public void Add(Product product)
        {
            // İŞ KURALLARI (BUSINESS RULES) BURAYA YAZILIR
            if (string.IsNullOrEmpty(product.ProductName))
            {
                throw new Exception("Ürün adı boş geçilemez!"); // İşlemi durdur
            }

            if (product.UnitPrice <= 0)
            {
                throw new Exception("Ürün fiyatı 0 veya 0'dan küçük olamaz!"); // İşlemi durdur
            }

            // Eğer kurallardan başarıyla geçerse, DAL katmanına "Artık bunu kaydedebilirsin" diyoruz.
            _productDal.Insert(product);
        }

        public void Delete(Product product)
        {
            _productDal.Delete(product);
        }

        public List<Product> GetAll()
        {
            return _productDal.GetAll();
        }

        public Product GetById(int id)
        {
            return _productDal.GetById(id);
        }

        public void Update(Product product)
        {
            _productDal.Update(product);
        }
    }
}
