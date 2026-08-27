namespace UILayer.Forms
{
    partial class EnCokSatanlarRaporForm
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
            btnGenerateReport = new Button();
            dtpEndDate = new DateTimePicker();
            label4 = new Label();
            label3 = new Label();
            dtpStartDate = new DateTimePicker();
            label2 = new Label();
            label1 = new Label();
            numTopN = new NumericUpDown();
            cmbCategory = new ComboBox();
            dgvTopProducts = new DataGridView();
            lblTotalQuantity = new Label();
            lblTotalRevenue = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numTopN).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGenerateReport);
            groupBox1.Controls.Add(dtpEndDate);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpStartDate);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(numTopN);
            groupBox1.Controls.Add(cmbCategory);
            groupBox1.Location = new Point(23, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(440, 320);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(186, 238);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(211, 64);
            btnGenerateReport.TabIndex = 8;
            btnGenerateReport.Text = "Rapor Oluştur";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(176, 195);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(89, 200);
            label4.Name = "label4";
            label4.Size = new Size(79, 20);
            label4.TabIndex = 6;
            label4.Text = "Bitiş Tarihi:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(54, 152);
            label3.Name = "label3";
            label3.Size = new Size(114, 20);
            label3.TabIndex = 5;
            label3.Text = "Başlangıç Tarihi:";
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(176, 146);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(2, 97);
            label2.Name = "label2";
            label2.Size = new Size(168, 20);
            label2.TabIndex = 3;
            label2.Text = "Listelenecek Ürün Sayısı:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(101, 46);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 2;
            label1.Text = "Kategori:";
            // 
            // numTopN
            // 
            numTopN.Location = new Point(176, 95);
            numTopN.Name = "numTopN";
            numTopN.Size = new Size(190, 27);
            numTopN.TabIndex = 1;
            // 
            // cmbCategory
            // 
            cmbCategory.FormattingEnabled = true;
            cmbCategory.Location = new Point(176, 38);
            cmbCategory.Name = "cmbCategory";
            cmbCategory.Size = new Size(190, 28);
            cmbCategory.TabIndex = 0;
            // 
            // dgvTopProducts
            // 
            dgvTopProducts.AllowUserToAddRows = false;
            dgvTopProducts.AllowUserToDeleteRows = false;
            dgvTopProducts.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTopProducts.Location = new Point(492, 38);
            dgvTopProducts.Name = "dgvTopProducts";
            dgvTopProducts.ReadOnly = true;
            dgvTopProducts.RowHeadersWidth = 51;
            dgvTopProducts.Size = new Size(745, 464);
            dgvTopProducts.TabIndex = 1;
            // 
            // lblTotalQuantity
            // 
            lblTotalQuantity.AutoSize = true;
            lblTotalQuantity.Location = new Point(522, 543);
            lblTotalQuantity.Name = "lblTotalQuantity";
            lblTotalQuantity.Size = new Size(69, 20);
            lblTotalQuantity.TabIndex = 3;
            lblTotalQuantity.Text = "Kategori:";
            // 
            // lblTotalRevenue
            // 
            lblTotalRevenue.AutoSize = true;
            lblTotalRevenue.Location = new Point(522, 586);
            lblTotalRevenue.Name = "lblTotalRevenue";
            lblTotalRevenue.Size = new Size(69, 20);
            lblTotalRevenue.TabIndex = 4;
            lblTotalRevenue.Text = "Kategori:";
            // 
            // EnCokSatanlarRaporForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1264, 707);
            Controls.Add(lblTotalRevenue);
            Controls.Add(lblTotalQuantity);
            Controls.Add(dgvTopProducts);
            Controls.Add(groupBox1);
            Name = "EnCokSatanlarRaporForm";
            Text = "EnCokSatanlarRaporForm";
            Load += EnCokSatanlarRaporForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numTopN).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvTopProducts).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ComboBox cmbCategory;
        private Button btnGenerateReport;
        private DateTimePicker dtpEndDate;
        private Label label4;
        private Label label3;
        private DateTimePicker dtpStartDate;
        private Label label2;
        private Label label1;
        private NumericUpDown numTopN;
        private DataGridView dgvTopProducts;
        private Label lblTotalQuantity;
        private Label lblTotalRevenue;
    }
}