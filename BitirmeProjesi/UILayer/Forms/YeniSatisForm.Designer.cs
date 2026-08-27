namespace UILayer.Forms
{
    partial class YeniSatisForm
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
            label5 = new Label();
            label4 = new Label();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            textBox3 = new TextBox();
            textBox2 = new TextBox();
            button1 = new Button();
            txtTcNo = new TextBox();
            groupBox2 = new GroupBox();
            label6 = new Label();
            label7 = new Label();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            textBox8 = new TextBox();
            textBox9 = new TextBox();
            button3 = new Button();
            textBox10 = new TextBox();
            groupBox3 = new GroupBox();
            button4 = new Button();
            label12 = new Label();
            numQuantity = new NumericUpDown();
            label11 = new Label();
            txtBarcode = new TextBox();
            dgvCart = new DataGridView();
            button5 = new Button();
            groupBox4 = new GroupBox();
            button6 = new Button();
            label18 = new Label();
            label17 = new Label();
            label16 = new Label();
            label15 = new Label();
            lblTotalAmount = new Label();
            label13 = new Label();
            groupBox5 = new GroupBox();
            label22 = new Label();
            label21 = new Label();
            label20 = new Label();
            label19 = new Label();
            cmbKasa = new ComboBox();
            label14 = new Label();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            groupBox4.SuspendLayout();
            groupBox5.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(textBox5);
            groupBox1.Controls.Add(textBox4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(textBox3);
            groupBox1.Controls.Add(textBox2);
            groupBox1.Controls.Add(button1);
            groupBox1.Controls.Add(txtTcNo);
            groupBox1.Location = new Point(23, 21);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(359, 305);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Müşteri Bilgileri";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(79, 276);
            label5.Name = "label5";
            label5.Size = new Size(67, 20);
            label5.TabIndex = 10;
            label5.Text = "Cinsiyeti:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(109, 232);
            label4.Name = "label4";
            label4.Size = new Size(37, 20);
            label4.TabIndex = 9;
            label4.Text = "Yaşı:";
            // 
            // textBox5
            // 
            textBox5.Location = new Point(152, 273);
            textBox5.Name = "textBox5";
            textBox5.ReadOnly = true;
            textBox5.Size = new Size(201, 27);
            textBox5.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(152, 229);
            textBox4.Name = "textBox4";
            textBox4.ReadOnly = true;
            textBox4.Size = new Size(201, 27);
            textBox4.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(79, 185);
            label3.Name = "label3";
            label3.Size = new Size(67, 20);
            label3.TabIndex = 6;
            label3.Text = "Soy İsim:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(107, 135);
            label2.Name = "label2";
            label2.Size = new Size(39, 20);
            label2.TabIndex = 5;
            label2.Text = "İsim:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 45);
            label1.Name = "label1";
            label1.Size = new Size(140, 20);
            label1.TabIndex = 4;
            label1.Text = "TC Kimlik Numarası:";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(152, 182);
            textBox3.Name = "textBox3";
            textBox3.ReadOnly = true;
            textBox3.Size = new Size(201, 27);
            textBox3.TabIndex = 3;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(152, 128);
            textBox2.Name = "textBox2";
            textBox2.ReadOnly = true;
            textBox2.Size = new Size(201, 27);
            textBox2.TabIndex = 2;
            // 
            // button1
            // 
            button1.Location = new Point(168, 84);
            button1.Name = "button1";
            button1.Size = new Size(171, 29);
            button1.TabIndex = 1;
            button1.Text = "Bilgileri Getir";
            button1.UseVisualStyleBackColor = true;
            button1.Click += btnSelectCustomer_Click;
            // 
            // txtTcNo
            // 
            txtTcNo.Location = new Point(152, 42);
            txtTcNo.Name = "txtTcNo";
            txtTcNo.Size = new Size(201, 27);
            txtTcNo.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(textBox6);
            groupBox2.Controls.Add(textBox7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(textBox8);
            groupBox2.Controls.Add(textBox9);
            groupBox2.Controls.Add(button3);
            groupBox2.Controls.Add(textBox10);
            groupBox2.Location = new Point(23, 387);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(369, 324);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Yeni Müşteri Bilgilerini Girin";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(86, 232);
            label6.Name = "label6";
            label6.Size = new Size(67, 20);
            label6.TabIndex = 21;
            label6.Text = "Cinsiyeti:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(116, 188);
            label7.Name = "label7";
            label7.Size = new Size(37, 20);
            label7.TabIndex = 20;
            label7.Text = "Yaşı:";
            // 
            // textBox6
            // 
            textBox6.Location = new Point(159, 229);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(201, 27);
            textBox6.TabIndex = 19;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(159, 185);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(201, 27);
            textBox7.TabIndex = 18;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(86, 141);
            label8.Name = "label8";
            label8.Size = new Size(67, 20);
            label8.TabIndex = 17;
            label8.Text = "Soy İsim:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(114, 91);
            label9.Name = "label9";
            label9.Size = new Size(39, 20);
            label9.TabIndex = 16;
            label9.Text = "İsim:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(13, 41);
            label10.Name = "label10";
            label10.Size = new Size(140, 20);
            label10.TabIndex = 15;
            label10.Text = "TC Kimlik Numarası:";
            // 
            // textBox8
            // 
            textBox8.Location = new Point(159, 138);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(201, 27);
            textBox8.TabIndex = 14;
            // 
            // textBox9
            // 
            textBox9.Location = new Point(159, 84);
            textBox9.Name = "textBox9";
            textBox9.Size = new Size(201, 27);
            textBox9.TabIndex = 13;
            // 
            // button3
            // 
            button3.Location = new Point(159, 287);
            button3.Name = "button3";
            button3.Size = new Size(171, 29);
            button3.TabIndex = 12;
            button3.Text = "Müşteri Ekle";
            button3.UseVisualStyleBackColor = true;
            button3.Click += btnAddCustomer_Click;
            // 
            // textBox10
            // 
            textBox10.Location = new Point(159, 38);
            textBox10.Name = "textBox10";
            textBox10.Size = new Size(201, 27);
            textBox10.TabIndex = 11;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(button4);
            groupBox3.Controls.Add(label12);
            groupBox3.Controls.Add(numQuantity);
            groupBox3.Controls.Add(label11);
            groupBox3.Controls.Add(txtBarcode);
            groupBox3.Location = new Point(427, 30);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(353, 220);
            groupBox3.TabIndex = 3;
            groupBox3.TabStop = false;
            groupBox3.Text = "Sepete Ürün Ekle";
            // 
            // button4
            // 
            button4.Location = new Point(170, 169);
            button4.Name = "button4";
            button4.Size = new Size(122, 45);
            button4.TabIndex = 4;
            button4.Text = "Sepete Ekle";
            button4.UseVisualStyleBackColor = true;
            button4.Click += btnAddToCart_Click;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(98, 136);
            label12.Name = "label12";
            label12.Size = new Size(44, 20);
            label12.TabIndex = 3;
            label12.Text = "Adet:";
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(159, 129);
            numQuantity.Maximum = new decimal(new int[] { 10000, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(169, 27);
            numQuantity.TabIndex = 2;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(40, 78);
            label11.Name = "label11";
            label11.Size = new Size(102, 20);
            label11.TabIndex = 1;
            label11.Text = "Ürün Barkodu:";
            // 
            // txtBarcode
            // 
            txtBarcode.Location = new Point(159, 79);
            txtBarcode.Name = "txtBarcode";
            txtBarcode.Size = new Size(169, 27);
            txtBarcode.TabIndex = 0;
            // 
            // dgvCart
            // 
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(810, 30);
            dgvCart.Name = "dgvCart";
            dgvCart.ReadOnly = true;
            dgvCart.RowHeadersWidth = 51;
            dgvCart.Size = new Size(796, 408);
            dgvCart.TabIndex = 4;
            // 
            // button5
            // 
            button5.Location = new Point(1404, 452);
            button5.Name = "button5";
            button5.Size = new Size(181, 72);
            button5.TabIndex = 5;
            button5.Text = "Seçili Ürünü Sepetten Çıkar";
            button5.UseVisualStyleBackColor = true;
            button5.Click += btnRemoveItem_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(label14);
            groupBox4.Controls.Add(cmbKasa);
            groupBox4.Controls.Add(button6);
            groupBox4.Controls.Add(label18);
            groupBox4.Controls.Add(label17);
            groupBox4.Controls.Add(label16);
            groupBox4.Controls.Add(label15);
            groupBox4.Controls.Add(lblTotalAmount);
            groupBox4.Controls.Add(label13);
            groupBox4.Location = new Point(810, 471);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(542, 252);
            groupBox4.TabIndex = 6;
            groupBox4.TabStop = false;
            groupBox4.Text = "Satışı Tamamla";
            // 
            // button6
            // 
            button6.Location = new Point(367, 38);
            button6.Name = "button6";
            button6.Size = new Size(169, 193);
            button6.TabIndex = 6;
            button6.Text = "Satışı Tamamla";
            button6.UseVisualStyleBackColor = true;
            button6.Click += btnSaleComplete_Click;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(200, 148);
            label18.Name = "label18";
            label18.Size = new Size(58, 20);
            label18.TabIndex = 5;
            label18.Text = "label18";
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(200, 104);
            label17.Name = "label17";
            label17.Size = new Size(58, 20);
            label17.TabIndex = 4;
            label17.Text = "label17";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(41, 148);
            label16.Name = "label16";
            label16.Size = new Size(140, 20);
            label16.TabIndex = 3;
            label16.Text = "Toplam Tutar(Euro):";
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(34, 102);
            label15.Name = "label15";
            label15.Size = new Size(147, 20);
            label15.TabIndex = 2;
            label15.Text = "Toplam Tutar(Dolar):";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(200, 60);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(58, 20);
            lblTotalAmount.TabIndex = 1;
            lblTotalAmount.Text = "label14";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(78, 60);
            label13.Name = "label13";
            label13.Size = new Size(100, 20);
            label13.TabIndex = 0;
            label13.Text = "Toplam Tutar:";
            // 
            // groupBox5
            // 
            groupBox5.Controls.Add(label22);
            groupBox5.Controls.Add(label21);
            groupBox5.Controls.Add(label20);
            groupBox5.Controls.Add(label19);
            groupBox5.Location = new Point(427, 272);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(170, 150);
            groupBox5.TabIndex = 7;
            groupBox5.TabStop = false;
            groupBox5.Text = "Güncel Döviz Kurları";
            // 
            // label22
            // 
            label22.AutoSize = true;
            label22.Location = new Point(102, 100);
            label22.Name = "label22";
            label22.Size = new Size(44, 20);
            label22.TabIndex = 3;
            label22.Text = "45 TL";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Location = new Point(102, 57);
            label21.Name = "label21";
            label21.Size = new Size(44, 20);
            label21.TabIndex = 2;
            label21.Text = "40 TL";
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Location = new Point(54, 100);
            label20.Name = "label20";
            label20.Size = new Size(42, 20);
            label20.TabIndex = 1;
            label20.Text = "Euro:";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Location = new Point(47, 57);
            label19.Name = "label19";
            label19.Size = new Size(49, 20);
            label19.TabIndex = 0;
            label19.Text = "Dolar:";
            // 
            // cmbKasa
            // 
            cmbKasa.FormattingEnabled = true;
            cmbKasa.Items.AddRange(new object[] { "Kasa-1", "Kasa-2", "Kasa-3", "Kasa-4", "Kasa-5", "Kasa-6", "Kasa-7", "Kasa-8", "Kasa-9", "Kasa-10" });
            cmbKasa.Location = new Point(200, 187);
            cmbKasa.Name = "cmbKasa";
            cmbKasa.Size = new Size(151, 28);
            cmbKasa.TabIndex = 7;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(12, 195);
            label14.Name = "label14";
            label14.Size = new Size(169, 20);
            label14.TabIndex = 8;
            label14.Text = "Ürünlerin Geleceği Kasa:";
            // 
            // YeniSatisForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1637, 853);
            Controls.Add(groupBox5);
            Controls.Add(groupBox4);
            Controls.Add(button5);
            Controls.Add(dgvCart);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "YeniSatisForm";
            Text = "YeniSatisForm";
            Load += YeniSatisForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox textBox3;
        private TextBox textBox2;
        private Button button1;
        private TextBox txtTcNo;
        private Label label5;
        private Label label4;
        private TextBox textBox5;
        private TextBox textBox4;
        private GroupBox groupBox2;
        private Label label6;
        private Label label7;
        private TextBox textBox6;
        private TextBox textBox7;
        private Label label8;
        private Label label9;
        private Label label10;
        private TextBox textBox8;
        private TextBox textBox9;
        private Button button3;
        private TextBox textBox10;
        private GroupBox groupBox3;
        private Label label11;
        private TextBox txtBarcode;
        private Button button4;
        private Label label12;
        private NumericUpDown numQuantity;
        private DataGridView dgvCart;
        private Button button5;
        private GroupBox groupBox4;
        private Label lblTotalAmount;
        private Label label13;
        private Button button6;
        private Label label18;
        private Label label17;
        private Label label16;
        private Label label15;
        private GroupBox groupBox5;
        private Label label22;
        private Label label21;
        private Label label20;
        private Label label19;
        private Label label14;
        private ComboBox cmbKasa;
    }
}