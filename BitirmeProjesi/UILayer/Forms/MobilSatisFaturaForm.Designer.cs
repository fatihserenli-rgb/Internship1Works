namespace UILayer.Forms
{
    partial class MobilSatisFaturaForm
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
            dgvPendingOrders = new DataGridView();
            groupBox2 = new GroupBox();
            label1 = new Label();
            lblTotalAmount = new Label();
            btnApprove = new Button();
            dgvOrderDetails = new DataGridView();
            cmbKasa = new ComboBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPendingOrders).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(dgvPendingOrders);
            groupBox1.Location = new Point(28, 31);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(582, 558);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Onay Bekleyen Siparişler";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(332, 441);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(230, 95);
            btnRefresh.TabIndex = 5;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvPendingOrders
            // 
            dgvPendingOrders.AllowUserToAddRows = false;
            dgvPendingOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPendingOrders.Location = new Point(18, 38);
            dgvPendingOrders.Name = "dgvPendingOrders";
            dgvPendingOrders.ReadOnly = true;
            dgvPendingOrders.RowHeadersWidth = 51;
            dgvPendingOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvPendingOrders.Size = new Size(570, 387);
            dgvPendingOrders.TabIndex = 0;
            dgvPendingOrders.CellClick += dgvPendingOrders_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(cmbKasa);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(lblTotalAmount);
            groupBox2.Controls.Add(btnApprove);
            groupBox2.Controls.Add(dgvOrderDetails);
            groupBox2.Location = new Point(616, 31);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(700, 558);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sipariş İçeriği";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 459);
            label1.Name = "label1";
            label1.Size = new Size(100, 20);
            label1.TabIndex = 4;
            label1.Text = "Toplam Tutar:";
            // 
            // lblTotalAmount
            // 
            lblTotalAmount.AutoSize = true;
            lblTotalAmount.Location = new Point(112, 459);
            lblTotalAmount.Name = "lblTotalAmount";
            lblTotalAmount.Size = new Size(50, 20);
            lblTotalAmount.TabIndex = 3;
            lblTotalAmount.Text = "label1";
            // 
            // btnApprove
            // 
            btnApprove.Location = new Point(464, 441);
            btnApprove.Name = "btnApprove";
            btnApprove.Size = new Size(230, 95);
            btnApprove.TabIndex = 2;
            btnApprove.Text = "Ödemeyi Al ve Faturayı Kes";
            btnApprove.UseVisualStyleBackColor = true;
            btnApprove.Click += btnApprove_Click;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.AllowUserToAddRows = false;
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Location = new Point(6, 38);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersWidth = 51;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(688, 387);
            dgvOrderDetails.TabIndex = 0;
            // 
            // cmbKasa
            // 
            cmbKasa.FormattingEnabled = true;
            cmbKasa.Items.AddRange(new object[] { "Kasa-1", "Kasa-2", "Kasa-3", "Kasa-4", "Kasa-5", "Kasa-6", "Kasa-7", "Kasa-8", "Kasa-9", "Kasa-10" });
            cmbKasa.Location = new Point(293, 441);
            cmbKasa.Name = "cmbKasa";
            cmbKasa.Size = new Size(151, 28);
            cmbKasa.TabIndex = 5;
            // 
            // MobilSatisFaturaForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1328, 728);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "MobilSatisFaturaForm";
            Text = "MobilSatisFaturaForm";
            Load += MobilSatisFaturaForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvPendingOrders).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvPendingOrders;
        private GroupBox groupBox2;
        private Button btnApprove;
        private DataGridView dgvOrderDetails;
        private Label label1;
        private Label lblTotalAmount;
        private Button btnRefresh;
        private ComboBox cmbKasa;
    }
}