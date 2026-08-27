namespace UILayer.Forms
{
    partial class SatisVePrimRaporuForm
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
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            cmbUserFilter = new ComboBox();
            dgvPremiumSummary = new DataGridView();
            dgvPersonnelSales = new DataGridView();
            lblTotalBranchSales = new Label();
            lblTotalPremiumPaid = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPremiumSummary).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnelSales).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnGenerateReport);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(dtpEndDate);
            groupBox1.Controls.Add(dtpStartDate);
            groupBox1.Controls.Add(cmbUserFilter);
            groupBox1.Location = new Point(22, 42);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(448, 313);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(209, 217);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(169, 76);
            btnGenerateReport.TabIndex = 6;
            btnGenerateReport.Text = "Rapor Oluştur";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(52, 166);
            label3.Name = "label3";
            label3.Size = new Size(123, 20);
            label3.TabIndex = 5;
            label3.Text = "Rapor Bitiş Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(22, 109);
            label2.Name = "label2";
            label2.Size = new Size(153, 20);
            label2.TabIndex = 4;
            label2.Text = "Rapo Başlangıç Tarihi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(65, 48);
            label1.Name = "label1";
            label1.Size = new Size(110, 20);
            label1.TabIndex = 3;
            label1.Text = "Satış Temsilcisi:";
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(192, 161);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(192, 104);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // cmbUserFilter
            // 
            cmbUserFilter.FormattingEnabled = true;
            cmbUserFilter.Location = new Point(192, 45);
            cmbUserFilter.Name = "cmbUserFilter";
            cmbUserFilter.Size = new Size(250, 28);
            cmbUserFilter.TabIndex = 0;
            // 
            // dgvPremiumSummary
            // 
            dgvPremiumSummary.AllowUserToAddRows = false;
            dgvPremiumSummary.AllowUserToDeleteRows = false;
            dgvPremiumSummary.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPremiumSummary.Location = new Point(510, 42);
            dgvPremiumSummary.Name = "dgvPremiumSummary";
            dgvPremiumSummary.ReadOnly = true;
            dgvPremiumSummary.RowHeadersWidth = 51;
            dgvPremiumSummary.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPremiumSummary.Size = new Size(693, 230);
            dgvPremiumSummary.TabIndex = 1;
            // 
            // dgvPersonnelSales
            // 
            dgvPersonnelSales.AllowUserToAddRows = false;
            dgvPersonnelSales.AllowUserToDeleteRows = false;
            dgvPersonnelSales.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPersonnelSales.Location = new Point(510, 375);
            dgvPersonnelSales.Name = "dgvPersonnelSales";
            dgvPersonnelSales.ReadOnly = true;
            dgvPersonnelSales.RowHeadersWidth = 51;
            dgvPersonnelSales.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPersonnelSales.Size = new Size(693, 377);
            dgvPersonnelSales.TabIndex = 2;
            // 
            // lblTotalBranchSales
            // 
            lblTotalBranchSales.AutoSize = true;
            lblTotalBranchSales.Location = new Point(510, 773);
            lblTotalBranchSales.Name = "lblTotalBranchSales";
            lblTotalBranchSales.Size = new Size(50, 20);
            lblTotalBranchSales.TabIndex = 3;
            lblTotalBranchSales.Text = "label4";
            // 
            // lblTotalPremiumPaid
            // 
            lblTotalPremiumPaid.AutoSize = true;
            lblTotalPremiumPaid.Location = new Point(510, 304);
            lblTotalPremiumPaid.Name = "lblTotalPremiumPaid";
            lblTotalPremiumPaid.Size = new Size(50, 20);
            lblTotalPremiumPaid.TabIndex = 4;
            lblTotalPremiumPaid.Text = "label4";
            // 
            // SatisVePrimRaporuForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1215, 821);
            Controls.Add(lblTotalPremiumPaid);
            Controls.Add(lblTotalBranchSales);
            Controls.Add(dgvPersonnelSales);
            Controls.Add(dgvPremiumSummary);
            Controls.Add(groupBox1);
            Name = "SatisVePrimRaporuForm";
            Text = "SatisVePrimRaporuForm";
            Load += SatisVePrimRaporuForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPremiumSummary).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvPersonnelSales).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private ComboBox cmbUserFilter;
        private Button btnGenerateReport;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvPremiumSummary;
        private DataGridView dgvPersonnelSales;
        private Label lblTotalBranchSales;
        private Label lblTotalPremiumPaid;
    }
}