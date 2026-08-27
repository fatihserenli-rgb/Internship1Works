
using BusinessLayer.Concrete;
using DataAccessLayer.EntityFramework;
using EntityLayer.Concrete;

public class Program
{
    static void Main(string[] args)
    {
        // 1. HAZIRLIK: İş Katmanını (Beyni) ayağa kaldırıyoruz.
        // BLL bizden bir DAL istiyordu. Ona diyoruz ki: "Veritabanı işlemleri için Entity Framework kullan (EfProductDal)."
        ProductManager productManager = new ProductManager(new EfProductDal());
        //Category category = new Category();
        //category.CategoryName = "denenme";
        // 2. KULLANICI ETKİLEŞİMİ: Kullanıcının ekrandan veri girdiğini hayal edelim.
        Product yeniUrun = new Product();
        yeniUrun.ProductId = 2;
        yeniUrun.CategoryId = 1; // Daha önce eklenmiş bir kategori ID'si olmalı
        yeniUrun.ProductName = "Mouse";
        yeniUrun.UnitPrice = 1000;
        yeniUrun.UnitsInStock = 75;

        try
        {
            // 3. İŞLEM BAŞLIYOR: UI doğrudan veritabanına değil, İş Katmanına (Manager) gidiyor.
            Console.WriteLine("Ürün ekleniyor, lütfen bekleyin...");

            //Console.WriteLine($"ürün adı {yeniUrun.ProductName}");
            //productManager.Add(yeniUrun); // Kurallar kontrol edilecek, uygunsa DAL'a iletilecek.
            foreach (var item in productManager.GetAll()) {
                Console.WriteLine($"ürün adı {item.ProductName}, ürün id : {item.ProductId}");
            }
            /*Product urun = productManager.GetById(2);
            Console.WriteLine($"ürün adı {urun.ProductName}");*/

            Console.WriteLine("İşlem Başarılı: Ürün veritabanına kaydedildi!");
        }
        catch (Exception ex)
        {
            // Eğer BLL'de yazdığımız kurallara (Fiyat <= 0 veya İsim boş) takılırsa, BLL bir hata fırlatacak.
            // O hatayı burada yakalayıp kullanıcıya gösteriyoruz.
            Console.WriteLine("HATA: " + ex.Message);
        }

        //Console.ReadLine(); // Ekranın kapanmaması için
    }
}