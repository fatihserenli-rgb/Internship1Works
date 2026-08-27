namespace UILayer.Forms
{
    partial class StokTakipRaporForm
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
            btnFilter = new Button();
            label3 = new Label();
            chkCriticalStock = new CheckBox();
            label2 = new Label();
            txtSearch = new TextBox();
            label1 = new Label();
            cmbCategoryFilter = new ComboBox();
            dgvStockReport = new DataGridView();
            lblTotalProducts = new Label();
            lblTotalItems = new Label();
            lblTotalStockValue = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStockReport).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnFilter);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(chkCriticalStock);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(txtSearch);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbCategoryFilter);
            groupBox1.Location = new Point(26, 42);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(373, 288);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(185, 197);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(159, 70);
            btnFilter.TabIndex = 6;
            btnFilter.Text = "Rapor Oluştur";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 161);
            label3.Name = "label3";
            label3.Size = new Size(199, 20);
            label3.TabIndex = 5;
            label3.Text = "Sadece Kritik Stokları Göster:";
            // 
            // chkCriticalStock
            // 
            chkCriticalStock.AutoSize = true;
            chkCriticalStock.Location = new Point(211, 161);
            chkCriticalStock.Name = "chkCriticalStock";
            chkCriticalStock.Size = new Size(18, 17);
            chkCriticalStock.TabIndex = 4;
            chkCriticalStock.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 110);
            label2.Name = "label2";
            label2.Size = new Size(155, 20);
            label2.TabIndex = 3;
            label2.Text = "Ürün Adı veya Barkod:";
            // 
            // txtSearch
            // 
            txtSearch.Location = new Point(167, 110);
            txtSearch.Name = "txtSearch";
            txtSearch.Size = new Size(200, 27);
            txtSearch.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(92, 65);
            label1.Name = "label1";
            label1.Size = new Size(69, 20);
            label1.TabIndex = 1;
            label1.Text = "Kategori:";
            // 
            // cmbCategoryFilter
            // 
            cmbCategoryFilter.FormattingEnabled = true;
            cmbCategoryFilter.Location = new Point(167, 57);
            cmbCategoryFilter.Name = "cmbCategoryFilter";
            cmbCategoryFilter.Size = new Size(200, 28);
            cmbCategoryFilter.TabIndex = 0;
            // 
            // dgvStockReport
            // 
            dgvStockReport.AllowUserToAddRows = false;
            dgvStockReport.AllowUserToDeleteRows = false;
            dgvStockReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvStockReport.Location = new Point(431, 67);
            dgvStockReport.Name = "dgvStockReport";
            dgvStockReport.ReadOnly = true;
            dgvStockReport.RowHeadersWidth = 51;
            dgvStockReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvStockReport.Size = new Size(709, 398);
            dgvStockReport.TabIndex = 1;
            dgvStockReport.CellFormatting += DgvStockReport_CellFormatting;
            // 
            // lblTotalProducts
            // 
            lblTotalProducts.AutoSize = true;
            lblTotalProducts.Location = new Point(438, 513);
            lblTotalProducts.Name = "lblTotalProducts";
            lblTotalProducts.Size = new Size(50, 20);
            lblTotalProducts.TabIndex = 2;
            lblTotalProducts.Text = "label4";
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Location = new Point(438, 556);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(50, 20);
            lblTotalItems.TabIndex = 3;
            lblTotalItems.Text = "label4";
            // 
            // lblTotalStockValue
            // 
            lblTotalStockValue.AutoSize = true;
            lblTotalStockValue.Location = new Point(438, 596);
            lblTotalStockValue.Name = "lblTotalStockValue";
            lblTotalStockValue.Size = new Size(50, 20);
            lblTotalStockValue.TabIndex = 4;
            lblTotalStockValue.Text = "label4";
            // 
            // StokTakipRaporForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1152, 715);
            Controls.Add(lblTotalStockValue);
            Controls.Add(lblTotalItems);
            Controls.Add(lblTotalProducts);
            Controls.Add(dgvStockReport);
            Controls.Add(groupBox1);
            Name = "StokTakipRaporForm";
            Text = "StokTakipRaporForm";
            Load += StokTakipRaporForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvStockReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private CheckBox chkCriticalStock;
        private Label label2;
        private TextBox txtSearch;
        private Label label1;
        private ComboBox cmbCategoryFilter;
        private Button btnFilter;
        private Label label3;
        private DataGridView dgvStockReport;
        private Label lblTotalProducts;
        private Label lblTotalItems;
        private Label lblTotalStockValue;
    }
}