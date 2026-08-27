namespace UILayer.Forms
{
    partial class YeniGiderForm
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
            btnSave = new Button();
            numEurRate = new NumericUpDown();
            numUsdRate = new NumericUpDown();
            label6 = new Label();
            label5 = new Label();
            label3 = new Label();
            dtpExpenseDate = new DateTimePicker();
            label2 = new Label();
            numAmount = new NumericUpDown();
            label1 = new Label();
            cmbExpenseType = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numEurRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numUsdRate).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnSave);
            groupBox1.Controls.Add(numEurRate);
            groupBox1.Controls.Add(numUsdRate);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(dtpExpenseDate);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(numAmount);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(cmbExpenseType);
            groupBox1.Location = new Point(213, 40);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(648, 467);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Gider / Harcama Bilgileri";
            // 
            // btnSave
            // 
            btnSave.Location = new Point(210, 317);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(199, 92);
            btnSave.TabIndex = 12;
            btnSave.Text = "Gideri Kaydet";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // numEurRate
            // 
            numEurRate.DecimalPlaces = 4;
            numEurRate.Location = new Point(300, 230);
            numEurRate.Maximum = new decimal(new int[] { 999999, 0, 0, 0 });
            numEurRate.Name = "numEurRate";
            numEurRate.Size = new Size(267, 27);
            numEurRate.TabIndex = 11;
            // 
            // numUsdRate
            // 
            numUsdRate.DecimalPlaces = 4;
            numUsdRate.Location = new Point(300, 180);
            numUsdRate.Maximum = new decimal(new int[] { 9999999, 0, 0, 0 });
            numUsdRate.Name = "numUsdRate";
            numUsdRate.Size = new Size(267, 27);
            numUsdRate.TabIndex = 10;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(192, 230);
            label6.Name = "label6";
            label6.Size = new Size(73, 20);
            label6.TabIndex = 9;
            label6.Text = "EUR Kuru:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(190, 187);
            label5.Name = "label5";
            label5.Size = new Size(75, 20);
            label5.TabIndex = 8;
            label5.Text = "USD Kuru:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(179, 132);
            label3.Name = "label3";
            label3.Size = new Size(86, 20);
            label3.TabIndex = 5;
            label3.Text = "İşlem Tarihi:";
            // 
            // dtpExpenseDate
            // 
            dtpExpenseDate.Location = new Point(300, 127);
            dtpExpenseDate.Name = "dtpExpenseDate";
            dtpExpenseDate.Size = new Size(267, 27);
            dtpExpenseDate.TabIndex = 4;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(175, 79);
            label2.Name = "label2";
            label2.Size = new Size(90, 20);
            label2.TabIndex = 3;
            label2.Text = "Gider Tutarı:";
            // 
            // numAmount
            // 
            numAmount.DecimalPlaces = 4;
            numAmount.Location = new Point(300, 77);
            numAmount.Maximum = new decimal(new int[] { 1215752191, 23, 0, 0 });
            numAmount.Name = "numAmount";
            numAmount.Size = new Size(267, 27);
            numAmount.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(188, 34);
            label1.Name = "label1";
            label1.Size = new Size(77, 20);
            label1.TabIndex = 1;
            label1.Text = "Gider Tipi:";
            // 
            // cmbExpenseType
            // 
            cmbExpenseType.FormattingEnabled = true;
            cmbExpenseType.Items.AddRange(new object[] { "Maaş ve Prim Ödemesi", "Fatura (Elektrik, Su, İnternet)", "Teknik Altyapı ve Sunucu", "Kırtasiye ve Ofis", "Diğer" });
            cmbExpenseType.Location = new Point(300, 26);
            cmbExpenseType.Name = "cmbExpenseType";
            cmbExpenseType.Size = new Size(267, 28);
            cmbExpenseType.TabIndex = 0;
            // 
            // YeniGiderForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1048, 558);
            Controls.Add(groupBox1);
            Name = "YeniGiderForm";
            Text = "YeniGiderForm";
            Load += YeniGiderForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numEurRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numUsdRate).EndInit();
            ((System.ComponentModel.ISupportInitialize)numAmount).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label3;
        private DateTimePicker dtpExpenseDate;
        private Label label2;
        private NumericUpDown numAmount;
        private Label label1;
        private ComboBox cmbExpenseType;
        private Button btnSave;
        private NumericUpDown numEurRate;
        private NumericUpDown numUsdRate;
        private Label label6;
        private Label label5;
    }
}