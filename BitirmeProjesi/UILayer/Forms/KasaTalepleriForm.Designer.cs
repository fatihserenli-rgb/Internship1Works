namespace UILayer.Forms
{
    partial class KasaTalepleriForm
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
            dgvOrders = new DataGridView();
            groupBox2 = new GroupBox();
            btnDeliver = new Button();
            dgvOrderDetails = new DataGridView();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).BeginInit();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnRefresh);
            groupBox1.Controls.Add(dgvOrders);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(578, 728);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Bekleyen Kasa Talepleri";
            // 
            // btnRefresh
            // 
            btnRefresh.Location = new Point(394, 580);
            btnRefresh.Name = "btnRefresh";
            btnRefresh.Size = new Size(178, 70);
            btnRefresh.TabIndex = 2;
            btnRefresh.Text = "Yenile";
            btnRefresh.UseVisualStyleBackColor = true;
            btnRefresh.Click += btnRefresh_Click;
            // 
            // dgvOrders
            // 
            dgvOrders.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrders.Location = new Point(6, 50);
            dgvOrders.Name = "dgvOrders";
            dgvOrders.ReadOnly = true;
            dgvOrders.RowHeadersWidth = 51;
            dgvOrders.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrders.Size = new Size(566, 524);
            dgvOrders.TabIndex = 0;
            dgvOrders.CellClick += dgvOrders_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnDeliver);
            groupBox2.Controls.Add(dgvOrderDetails);
            groupBox2.Location = new Point(608, 17);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(709, 723);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Sipariş İçeriği";
            // 
            // btnDeliver
            // 
            btnDeliver.Location = new Point(487, 576);
            btnDeliver.Name = "btnDeliver";
            btnDeliver.Size = new Size(178, 69);
            btnDeliver.TabIndex = 1;
            btnDeliver.Text = "Teslim Edildi";
            btnDeliver.UseVisualStyleBackColor = true;
            btnDeliver.Click += btnDeliver_Click;
            // 
            // dgvOrderDetails
            // 
            dgvOrderDetails.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvOrderDetails.Location = new Point(32, 45);
            dgvOrderDetails.Name = "dgvOrderDetails";
            dgvOrderDetails.ReadOnly = true;
            dgvOrderDetails.RowHeadersWidth = 51;
            dgvOrderDetails.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvOrderDetails.Size = new Size(633, 524);
            dgvOrderDetails.TabIndex = 0;
            // 
            // KasaTalepleriForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1423, 784);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "KasaTalepleriForm";
            Text = "KasaTalepleriForm";
            Load += KasaTalepleriForm_Load;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            groupBox2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvOrderDetails).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private DataGridView dgvOrders;
        private GroupBox groupBox2;
        private DataGridView dgvOrderDetails;
        private Button btnDeliver;
        private Button btnRefresh;
    }
}