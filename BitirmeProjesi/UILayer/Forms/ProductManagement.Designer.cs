namespace UILayer.Forms
{
    partial class ProductManagement
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            btnSil = new Button();
            nudStokSeviyesi = new NumericUpDown();
            label7 = new Label();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnTemizle = new Button();
            btnGuncelle = new Button();
            btnEkle = new Button();
            nudStokadedi = new NumericUpDown();
            nudFiyat = new NumericUpDown();
            txtUrunadi = new TextBox();
            txtBarkod = new TextBox();
            cmbTetarikci = new ComboBox();
            cmbKategori = new ComboBox();
            dataGridView1 = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)nudStokSeviyesi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStokadedi).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSil);
            groupBox1.Controls.Add(nudStokSeviyesi);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnTemizle);
            groupBox1.Controls.Add(btnGuncelle);
            groupBox1.Controls.Add(btnEkle);
            groupBox1.Controls.Add(nudStokadedi);
            groupBox1.Controls.Add(nudFiyat);
            groupBox1.Controls.Add(txtUrunadi);
            groupBox1.Controls.Add(txtBarkod);
            groupBox1.Controls.Add(cmbTetarikci);
            groupBox1.Controls.Add(cmbKategori);
            groupBox1.Location = new Point(27, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(477, 584);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ürün Bilgileri";
            // 
            // btnSil
            // 
            btnSil.Location = new Point(291, 516);
            btnSil.Name = "btnSil";
            btnSil.Size = new Size(152, 49);
            btnSil.TabIndex = 17;
            btnSil.Text = "Ürünü Sil";
            btnSil.UseVisualStyleBackColor = true;
            btnSil.Click += btnSil_Click;
            // 
            // nudStokSeviyesi
            // 
            nudStokSeviyesi.Location = new Point(174, 363);
            nudStokSeviyesi.Name = "nudStokSeviyesi";
            nudStokSeviyesi.Size = new Size(290, 27);
            nudStokSeviyesi.TabIndex = 16;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(22, 363);
            label7.Name = "label7";
            label7.Size = new Size(135, 20);
            label7.TabIndex = 15;
            label7.Text = "Kritik Stok Seviyesi:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(22, 304);
            label6.Name = "label6";
            label6.Size = new Size(85, 20);
            label6.TabIndex = 14;
            label6.Text = "Stok Adedi:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(22, 245);
            label5.Name = "label5";
            label5.Size = new Size(86, 20);
            label5.TabIndex = 13;
            label5.Text = "Birim Fiyatı:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(22, 192);
            label4.Name = "label4";
            label4.Size = new Size(70, 20);
            label4.TabIndex = 12;
            label4.Text = "Ürün Adı:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(22, 144);
            label3.Name = "label3";
            label3.Size = new Size(59, 20);
            label3.TabIndex = 11;
            label3.Text = "Barkod:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 90);
            label2.Name = "label2";
            label2.Size = new Size(71, 20);
            label2.TabIndex = 10;
            label2.Text = "Tedarikçi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(22, 44);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 9;
            label1.Text = "Kategori:";
            // 
            // btnTemizle
            // 
            btnTemizle.Location = new Point(291, 437);
            btnTemizle.Name = "btnTemizle";
            btnTemizle.Size = new Size(152, 51);
            btnTemizle.TabIndex = 8;
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = true;
            btnTemizle.Click += btnTemizle_Click;
            // 
            // btnGuncelle
            // 
            btnGuncelle.Location = new Point(64, 516);
            btnGuncelle.Name = "btnGuncelle";
            btnGuncelle.Size = new Size(148, 49);
            btnGuncelle.TabIndex = 7;
            btnGuncelle.Text = "Güncelle";
            btnGuncelle.UseVisualStyleBackColor = true;
            btnGuncelle.Click += btnGuncelle_Click;
            // 
            // btnEkle
            // 
            btnEkle.Location = new Point(60, 437);
            btnEkle.Name = "btnEkle";
            btnEkle.Size = new Size(152, 48);
            btnEkle.TabIndex = 6;
            btnEkle.Text = "Ekle";
            btnEkle.UseVisualStyleBackColor = true;
            btnEkle.Click += btnEkle_Click;
            // 
            // nudStokadedi
            // 
            nudStokadedi.Location = new Point(174, 302);
            nudStokadedi.Name = "nudStokadedi";
            nudStokadedi.Size = new Size(290, 27);
            nudStokadedi.TabIndex = 5;
            // 
            // nudFiyat
            // 
            nudFiyat.DecimalPlaces = 2;
            nudFiyat.Location = new Point(174, 243);
            nudFiyat.Maximum = new decimal(new int[] { -727379969, 232, 0, 0 });
            nudFiyat.Name = "nudFiyat";
            nudFiyat.Size = new Size(290, 27);
            nudFiyat.TabIndex = 4;
            // 
            // txtUrunadi
            // 
            txtUrunadi.Location = new Point(174, 189);
            txtUrunadi.Name = "txtUrunadi";
            txtUrunadi.Size = new Size(290, 27);
            txtUrunadi.TabIndex = 3;
            // 
            // txtBarkod
            // 
            txtBarkod.Location = new Point(174, 141);
            txtBarkod.Name = "txtBarkod";
            txtBarkod.Size = new Size(290, 27);
            txtBarkod.TabIndex = 2;
            // 
            // cmbTetarikci
            // 
            cmbTetarikci.FormattingEnabled = true;
            cmbTetarikci.Location = new Point(174, 87);
            cmbTetarikci.Name = "cmbTetarikci";
            cmbTetarikci.Size = new Size(290, 28);
            cmbTetarikci.TabIndex = 1;
            // 
            // cmbKategori
            // 
            cmbKategori.FormattingEnabled = true;
            cmbKategori.Location = new Point(174, 41);
            cmbKategori.Name = "cmbKategori";
            cmbKategori.Size = new Size(290, 28);
            cmbKategori.TabIndex = 0;
            // 
            // dataGridView1
            // 
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Location = new Point(547, 126);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.ReadOnly = true;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(970, 582);
            dataGridView1.TabIndex = 1;
            dataGridView1.CellClick += dataGridView1_CellClick;
            // 
            // ProductManagement
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1576, 786);
            Controls.Add(dataGridView1);
            Controls.Add(groupBox1);
            Name = "ProductManagement";
            Text = "ProductManagement";
            Load += ProductManagement_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)nudStokSeviyesi).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStokadedi).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudFiyat).EndInit();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnTemizle;
        private Button btnGuncelle;
        private Button btnEkle;
        private NumericUpDown nudStokadedi;
        private NumericUpDown nudFiyat;
        private TextBox txtUrunadi;
        private TextBox txtBarkod;
        private ComboBox cmbTetarikci;
        private ComboBox cmbKategori;
        private Label label6;
        private Label label5;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private NumericUpDown nudStokSeviyesi;
        private Label label7;
        private DataGridView dataGridView1;
        private Button btnSil;
    }
}