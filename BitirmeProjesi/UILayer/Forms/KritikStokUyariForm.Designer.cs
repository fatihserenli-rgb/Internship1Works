namespace UILayer.Forms
{
    partial class KritikStokUyariForm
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
            btnRefresh = new Button();
            numManualThreshold = new NumericUpDown();
            rdbByManualLevel = new RadioButton();
            rdbByProductLevel = new RadioButton();
            dgvCriticalStocks = new DataGridView();
            btnGoToPurchase = new Button();
            lblSupplierInfo = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numManualThreshold).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalStocks).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(numManualThreshold);
            groupBox1.Controls.Add(rdbByManualLevel);
            groupBox1.Controls.Add(rdbByProductLevel);
            groupBox1.Location = new Point(27, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(338, 228);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(76, 160);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(150, 62);
            btnRefresh.TabIndex = 3;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // numManualThreshold
            // 
            numManualThreshold.Location = new Point(29, 108);
            numManualThreshold.Name = "numManualThreshold";
            numManualThreshold.Size = new Size(150, 27);
            numManualThreshold.TabIndex = 2;
            // 
            // rdbByManualLevel
            // 
            rdbByManualLevel.AutoSize = true;
            rdbByManualLevel.Location = new Point(6, 78);
            rdbByManualLevel.Name = "rdbByManualLevel";
            rdbByManualLevel.Size = new Size(173, 24);
            rdbByManualLevel.TabIndex = 1;
            rdbByManualLevel.TabStop = true;
            rdbByManualLevel.Text = "numManualThreshold";
            rdbByManualLevel.UseVisualStyleBackColor = true;
            // 
            // rdbByProductLevel
            // 
            rdbByProductLevel.AutoSize = true;
            rdbByProductLevel.Location = new Point(6, 39);
            rdbByProductLevel.Name = "rdbByProductLevel";
            rdbByProductLevel.Size = new Size(305, 24);
            rdbByProductLevel.TabIndex = 0;
            rdbByProductLevel.TabStop = true;
            rdbByProductLevel.Text = "Ürünlerin Kendi Kritik Sınırına Göre Listele";
            rdbByProductLevel.UseVisualStyleBackColor = true;
            // 
            // dgvCriticalStocks
            // 
            dgvCriticalStocks.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvCriticalStocks.Location = new Point(421, 45);
            dgvCriticalStocks.Name = "dgvCriticalStocks";
            dgvCriticalStocks.RowHeadersWidth = 51;
            dgvCriticalStocks.Size = new Size(792, 389);
            dgvCriticalStocks.TabIndex = 1;
            dgvCriticalStocks.CellClick += dgvCriticalStocks_CellClick;
            // 
            // btnGoToPurchase
            // 
            btnGoToPurchase.Location = new Point(1065, 452);
            btnGoToPurchase.Name = "btnGoToPurchase";
            btnGoToPurchase.Size = new Size(148, 72);
            btnGoToPurchase.TabIndex = 2;
            btnGoToPurchase.Text = "Seçili Ürünü Sipariş Et (Mal Alımına Git)";
            btnGoToPurchase.UseVisualStyleBackColor = true;
            btnGoToPurchase.Click += btnGoToPurchase_Click;
            // 
            // lblSupplierInfo
            // 
            lblSupplierInfo.AutoSize = true;
            lblSupplierInfo.Location = new Point(421, 478);
            lblSupplierInfo.Name = "lblSupplierInfo";
            lblSupplierInfo.Size = new Size(50, 20);
            lblSupplierInfo.TabIndex = 3;
            lblSupplierInfo.Text = "label1";
            // 
            // KritikStokUyariForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1258, 739);
            Controls.Add(lblSupplierInfo);
            Controls.Add(btnGoToPurchase);
            Controls.Add(dgvCriticalStocks);
            Controls.Add(groupBox1);
            Name = "KritikStokUyariForm";
            Text = "KritikStokUyariForm";
            Load += KritikStokUyariForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numManualThreshold).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCriticalStocks).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnRefresh;
        private NumericUpDown numManualThreshold;
        private RadioButton rdbByManualLevel;
        private RadioButton rdbByProductLevel;
        private DataGridView dgvCriticalStocks;
        private Button btnGoToPurchase;
        private Label lblSupplierInfo;
    }
}