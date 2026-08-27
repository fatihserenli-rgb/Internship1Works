using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace WFA_EF_Performance
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnConnected_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();

            string adres = "Server=localhost\\SQLEXPRESS;Database=NORTHWND;Trusted_Connection=True;";

            // UI (ListBox) donmasını önlemek için verileri önce bu sepete toplayacağız
            List<int> siparisler = new List<int>();

            using (SqlConnection baglanti = new SqlConnection(adres))
            {
                using (SqlCommand komut = new SqlCommand("SELECT OrderID FROM Orders", baglanti))
                {
                    baglanti.Open(); // Kapıyı açıyoruz

                    using (SqlDataReader dr = komut.ExecuteReader())
                    {
                        while (dr.Read())
                        {
                            // ListBox'a değil, RAM'deki (bellekteki) listemize ekliyoruz (Çok Hızlı)
                            siparisler.Add(dr.GetInt32(0));
                        }
                    } // dr kapandı
                } // komut kapandı
            } // bağlantı güvenle kapandı

            // Döngü tamamen bittikten sonra 830 satırı TEK SEFERDE ListBox'a basıyoruz
            listBox1.DataSource = siparisler;

            sw.Stop();
            lblEntityFramework.Text = sw.ElapsedMilliseconds.ToString() + " ms";
        }

        private void btnDisConnected_Click(object sender, EventArgs e)
        {
            System.Diagnostics.Stopwatch sw = System.Diagnostics.Stopwatch.StartNew();

            string adres = "Server=localhost\\SQLEXPRESS;Database=NORTHWND;Trusted_Connection=True;";
            DataTable dt = new DataTable();

            // SqlConnection nesnesi yok! Sadece adres metnini (string) veriyoruz.
            // Arka planda kendi SqlConnection'ını oluşturup, veriyi çekip, bağlantıyı yok edecek.
            using (SqlDataAdapter adapter = new SqlDataAdapter("SELECT OrderID FROM Orders", adres))
            {
                adapter.Fill(dt);
            }

            listBox2.DataSource = dt;
            listBox2.DisplayMember = "OrderID";

            sw.Stop();
            lblDisconnected.Text = sw.ElapsedMilliseconds.ToString() + " ms";
        }

        private void btnEntityFramework_Click(object sender, EventArgs e)
        {
            DateTime baslangic = DateTime.Now;
            NorthwindEntities db = new NorthwindEntities();
            listBox3.DataSource = db.Orders.ToList();
            listBox3.DisplayMember = "OrdeRID";
            DateTime bitis = DateTime.Now;
            TimeSpan ts = bitis - baslangic;
            lblEntityFramework.Text = ts.Milliseconds.ToString();
        }
    }
}
