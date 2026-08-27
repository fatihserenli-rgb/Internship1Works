namespace UILayer
{
    partial class LoginForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            txtUserName = new TextBox();
            txtPassword = new TextBox();
            lblUserName = new Label();
            lblPassword = new Label();
            btnEnter = new Button();
            menuStrip1 = new MenuStrip();
            tsmSatısislemleri = new ToolStripMenuItem();
            tsmYeniSatis = new ToolStripMenuItem();
            tsmMobilSatısFaturasiKes = new ToolStripMenuItem();
            tsmDepoveStokIslemleri = new ToolStripMenuItem();
            tsmKasaTalepleri = new ToolStripMenuItem();
            tsmKritikStokUyarilari = new ToolStripMenuItem();
            tsmMalTedarigi = new ToolStripMenuItem();
            tsmYonetimveTanimlamalar = new ToolStripMenuItem();
            tsmUrunYönetimi = new ToolStripMenuItem();
            tsmKategoriYonetimi = new ToolStripMenuItem();
            tsmTedarikciYonetimi = new ToolStripMenuItem();
            tsmPersonelYonetimi = new ToolStripMenuItem();
            tsmMuhasebeIslemleri = new ToolStripMenuItem();
            tsmYeniGiderGirisi = new ToolStripMenuItem();
            tsmGecmisGiderleriListele = new ToolStripMenuItem();
            tsmTeknikServisveDestek = new ToolStripMenuItem();
            tsmYeniSorunBildir = new ToolStripMenuItem();
            tsmSorunlariYonetTakipEt = new ToolStripMenuItem();
            tsmRaporlar = new ToolStripMenuItem();
            tsmStokTakipRaporu = new ToolStripMenuItem();
            tsmSatisvePrimRaporu = new ToolStripMenuItem();
            tsmEnCokSatanUrunlerRaporu = new ToolStripMenuItem();
            tsmTedarikciHareketRaporu = new ToolStripMenuItem();
            tsmMaliGiderRaporu = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // txtUserName
            // 
            txtUserName.BackColor = Color.RosyBrown;
            txtUserName.Location = new Point(463, 217);
            txtUserName.Name = "txtUserName";
            txtUserName.Size = new Size(191, 27);
            txtUserName.TabIndex = 0;
            // 
            // txtPassword
            // 
            txtPassword.BackColor = Color.RosyBrown;
            txtPassword.Location = new Point(463, 276);
            txtPassword.Name = "txtPassword";
            txtPassword.Size = new Size(191, 27);
            txtPassword.TabIndex = 1;
            txtPassword.UseSystemPasswordChar = true;
            // 
            // lblUserName
            // 
            lblUserName.AutoSize = true;
            lblUserName.BackColor = SystemColors.ActiveBorder;
            lblUserName.Location = new Point(362, 220);
            lblUserName.Name = "lblUserName";
            lblUserName.Size = new Size(95, 20);
            lblUserName.TabIndex = 2;
            lblUserName.Text = "Kullanıcı Adı:";
            // 
            // lblPassword
            // 
            lblPassword.AutoSize = true;
            lblPassword.BackColor = SystemColors.ActiveBorder;
            lblPassword.Location = new Point(415, 279);
            lblPassword.Name = "lblPassword";
            lblPassword.Size = new Size(42, 20);
            lblPassword.TabIndex = 3;
            lblPassword.Text = "Şifre:";
            // 
            // btnEnter
            // 
            btnEnter.BackColor = Color.DarkGray;
            btnEnter.Location = new Point(499, 332);
            btnEnter.Name = "btnEnter";
            btnEnter.Size = new Size(116, 42);
            btnEnter.TabIndex = 4;
            btnEnter.Text = "Giriş Yap";
            btnEnter.UseVisualStyleBackColor = false;
            btnEnter.Click += btnEnter_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { tsmSatısislemleri, tsmDepoveStokIslemleri, tsmYonetimveTanimlamalar, tsmMuhasebeIslemleri, tsmRaporlar, tsmTeknikServisveDestek });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1106, 28);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // tsmSatısislemleri
            // 
            tsmSatısislemleri.DropDownItems.AddRange(new ToolStripItem[] { tsmYeniSatis, tsmMobilSatısFaturasiKes });
            tsmSatısislemleri.Name = "tsmSatısislemleri";
            tsmSatısislemleri.Size = new Size(114, 24);
            tsmSatısislemleri.Text = "Satış İşlemleri";
            tsmSatısislemleri.Visible = false;
            // 
            // tsmYeniSatis
            // 
            tsmYeniSatis.Name = "tsmYeniSatis";
            tsmYeniSatis.Size = new Size(247, 26);
            tsmYeniSatis.Text = "Yeni Satış";
            tsmYeniSatis.Click += tsmYeniSatis_Click;
            // 
            // tsmMobilSatısFaturasiKes
            // 
            tsmMobilSatısFaturasiKes.Name = "tsmMobilSatısFaturasiKes";
            tsmMobilSatısFaturasiKes.Size = new Size(247, 26);
            tsmMobilSatısFaturasiKes.Text = "Mobil Satış Faturası Kes";
            tsmMobilSatısFaturasiKes.Visible = false;
            tsmMobilSatısFaturasiKes.Click += tsmMobilSatısFaturasiKes_Click;
            // 
            // tsmDepoveStokIslemleri
            // 
            tsmDepoveStokIslemleri.DropDownItems.AddRange(new ToolStripItem[] { tsmKasaTalepleri, tsmKritikStokUyarilari, tsmMalTedarigi });
            tsmDepoveStokIslemleri.Name = "tsmDepoveStokIslemleri";
            tsmDepoveStokIslemleri.Size = new Size(172, 24);
            tsmDepoveStokIslemleri.Text = "Depo ve Stok İşlemleri";
            tsmDepoveStokIslemleri.Visible = false;
            // 
            // tsmKasaTalepleri
            // 
            tsmKasaTalepleri.Name = "tsmKasaTalepleri";
            tsmKasaTalepleri.Size = new Size(218, 26);
            tsmKasaTalepleri.Text = "Kasa Talepleri";
            tsmKasaTalepleri.Click += tsmKasaTalepleri_Click;
            // 
            // tsmKritikStokUyarilari
            // 
            tsmKritikStokUyarilari.Name = "tsmKritikStokUyarilari";
            tsmKritikStokUyarilari.Size = new Size(218, 26);
            tsmKritikStokUyarilari.Text = "Kritik Stok Uyarıları";
            tsmKritikStokUyarilari.Click += tsmKritikStokUyarilari_Click;
            // 
            // tsmMalTedarigi
            // 
            tsmMalTedarigi.Name = "tsmMalTedarigi";
            tsmMalTedarigi.Size = new Size(218, 26);
            tsmMalTedarigi.Text = "Mal Tedariği";
            tsmMalTedarigi.Click += tsmMalAlim_Click;
            // 
            // tsmYonetimveTanimlamalar
            // 
            tsmYonetimveTanimlamalar.DropDownItems.AddRange(new ToolStripItem[] { tsmUrunYönetimi, tsmKategoriYonetimi, tsmTedarikciYonetimi, tsmPersonelYonetimi });
            tsmYonetimveTanimlamalar.Name = "tsmYonetimveTanimlamalar";
            tsmYonetimveTanimlamalar.Size = new Size(189, 24);
            tsmYonetimveTanimlamalar.Text = "Yönetim ve Tanımlamalar";
            tsmYonetimveTanimlamalar.Visible = false;
            // 
            // tsmUrunYönetimi
            // 
            tsmUrunYönetimi.Name = "tsmUrunYönetimi";
            tsmUrunYönetimi.Size = new Size(213, 26);
            tsmUrunYönetimi.Text = "Ürün Yönetimi";
            tsmUrunYönetimi.Click += tsmUrunYonetimi_Click;
            // 
            // tsmKategoriYonetimi
            // 
            tsmKategoriYonetimi.Name = "tsmKategoriYonetimi";
            tsmKategoriYonetimi.Size = new Size(213, 26);
            tsmKategoriYonetimi.Text = "Kategori Yönetimi";
            tsmKategoriYonetimi.Click += tsmKategoriYonetimi_Click;
            // 
            // tsmTedarikciYonetimi
            // 
            tsmTedarikciYonetimi.Name = "tsmTedarikciYonetimi";
            tsmTedarikciYonetimi.Size = new Size(213, 26);
            tsmTedarikciYonetimi.Text = "Tedarikçi Yönetimi";
            tsmTedarikciYonetimi.Click += tsmTedarikciYonetimi_Click;
            // 
            // tsmPersonelYonetimi
            // 
            tsmPersonelYonetimi.Name = "tsmPersonelYonetimi";
            tsmPersonelYonetimi.Size = new Size(213, 26);
            tsmPersonelYonetimi.Text = "Personel Yönetimi";
            tsmPersonelYonetimi.Click += tsmPersonelYonetimi_Click;
            // 
            // tsmMuhasebeIslemleri
            // 
            tsmMuhasebeIslemleri.DropDownItems.AddRange(new ToolStripItem[] { tsmYeniGiderGirisi, tsmGecmisGiderleriListele });
            tsmMuhasebeIslemleri.Name = "tsmMuhasebeIslemleri";
            tsmMuhasebeIslemleri.Size = new Size(151, 24);
            tsmMuhasebeIslemleri.Text = "Muhasebe İşlemleri";
            tsmMuhasebeIslemleri.Visible = false;
            // 
            // tsmYeniGiderGirisi
            // 
            tsmYeniGiderGirisi.Name = "tsmYeniGiderGirisi";
            tsmYeniGiderGirisi.Size = new Size(247, 26);
            tsmYeniGiderGirisi.Text = "Yeni Gider Girişi";
            tsmYeniGiderGirisi.Click += tsmYeniGiderGirisi_Click;
            // 
            // tsmGecmisGiderleriListele
            // 
            tsmGecmisGiderleriListele.Name = "tsmGecmisGiderleriListele";
            tsmGecmisGiderleriListele.Size = new Size(247, 26);
            tsmGecmisGiderleriListele.Text = "Geçmiş Giderleri Listele";
            tsmGecmisGiderleriListele.Click += tsmGecmisGiderleriListele_Click;
            // 
            // tsmTeknikServisveDestek
            // 
            tsmTeknikServisveDestek.DropDownItems.AddRange(new ToolStripItem[] { tsmYeniSorunBildir, tsmSorunlariYonetTakipEt });
            tsmTeknikServisveDestek.Name = "tsmTeknikServisveDestek";
            tsmTeknikServisveDestek.Size = new Size(174, 24);
            tsmTeknikServisveDestek.Text = "Teknik Servis ve Destek";
            tsmTeknikServisveDestek.Visible = false;
            // 
            // tsmYeniSorunBildir
            // 
            tsmYeniSorunBildir.Name = "tsmYeniSorunBildir";
            tsmYeniSorunBildir.Size = new Size(257, 26);
            tsmYeniSorunBildir.Text = "Yeni Sorun Bildir";
            tsmYeniSorunBildir.Click += tsmYeniSorunBildir_Click;
            // 
            // tsmSorunlariYonetTakipEt
            // 
            tsmSorunlariYonetTakipEt.Name = "tsmSorunlariYonetTakipEt";
            tsmSorunlariYonetTakipEt.Size = new Size(257, 26);
            tsmSorunlariYonetTakipEt.Text = "Sorunları Yönet / Takip Et";
            tsmSorunlariYonetTakipEt.Visible = false;
            tsmSorunlariYonetTakipEt.Click += tsmSorunlariYonetTakipEt_Click;
            // 
            // tsmRaporlar
            // 
            tsmRaporlar.DropDownItems.AddRange(new ToolStripItem[] { tsmStokTakipRaporu, tsmSatisvePrimRaporu, tsmEnCokSatanUrunlerRaporu, tsmTedarikciHareketRaporu, tsmMaliGiderRaporu });
            tsmRaporlar.Name = "tsmRaporlar";
            tsmRaporlar.Size = new Size(80, 24);
            tsmRaporlar.Text = "Raporlar";
            tsmRaporlar.Visible = false;
            // 
            // tsmStokTakipRaporu
            // 
            tsmStokTakipRaporu.Name = "tsmStokTakipRaporu";
            tsmStokTakipRaporu.Size = new Size(282, 26);
            tsmStokTakipRaporu.Text = "Stok Takip Raporu";
            tsmStokTakipRaporu.Visible = false;
            tsmStokTakipRaporu.Click += tsmStokTakipRaporu_Click;
            // 
            // tsmSatisvePrimRaporu
            // 
            tsmSatisvePrimRaporu.Name = "tsmSatisvePrimRaporu";
            tsmSatisvePrimRaporu.Size = new Size(282, 26);
            tsmSatisvePrimRaporu.Text = "Satış ve Prim Raporu";
            tsmSatisvePrimRaporu.Click += tsmSatısvePrimRaporu_Click;
            // 
            // tsmEnCokSatanUrunlerRaporu
            // 
            tsmEnCokSatanUrunlerRaporu.Name = "tsmEnCokSatanUrunlerRaporu";
            tsmEnCokSatanUrunlerRaporu.Size = new Size(282, 26);
            tsmEnCokSatanUrunlerRaporu.Text = "En Çok Satan Ürünler Raporu";
            tsmEnCokSatanUrunlerRaporu.Visible = false;
            tsmEnCokSatanUrunlerRaporu.Click += tsmEnCokSatanUrunlerRaporu_Click;
            // 
            // tsmTedarikciHareketRaporu
            // 
            tsmTedarikciHareketRaporu.Name = "tsmTedarikciHareketRaporu";
            tsmTedarikciHareketRaporu.Size = new Size(282, 26);
            tsmTedarikciHareketRaporu.Text = "Tedarikçi Hareket Raporu";
            tsmTedarikciHareketRaporu.Visible = false;
            tsmTedarikciHareketRaporu.Click += tsmTedarikciHareketRaporu_Click;
            // 
            // tsmMaliGiderRaporu
            // 
            tsmMaliGiderRaporu.Name = "tsmMaliGiderRaporu";
            tsmMaliGiderRaporu.Size = new Size(282, 26);
            tsmMaliGiderRaporu.Text = "Mali Gider Raporu";
            tsmMaliGiderRaporu.Visible = false;
            tsmMaliGiderRaporu.Click += tsmMaliGiderRaporu_Click;
            // 
            // LoginForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1106, 600);
            Controls.Add(btnEnter);
            Controls.Add(lblPassword);
            Controls.Add(lblUserName);
            Controls.Add(txtPassword);
            Controls.Add(txtUserName);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "LoginForm";
            Text = "Form1";
            Load += LoginForm_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtUserName;
        private TextBox txtPassword;
        private Label lblUserName;
        private Label lblPassword;
        private Button btnEnter;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem tsmSatısislemleri;
        private ToolStripMenuItem tsmYeniSatis;
        private ToolStripMenuItem tsmMobilSatısFaturasiKes;
        private ToolStripMenuItem tsmDepoveStokIslemleri;
        private ToolStripMenuItem tsmKasaTalepleri;
        private ToolStripMenuItem tsmKritikStokUyarilari;
        private ToolStripMenuItem tsmYonetimveTanimlamalar;
        private ToolStripMenuItem tsmUrunYönetimi;
        private ToolStripMenuItem tsmKategoriYonetimi;
        private ToolStripMenuItem tsmTedarikciYonetimi;
        private ToolStripMenuItem tsmPersonelYonetimi;
        private ToolStripMenuItem tsmMuhasebeIslemleri;
        private ToolStripMenuItem tsmYeniGiderGirisi;
        private ToolStripMenuItem tsmGecmisGiderleriListele;
        private ToolStripMenuItem tsmTeknikServisveDestek;
        private ToolStripMenuItem tsmYeniSorunBildir;
        private ToolStripMenuItem tsmSorunlariYonetTakipEt;
        private ToolStripMenuItem tsmRaporlar;
        private ToolStripMenuItem tsmStokTakipRaporu;
        private ToolStripMenuItem tsmSatisvePrimRaporu;
        private ToolStripMenuItem tsmEnCokSatanUrunlerRaporu;
        private ToolStripMenuItem tsmTedarikciHareketRaporu;
        private ToolStripMenuItem tsmMaliGiderRaporu;
        private ToolStripMenuItem tsmMalTedarigi;
    }
}
