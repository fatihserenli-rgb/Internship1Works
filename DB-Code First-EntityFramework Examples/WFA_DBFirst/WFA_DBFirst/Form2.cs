using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.Entity;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using WFA_DBFirst.northwind;
namespace WFA_DBFirst
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }


        // 1. db nesnesini Form seviyesine (Global) taşıyoruz ki tüm butonlar erişebilsin
        private NORTHWNDEntities db = new NORTHWNDEntities();

        public Form2(Role role)
        {
            InitializeComponent();
            this.role = role;
        }
        private Role role;
        private void Form2_Load(object sender, EventArgs e)
        {
            // 1. Verileri belleğe yüklüyoruz
            db.Employees.Load();

            // 2. DataGridView'i Canlı Liste (BindingList) ile bağlıyoruz.
            // Bu sayede SaveChanges yapmasak bile ekleme/silme/güncelleme ekranda anında görünür!
            dataGridView1.DataSource = db.Employees.Local.ToBindingList();

            // Otomatik üretilen ID'nin hücreden elle değiştirilmesini engelliyoruz
            if (dataGridView1.Columns["EmployeeID"] != null)
                dataGridView1.Columns["EmployeeID"].ReadOnly = true;

            foreach (var item in role.Authorities)
            {
                if(item.AuthorityName == "Adding")
                {
                    groupBox1.Visible = true;
                    button1.Visible = true;
                }
                if(item.AuthorityName == "Deleting")
                {
                    button2.Visible = true;
                    button1.Visible = true;
                }
                if(item.AuthorityName == "Viewing")
                {
                    dataGridView1.Visible = true;
                }
                if(item.AuthorityName == "Updating")
                {
                    dataGridView1.ReadOnly = false;
                    button1.Visible = true;
                }
            }
        }

        private void Form2_FormClosed(object sender, FormClosedEventArgs e)
        {
            // Form kapanırken db bağlantısını temizlemek iyi bir pratiktir
            db.Dispose();
            Application.Exit();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Ekranda yapılan tüm değişiklikleri (eklenenler ve güncellenenler) DB'ye yazar
                db.SaveChanges();
                MessageBox.Show("Değişiklikler başarıyla kaydedildi!", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Kaydedilirken hata oluştu: " + ex.Message);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow != null)
            {
                //NORTHWNDEntities ent = new NORTHWNDEntities();
                var secilenCalisan = (Employee)dataGridView1.CurrentRow.DataBoundItem;
                DialogResult cevap = MessageBox.Show(secilenCalisan.FirstName + " adlı çalışanı silmek istediğinize emin misiniz?", "Silme Onayı", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (cevap == DialogResult.Yes)
                {
                    // Veritabanından sil
                    db.Employees.Remove(secilenCalisan);

                    // Değişikliği kalıcı yap (Eğer hemen silinmesini istemiyorsan bunu btnKaydet içine de bırakabilirsin)
                    //ent.SaveChanges();
                }
            } else
            {
                MessageBox.Show("Lütfen silinecek satırı seçin.");
            }
        }

        private void Ekle_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtAd.Text) || string.IsNullOrWhiteSpace(txtSoyad.Text))
            {
                MessageBox.Show("Ekleme başarısız:Yeni çalışanın adı ve soyadının belirtilmesi zorunludur!");
                return;
            }
            //NORTHWNDEntities ent = new NORTHWNDEntities();
            Employee employee = new Employee();
            employee.FirstName = txtAd.Text;
            employee.LastName = txtSoyad.Text;

            db.Employees.Add(employee);
            //ent.SaveChanges();

            txtAd.Clear();
            txtSoyad.Clear();
        }
    }
}