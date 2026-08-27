namespace UILayer.Forms
{
    partial class GiderleriListeleForm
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
            btnListExpenses = new Button();
            dtpEndDate = new DateTimePicker();
            dtpStartDate = new DateTimePicker();
            cmbExpenseType = new ComboBox();
            dgvExpenses = new DataGridView();
            btnDeleteExpense = new Button();
            lblTotalAmount = new Label();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnListExpenses);
            groupBox1.Controls.Add(dtpEndDate);
            groupBox1.Controls.Add(dtpStartDate);
            groupBox1.Controls.Add(cmbExpenseType);
            groupBox1.Location = new Point(21, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(385, 305);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(41, 124);
            label3.Name = "label3";
            label3.Size = new Size(79, 20);
            label3.TabIndex = 6;
            label3.Text = "Bitiş Tarihi:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 79);
            label2.Name = "label2";
            label2.Size = new Size(114, 20);
            label2.TabIndex = 5;
            label2.Text = "Başlangıç Tarihi:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(43, 29);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 4;
            label1.Text = "Gider Tipi:";
            // 
            // btnListExpenses
            // 
            btnListExpenses.Location = new Point(162, 189);
            btnListExpenses.Name = "btnListExpenses";
            btnListExpenses.Size = new Size(201, 83);
            btnListExpenses.TabIndex = 3;
            btnListExpenses.Text = "Rapor Oluştur";
            btnListExpenses.UseVisualStyleBackColor = true;
            btnListExpenses.Click += btnListExpenses_Click;
            // 
            // dtpEndDate
            // 
            dtpEndDate.Location = new Point(129, 119);
            dtpEndDate.Name = "dtpEndDate";
            dtpEndDate.Size = new Size(250, 27);
            dtpEndDate.TabIndex = 2;
            // 
            // dtpStartDate
            // 
            dtpStartDate.Location = new Point(129, 74);
            dtpStartDate.Name = "dtpStartDate";
            dtpStartDate.Size = new Size(250, 27);
            dtpStartDate.TabIndex = 1;
            // 
            // cmbExpenseType
            // 
            cmbExpenseType.FormattingEnabled = true;
            cmbExpenseType.Items.AddRange(new object[] { "Maaş ve Prim Ödemesi", "Fatura (Elektrik, Su, İnternet)", "Tedarikçi Ürün Alımı", "Teknik Altyapı ve Sunucu", "Kırtasiye ve Ofis", "Diğer" });
            cmbExpenseType.Location = new Point(129, 26);
            cmbExpenseType.Name = "cmbExpenseType";
            cmbExpenseType.Size = new Size(250, 28);
            cmbExpenseType.TabIndex = 0;
            // 
            // dgvExpenses
            // 
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvExpenses.Location = new Point(436, 30);
            dgvExpenses.Name = "dgvExpenses";
            dgvExpenses.ReadOnly = true;
            dgvExpenses.RowHeadersWidth = 51;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvExpenses.Size = new Size(892, 552);
            dgvExpenses.TabIndex = 1;
            // 
            // btnDeleteExpense
            // 
            btnDeleteExpense.Location = new Point(1141, 607);
            btnDeleteExpense.Name = "btnDeleteExpense";
            btnDeleteExpense.Size = new Size(187, 86);
            btnDeleteExpense.TabIndex = 2;
            btnDeleteExpense.Text = "Seçili Giderleri Sil";
            btnDeleteExpense.UseVisualStyleBackColor = true;
            btnDeleteExpense.Click += btnDeleteExpense_Click;
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(436, 607);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(50, 20);
            lblTotalAmount.TabIndex = 3;
            lblTotalAmount.Text = "label4";
            // 
            // GiderleriListeleForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1359, 796);
            Controls.Add(lblTotalAmount);
            Controls.Add(btnDeleteExpense);
            Controls.Add(dgvExpenses);
            Controls.Add(groupBox1);
            Name = "GiderleriListeleForm";
            Text = "GiderleriListeleForm";
            Load += GiderleriListeleForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvExpenses).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnListExpenses;
        private DateTimePicker dtpEndDate;
        private DateTimePicker dtpStartDate;
        private ComboBox cmbExpenseType;
        private Label label3;
        private Label label2;
        private Label label1;
        private DataGridView dgvExpenses;
        private Button btnDeleteExpense;
        private Label lblTotalAmount;
    }
}