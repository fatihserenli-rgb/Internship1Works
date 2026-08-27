namespace UILayer.Forms
{
    partial class TedarikHareketReportForm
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
            cmbSupplierFilter = new ComboBox();
            dgvReport = new DataGridView();
            lblTotalTransaction = new Label();
            lblTotalItems = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();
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
            groupBox1.Controls.Add(cmbSupplierFilter);
            groupBox1.Location = new Point(26, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(376, 276);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(29, 156);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 6;
            label3.Text = "Bitiş Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(-6, 95);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 5;
            label2.Text = "Başlangıç Tarihi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(37, 36);
            label1.Name = "label1";
            label1.Size = new Size(71, 20);
            label1.TabIndex = 4;
            label1.Text = "Tedarikçi:";
            // 
            // btnGenerateReport
            // 
            btnGenerateReport.Location = new Point(140, 214);
            btnGenerateReport.Name = "btnGenerateReport";
            btnGenerateReport.Size = new Size(193, 57);
            btnGenerateReport.TabIndex = 3;
            btnGenerateReport.Text = "Raporu Getir";
            btnGenerateReport.UseVisualStyleBackColor = true;
            btnGenerateReport.Click += btnGenerateReport_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(116, 151);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(116, 94);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // cmbSupplierFilter
            // 
            cmbSupplierFilter.FormattingEnabled = true;
            cmbSupplierFilter.Location = new Point(114, 36);
            cmbSupplierFilter.Name = "cmbSupplierFilter";
            cmbSupplierFilter.Size = new Size(252, 28);
            cmbSupplierFilter.TabIndex = 0;
            // 
            // dgvReport
            // 
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvReport.Location = new Point(448, 67);
            dgvReport.Name = "dgvReport";
            dgvReport.ReadOnly = true;
            dgvReport.RowHeadersWidth = 51;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.Size = new Size(835, 531);
            dgvReport.TabIndex = 1;
            // 
            // lblTotalTransaction
            // 
            lblTotalTransaction.AutoSize = true;
            lblTotalTransaction.Location = new Point(448, 624);
            lblTotalTransaction.Name = "lblTotalTransaction";
            lblTotalTransaction.Size = new Size(50, 20);
            lblTotalTransaction.TabIndex = 2;
            lblTotalTransaction.Text = "label4";
            // 
            // lblTotalItems
            // 
            lblTotalItems.AutoSize = true;
            lblTotalItems.Location = new Point(448, 660);
            lblTotalItems.Name = "lblTotalItems";
            lblTotalItems.Size = new Size(50, 20);
            lblTotalItems.TabIndex = 3;
            lblTotalItems.Text = "label4";
            // 
            // TedarikHareketReportForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1436, 739);
            Controls.Add(lblTotalItems);
            Controls.Add(lblTotalTransaction);
            Controls.Add(dgvReport);
            Controls.Add(groupBox1);
            Name = "TedarikHareketReportForm";
            Text = "TedarikHareketReportForm";
            Load += TedarikHareketReportForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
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
        private ComboBox cmbSupplierFilter;
        private DataGridView dgvReport;
        private Label lblTotalTransaction;
        private Label lblTotalItems;
    }
}