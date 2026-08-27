namespace UILayer.Forms
{
    partial class MalTedarikForm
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
            label2 = new Label();
            label1 = new Label();
            dtpTransactionDate = new DateTimePicker();
            cmbSupplier = new ComboBox();
            groupBox2 = new GroupBox();
            button1 = new Button();
            label5 = new Label();
            label4 = new Label();
            numTotalCost = new NumericUpDown();
            numQuantity = new NumericUpDown();
            label3 = new Label();
            cmbProduct = new ComboBox();
            dgvCart = new DataGridView();
            button2 = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalCost).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpTransactionDate);
            groupBox1.Controls.Add(cmbSupplier);
            groupBox1.Location = new Point(35, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(387, 160);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Tedarikçi ve Fatura Bilgileri";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(25, 111);
            label2.Name = "label2";
            label2.Size = new Size(86, 20);
            label2.TabIndex = 3;
            label2.Text = "İşlem Tarihi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(40, 58);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 2;
            label1.Text = "Tedarikçi:";
            // 
            // dtpTransactionDate
            // 
            dtpTransactionDate.Location = new Point(128, 111);
            dtpTransactionDate.Name = "dtpTransactionDate";
            dtpTransactionDate.Size = new Size(250, 27);
            dtpTransactionDate.TabIndex = 1;
            // 
            // cmbSupplier
            // 
            cmbSupplier.FormattingEnabled = true;
            cmbSupplier.Location = new Point(128, 55);
            cmbSupplier.Name = "cmbSupplier";
            cmbSupplier.Size = new Size(250, 28);
            cmbSupplier.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(button1);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(numTotalCost);
            groupBox2.Controls.Add(numQuantity);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(cmbProduct);
            groupBox2.Location = new Point(36, 222);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(386, 250);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Ürün Ekleme Alanı";
            // 
            // button1
            // 
            button1.Location = new Point(102, 194);
            button1.Name = "button1";
            button1.Size = new Size(167, 40);
            button1.TabIndex = 6;
            button1.Text = "Listeye Ekle";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(0, 146);
            label5.Name = "label5";
            label5.Size = new Size(139, 20);
            label5.TabIndex = 5;
            label5.Text = "Toplam Alım Tutarı:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(49, 107);
            label4.Name = "label4";
            label4.Size = new Size(90, 20);
            label4.TabIndex = 4;
            label4.Text = "Alınan Adet:";
            // 
            // numTotalCost
            // 
            numTotalCost.Location = new Point(145, 146);
            numTotalCost.Maximum = new decimal(new int[] { 99999999, 0, 0, 0 });
            numTotalCost.Name = "numTotalCost";
            numTotalCost.Size = new Size(232, 27);
            numTotalCost.TabIndex = 3;
            // 
            // numQuantity
            // 
            numQuantity.Location = new Point(145, 105);
            numQuantity.Maximum = new decimal(new int[] { 100000, 0, 0, 0 });
            numQuantity.Name = "numQuantity";
            numQuantity.Size = new Size(232, 27);
            numQuantity.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(48, 54);
            label3.Name = "label3";
            label3.Size = new Size(91, 20);
            label3.TabIndex = 1;
            label3.Text = "Ürün Seçimi:";
            // 
            // cmbProduct
            // 
            cmbProduct.FormattingEnabled = true;
            cmbProduct.Location = new Point(145, 54);
            cmbProduct.Name = "cmbProduct";
            cmbProduct.Size = new Size(232, 28);
            cmbProduct.TabIndex = 0;
            // 
            // dgvCart
            // 
            dgvCart.AllowUserToAddRows = false;
            dgvCart.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCart.Location = new Point(490, 75);
            dgvCart.Name = "dgvCart";
            dgvCart.RowHeadersWidth = 51;
            dgvCart.Size = new Size(697, 444);
            dgvCart.TabIndex = 2;
            // 
            // button2
            // 
            button2.Location = new Point(689, 525);
            button2.Name = "button2";
            button2.Size = new Size(261, 75);
            button2.TabIndex = 3;
            button2.Text = "Alımları Onayla";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // MalTedarikForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1223, 729);
            Controls.Add(button2);
            Controls.Add(dgvCart);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "MalTedarikForm";
            Text = "MalTedarikForm";
            Load += MalTedarikForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTotalCost).EndInit();
            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label2;
        private Label label1;
        private DateTimePicker dtpTransactionDate;
        private ComboBox cmbSupplier;
        private GroupBox groupBox2;
        private Button button1;
        private Label label5;
        private Label label4;
        private NumericUpDown numTotalCost;
        private NumericUpDown numQuantity;
        private Label label3;
        private ComboBox cmbProduct;
        private DataGridView dgvCart;
        private Button button2;
    }
}