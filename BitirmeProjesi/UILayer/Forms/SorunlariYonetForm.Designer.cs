namespace UILayer.Forms
{
    partial class SorunlariYonetForm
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
            label2 = new Label();
            chkOnlyAppIssues = new CheckBox();
            cmbStatusFilter = new ComboBox();
            label1 = new Label();
            dgvTickets = new DataGridView();
            groupBox2 = new GroupBox();
            btnUpdateStatus = new Button();
            cmbUpdateStatus = new ComboBox();
            label6 = new Label();
            label5 = new Label();
            label4 = new Label();
            txtTicketDescription = new TextBox();
            label3 = new Label();
            txtTicketTitle = new TextBox();
            txtReportedBy = new TextBox();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).BeginInit();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(btnFilter);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(chkOnlyAppIssues);
            groupBox1.Controls.Add(cmbStatusFilter);
            groupBox1.Controls.Add(label1);
            groupBox1.Location = new Point(56, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(443, 262);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Filtreleme Alanı";
            // 
            // btnFilter
            // 
            btnFilter.Location = new Point(220, 187);
            btnFilter.Name = "btnFilter";
            btnFilter.Size = new Size(121, 52);
            btnFilter.TabIndex = 4;
            btnFilter.Text = "Fitrele";
            btnFilter.UseVisualStyleBackColor = true;
            btnFilter.Click += btnFilter_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(28, 136);
            label2.Name = "label2";
            label2.Size = new Size(227, 20);
            label2.TabIndex = 3;
            label2.Text = "Sadece Yazılım Hatalarını Göster:";
            // 
            // chkOnlyAppIssues
            // 
            chkOnlyAppIssues.AutoSize = true;
            chkOnlyAppIssues.Location = new Point(261, 139);
            chkOnlyAppIssues.Name = "chkOnlyAppIssues";
            chkOnlyAppIssues.Size = new Size(18, 17);
            chkOnlyAppIssues.TabIndex = 2;
            chkOnlyAppIssues.UseVisualStyleBackColor = true;
            // 
            // cmbStatusFilter
            // 
            cmbStatusFilter.FormattingEnabled = true;
            cmbStatusFilter.Location = new Point(138, 78);
            cmbStatusFilter.Name = "cmbStatusFilter";
            cmbStatusFilter.Size = new Size(269, 28);
            cmbStatusFilter.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(28, 81);
            label1.Name = "label1";
            label1.Size = new Size(104, 20);
            label1.TabIndex = 0;
            label1.Text = "Durum Filtresi:";
            // 
            // dgvTickets
            // 
            dgvTickets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvTickets.Location = new Point(56, 292);
            dgvTickets.Name = "dgvTickets";
            dgvTickets.ReadOnly = true;
            dgvTickets.RowHeadersWidth = 51;
            dgvTickets.Size = new Size(709, 494);
            dgvTickets.TabIndex = 1;
            dgvTickets.CellClick += dgvTickets_CellClick;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(btnUpdateStatus);
            groupBox2.Controls.Add(cmbUpdateStatus);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(txtTicketDescription);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(txtTicketTitle);
            groupBox2.Controls.Add(txtReportedBy);
            groupBox2.Location = new Point(771, 66);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(461, 692);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "groupBox2";
            // 
            // btnUpdateStatus
            // 
            btnUpdateStatus.Location = new Point(146, 559);
            btnUpdateStatus.Name = "btnUpdateStatus";
            btnUpdateStatus.Size = new Size(166, 82);
            btnUpdateStatus.TabIndex = 3;
            btnUpdateStatus.Text = "Durum Güncelle";
            btnUpdateStatus.UseVisualStyleBackColor = true;
            btnUpdateStatus.Click += btnUpdateStatus_Click;
            // 
            // cmbUpdateStatus
            // 
            cmbUpdateStatus.FormattingEnabled = true;
            cmbUpdateStatus.Location = new Point(162, 505);
            cmbUpdateStatus.Name = "cmbUpdateStatus";
            cmbUpdateStatus.Size = new Size(258, 28);
            cmbUpdateStatus.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(17, 505);
            label6.Name = "label6";
            label6.Size = new Size(139, 20);
            label6.TabIndex = 1;
            label6.Text = "Durum Güncelleme:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(23, 226);
            label5.Name = "label5";
            label5.Size = new Size(73, 20);
            label5.TabIndex = 1;
            label5.Text = "Açıklama:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(50, 152);
            label4.Name = "label4";
            label4.Size = new Size(46, 20);
            label4.TabIndex = 1;
            label4.Text = "Konu:";
            // 
            // txtTicketDescription
            // 
            txtTicketDescription.Location = new Point(102, 226);
            txtTicketDescription.Multiline = true;
            txtTicketDescription.Name = "txtTicketDescription";
            txtTicketDescription.ReadOnly = true;
            txtTicketDescription.Size = new Size(334, 222);
            txtTicketDescription.TabIndex = 0;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 54);
            label3.Name = "label3";
            label3.Size = new Size(90, 20);
            label3.TabIndex = 1;
            label3.Text = "Bildiren Kişi:";
            // 
            // txtTicketTitle
            // 
            txtTicketTitle.Location = new Point(102, 145);
            txtTicketTitle.Name = "txtTicketTitle";
            txtTicketTitle.ReadOnly = true;
            txtTicketTitle.Size = new Size(334, 27);
            txtTicketTitle.TabIndex = 0;
            // 
            // txtReportedBy
            // 
            txtReportedBy.Location = new Point(102, 54);
            txtReportedBy.Name = "txtReportedBy";
            txtReportedBy.ReadOnly = true;
            txtReportedBy.Size = new Size(334, 27);
            txtReportedBy.TabIndex = 0;
            // 
            // SorunlariYonetForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Info;
            ClientSize = new Size(1314, 816);
            Controls.Add(groupBox2);
            Controls.Add(dgvTickets);
            Controls.Add(groupBox1);
            Name = "SorunlariYonetForm";
            Text = "SorunlariYonetForm";
            Load += SorunlariYonetForm_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTickets).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Button btnFilter;
        private Label label2;
        private CheckBox chkOnlyAppIssues;
        private ComboBox cmbStatusFilter;
        private Label label1;
        private DataGridView dgvTickets;
        private GroupBox groupBox2;
        private ComboBox cmbUpdateStatus;
        private Label label6;
        private Label label5;
        private Label label4;
        private TextBox txtTicketDescription;
        private Label label3;
        private TextBox txtTicketTitle;
        private TextBox txtReportedBy;
        private Button btnUpdateStatus;
    }
}