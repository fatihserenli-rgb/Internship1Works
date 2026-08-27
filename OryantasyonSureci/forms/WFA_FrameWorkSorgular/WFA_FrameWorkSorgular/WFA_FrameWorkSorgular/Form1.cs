using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Data.SqlClient;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WFA_FrameWorkSorgular
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        NorthwindEntities db = new NorthwindEntities();
        private void btnSorguBir_Click(object sender, EventArgs e)
        {
            //Soru

            //Fiyatı 20 ile 50 arasında olan ürünlerin ID,Ürünadı,fiyatı,stok miktarı ve kategori adını listeleyin.
            //T-SQL
            /*
             select ProductID,ProductName,UnitPrice,UnitsInStock,CategoryName as 'CategoryName' from Products p join Categories c on c.CategoryID=p.CategoryID Where UnitPrice>20 and UnitPrice<50
             */

            /*string adres = "Server=localhost\\SQLEXPRESS;Database=NORTHWND;Trusted_Connection=True;";
            using (SqlConnection connection = new SqlConnection(adres))
            {
                using (SqlCommand command = new SqlCommand("SELECT P.ProductID,P.ProductName,P.UnitPrice,P.UnitsInStock,C.CategoryName FROM Products P JOIN Categories C ON P.CategoryID = C.CategoryID WHERE P.UnitPrice > 20 AND P.UnitPrice < 50", connection))
                {
                    connection.Open();
                    using (SqlDataReader dr = command.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            dataGridView1.add
                        }
                    }
                }
            }*/

            //Linq
            /*
            var result = from p in db.Products //bana p gelicek productstan
                         where p.UnitPrice > 20 && p.UnitPrice < 50 //filtreledik
                         select new
                         {
                             p.ProductID,
                             p.ProductName,
                             p.UnitPrice,
                             p.UnitsInStock,
                             p.Category.CategoryName
                         };
            dataGridView1.DataSource = result.ToList();*/

            //Linq to Entity//asda
            var result = db.Products.Where(x => x.UnitPrice > 20 && x.UnitPrice < 50).Select(x => new //Lambda ile yapılış x=>x.property --ilk x products olarak algılıyor.
            {
                x.ProductID,
                x.ProductName,
                x.UnitPrice,
                x.UnitsInStock,
                x.Category.CategoryName
            }).ToList();
            dataGridView1.DataSource = result;

        }

        private void btnSorgu2_Click(object sender, EventArgs e)
        {

            //Soru
            /*
             * Siparişler tablosundan müşteri şirket adı,çalışan adı ve soyadı, sipariş ID'si,Sipariş tarihi ve KargoŞirket adını getiren sorgu yazın
             */

            /*var result = from O in db.Orders
                         select new
                         {
                             O.Customer.CompanyName,
                             CalisanAdSoyad = O.Employee.FirstName + " " + O.Employee.LastName,
                             O.OrderID,
                             O.OrderDate,
                             O.ShipVia
                         };

            dataGridView1.DataSource = result.ToList();*/

            var result = db.Orders.Select(x => new
            {
                x.Customer.CompanyName,
                CalisanAdSoyad = x.Employee.FirstName + " " + x.Employee.LastName,
                x.OrderID,
                x.OrderDate,
                x.ShipVia
            });

            dataGridView1.DataSource = result.ToList();
        }

        private void btnSorgu3_Click(object sender, EventArgs e)
        {
            //Müşteri tablosunda bulunan 'CompanyName' içerisinde "restaurant"geçen müşterileri listeleyin

            //T-SQL
            //select * from Customers where CompanyName like '%restaurant%'

            //Linq

            var result = from C in db.Customers
                         where C.CompanyName.Contains("restaurant")
                         select new
                         {
                             C.CustomerID,
                             C.CompanyName,
                             C.ContactName
                         };
            dataGridView1.DataSource = result.ToList();

            //Linq to Entity

        }

        private void btnSorgu4_Click(object sender, EventArgs e)
        {
            //kategorisi beverages olan ve ürün adı "kola" fiyatı 5 stok adet 500 olan ürünü ekleyin

            //T-SQL

            //insert into Products (ProductName,CategoryID,UnitPrice,UnitsInStock) values ('Kola',1,5,500)

            var category = db.Categories.FirstOrDefault(c => c.CategoryName == "Beverages");

            if (category != null)
            {
                // 2. Adım: Yeni ürünü oluşturuyoruz
                Product newProduct = new Product
                {
                    ProductName = "Kola",
                    UnitPrice = 5,
                    UnitsInStock = 500,
                    CategoryID = category.CategoryID // Bulduğumuz kategorinin ID'sini bağlıyoruz
                };

                // 3. Adım: Ürünü Entity Framework'ün takip listesine ekliyoruz
                db.Products.Add(newProduct);

                // 4. Adım: Değişiklikleri veritabanına yansıtıyoruz (SQL INSERT komutunu bu çalıştırır)
                db.SaveChanges();

            }
            //Ekleme İşlemi
        }

        private void btnSorgu5_Click(object sender, EventArgs e)
        {
            // Fiyatı 20'den büyük veya 100'den küçük olan ürünlerin ilk 3'nü getiren sorgu.
            var result = db.Products.Where(x => x.UnitPrice > 20 && x.UnitPrice < 100).Take(3).ToList();
            dataGridView1.DataSource = result;//

        }

        private void btnSorgu6_Click(object sender, EventArgs e)
        {

            //Janet'in almış olduğu siparişleri listeleyin

            //T-SQL

            //select * from Orders Where EmployeeID = (Select EmployeeID from Employees Where FirstName = 'Janet')

            //Linq
            //Linq to entity

            var result = db.Orders.Where(x => x.Employee.FirstName == "Janet").ToList();
            dataGridView1.DataSource = result;
        }

        private void btnSorgu7_Click(object sender, EventArgs e)
        {
            //ürün adında r ile başlayan t ile biten ürünler nelerdir.

            //T-SQL
            //
            //Select * from Product Where ProductName like 'r%t'
            var result3 = db.Products.Where(x => x.ProductName.StartsWith("r"));
            //Linq

            //Linq to entity/

            Stopwatch watch1 = Stopwatch.StartNew();
            watch1.Start();
            var result = db.Products;
            watch1.Stop();

            Stopwatch watch2 = Stopwatch.StartNew();
            watch2.Start();
            var result2 = db.Products.Where(x => DbFunctions.Like(x.ProductName, "%yru%"));
            watch2.Stop();

            MessageBox.Show($"W1: {watch1.Elapsed.TotalMilliseconds} \r\n W2: {watch2.Elapsed.TotalMilliseconds}");

            dataGridView1.DataSource = result.ToList();
        }

        private void btnSorgu8_Click(object sender, EventArgs e)
        {

            Product product = db.Products.Find(6);
            if (product == null)
                MessageBox.Show("dont have product");
            else
                MessageBox.Show($"Product Name: {product.ProductName}");
        }

        private void btnSorgu9_Click(object sender, EventArgs e)
        {
            //Hangi kategoriden stokta toplam ne kadar ürün var ?

            //T-SQL

            //select c.CategoryName,sum(p.UnitsInStock) from Products p join Categories c on p.CategoryID=c.CategoryID group by c.CategoryName            
            //Linq

            //Linq To Entity

            var result = db.Products
               .GroupBy(p => p.Category.CategoryName) // Kategorinin adına göre grupluyoruz
               .Select(g => new
               {
                   KategoriAdi = g.Key,              // Grupladığımız alan (CategoryName)
                   ToplamStok = g.Sum(p => p.UnitsInStock) // Gruptaki stokları topluyoruz
               })
               .ToList();

            dataGridView1.DataSource = result;
        }

        private void btnSorgu10_Click(object sender, EventArgs e)
        {
            //En pahalı ve en ucuz ürünler hangileri

            //Ürünlerden en az stok olan en fazla stok olanların sayılarını getiren sorgu

            var enPahaliUrun = db.Products
                     .OrderByDescending(p => p.UnitPrice)
                     .FirstOrDefault();

            var enUcuzUrun = db.Products
                               .OrderBy(p => p.UnitPrice)
                               .FirstOrDefault();
            var sonuc1 = new
            {
                EnPahali = enPahaliUrun?.ProductName,
                EnPahaliFiyat = enPahaliUrun?.UnitPrice,
                EnUcuz = enUcuzUrun?.ProductName,
                EnUcuzFiyat = enUcuzUrun?.UnitPrice
            };

            // Method Syntax
            var enAzStokSayisi = db.Products.Min(p => p.UnitsInStock);
            var enFazlaStokSayisi = db.Products.Max(p => p.UnitsInStock);

            // Tek bir anonim tip içinde birleştirmek isterseniz:
            var stokOzeti = new
            {
                EnAzStokMiktari = db.Products.Min(p => p.UnitsInStock),
                EnFazlaStokMiktari = db.Products.Max(p => p.UnitsInStock)
            };

            var result = new[] {
                new
                {
                    EnPahali = enPahaliUrun?.ProductName,
                    EnPahaliFiyat = enPahaliUrun?.UnitPrice,
                    EnUcuz = enUcuzUrun?.ProductName,
                    EnUcuzFiyat = enUcuzUrun?.UnitPrice,
                    EnAzStokMiktari = stokOzeti?.EnAzStokMiktari,
                    EnFazlaStokMiktari = stokOzeti?.EnFazlaStokMiktari
                }
            }.ToList();
            dataGridView1.DataSource = result;
        }

        private void btnSorgu11_Click(object sender, EventArgs e)
        {
            //Fiyatı 200'den fazla olan ürünü getiren sorgu.
            var result = db.Products.Where(x => x.UnitPrice > 200).ToList();
            dataGridView1.DataSource= result;
          
        }

        private void btnSorgu12_Click(object sender, EventArgs e)
        {
            //Çalışanların ülkelerini listeleyin
            var result = db.Employees.Select(x => new
                {
                    CalisanAdi = x.FirstName + " " + x.LastName,
                    x.Country
                }
            ).ToList();
            dataGridView1.DataSource= result;
           
        }

        private void btnSorgu13_Click(object sender, EventArgs e)
        {
            var result = db.Customers
               .Select(c => new
               {
                   MusteriAdi = c.CompanyName,
                   SiparisSayisi = c.Orders.Count
               })
               .ToList();

            dataGridView1.DataSource = result;

        }

        private void btnSorgu14_Click(object sender, EventArgs e)
        {
            //Hangi Siparişten ne kadar gelir elde edilmiş ?
            var result = db.Orders
               .Select(o => new
               {
                   SiparisID = o.OrderID,
                   Musteri = o.Customer.CompanyName,
                   // İhtiyacımız olan detay verilerini çekiyoruz
                   Detaylar = o.Order_Details.Select(od => new
                   {
                       od.Quantity,
                       od.UnitPrice,
                       od.Discount
                   })
               })
               .ToList() // .ToList() yazarak veriyi C# belleğine çektik!
               .Select(o => new
               {
                   o.SiparisID,
                   o.Musteri,
                   // Artık tamamen C# kodu çalıştığı için hata verme ihtimali 0'dır
                   ToplamGelir = o.Detaylar.Sum(od => (decimal)od.Quantity * od.UnitPrice * (1 - (decimal)od.Discount))
               })
               .ToList();

            dataGridView1.DataSource = result;//
        }
    }
}
