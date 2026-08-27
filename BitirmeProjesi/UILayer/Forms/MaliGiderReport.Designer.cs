namespace UILayer.Forms
{
    partial class MaliGiderReport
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            btnGenerateReport = new Button();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            cmbExpenseTypeFilter = new ComboBox();
            dgvExpenseReport = new DataGridView();
            lblTotalYTL = new Label();
            lblTotalUSD = new Label();
            lblTotalEUR = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenseReport).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnGenerateReport);
            groupBox1.Controls.Add(dtpEndDate);
            groupBox1.Controls.Add(dtpStartDate);
            groupBox1.Controls.Add(cmbExpenseTypeFilter);
            groupBox1.Location = new Point(33, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(401, 339);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 185);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 6;
            label3.Text = "Bitiş Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(4, 127);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 5;
            label2.Text = "Başlangıç Tarihi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 61);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 4;
            label1.Text = "Gider Tipi:";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(175, 235);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(145, 80);
            btnGenerateReport.TabIndex = 3;
            btnGenerateReport.Text = "Rapor Oluştur";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(132, 185);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(132, 127);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // cmbExpenseTypeFilter
            // 
            cmbExpenseTypeFilter.FormattingEnabled = true;
            cmbExpenseTypeFilter.Items.AddRange(new object[] { "Tümü", "Maaş ve Prim Ödemesi", "Tedarikçi Ürün Alımı", "Fatura", "Teknik Altyapı", "Diğer" });
            cmbExpenseTypeFilter.Location = new Point(132, 58);
            cmbExpenseTypeFilter.Name = "cmbExpenseTypeFilter";
            cmbExpenseTypeFilter.Size = new Size(250, 28);
            cmbExpenseTypeFilter.TabIndex = 0;
            // 
            // dgvExpenseReport
            // 
            dgvExpenseReport.AllowUserToAddRows = false;
            dgvExpenseReport.AllowUserToDeleteRows = false;
            dgvExpenseReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenseReport.Location = new Point(496, 79);
            dgvExpenseReport.Name = "dgvExpenseReport";
            dgvExpenseReport.ReadOnly = true;
            dgvExpenseReport.RowHeadersWidth = 51;
            dgvExpenseReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenseReport.Size = new Size(721, 438);
            dgvExpenseReport.TabIndex = 1;
            // 
            // lblTotalYTL
            // 
            lblTotalYTL.AutoSize = true;
            lblTotalYTL.Location = new Point(512, 545);
            lblTotalYTL.Name = "lblTotalYTL";
            lblTotalYTL.Size = new Size(50, 20);
            lblTotalYTL.TabIndex = 2;
            lblTotalYTL.Text = "label4";
            // 
            // lblTotalUSD
            // 
            lblTotalUSD.AutoSize = true;
            lblTotalUSD.Location = new Point(512, 579);
            lblTotalUSD.Name = "lblTotalUSD";
            lblTotalUSD.Size = new Size(50, 20);
            lblTotalUSD.TabIndex = 3;
            lblTotalUSD.Text = "label4";
            // 
            // lblTotalEUR
            // 
            lblTotalEUR.AutoSize = true;
            lblTotalEUR.Location = new Point(512, 611);
            lblTotalEUR.Name = "lblTotalEUR";
            lblTotalEUR.Size = new Size(50, 20);
            lblTotalEUR.TabIndex = 4;
            lblTotalEUR.Text = "label4";
            // 
            // MaliGiderReport
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1308, 728);
            Controls.Add(lblTotalEUR);
            Controls.Add(lblTotalUSD);
            Controls.Add(lblTotalYTL);
            Controls.Add(dgvExpenseReport);
            Controls.Add(groupBox1);
            Name = "MaliGiderReport";
            Text = "MaliGiderReport";
            Load += MaliGiderReport_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenseReport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button btnGenerateReport;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private ComboBox cmbExpenseTypeFilter;
        private DataGridView dgvExpenseReport;
        private Label lblTotalYTL;
        private Label lblTotalUSD;
        private Label lblTotalEUR;
    }
}