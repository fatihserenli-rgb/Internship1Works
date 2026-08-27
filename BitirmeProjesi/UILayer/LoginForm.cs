using DataAccessLayer.Entity;
using Teknoroma.Business.Concrete;
using UILayer.Forms;

namespace UILayer
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
        }
        private User _user;
        UserManager userManager = new UserManager();
        private void btnEnter_Click(object sender, EventArgs e)
        {
            string username = txtUserName.Text;
            string password = txtPassword.Text;
            try
            {
                User user = userManager.Login(username, password);
                _user = user;
                HashSet<string> permissions = new HashSet<string>();
                foreach (var item in user.Role.RolePermissions)
                {
                    permissions.Add(item.Permission.PermissionName);
                }

                if (permissions.Contains("Satýþ iþlemleri"))
                {
                    tsmSatýsislemleri.Visible = true;
                    if (permissions.Contains("Mobil Satýþ Faturasý"))
                    {
                        tsmMobilSatýsFaturasiKes.Visible = true;
                    }
                }
                if (permissions.Contains("Depo ve Stok Ýþlemleri"))
                {
                    tsmDepoveStokIslemleri.Visible = true;
                }
                if (permissions.Contains("Yönetim ve Tanýmlamalar"))
                {
                    tsmYonetimveTanimlamalar.Visible = true;
                }
                if (permissions.Contains("Muhasebe Ýþlemleri"))
                {
                    tsmMuhasebeIslemleri.Visible = true;
                }
                if (permissions.Contains("Teknik Servis ve Destek"))
                {
                    tsmTeknikServisveDestek.Visible = true;
                    if (permissions.Contains("Sorunlarý Yönet / Takip et"))
                    {
                        tsmSorunlariYonetTakipEt.Visible = true;
                    }
                }
                if (permissions.Contains("Raporlar"))
                {
                    tsmRaporlar.Visible = true;
                    if (permissions.Contains("Stok Takip Raporu"))
                    {
                        tsmStokTakipRaporu.Visible = true;
                    }
                    if (permissions.Contains("En Çok Satan Ürünler Raporu"))
                    {
                        tsmEnCokSatanUrunlerRaporu.Visible = true;
                    }
                    if (permissions.Contains("Tedarikçi Hareket Raporu"))
                    {
                        tsmTedarikciHareketRaporu.Visible = true;
                    }
                    if (permissions.Contains("Mali Gider Raporu"))
                    {
                        tsmMaliGiderRaporu.Visible = true;
                    }
                }

                txtUserName.Visible = false;
                txtPassword.Visible = false;
                btnEnter.Visible = false;
                lblPassword.Visible = false;
                lblUserName.Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        void Settings(Form childForm)
        {
            bool durum = false;
            this.Width = childForm.Width + 5;
            this.Height = childForm.Height + 30;
            foreach (Form _child in MdiChildren)
            {
                if (_child.Text == childForm.Text)
                {
                    durum = true;
                    _child.Activate();
                }
                else
                {
                    _child.Close();
                }
            }
            if (durum == false)
            {
                childForm.MdiParent = this;
                childForm.FormBorderStyle = FormBorderStyle.None;
                childForm.StartPosition = FormStartPosition.Manual;
                childForm.Show();
            }
        }


        private void tsmUrunYonetimi_Click(object sender, EventArgs e)
        {
            Settings(new ProductManagement());
        }

        private void tsmMalAlim_Click(object sender, EventArgs e)
        {
            Settings(new MalTedarikForm());
        }

        private void tsmYeniSatis_Click(object sender, EventArgs e)
        {
            Settings(new YeniSatisForm(_user));
        }

        private void tsmKasaTalepleri_Click(object sender, EventArgs e)
        {
            Settings(new KasaTalepleriForm());
        }

        private void tsmYeniGiderGirisi_Click(object sender, EventArgs e)
        {
            Settings(new YeniGiderForm());
        }

        private void tsmMobilSatýsFaturasiKes_Click(object sender, EventArgs e)
        {
            Settings(new MobilSatisFaturaForm());
        }

        private void tsmTedarikciHareketRaporu_Click(object sender, EventArgs e)
        {
            Settings(new TedarikHareketReportForm());
        }

        private void tsmMaliGiderRaporu_Click(object sender, EventArgs e)
        {
            Settings(new MaliGiderReport());
        }

        private void tsmSatýsvePrimRaporu_Click(object sender, EventArgs e)
        {
            Settings(new SatisVePrimRaporuForm(_user));
        }

        private void tsmStokTakipRaporu_Click(object sender, EventArgs e)
        {
            Settings(new StokTakipRaporForm());
        }

        private void tsmEnCokSatanUrunlerRaporu_Click(object sender, EventArgs e)
        {
            Settings(new EnCokSatanlarRaporForm());
        }

        private void tsmGecmisGiderleriListele_Click(object sender, EventArgs e)
        {
            Settings(new GiderleriListeleForm());
        }

        private void tsmKritikStokUyarilari_Click(object sender, EventArgs e)
        {
            Settings(new KritikStokUyariForm());
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {

        }

        private void tsmKategoriYonetimi_Click(object sender, EventArgs e)
        {
            Settings(new KategoriYonetimiForm());
        }

        private void tsmTedarikciYonetimi_Click(object sender, EventArgs e)
        {
            Settings(new TedarikciYonetimForm());
        }

        private void tsmPersonelYonetimi_Click(object sender, EventArgs e)
        {
            Settings(new PersonelYonetimiForm());
        }

        private void tsmYeniSorunBildir_Click(object sender, EventArgs e)
        {
            Settings(new YeniSorunBildirForm(_user));
        }

        private void tsmSorunlariYonetTakipEt_Click(object sender, EventArgs e)
        {
            Settings(new SorunlariYonetForm());
        }
    }
}
